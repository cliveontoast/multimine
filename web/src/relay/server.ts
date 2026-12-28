import { createHash, createHmac, timingSafeEqual } from "node:crypto";
import { readFileSync, readdirSync } from "node:fs";
import { createServer, type IncomingMessage, type Server, type ServerResponse } from "node:http";
import { extname, join, relative } from "node:path";
import { gzipSync } from "node:zlib";
import { PASSWORD_LENGTH, passwordLetters, type Line } from "./frames.ts";
import { Relay, type Sink } from "./relay.ts";

export interface Options {
  password: string;
  /** The built page. */
  folder: string;
  /** Milliseconds. A stream is ended after `stream`, so that a dead one is noticed. */
  stream?: number;
  beat?: number;
  grace?: number;
}

const BODY_LIMIT = 64 * 1024;
const TRIES = 20; // wrong passwords from one address
const TRIES_FOR = 10 * 60_000;
const TYPES: Record<string, string> = {
  ".html": "text/html; charset=utf-8",
  ".js": "text/javascript; charset=utf-8",
  ".css": "text/css; charset=utf-8",
  ".bmp": "image/bmp",
  ".ico": "image/x-icon",
};
const SAFETY = {
  "x-content-type-options": "nosniff",
  "referrer-policy": "no-referrer",
  "content-security-policy":
    "default-src 'self'; style-src 'self' 'unsafe-inline'; img-src 'self' data: blob:; frame-ancestors 'none'; base-uri 'none'; form-action 'none'",
};

/** The page and the go-between. Uses only what comes with Node.js. */
export function makeServer(options: Options): Server {
  const { stream = 60_000, beat = 15_000 } = options;
  const password = passwordLetters(options.password);
  if (password.length < PASSWORD_LENGTH) throw new Error(`The password needs at least ${PASSWORD_LENGTH} letters (a to z).`);
  // Stays the same when the server restarts, and changes with the password.
  const token = createHmac("sha256", password).update("multimine 1").digest("base64url");
  const relay = new Relay(options.grace);
  const files = load(options.folder);
  const wrong = new Map<string, { count: number; until: number }>();

  const sweeping = setInterval(() => {
    relay.sweep();
    for (const [who, w] of wrong) if (w.until < Date.now()) wrong.delete(who);
  }, 5000);

  const server = createServer((request, response) => {
    answer(request, response).catch(() => {
      if (!response.headersSent) reply(response, 500, { error: "error" });
      else response.end();
    });
  });
  server.on("close", () => clearInterval(sweeping));
  return server;

  async function answer(request: IncomingMessage, response: ServerResponse): Promise<void> {
    const url = new URL(request.url ?? "/", "http://x");
    if (!url.pathname.startsWith("/api/")) return page(request, response, url.pathname);
    if (url.pathname === "/api/info") return reply(response, 200, { multimine: "relay" });
    if (url.pathname === "/api/enter" && request.method === "POST") return enter(request, response);
    if (!same(String(request.headers["x-multimine"] ?? ""), token)) return reply(response, 403, { error: "password" });

    if (url.pathname === "/api/stream") {
      const [id, got] = [url.searchParams.get("client") ?? "", Number(url.searchParams.get("got"))];
      return open(response, id, got, url.searchParams.has("once"));
    }
    if (url.pathname === "/api/allowed") return reply(response, 200, {});
    if (request.method !== "POST") return reply(response, 405, { error: "method" });
    if (url.pathname === "/api/games") return reply(response, 200, { games: relay.games() });
    if (url.pathname === "/api/hello") {
      const client = relay.hello();
      return client ? reply(response, 200, { client }) : reply(response, 503, { error: "full" });
    }
    const body = await read(request);
    if (url.pathname === "/api/leave") {
      relay.leave(String(body?.client));
      return reply(response, 200, {});
    }
    if (url.pathname === "/api/send") {
      if (!Number.isInteger(body?.batch) || !Number.isInteger(body.got) || !Array.isArray(body.frames)) return reply(response, 400, { error: "bad" });
      const result = relay.batch(String(body.client), body.batch, body.got, body.frames);
      return reply(response, { ok: 200, unknown: 410, bad: 400 }[result], {});
    }
    reply(response, 404, { error: "not found" });
  }

  async function enter(request: IncomingMessage, response: ServerResponse): Promise<void> {
    // Azure adds the real address at the end.
    const who = String(request.headers["x-forwarded-for"] ?? request.socket.remoteAddress).split(",").at(-1)!.trim().replace(/^([\d.]+):\d+$/, "$1");
    const before = wrong.get(who);
    if (before && before.until > Date.now() && before.count >= TRIES) return reply(response, 429, { error: "wait" });
    const body = await read(request);
    if (typeof body?.password === "string" && same(passwordLetters(body.password), password)) return reply(response, 200, { token });
    const fresh = !before || before.until < Date.now();
    if (wrong.size < 10_000 || before) wrong.set(who, { count: fresh ? 1 : before.count + 1, until: fresh ? Date.now() + TRIES_FOR : before.until });
    reply(response, 403, { error: "password" });
  }

  /** `once` ends after the first lines, for networks that hold a stream back until it ends. */
  function open(response: ServerResponse, id: string, got: number, once: boolean): void {
    const write = (lines: Line[]) => response.write(lines.map((l) => JSON.stringify(l) + "\n").join(""));
    let first = true;
    const start = () => {
      if (first) response.writeHead(200, { ...SAFETY, "content-type": "application/x-ndjson", "cache-control": "no-store, no-transform", "x-accel-buffering": "no" });
      first = false;
    };
    const finish = () => {
      clearTimeout(ending);
      clearInterval(beating);
      relay.detach(id, sink);
      if (response.writableEnded) return;
      start();
      response.end();
    };
    const sink: Sink = {
      lines(lines) {
        start();
        write(lines);
        if (once) finish();
      },
      end: finish,
    };
    const ending = setTimeout(finish, once ? Math.min(stream, 20_000) : stream);
    const beating = once ? undefined : setInterval(() => response.write("\n"), beat);
    response.on("close", finish);
    if (!once) {
      // Sent at once, so the browser can tell that streaming works.
      start();
      response.write("\n");
    }
    if (!relay.attach(id, Number.isInteger(got) ? got : 0, sink)) {
      if (first) {
        first = false;
        reply(response, 410, { error: "gone" });
      } else response.write('{"gone":true}\n');
      finish();
    }
  }

  function page(request: IncomingMessage, response: ServerResponse, path: string): void {
    const file = files.get(path === "/" ? "/index.html" : path);
    if (!file || (request.method !== "GET" && request.method !== "HEAD")) return reply(response, 404, { error: "not found" });
    const headers: Record<string, string> = { ...SAFETY, "content-type": file.type, "cache-control": "no-cache", etag: file.tag, vary: "accept-encoding" };
    if (request.headers["if-none-match"] === file.tag) {
      response.writeHead(304, headers).end();
      return;
    }
    const zip = /\bgzip\b/.test(String(request.headers["accept-encoding"] ?? ""));
    if (zip) headers["content-encoding"] = "gzip";
    const body = zip ? file.zipped : file.body;
    response.writeHead(200, { ...headers, "content-length": body.length }).end(request.method === "HEAD" ? undefined : body);
  }
}

const same = (a: string, b: string) => {
  const digest = (s: string) => createHash("sha256").update(s).digest();
  return timingSafeEqual(digest(a), digest(b));
};

function reply(response: ServerResponse, status: number, body: object): void {
  if (response.writableEnded) return;
  response.writeHead(status, { ...SAFETY, "content-type": "application/json", "cache-control": "no-store" }).end(JSON.stringify(body));
}

/** Null when it is too long or not JSON. */
async function read(request: IncomingMessage): Promise<any> {
  const parts: Buffer[] = [];
  let size = 0;
  for await (const part of request) {
    size += part.length;
    if (size <= BODY_LIMIT) parts.push(part);
  }
  if (size > BODY_LIMIT) return null;
  try {
    return JSON.parse(Buffer.concat(parts).toString("utf8"));
  } catch {
    return null;
  }
}

/** Read once at the start, so that a request can never reach any other file. */
function load(folder: string) {
  const files = new Map<string, { body: Buffer; zipped: Buffer; type: string; tag: string }>();
  const walk = (at: string) => {
    for (const entry of readdirSync(at, { withFileTypes: true })) {
      const path = join(at, entry.name);
      if (entry.isDirectory()) {
        walk(path);
        continue;
      }
      const body = readFileSync(path);
      const tag = `"${createHash("sha256").update(body).digest("base64url").slice(0, 22)}"`;
      const type = TYPES[extname(path).toLowerCase()] ?? "application/octet-stream";
      files.set(`/${relative(folder, path).replace(/\\/g, "/")}`, { body, zipped: gzipSync(body), type, tag });
    }
  };
  walk(folder);
  return files;
}
