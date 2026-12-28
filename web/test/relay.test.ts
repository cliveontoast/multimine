import { afterEach, beforeAll, describe, expect, test } from "bun:test";
import { createServer, request as ask, type Server } from "node:http";
import type { AddressInfo } from "node:net";
import { build } from "../build.ts";
import { Action } from "../src/rules/game.ts";
import { realClock } from "../src/program/clock.ts";
import { RelayTransport, WrongPassword } from "../src/program/relay-transport.ts";
import { Relay } from "../src/relay/relay.ts";
import { makeServer, type Options } from "../src/relay/server.ts";
import { FakeClock, makeHost, makePlayer } from "./helpers.ts";

const PASSWORD = "abcdefghijkl";
let folder = "";
beforeAll(async () => void (folder = await build()));
const servers: Server[] = [];
afterEach(() => servers.splice(0).forEach((s) => (s.closeAllConnections?.(), s.close())));

const until = async (what: () => boolean, ms = 4000) => {
  for (const end = Date.now() + ms; Date.now() < end && !what(); ) await Bun.sleep(5);
  expect(what()).toBe(true);
};
async function listen(server: Server, port = 0): Promise<string> {
  servers.push(server);
  await new Promise<void>((done) => server.listen(port, "127.0.0.1", done));
  return `http://127.0.0.1:${(server.address() as AddressInfo).port}`;
}
const start = (more: Partial<Options> = {}) => listen(makeServer({ password: PASSWORD, folder, ...more }));
const quick = { answer: 1500, lost: 700, quiet: 1000, streamStart: 400, again: 50 };
async function tab(base: string, patience = quick) {
  const token = await RelayTransport.enter(PASSWORD, base);
  return new RelayTransport(() => token, base, patience);
}

/** A slow or awkward network in front of the server. */
function between(target: string, how: { delay?: () => number; holdStreams?: boolean; lose?: () => boolean }): Server {
  return createServer(async (req, res) => {
    const parts: Buffer[] = [];
    for await (const p of req) parts.push(p);
    const pause = () => Bun.sleep(how.delay?.() ?? 0);
    await pause();
    const out = ask(target + req.url, { method: req.method, headers: req.headers }, async (back) => {
      if (how.lose?.()) {
        back.destroy();
        return void res.destroy(); // done by the server, but the answer is lost
      }
      const held: Buffer[] = [];
      let last = pause();
      back.on("data", (d) => {
        if (how.holdStreams) held.push(d);
        else last = last.then(() => void (res.headersSent || res.writeHead(back.statusCode!, back.headers), res.write(d)));
      });
      back.on("end", () => void last.then(() => (res.headersSent || res.writeHead(back.statusCode!, back.headers), res.end(Buffer.concat(held)))));
      back.on("error", () => res.destroy());
    });
    out.on("error", () => res.destroy());
    res.on("close", () => out.destroy());
    out.end(Buffer.concat(parts));
  });
}

/** Ann hosts and plays, Bob and Cat join, each from a browser of their own. */
async function party(base: string, trust = 0) {
  const clock = new FakeClock();
  const hosting = await tab(base);
  const { host } = makeHost(hosting, clock);
  expect(await host.start()).toBe(true);
  const ann = makePlayer(hosting, realClock, "Ann", 0xff);
  const bob = makePlayer(await tab(base), realClock, "Bob", 0xff00);
  const cat = makePlayer(await tab(base), realClock, "Cat", 0xff0000);
  await ann.player.join("localhost:14988", false);
  await until(() => ann.player.joined);
  for (const p of [bob, cat]) {
    expect(await p.player.join("localhost")).toBe(true);
    await until(() => p.player.joined);
  }
  host.pickTrust(trust);
  host.pressStart();
  const all = [ann, bob, cat];
  await until(() => all.every((p) => p.log.includes("getReady")));
  clock.pass(5000);
  await until(() => all.every((p) => p.log.includes("play")));
  return { host, all, ann: ann.player, bob: bob.player, cat: cat.player, clock };
}
const picture = (p: any) => JSON.stringify([p.game.cells.map((c: any) => [c.state === "pressed" ? "closed" : c.state, c.owner === 0 ? 0 : c.owner, c.state === "open" ? c.number : 0]), p.game.totals]);

async function playToTheEnd(base: string, trust: number) {
  const { host, all, ann } = await party(base, trust);
  const board = (host as any).game.board;
  const cells = [...board.cells].sort((a: any, b: any) => ((a.index * 37) % 81) - ((b.index * 37) % 81));
  for (const [i, c] of cells.entries()) {
    all[i % 3]!.player.mouse(c.x, c.y, c.mine ? Action.Flag : Action.Open, 0);
    all[(i + 1) % 3]!.player.mouse(c.x, c.y, c.mine ? Action.Flag : Action.Open, 0); // a clash
    if (i % 5 === 0) await Bun.sleep(2);
  }
  await until(() => all.every((p) => p.player.game.over), 12_000);
  await until(() => new Set(all.map((p) => JSON.stringify([...p.player.game.totals.entries()].length))).size === 1);
  await Bun.sleep(100);
  // On your own screen you are owner 0 or your number, so owners are compared by colour.
  const seen = all.map(({ player: p }) =>
    JSON.stringify(p.game.cells.map((c) => [c.state, c.state === "closed" ? null : p.colourOf(c.owner), c.state === "open" ? c.number : null])),
  );
  expect(new Set(seen).size).toBe(1);
  expect(ann.game.cells.filter((c) => c.state === "open").length).toBeGreaterThan(20);
}

describe("playing through the go-between", () => {
  for (const trust of [0, 1])
    test(`a full game, ${trust ? "full" : "zero"} trust`, async () => playToTheEnd(await start(), trust));

  test("a full game over a slow network that loses some answers", async () => {
    let n = 0;
    const slow = between(await start(), { delay: () => (n++ * 7) % 30, lose: () => n % 23 === 0 });
    await playToTheEnd(await listen(slow), 1);
  }, 20_000);

  test("a full game over a network that holds streams back", async () => {
    await playToTheEnd(await listen(between(await start(), { holdStreams: true })), 0);
  }, 20_000);

  test("chat, leaving, and stopping the server", async () => {
    const { host, ann, bob, cat, all } = await party(await start());
    bob.chat("hi");
    await until(() => [ann, cat].every((p) => p.history.endsWith("Bob: hi")));
    bob.leave();
    await until(() => ann.others.size === 1 && cat.others.size === 1);
    host.stop();
    await until(() => !cat.joined && !ann.joined);
    expect(all[2]!.log.at(-1)).toContain("|");
  });

  test("several games at once, each on a port of its own, and all in the list", async () => {
    const base = await start();
    const looking = await tab(base);
    expect(await looking.games()).toEqual([]);
    const hosts = await Promise.all(["One", "Two", "Three"].map(async (name) => Object.assign(makeHost(await tab(base), realClock).host, { name })));
    expect(await Promise.all(hosts.map((h) => h.start()))).toEqual([true, true, true]); // all at the same moment
    expect(hosts.map((h) => h.port).sort()).toEqual(["14988", "14989", "14990"]);
    const names = async () => (await looking.games()).map((g) => `${g.port} ${g.name} ${g.players}/${g.limit}`);
    const wanted = hosts.map((h) => `${h.port} ${h.name} 0/4`).sort();
    for (let i = 0; i < 100 && String(await names()) !== String(wanted); i++) await Bun.sleep(10);
    expect(await names()).toEqual(wanted);

    // Joining one of them leaves the others alone.
    const bob = makePlayer(await tab(base), realClock, "Bob");
    expect(await bob.player.join("localhost:14989")).toBe(true);
    await until(() => bob.player.joined);
    expect(hosts.map((h) => [h.port, h.players.length]).sort()).toEqual([["14988", 0], ["14989", 1], ["14990", 0]]);
    for (const h of hosts) h.stop();
    for (let i = 0; i < 100 && (await names()).length; i++) await Bun.sleep(10);
    expect(await names()).toEqual([]);
    expect((looking as any).line).toBeNull(); // looking takes no place on the server
  });

  test("joining when nobody is hosting", async () => {
    const p = makePlayer(await tab(await start()), realClock, "Bob");
    expect(await p.player.join("localhost")).toBe(false);
    expect(p.log.at(-1)).toContain("Could not connect to server");
    expect(await p.player.join("toast.hopto.org")).toBe(false);
    expect(p.log.at(-1)).toContain("Host not found");
  });

  test("a player whose computer disappears is removed", async () => {
    const base = await start({ grace: 300 });
    const { ann, bob } = await party(base);
    const line = (bob as any).transport.line;
    line.finished = true; // says nothing more, and never says goodbye
    line.stream.abort();
    await until(() => ann.others.size === 1, 7000);
  }, 10_000);

  test("after the server restarts, players are told and can join again", async () => {
    const base = await start();
    const { ann, bob } = await party(base);
    const old = servers.at(-1)!;
    old.closeAllConnections?.();
    await new Promise((done) => old.close(done));
    await listen(makeServer({ password: PASSWORD, folder }), Number(new URL(base).port));
    await until(() => !bob.joined, 6000);
    expect(ann.joined).toBe(true); // the host's own player is in the host's browser
    const looking = await tab(base);
    for (let i = 0; i < 100 && !(await looking.games())[0]?.name; i++) await Bun.sleep(50);
    expect(await looking.games()).toMatchObject([{ port: 14988, name: "A nameless server", limit: 4, playing: true }]);
    for (let i = 0; i < 40 && !bob.joined; i++) {
      await bob.join("localhost");
      await Bun.sleep(100);
    }
    expect(bob.joined).toBe(true);
  }, 15_000);

  test("a tab that isn't playing leaves the server alone", async () => {
    const base = await start();
    const t = await tab(base);
    const { host } = makeHost(t, realClock);
    await host.start();
    expect((t as any).line.finished).toBe(false);
    host.stop();
    await until(() => (t as any).line.finished);
  });
});

describe("the door", () => {
  test("only the password lets you in; spaces and capitals don't matter", async () => {
    const base = await start();
    expect(RelayTransport.enter("abcdefghijkm", base)).rejects.toThrow(WrongPassword);
    expect(RelayTransport.enter("", base)).rejects.toThrow(WrongPassword);
    expect(await RelayTransport.enter(" ABCD efgh-ijkl ", base)).toBeString();
    for (const path of ["hello", "send", "leave", "games", "stream?client=x&got=0", "allowed"])
      for (const headers of [{}, { "x-multimine": "wrong" }])
        expect((await fetch(`${base}/api/${path}`, { method: path.includes("stream") ? "GET" : "POST", headers: headers as any })).status).toBe(403);
  });
  test("many wrong guesses are turned away, even with a made-up address", async () => {
    const base = await start();
    const guess = (i: number, password: string) =>
      fetch(`${base}/api/enter`, { method: "POST", headers: { "x-forwarded-for": `1.1.1.${i}, 9.9.9.9:${5000 + i}` }, body: JSON.stringify({ password }) });
    for (let i = 0; i < 20; i++) expect((await guess(i, "wrong")).status).toBe(403);
    expect((await guess(30, PASSWORD)).status).toBe(429);
    expect((await fetch(`${base}/api/enter`, { method: "POST", body: JSON.stringify({ password: PASSWORD }) })).status).toBe(200);
  });
  test("a short or missing password stops the server from starting", () => {
    for (const password of ["", "abc", "123456789012"]) expect(() => makeServer({ password, folder })).toThrow("at least 12 letters");
  });
  test("a changed password shuts out old tokens", async () => {
    const token = await RelayTransport.enter(PASSWORD, await start());
    const base = await start({ password: "zzzzzzzzzzzz" });
    const t = new RelayTransport(() => token, base);
    expect(await t.allowed()).toBe(false);
    expect(t.listen(1, () => {})).rejects.toThrow("The password has changed");
  });
  test("the page is served, and nothing outside it", async () => {
    const base = await start();
    const page = await fetch(base);
    expect(page.headers.get("content-type")).toContain("text/html");
    expect(await page.text()).toContain("main.js");
    expect((await fetch(`${base}/main.js`, { headers: { "if-none-match": (await fetch(`${base}/main.js`)).headers.get("etag")! } })).status).toBe(304);
    for (const path of ["/../package.json", "/%2e%2e/package.json", "/server.mjs", "/..%5cpackage.json"]) expect((await fetch(base + path)).status).toBe(404);
  });
  test("bad requests do no harm", async () => {
    const base = await start();
    const headers = { "x-multimine": await RelayTransport.enter(PASSWORD, base) };
    const post = (path: string, body: string) => fetch(`${base}/api/${path}`, { method: "POST", headers, body });
    const { client } = (await (await post("hello", "")).json()) as any;
    for (const body of ["", "{", "null", "[]", "{}", JSON.stringify({ client, batch: 1, got: 0, frames: [{ k: "nope" }] }), "x".repeat(70_000)])
      expect((await post("send", body)).status).toBe(400);
    expect((await post("send", JSON.stringify({ client: "nobody", batch: 1, got: 0, frames: [] }))).status).toBe(410);
    expect((await fetch(`${base}/api/info`)).status).toBe(200);
  });
});

test("the list of games holds only what a host says about its own port", () => {
  const relay = new Relay();
  const [host, other] = [relay.hello()!, relay.hello()!];
  const info = { name: "Ours", players: 1, limit: 4, playing: false };
  relay.batch(host, 1, 0, [{ k: "listen", port: 5 }]);
  expect(relay.games()).toEqual([{ port: 5, name: "", players: 0, limit: 0, playing: false }]); // a page from before the list
  relay.batch(host, 2, 0, [{ k: "describe", port: 5, ...info, extra: "x" }]);
  expect(relay.batch(other, 1, 0, [{ k: "describe", port: 5, ...info, name: "Mine" }, { k: "describe", port: 6, ...info }])).toBe("ok");
  expect(relay.games()).toEqual([{ port: 5, ...info }]);
  for (const wrong of [{ name: "x".repeat(32) }, { name: 5 }, { players: -1 }, { limit: 1.5 }, { playing: "yes" }]) {
    const c = relay.hello()!;
    expect(relay.batch(c, 1, 0, [{ k: "describe", port: 5, ...info, ...wrong }])).toBe("bad");
    relay.leave(c);
  }
  relay.leave(host);
  expect(relay.games()).toEqual([]);
});

test("a browser that never collects its messages is dropped", () => {
  const relay = new Relay();
  const [host, player] = [relay.hello()!, relay.hello()!];
  relay.batch(host, 1, 0, [{ k: "listen", port: 1 }]);
  relay.batch(player, 1, 0, [{ k: "connect", port: 1, id: "a" }]);
  for (let i = 2; i < 5100; i++) relay.batch(player, i, 0, [{ k: "data", id: "a", m: { i } }]);
  expect(relay.count).toBe(1);
});
