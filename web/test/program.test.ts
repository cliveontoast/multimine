import { describe, expect, test } from "bun:test";
import { Files } from "../src/program/files.ts";
import { MemoryNetwork } from "../src/program/memory-transport.ts";
import { Player } from "../src/program/player.ts";
import { Action, type Game } from "../src/rules/game.ts";
import { View } from "../src/rules/view.ts";
import { FakeClock, makeHost, makePlayer, memoryStore, table } from "./helpers.ts";

/** What each player's screen shows of the board, with owners as real player numbers. */
const screen = (p: Player) =>
  p.game.cells.map((c) => `${c.state[0]}${c.state === "closed" ? "" : c.owner}${c.state === "open" ? (c.mine ? "*" : c.number) : ""}`).join(" ");
const total = (viewer: Player, of: Player) => viewer.game.totals[viewer === of ? 0 : of.game.me];
const titles = (log: string[]) => log.map((l) => l.split("|")[0]);

describe("joining", () => {
  test("players get numbers, names, colours and the server's details", async () => {
    const { players, people, host } = await table(["Ann", "Bob", "Cat"]);
    expect(players.map((p) => p.game.me)).toEqual([1, 2, 3]);
    expect([...players[2]!.others]).toEqual([
      [1, { name: "Ann", colour: 0x100000 }],
      [2, { name: "Bob", colour: 0x100001 }],
    ]);
    expect([...players[0]!.others.keys()]).toEqual([2, 3]);
    expect(players[1]!.details).toMatchObject({ serverName: "A nameless server", port: 14988, noGameOn: true });
    expect(host.players).toEqual([1, 2, 3]);
    expect(people[1]!.log[0]).toContain("localhost|This client successfully connected");
    expect(people[1]!.log[1]).toBe("accepted");
    expect(players[1]!.history).toContain("5 pts for flagging a square");
  });

  test("a full server says so and the player can try again", async () => {
    const { net, clock, host, players } = await table(["Ann", "Bob"], "2");
    const late = makePlayer(net, clock, "Late");
    for (let i = 0; i < 5; i++) {
      await late.player.join("localhost");
      await net.settle();
      expect(titles(late.log).at(-1)).toBe("Server full");
    }
    players[1]!.leave();
    await net.settle();
    await late.player.join("localhost");
    await net.settle();
    expect(late.player.game.me).toBe(2);
    expect(host.players).toEqual([1, 2]);
  });

  test("wrong places are reported", async () => {
    const net = new MemoryNetwork();
    const { player, log } = makePlayer(net, new FakeClock(), "Ann");
    expect(await player.join("toast.hopto.org")).toBe(false);
    expect(await player.join("localhost:5")).toBe(false);
    expect(log.filter((l) => l.startsWith("Network Error"))).toEqual([
      "Network Error|Socket Error: Host not found",
      "Network Error|Socket Error: Connection refused",
    ]);
  });

  test("bad numbers, taken ports and old versions are refused", async () => {
    const net = new MemoryNetwork();
    const clock = new FakeClock();
    const one = makeHost(net, clock);
    one.host.maximumPlayers = "";
    expect(await one.host.start()).toBe(false);
    one.host.maximumPlayers = "0";
    expect(await one.host.start()).toBe(false);
    one.host.maximumPlayers = "1";
    one.host.port = "65536";
    expect(await one.host.start()).toBe(false);
    one.host.port = "14988";
    expect(await one.host.start()).toBe(true);
    const two = makeHost(net, clock);
    two.host.port = "65535";
    expect(await two.host.start()).toBe(true);
    const three = makeHost(net, clock);
    three.host.port = "65535"; // taken, and there is no next one
    expect(await three.host.start()).toBe(false);
    expect(three.log).toEqual(["Could not start server|Failed to Start Server"]);
    two.host.stop();

    for (const [version, number, reason] of [[29, 0, 1], [30, 1, 2]] as const) {
      const got: any[] = [];
      const c = await net.connect("localhost", 14988);
      c.start({
        message: (m: any) => {
          got.push(m);
          if (m.type === 1) c.send({ type: 2, name: "x", colour: 1, serverNumber: m.serverNumber + number, version });
        },
        closed: (how) => got.push(how),
      });
      await net.settle();
      expect(got[1]).toMatchObject({ type: 0, reason });
      expect(got[2]).toBe("closed");
    }
    expect(one.host.players).toEqual([]);
  });

  test("a taken port gives the next free one, and any other trouble is reported", async () => {
    const net = new MemoryNetwork();
    const hosts = [1, 2, 3].map(() => makeHost(net, new FakeClock()).host);
    for (const h of hosts) expect(await h.start()).toBe(true);
    expect(hosts.map((h) => h.port)).toEqual(["14988", "14989", "14990"]);
    hosts[1]!.stop();
    const next = makeHost(net, new FakeClock()).host;
    await next.start();
    expect(next.port).toBe("14989");
    let tries = 0;
    const broken = makeHost(Object.assign(new MemoryNetwork(), { listen: async () => (tries++, Promise.reject(new Error("no server"))) }), new FakeClock());
    expect(await broken.host.start()).toBe(false);
    expect([tries, broken.log]).toEqual([1, ["Could not start server|Failed to Start Server"]]);
  });

  test("the list of open games follows each game", async () => {
    const t = await table(["Ann", "Bob"], "3");
    const seen = async () => (await t.net.games()).map((g) => [g.port, g.name, g.players, g.limit, g.playing]);
    expect(await seen()).toEqual([[14988, "A nameless server", 2, 3, false]]);
    t.host.pressStart();
    expect((await seen())[0]![4]).toBe(true); // already during the countdown
    await t.net.settle();
    t.clock.pass(5000);
    await t.net.settle();
    expect((await seen())[0]![4]).toBe(true);
    t.players[1]!.leave();
    await t.net.settle();
    expect((await seen())[0]![2]).toBe(1);
    t.host.pressStart(); // stops it
    expect((await seen())[0]![4]).toBe(false);
    t.host.stop();
    expect(await seen()).toEqual([]);
  });

  test("an unknown message ends one connection, not the server (BUG-17)", async () => {
    const { net, host, players } = await table(["Ann", "Bob"]);
    const c = await net.connect("localhost", 14988);
    c.start({ message() {}, closed() {} });
    c.send({ type: 99 });
    (players[1] as any).connection.send({ type: 11, action: "x" });
    await net.settle();
    expect(host.running).toBe(true);
    expect(host.players).toEqual([1]);
    expect(players[0]!.others.size).toBe(0);
  });
});

describe("a full game", () => {
  test("three players, one leaves, everyone agrees", async () => {
    const t = await table(["Ann", "Bob", "Cat"]);
    const [ann, bob, cat] = t.players as [Player, Player, Player];
    t.host.pressStart();
    await t.net.settle();
    expect(t.host.startLabel).toBe("Stop game");
    expect(t.host.settingsLocked).toBe(true);
    for (const p of t.people) expect(p.log.at(-1)).toBe("getReady");
    ann.mouse(0, 0, 2, 0); // too early
    await t.net.settle();
    expect(ann.game.at(0, 0)!.state).toBe("closed");
    t.clock.pass(5000);
    await t.net.settle();
    for (const p of t.people) expect(p.log.at(-1)).toBe("play");

    const board = t.board();
    expect(ann.game.cells.some((c) => c.mine || c.number > 0)).toBe(false); // nobody is told where the mines are
    const safe = board.cells.filter((c) => !c.mine);
    const mines = board.cells.filter((c) => c.mine);

    // Cat opens a mine, flags one mine and one safe number, then goes.
    const wrong = safe.find((c) => c.number > 0)!;
    cat.mouse(mines[0]!.x, mines[0]!.y, 2, 0);
    cat.mouse(mines[1]!.x, mines[1]!.y, 5, 0);
    cat.mouse(wrong.x, wrong.y, 5, 0);
    await t.net.settle();
    expect(cat.game.flagCounter).toBe(2);
    for (const p of t.players) expect(total(p, cat)).toBe(5 + 5); // the mine was free (NEW-7)
    expect(cat.history).toContain("System: That mine cost you nothing. Free mines left until you open a safe cell: 4");
    expect(bob.history).not.toContain("That mine");
    cat.leave();
    await t.net.settle();
    expect(cat.joined).toBe(false);
    expect(cat.game.flagCounter).toBe(0);
    expect(cat.seconds).toBe(0);
    expect(t.people[2]!.log).not.toContain("end"); // it goes on without Cat
    expect(cat.history).toContain("System: Left server");
    expect(board.at(wrong.x, wrong.y)!.owner).toBe(-1);
    expect(bob.others.has(3)).toBe(false);

    // Opening the leaver's wrong flag costs nobody and crashes nothing (BUG-13).
    const before = total(ann, bob)!;
    bob.mouse(wrong.x, wrong.y, 2, 0);
    await t.net.settle();
    expect(total(ann, bob)).toBe(before + wrong.number);

    // Ann flags a safe cell wrongly; the others are opened in turn until the game ends.
    const last = safe.findLast((c) => c.state === "closed" && c.number > 0)!;
    ann.mouse(last.x, last.y, 5, 0);
    await t.net.settle();
    const beforeEnd = () => total(bob, ann)!;
    let annTotal = beforeEnd();
    for (const [i, c] of safe.entries()) {
      if (c === last || ann.game.over) continue;
      annTotal = beforeEnd();
      (i % 2 ? ann : bob).mouse(c.x, c.y, 2, 0);
      await t.net.settle();
      expect(screen(ann)).toBe(screen(bob));
    }
    // Her wrong flag keeps the game going (NEW-8), and "Stop game" takes the penalty (NEW-6).
    expect(ann.game.over || bob.game.over).toBe(false);
    annTotal = beforeEnd();
    const late = makePlayer(t.net, t.clock, "Late");
    await late.player.join("localhost");
    await t.net.settle();
    t.host.pressStart();
    await t.net.settle();
    expect(ann.game.over && bob.game.over).toBe(true);
    expect(t.host.startLabel).toBe("Start game");
    expect(beforeEnd()).toBe(annTotal - 40);
    for (const p of [ann, bob]) expect(p.game.cells.filter((c) => c.wrongFlag).map((c) => [c.x, c.y])).toEqual([[last.x, last.y]]); // NEW-4
    // Everybody hears who won (NEW-3), also someone who waits for the next game.
    const scores = [total(ann, ann)!, total(ann, bob)!];
    const best = Math.max(...scores);
    for (const p of [ann, bob, late.player]) {
      const heard = p.history.split("\n").filter((l) => /wins with|shares first/.test(l));
      expect(heard).toEqual(
        ["Ann", "Bob"].filter((_, i) => scores[i] === best).map((n) => `System: ${n} ${scores[0] === scores[1] ? "shares first place" : "wins"} with ${best} points`),
      );
    }
    expect(late.player.game.cells.some((c) => c.wrongFlag)).toBe(false);
    for (const p of [ann, bob]) expect(p.game.cellsLeft).toBe(1); // the one under the wrong flag (NEW-9)
    for (const p of t.people.slice(0, 2)) expect(p.log.at(-1)).toBe("end"); // sunglasses for both (NEW-10)
    expect(late.log).not.toContain("end");
    late.player.leave();
    await t.net.settle();
    expect(total(ann, ann)).toBe(total(bob, ann));
    expect(total(ann, bob)).toBe(total(bob, bob));

    // A second game on the same server, in 3BV, after a new player joins.
    const dan = makePlayer(t.net, t.clock, "Dan");
    await dan.player.join("localhost:14988");
    await t.net.settle();
    expect(dan.player.game.me).toBe(3);
    t.host.pickMode(2);
    t.host.pickPreset(1);
    await t.net.settle();
    expect(dan.player.details).toMatchObject({ mode: 2, preset: 1, boxes: { width: "16", height: "16", mines: "40" } });
    await t.begin();
    expect(dan.player.game.width).toBe(16);
    expect(dan.player.game.totals).toEqual([0, 0, 0, 0, 0]);
    expect(dan.player.game.cellsLeft).toBe(16 * 16 - 40);
    t.host.pressStart(); // now stops it
    await t.net.settle();
    expect(dan.player.game.over).toBe(true);
  });

  test("two players race for one cell: the first to reach the server gets it", async () => {
    const t = await table(["Ann", "Bob"]);
    await t.begin();
    const [ann, bob] = t.players as [Player, Player];
    const cell = t.board().cells.find((c) => !c.mine && c.number > 0)!;
    bob.mouse(cell.x, cell.y, 2, 0);
    ann.mouse(cell.x, cell.y, 2, 0);
    await t.net.settle();
    expect(total(ann, bob)).toBe(cell.number);
    expect(total(bob, ann)).toBe(0);
  });

  test("the timer counts seconds and starts again in every mode (BUG-7)", async () => {
    const t = await table(["Ann"]);
    await t.begin();
    const ann = t.players[0]!;
    t.clock.pass(12_345);
    expect(ann.seconds).toBe(12);
    t.host.pressStart();
    await t.net.settle();
    t.clock.pass(9000);
    expect(ann.seconds).toBe(12);
    t.host.pickMode(1);
    await t.begin();
    t.clock.pass(3000);
    expect(ann.seconds).toBe(3);
  });
});

describe("odd moments", () => {
  test("a joiner in the wait plays; one during a game waits for the next (BUG-5)", async () => {
    const t = await table(["Ann"]);
    t.host.pressStart();
    await t.net.settle();
    const early = makePlayer(t.net, t.clock, "Early");
    await early.player.join("localhost");
    await t.net.settle();
    expect(early.log.at(-1)).toBe("getReady");
    t.clock.pass(5000);
    await t.net.settle();
    expect(early.log.at(-1)).toBe("play");
    const cell = t.board().cells.find((c) => !c.mine && c.number > 0)!;
    early.player.mouse(cell.x, cell.y, 2, 0);
    await t.net.settle();
    expect(screen(early.player)).toBe(screen(t.players[0]!));

    const late = makePlayer(t.net, t.clock, "Late");
    await late.player.join("localhost");
    await t.net.settle();
    expect(late.log).toContain("Game in progress|Wait a bit.. maybe the game will end.");
    expect(late.player.gameOn).toBe(true);
    expect(total(late.player, early.player)).toBe(cell.number);
    // Clicks stay on the late player's practice board, even ones sent by a cheating program.
    const before = t.board().cells.map((c) => c.state).join();
    for (const c of t.board().cells) {
      late.player.mouse(c.x, c.y, 2, 0);
      (late.player as any).connection.send({ type: 11, id: 1, action: 2, x: c.x, y: c.y });
    }
    await t.net.settle();
    expect(t.board().cells.map((c) => c.state).join()).toBe(before);
    expect(late.player.game.cells.some((c) => c.state === "open")).toBe(true);
    t.host.pressStart();
    await t.net.settle();
    await t.begin();
    expect(late.log.at(-1)).toBe("play");
    expect(late.player.game.cells.every((c) => c.state === "closed")).toBe(true);
  });

  test("Stop game in the wait cancels it (BUG-10); so does Stop Server (BUG-18)", async () => {
    const t = await table(["Ann", "Bob"]);
    t.host.pressStart();
    await t.net.settle();
    t.clock.pass(3000);
    t.host.pressStart();
    await t.net.settle();
    expect(t.people[1]!.log.at(-1)).toBe("cancelled");
    expect(t.players[1]!.history).not.toContain("wins"); // nothing was played
    expect(t.players[1]!.history).not.toContain("shares");
    expect(t.host.startLabel).toBe("Start game");
    expect(t.host.settingsLocked).toBe(false);
    t.clock.pass(9000);
    await t.net.settle();
    expect(t.players[0]!.game.over).toBe(true);
    t.host.pressStart();
    t.host.stop();
    await t.net.settle();
    t.clock.pass(9000);
    await t.net.settle();
    expect(t.host.running).toBe(false);
    for (const p of t.people) {
      expect(p.log).toContain("server closed|Server closed");
      expect(p.log).not.toContain("play");
    }
    expect(await t.host.start()).toBe(true);
  });

  test("the practice board works, with flags, before joining and after leaving (NEW-12, BUG-15)", async () => {
    const t = await table(["Ann", "Bob"]);
    const bob = t.players[1]!;
    const practise = () => {
      expect(bob.game.flagCounter).toBe(0);
      bob.mouse(0, 0, 5, 0);
      expect(bob.game.at(0, 0)!.state).toBe("flagged");
      expect(bob.game.flagCounter).toBe(1);
      bob.mouse(0, 0, 5, 0);
      expect(bob.game.flagCounter).toBe(0);
      bob.mouse(5, 5, 2, 0);
      expect(bob.game.at(5, 5)!.state).toBe("open");
    };
    practise();
    await t.begin();
    bob.leave();
    practise();
    await t.net.settle();
    expect(t.host.players).toEqual([1]);
  });

  test("on the practice board an open-around click uses the flags (NEW-12)", () => {
    const view = View.practice(10, 10, 20, () => 7);
    const { board } = (view as any).practice as Game;
    const number = board.cells.find((c) => !c.mine && c.number > 0 && board.around(c).some((n) => !n.mine))!;
    const around = board.around(number).filter((c) => c !== number).map(({ x, y, mine }) => ({ x, y, mine }));
    view.mouse(number.x, number.y, Action.Open, 0);
    view.mouse(number.x, number.y, Action.Chord, 0);
    expect(around.every((c) => view.at(c.x, c.y)!.state !== "open")).toBe(true); // no flags yet
    for (const c of around) if (c.mine) view.mouse(c.x, c.y, Action.Flag, 0);
    expect(view.flagCounter).toBe(around.filter((c) => c.mine).length);
    view.mouse(number.x, number.y, Action.Chord, 0);
    for (const c of around) expect(view.at(c.x, c.y)!.state).toBe(c.mine ? "flagged" : "open");
  });

  test("the flag counter follows the host (BUG-25), and a held cell shows a flag (BUG-14)", async () => {
    const t = await table(["Ann", "Bob"]);
    await t.begin();
    const [ann, bob] = t.players as [Player, Player];
    const cell = t.board().cells.find((c) => !c.mine && c.number > 0)!;
    bob.mouse(cell.x, cell.y, 1, 0); // holds left
    expect(bob.game.at(cell.x, cell.y)!.state).toBe("pressed");
    ann.mouse(cell.x, cell.y, 5, 0);
    await t.net.settle();
    expect(ann.game.flagCounter).toBe(1);
    expect(bob.game.at(cell.x, cell.y)!.state).toBe("flagged");
    bob.mouse(cell.x, cell.y, 2, 0);
    await t.net.settle();
    expect(ann.game.flagCounter).toBe(0);
    expect(screen(ann)).toBe(screen(bob));
  });

  test("a board that can't be made is reported to the host only", async () => {
    const t = await table(["Ann"]);
    t.host.setBox("mines", "81");
    t.host.pressStart();
    await t.net.settle();
    expect(titles(t.hostLog)).toEqual(["Game creation error"]);
    expect(t.host.startLabel).toBe("Start game");
    t.host.setBox("mines", "0");
    t.host.setBox("width", "");
    t.host.pressStart();
    expect(t.hostLog.length).toBe(2);
  });

  test("only open, chord and flag are accepted from players (BUG-9)", async () => {
    const t = await table(["Ann", "Bob"]);
    await t.begin();
    const raw = (t.players[1] as any).connection;
    for (const c of t.board().cells) raw.send({ type: 11, id: 1, action: 1, x: c.x, y: c.y });
    raw.send({ type: 11, id: 1, action: 2, x: -5, y: 999 });
    await t.net.settle();
    expect(t.players[0]!.game.over).toBe(false);
  });

  test("chat, names and colours reach everyone", async () => {
    const t = await table(["Ann", "Bob"]);
    const [ann, bob] = t.players as [Player, Player];
    ann.chat("hello");
    ann.chat("");
    bob.chat("x".repeat(200));
    await t.net.settle();
    expect(bob.history).toContain("\nAnn: hello");
    expect(ann.history.endsWith(`\nBob: ${"x".repeat(99)}`)).toBe(true);
    expect(ann.changeSettings("", 5)).toBe(false);
    ann.changeSettings("Anna", 5);
    await t.net.settle();
    expect(bob.others.get(1)).toEqual({ name: "Anna", colour: 5 });
    await t.begin();
    ann.changeSettings("Annie", 6); // the colour can't change during a game
    await t.net.settle();
    expect(bob.others.get(1)).toEqual({ name: "Annie", colour: 5 });
    expect(t.people[0]!.store.data["Player.nfo"]).toBe("Annie\n5");
  });
});

describe("files", () => {
  test("Player.nfo", () => {
    const f = new Files(memoryStore({ "Player.nfo": "Clive\nFF8040" }));
    expect(f.readPlayer(7)).toEqual({ name: "Clive", colour: 0xff8040 });
    const odd = new Files(memoryStore({ "Player.nfo": "\n0" })).readPlayer(7);
    expect(odd.name).toBe("Player 7");
    expect(odd.colour).toBeGreaterThan(0);
  });
  test("Servers.nfo", () => {
    const store = memoryStore();
    const f = new Files(store);
    expect(f.places()).toEqual(["localhost", "toast.hopto.org"]);
    f.rememberPlace("here:5");
    f.rememberPlace("toast.hopto.org");
    expect(f.places()).toEqual(["localhost", "toast.hopto.org", "here:5"]);
    f.rememberPlace("localhost");
    expect(store.data["Servers.nfo"]).toBe("localhost\nlocalhost\ntoast.hopto.org\nhere:5");
  });
});

describe("answers found in the old source", () => {
  test("a random name is not saved until the player changes something", () => {
    const store = memoryStore({});
    const hooks = new Proxy({}, { get: () => () => {} }) as never;
    const p = new Player(new MemoryNetwork(), new Files(store), hooks);
    expect(store.data["Player.nfo"]).toBeUndefined();
    p.changeSettings("Ann", p.me.colour);
    expect(store.data["Player.nfo"]).toStartWith("Ann\n");
  });
});

test("a name of 31 characters keeps its colour in the file (BUG-33)", () => {
  const files = new Files(memoryStore());
  const me = { name: "x".repeat(31), colour: 0x123456 };
  files.writePlayer(me);
  expect(files.readPlayer(0)).toEqual(me);
});
