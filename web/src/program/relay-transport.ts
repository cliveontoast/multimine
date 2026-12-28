import type { Down, Line, Up } from "../relay/frames.ts";
import { pair } from "./memory-transport.ts";
import {
  Inbox, PortTaken, isThisComputer,
  type Connection, type GameInfo, type Handlers, type Listener, type OpenGame, type Transport,
} from "./transport.ts";

export class WrongPassword extends Error {}

/** Unlike randomUUID, this also works on a page without https. */
const newId = () => Array.from(crypto.getRandomValues(new Uint8Array(16)), (b) => b.toString(16).padStart(2, "0")).join("");

const wait = (ms: number) => new Promise<void>((done) => setTimeout(done, ms));

/**
 * Plays through the website's own server, over ordinary web requests. Works wherever the page
 * itself loads. One stream brings everything in, and one request at a time takes things out.
 */
export class RelayTransport implements Transport {
  private line: LineToServer | null = null;
  private hosting = new Map<number, (c: Connection) => void>();
  private described = new Map<number, GameInfo>();

  constructor(
    private token: () => string,
    private base = "",
    private patience = { answer: 15_000, lost: 45_000, quiet: 40_000, streamStart: 4000, again: 5000 },
  ) {}

  /** Whether this page came from a server that passes messages along. */
  static async offered(base = ""): Promise<boolean> {
    try {
      const answer = await fetch(`${base}/api/info`, { signal: AbortSignal.timeout(20_000) });
      return answer.ok && (await answer.json()).multimine === "relay";
    } catch {
      return false;
    }
  }
  /** Exchanges the password for a token to keep. */
  static async enter(password: string, base = ""): Promise<string> {
    const answer = await fetch(`${base}/api/enter`, { method: "POST", body: JSON.stringify({ password }) });
    if (answer.status === 403) throw new WrongPassword("That is not the password.");
    if (answer.status === 429) throw new WrongPassword("Too many wrong passwords. Try again in 10 minutes.");
    if (!answer.ok) throw new Error("The server did not answer.");
    return (await answer.json()).token;
  }

  /** Whether the kept token still works. When unsure, yes: joining gives a proper error. */
  async allowed(): Promise<boolean> {
    if (!this.token()) return false;
    try {
      return (await fetch(`${this.base}/api/allowed`, { headers: { "x-multimine": this.token() } })).status !== 403;
    } catch {
      return true;
    }
  }

  async listen(port: number, accept: (c: Connection) => void): Promise<Listener> {
    if (!(await this.claim(port, accept))) throw new PortTaken();
    this.hosting.set(port, accept);
    return {
      describe: (info) => {
        if (this.hosting.get(port) !== accept) return;
        this.described.set(port, info);
        this.line?.send({ k: "describe", port, ...info });
      },
      close: () => {
        if (this.hosting.get(port) !== accept) return;
        this.hosting.delete(port);
        this.described.delete(port);
        this.line?.accept.delete(port);
        this.line?.send({ k: "unlisten", port });
        this.line?.restIfIdle();
      },
    };
  }
  private async claim(port: number, accept: (c: Connection) => void): Promise<boolean> {
    const line = await this.connected();
    const ok = await line.ask({ k: "listen", port }, (f) => (f.k === "listening" && f.port === port ? f.ok : null));
    if (ok) line.accept.set(port, accept);
    else line.restIfIdle();
    return ok;
  }
  /** After the server restarts, the host opens again by itself, so that players can come back. */
  private async reopen(): Promise<void> {
    for (const [port, accept] of [...this.hosting]) {
      while (this.hosting.get(port) === accept) {
        if (await this.claim(port, accept).catch(() => false)) {
          const info = this.described.get(port);
          if (info) this.line?.send({ k: "describe", port, ...info });
          break;
        }
        await wait(this.patience.again);
      }
      if (this.hosting.get(port) !== accept) this.line?.accept.delete(port);
    }
  }

  /** Asks without a line of its own, so that looking takes up no place on the server. */
  async games(): Promise<OpenGame[]> {
    const answer = await fetch(`${this.base}/api/games`, {
      method: "POST",
      headers: { "x-multimine": this.token() },
      signal: AbortSignal.timeout(this.patience.answer),
    }).catch(() => null);
    if (!answer?.ok) throw new Error("The server is not answering");
    return (await answer.json()).games;
  }

  async connect(host: string, port: number): Promise<Connection> {
    const name = host.trim().toLowerCase();
    if (!isThisComputer(name) && name !== globalThis.location?.hostname) throw new Error("Host not found");
    const own = this.hosting.get(port);
    if (own) {
      // The host's own player needs no network.
      const [a, b] = pair((run) => queueMicrotask(run));
      own(b);
      return a;
    }
    const line = await this.connected();
    const id = newId();
    const connection = new RelayEnd(line, id);
    line.ends.set(id, connection);
    const ok = await line
      .ask({ k: "connect", port, id }, (f) => ("id" in f && f.id === id ? (f.k === "connected" ? true : f.k === "refused" ? false : null) : null))
      .catch((e) => {
        connection.close();
        throw e;
      });
    if (ok) return connection;
    line.ends.delete(id);
    line.restIfIdle();
    throw new Error("Could not connect to server");
  }

  /** For when the page closes: there is no time to wait for anything. */
  leave(): void {
    this.hosting.clear();
    this.described.clear();
    this.line?.leave();
  }

  private async connected(): Promise<LineToServer> {
    if (!this.line || this.line.finished) {
      this.line = new LineToServer(this.base, this.token(), this.patience, () => void this.reopen());
    }
    await this.line.ready;
    return this.line;
  }
}

class RelayEnd implements Connection {
  readonly inbox = new Inbox();
  private open = true;
  constructor(private line: LineToServer, readonly id: string) {}

  send(message: object): void {
    if (this.open) this.line.send({ k: "data", id: this.id, m: message });
  }
  close(): void {
    if (!this.open) return;
    this.open = false;
    this.inbox.stop();
    this.line.ends.delete(this.id);
    this.line.send({ k: "bye", id: this.id });
    this.line.restIfIdle();
  }
  gone(how: "closed" | "broken"): void {
    if (!this.open) return;
    this.open = false;
    this.line.ends.delete(this.id);
    this.inbox.closed(how);
    this.line.restIfIdle();
  }
  start(handlers: Handlers): void {
    this.inbox.start(handlers);
  }
}

/** Everything one tab says to the server. Lives only while the tab hosts or plays. */
class LineToServer {
  readonly ends = new Map<string, RelayEnd>();
  readonly accept = new Map<number, (c: Connection) => void>();
  readonly ready: Promise<void>;
  finished = false;

  private client = "";
  private got = 0;
  private told = 0;
  private batch = 0;
  private queue: Up[] = [];
  private sending = false;
  private once = false;
  private stream: AbortController | null = null;
  private asking = new Set<(f: Down | null) => void>();
  private lastWord = performance.now();

  constructor(
    private base: string,
    private token: string,
    private patience: { answer: number; lost: number; quiet: number; streamStart: number },
    private lost: () => void,
  ) {
    this.ready = this.begin();
  }

  private request(path: string, body?: object): Promise<Response> {
    const text = body && JSON.stringify(body);
    return fetch(`${this.base}/api/${path}`, {
      method: "POST",
      headers: { "x-multimine": this.token },
      body: text,
      signal: AbortSignal.timeout(this.patience.answer),
    });
  }

  private async begin(): Promise<void> {
    try {
      const answer = await this.request("hello");
      if (answer.status === 403) {
        // Azure also says 403, without this, when the day's free allowance is used up.
        const { error } = await answer.json().catch(() => ({}));
        throw error === "password" ? new WrongPassword("The password has changed. Reload the page.") : new Error("The server has used up its free time for today");
      }
      if (answer.status === 503) throw new Error("The server is full");
      if (!answer.ok) throw new Error("The server is not answering");
      this.client = (await answer.json()).client;
    } catch (e) {
      this.finished = true;
      throw e instanceof TypeError || (e as Error).name === "TimeoutError" ? new Error("The server is not answering") : e;
    }
    this.lastWord = performance.now();
    void this.listenForever();
  }

  /** Sends a frame and waits for the answer that `pick` recognises. */
  ask(f: Up, pick: (f: Down) => boolean | null): Promise<boolean> {
    return new Promise((done, fail) => {
      const finish = (run: () => void) => {
        clearTimeout(timer);
        this.asking.delete(hear);
        run();
      };
      const hear = (answer: Down | null) => {
        if (!answer) return finish(() => fail(new Error("The connection to the server was lost")));
        const picked = pick(answer);
        if (picked !== null) finish(() => done(picked));
      };
      const timer = setTimeout(() => finish(() => fail(new Error("The server is not answering"))), this.patience.answer);
      this.asking.add(hear);
      this.send(f);
    });
  }

  send(f: Up): void {
    if (this.finished) return;
    this.queue.push(f);
    void this.pump();
  }

  /** What is queued while a request is under way goes together in the next one. */
  private async pump(): Promise<void> {
    if (this.sending) return;
    this.sending = true;
    while (!this.finished && (this.queue.length || this.got - this.told >= 200)) {
      const frames = this.queue.splice(0, 100);
      const batch = ++this.batch;
      for (let tries = 0; !this.finished; tries++) {
        const { got } = this;
        try {
          const answer = await this.request("send", { client: this.client, batch, got, frames });
          if (answer.ok) {
            this.told = got;
            this.lastWord = performance.now();
            break;
          }
          if (answer.status < 500) return this.end("broken");
        } catch {
          // Tried again below.
        }
        if (this.tooLong()) return this.end("broken");
        await wait(Math.min(300 * 2 ** tries, 4000));
      }
    }
    this.sending = false;
    if (this.resting) this.leave();
  }

  private tooLong(): boolean {
    return performance.now() - this.lastWord > this.patience.lost;
  }

  private async listenForever(): Promise<void> {
    for (let tries = 0; !this.finished; ) {
      const before = this.lastWord;
      try {
        await this.listenOnce();
      } catch {
        // Tried again below.
      }
      if (this.finished) return;
      if (this.lastWord !== before) {
        tries = 0;
        continue;
      }
      if (this.tooLong()) return this.end("broken");
      await wait(Math.min(300 * 2 ** tries++, 4000));
    }
  }

  private async listenOnce(): Promise<void> {
    const { once } = this;
    const stream = (this.stream = new AbortController());
    let watchdog = setTimeout(() => {
      // Some company networks and virus scanners hold a stream back until it ends.
      if (!once) this.once = true;
      stream.abort();
    }, once ? this.patience.quiet : this.patience.streamStart);
    try {
      const answer = await fetch(`${this.base}/api/stream?client=${this.client}&got=${this.got}${once ? "&once" : ""}`, {
        headers: { "x-multimine": this.token },
        signal: stream.signal,
        cache: "no-store",
      });
      if (answer.status === 410 || answer.status === 403) return this.end("broken");
      if (!answer.ok || !answer.body) return;
      const reader = answer.body.getReader();
      const decoder = new TextDecoder();
      let rest = "";
      for (;;) {
        const { done, value } = await reader.read();
        clearTimeout(watchdog);
        if (this.finished) return;
        this.lastWord = performance.now();
        if (done) return;
        watchdog = setTimeout(() => stream.abort(), this.patience.quiet);
        const lines = (rest + decoder.decode(value, { stream: true })).split("\n");
        rest = lines.pop()!;
        for (const l of lines) if (l) this.hear(JSON.parse(l));
      }
    } finally {
      clearTimeout(watchdog);
    }
  }

  private hear(line: Line | { gone: true }): void {
    if ("gone" in line) return this.end("broken");
    if (this.finished || line.s <= this.got) return;
    this.got = line.s;
    if (this.got - this.told >= 200) void this.pump();
    const { f } = line;
    for (const hear of [...this.asking]) hear(f);
    if (f.k === "open") {
      const accept = this.accept.get(f.port);
      if (!accept) return this.send({ k: "bye", id: f.id });
      const end = new RelayEnd(this, f.id);
      this.ends.set(f.id, end);
      accept(end);
    } else if (f.k === "data") this.ends.get(f.id)?.inbox.message(f.m);
    else if (f.k === "gone") this.ends.get(f.id)?.gone(f.how);
  }

  // Ending -------------------------------------------------------------------------------

  private get resting(): boolean {
    return !this.finished && !this.ends.size && !this.accept.size && !this.asking.size && !this.queue.length;
  }
  /** A tab that isn't hosting or playing uses none of the server's daily allowance. */
  restIfIdle(): void {
    if (!this.sending && this.resting) this.leave();
  }
  leave(): void {
    if (this.finished) return;
    this.finished = true;
    this.stream?.abort();
    if (!this.client) return;
    fetch(`${this.base}/api/leave`, {
      method: "POST",
      headers: { "x-multimine": this.token },
      body: JSON.stringify({ client: this.client }),
      keepalive: true, // goes out even while the page is closing
    }).catch(() => {});
  }
  private end(how: "broken"): void {
    if (this.finished) return;
    this.finished = true;
    this.stream?.abort();
    for (const hear of [...this.asking]) hear(null);
    this.accept.clear();
    this.lost();
    for (const e of [...this.ends.values()]) e.gone(how);
  }
}
