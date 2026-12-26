import { describe, expect, test } from "bun:test";
import { Board, GONE } from "../src/rules/board.ts";
import { Action, Game, Mode, type ScoreSettings } from "../src/rules/game.ts";
import { MemoryNetwork } from "../src/program/memory-transport.ts";
import { Random } from "../src/rules/random.ts";
import { ServerGame } from "./v27/server-game.ts";
import { table } from "./helpers.ts";

const SCORES: ScoreSettings = { flagPoints: 2, minePenalty: 7, wrongFlagPenalty: 11, endPenalty: 13, multiplier: 1.5 };

/** A board from a picture. */
function draw(...rows: string[]): Board {
  const board = Board.make(rows[0]!.length, rows.length, 0, 0)!;
  rows.forEach((row, y) =>
    [...row].forEach((c, x) => {
      if (c !== "*") return;
      board.at(x, y)!.mine = true;
      for (const d of board.around(board.at(x, y)!)) d.number++;
    }),
  );
  return board;
}

test("random games match v27 until a spread reaches another player's flag, except for BUG-1", () => {
  let lost = 0;
  let reached = 0;
  let ended = 0;
  let early = 0;
  let clicks = 0;
  for (let seed = 1; seed <= 1500; seed++) {
    const r = new Random(seed);
    const [width, height] = [3 + (r.next() % 9), 3 + (r.next() % 9)];
    const mines = r.next() % Math.ceil((width * height) / 4);
    const mode = seed % 3;
    const board = Board.make(width, height, mines, seed);
    const old = new ServerGame(4);
    expect(old.prepare(width, height, mines, seed, mode, SCORES)).toBe(board !== null);
    if (!board) continue;
    old.begin();
    const game = new Game(board, mode, SCORES, 4);
    game.freeMines.fill(0); // v27 had none (NEW-7)
    const penalty = mode === Mode.DeathMatch ? 30 : SCORES.wrongFlagPenalty;
    const missing = [0, 0, 0, 0, 0];
    let players = [1, 2, 3, 4];
    for (let i = 0; i < 400 && !game.over; i++) {
      if (r.next() % 150 === 0 && players.length > 1) {
        const gone = players.splice(r.next() % players.length, 1)[0]!;
        game.playerLeft(gone);
        old.playerLeft(gone);
        missing[gone] = NaN;
      }
      const who = players[r.next() % players.length]!;
      const action = [Action.Open, Action.Open, Action.Flag, Action.Chord][r.next() % 4]!;
      const [x, y] = [r.next() % width, r.next() % height];
      const p = board.at(x, y)!;
      const flagger = action === Action.Open && p.state === "flagged" && p.owner !== who && !p.mine ? p.owner : GONE;
      const flags = board.cells.filter((c) => c.state === "flagged" && c !== p);
      const news = old.click(who, action, x, y, players);
      const sheet = news[0]?.kind === "click" ? news[0].sheet : null;
      if (flagger !== GONE && sheet!.flagger !== flagger) {
        missing[flagger]! -= penalty;
        lost++;
      }
      game.click(who, action, x, y);
      clicks++;
      const cells = old.copy!.board.cells;
      if (flags.some((c) => c.state === "open")) {
        // From here the two games differ on purpose (NEW-1). What v27 opened is open here too.
        expect(cells.every((c, i) => c.state !== "open" || board.cells[i]!.state === "open")).toBe(true);
        reached++;
        break;
      }
      expect(board.cells.map((c) => `${c.state} ${c.owner}`)).toEqual(cells.map((c) => `${c.state} ${c.owner}`));
      // v27 also ended when the last safe cells had wrong flags (NEW-8).
      const wrong = board.cells.some((c) => c.state === "flagged" && !c.mine);
      // Now that only happens when the mines are claimed as well (BUG-32).
      expect(game.over).toBe(old.over && (!wrong || !board.cells.some((c) => c.state === "closed")));
      if (old.over) {
        if (wrong && !game.over) early++;
        game.end(players);
      }
      if (mode !== Mode.ThreeBV) for (const n of players) expect(game.totals[n]).toBe(old.totals[n]! + missing[n]!);
    }
    if (game.over) ended++;
  }
  expect(lost).toBeGreaterThan(20);
  expect(ended).toBeGreaterThan(100);
  expect(early).toBeGreaterThan(20);
  expect(reached).toBeGreaterThan(100);
  expect(clicks).toBeGreaterThan(20_000);
}, 60_000);

describe("fixed scoring", () => {
  test("a wrong flag on an empty cell costs its owner (BUG-1)", () => {
    const game = new Game(draw("....*.", "....*.", "....*."), Mode.DeathMatch, SCORES, 4);
    game.click(2, Action.Flag, 0, 0);
    expect(game.click(1, Action.Open, 0, 0)!.totals).toEqual([[1, 0], [2, 5 - 30]]);
  });

  test("two areas pay once each, in either order (BUG-24)", () => {
    const play = (...clicks: [number, number][]) => {
      const game = new Game(draw("...*", "....", "*..."), Mode.ThreeBV, { ...SCORES, multiplier: 1 }, 4);
      for (const [x, y] of clicks) game.click(1, Action.Open, x, y);
      return game.totals[1];
    };
    expect(play([0, 0], [3, 2])).toBe(2);
    expect(play([3, 2], [0, 0])).toBe(2);
  });

  test("on any board, opening every area pays one point per area", () => {
    for (let seed = 1; seed <= 300; seed++) {
      const board = Board.make(12, 12, 20, seed);
      if (!board) continue;
      const game = new Game(board, Mode.ThreeBV, { ...SCORES, multiplier: 1 }, 2);
      const r = new Random(seed);
      const empty = board.cells.filter((c) => c.number === 0).sort(() => (r.next() % 2) - 0.5);
      let areas = 0;
      for (const c of empty) {
        if (c.state === "open") continue;
        areas++;
        game.click(1, Action.Open, c.x, c.y);
      }
      expect(game.totals[1]).toBe(areas);
    }
  });
});

describe("version 29's rules", () => {
  const board3BV = (board: Board) => {
    // Counted another way: areas by joining cells, then the numbers beside none of them.
    const area = board.cells.map((_, i) => i);
    const root = (i: number): number => (area[i] === i ? i : root(area[i]!));
    const empty = board.cells.filter((c) => c.number === 0);
    for (const c of empty) for (const d of board.around(c)) if (d.number === 0) area[root(d.index)] = root(c.index);
    const lone = board.cells.filter((c) => !c.mine && c.number > 0 && !board.around(c).some((d) => d.number === 0));
    return new Set(empty.map((c) => root(c.index))).size + lone.length;
  };

  test("3BV pays exactly the board's 3BV, in any order, by clicks and chords (NEW-5)", () => {
    for (let seed = 1; seed <= 300; seed++) {
      const board = Board.make(10, 8, 12, seed);
      if (!board) continue;
      const game = new Game(board, Mode.ThreeBV, { ...SCORES, multiplier: 2.9 }, 3);
      const r = new Random(seed);
      game.freeMines.fill(0);
      for (const c of board.cells) if (c.mine) game.click(1, Action.Flag, c.x, c.y);
      const flagged = game.totals[1]!;
      while (!game.over) game.click(1 + (r.next() % 2), r.next() % 3 ? Action.Open : Action.Chord, r.next() % 10, r.next() % 8);
      const opened = board.cells.filter((c) => c.mine && c.state === "open").length;
      expect(game.totals[1]! + game.totals[2]! - flagged).toBe(2 * board3BV(board) - 7 * opened);
    }
  });

  test("the first mines are free, up to 5, until a safe cell is opened (NEW-7)", () => {
    const row = () => new Game(draw("*******.", "........"), Mode.DeathMatch, SCORES, 4);
    let game = row();
    expect([0, 1, 2, 3, 4].map((x) => game.click(1, Action.Open, x, 0)!.freeMinesLeft)).toEqual([4, 3, 2, 1, 0]);
    expect(game.totals[1]).toBe(0);
    expect(game.click(1, Action.Open, 5, 0)!.freeMinesLeft).toBeUndefined();
    expect(game.totals[1]).toBe(-20);

    game = row();
    game.click(1, Action.Open, 0, 0);
    game.click(1, Action.Flag, 1, 0); // doesn't use it up
    expect(game.click(1, Action.Open, 2, 0)!.freeMinesLeft).toBe(3);
    game.click(1, Action.Open, 0, 1); // safe
    const before = game.totals[1]!;
    game.click(1, Action.Open, 3, 0);
    expect(game.totals[1]).toBe(before - 20);
    expect(game.click(2, Action.Open, 1, 0)!.freeMinesLeft).toBe(4); // each player has their own, and it opens a right flag
    expect(game.totals.slice(1, 3)).toEqual([before - 20, 0]);
  });

  test("a chord that opens a mine is charged (NEW-7)", () => {
    const game = new Game(draw("*..", "...", "..."), Mode.DeathMatch, SCORES, 4);
    game.click(1, Action.Open, 1, 1);
    game.click(2, Action.Flag, 1, 0); // wrong
    const out = game.click(3, Action.Chord, 1, 1)!;
    expect(out.cells.some((c) => c.mine)).toBe(true);
    expect(game.totals[3]).toBeLessThan(0);
    expect(game.freeMines[3]).toBe(0);
  });

  test("a wrong flag on the last safe cell doesn't end the game (NEW-8)", () => {
    // Clive's board of 24 December 2026: the mine in the corner was closed, the flag beside it wrong.
    const game = new Game(draw(
      "..*.*.*..", ".........", ".........", "*........", ".........", "..*.*....", "..*......", "...*.....", "*...*....",
    ), Mode.DeathMatch, SCORES, 4);
    const { cells } = game.board;
    game.click(1, Action.Flag, 1, 8);
    for (const c of cells) if (!c.mine && c.state === "closed") game.click(1, Action.Open, c.x, c.y);
    expect(cells.filter((c) => !c.mine && c.state !== "open").map((c) => [c.x, c.y])).toEqual([[1, 8]]);
    expect(game.over).toBe(false);
    game.click(2, Action.Flag, 0, 8);
    expect(game.over).toBe(false);
    game.click(2, Action.Open, 1, 8);
    expect(game.over).toBe(true);
    expect(game.end([1, 2]).wrongFlags).toEqual([]);
  });

  describe("the game ends when every cell is open or flagged, although a flag is wrong (BUG-32)", () => {
    for (const mode of [Mode.DeathMatch, Mode.Tournament, Mode.ThreeBV])
      test(`mode ${mode}: with the wrong flag's penalty`, () => {
        const game = new Game(draw("*.", ".."), mode, SCORES, 3); // no empty cell, which would open the flag
        game.click(1, Action.Flag, 1, 1);
        for (const [x, y] of [[1, 0], [0, 1]] as const) game.click(2, Action.Open, x, y);
        expect(game.board.cells.filter((c) => c.state === "closed").map((c) => c.mine)).toEqual([true]);
        expect(game.over).toBe(false); // a closed cell without a flag, even a mine, keeps it going
        const before = game.totals[1]!;
        game.click(3, Action.Flag, 0, 0);
        expect(game.over).toBe(true);
        const { wrongFlags } = game.end([1, 2, 3]);
        expect(wrongFlags.map((c) => [c.x, c.y])).toEqual([[1, 1]]);
        expect(game.totals[1]).toBe(before - (mode === Mode.DeathMatch ? 40 : SCORES.endPenalty));
      });

    test("an open mine is claimed too, and so are the cells of someone who left", () => {
      const game = new Game(draw("*..", "*.."), Mode.DeathMatch, SCORES, 2);
      game.click(1, Action.Open, 0, 0);
      game.click(1, Action.Flag, 0, 1);
      game.click(1, Action.Flag, 2, 0);
      game.playerLeft(1);
      game.click(2, Action.Open, 1, 0);
      game.click(2, Action.Open, 1, 1);
      expect(game.over).toBe(false);
      game.click(2, Action.Flag, 2, 1); // both are wrong
      expect(game.over).toBe(true);
      expect(game.end([2]).totals).toEqual([[2, 2 + 2 + 5 - 40]]);
    });

    test("not when every flag is right: then every safe cell is open, and that already ended it", () => {
      const game = new Game(draw("*.."), Mode.DeathMatch, SCORES, 1);
      game.click(1, Action.Flag, 0, 0);
      game.click(1, Action.Open, 1, 0);
      expect(game.over).toBe(false);
      game.click(1, Action.Open, 2, 0);
      expect(game.over).toBe(true);
      expect(game.end([1]).wrongFlags).toEqual([]);
    });
  });

  test("the end: wrong flags, penalties and winners, ties too (NEW-3, NEW-4, NEW-6)", () => {
    const game = new Game(draw("*..", "...", "..."), Mode.DeathMatch, SCORES, 4);
    game.click(1, Action.Flag, 0, 0);
    game.click(2, Action.Flag, 1, 0);
    game.click(3, Action.Flag, 2, 0);
    game.playerLeft(3);
    const { wrongFlags, totals, winners } = game.end([1, 2, 4]);
    expect(wrongFlags.map((c) => c.x)).toEqual([1, 2]);
    expect(totals).toEqual([[1, 5], [2, 5 - 40], [4, 0]]);
    expect(winners).toEqual([1]);
    const tie = new Game(draw("*.."), Mode.DeathMatch, SCORES, 4);
    expect(tie.end([1, 2]).winners).toEqual([1, 2]);
  });
});

describe("a spread opens other players' flags (NEW-1)", () => {
  const field = () => draw("......*.", "......*.", "......*.");
  const states = (g: Game) => [0, 1, 2].map((y) => g.board.cells.slice(y * 8, y * 8 + 8).map((c) => c.state[0]).join(""));

  test("each flagger pays, and the opener gets the numbers under the flags", () => {
    const game = new Game(field(), Mode.DeathMatch, SCORES, 4);
    game.click(2, Action.Flag, 2, 1); // empty
    game.click(2, Action.Flag, 5, 1); // a 3, far from the click
    game.click(3, Action.Flag, 5, 0); // a 2
    const out = game.click(1, Action.Open, 0, 1)!;
    expect(states(game)).toEqual(["oooooocc", "oooooocc", "oooooocc"]);
    expect(out.totals).toEqual([[1, 3 + 2], [2, 5 + 5 - 60], [3, 5 - 30]]);
    expect(game.board.at(2, 1)!.owner).toBe(1);
  });

  test("a wall of flags no longer stops it, but your own flags stay", () => {
    const game = new Game(field(), Mode.DeathMatch, SCORES, 4);
    for (const y of [0, 1, 2]) game.click(2, Action.Flag, 3, y);
    game.click(1, Action.Flag, 1, 0);
    game.click(1, Action.Open, 0, 2);
    expect(states(game)).toEqual(["ofoooocc", "oooooocc", "oooooocc"]);
    expect(game.totals.slice(0, 3)).toEqual([0, 5, 15 - 90]);
  });

  test("nobody pays for a player who left", () => {
    const game = new Game(field(), Mode.Tournament, SCORES, 4);
    game.click(2, Action.Flag, 5, 1);
    game.playerLeft(2);
    const out = game.click(1, Action.Open, 0, 1)!;
    expect(out.totals).toEqual([[1, Math.trunc(3 * 1.5)]]);
  });

  test("a chord leaves the flags beside it, but a spread that it starts does not", () => {
    // The flag on (1,0) is wrong, and makes the chord on the 1 at (1,1) open its other neighbours.
    const game = new Game(draw("*....", ".....", "....."), Mode.DeathMatch, SCORES, 4);
    game.click(1, Action.Open, 1, 1);
    game.click(2, Action.Flag, 0, 0);
    game.click(2, Action.Flag, 4, 2);
    const out = game.click(1, Action.Chord, 1, 1)!;
    expect(game.board.at(0, 0)!.state).toBe("flagged");
    expect(game.board.at(4, 2)!.state).toBe("open");
    expect(out.totals.find(([n]) => n === 2)![1]).toBe(10 - 30);
  });

  test("in 3BV the area is still paid once", () => {
    const game = new Game(field(), Mode.ThreeBV, { ...SCORES, multiplier: 1 }, 4);
    game.click(2, Action.Flag, 5, 1);
    game.click(2, Action.Flag, 3, 1);
    expect(game.click(1, Action.Open, 0, 1)!.totals).toEqual([[1, 1], [2, 4 - 22]]);
  });
});

describe("huge empty boards (BUG-27)", () => {
  for (const mode of [Mode.DeathMatch, Mode.ThreeBV])
    test(`one click opens all of 999x999 without running out of stack, mode ${mode}`, () => {
      const game = new Game(Board.make(999, 999, 0, 1)!, mode, SCORES, 1);
      expect(game.click(1, Action.Open, 0, 0)!.cells.length).toBe(998_001);
      expect(game.over).toBe(true);
    }, 30_000);
});

test("boards with no room for the mines are refused", () => {
  let seed = 0;
  expect(Board.random(9, 9, 81, () => seed++)).toBeNull();
  expect(Board.random(0, 9, 0, () => seed++)).toBeNull();
  expect(Board.random(30, 30, 200, () => seed++)!.cells.filter((c) => c.mine).length).toBe(200);
});

for (const trust of [0, 1])
test(`${trust ? "full" : "zero"} trust: screens always agree with the host, however late the messages are (BUG-3, 4, 14, 25)`, async () => {
  let games = 0;
  let guessed = 0;
  for (let seed = 1; seed <= 60; seed++) {
    const t = await table(["Ann", "Bob", "Cat"]);
    t.host.pickMode(seed % 3);
    t.host.pickTrust(trust);
    await t.begin();
    const r = new Random(seed);
    const pending = (t.net as any).pending as (() => void)[];
    expect(t.net).toBeInstanceOf(MemoryNetwork);
    for (let i = 0; i < 500; i++) {
      const p = t.players[r.next() % 3]!;
      // Few cells and many clicks, so that players get in each other's way.
      // Later on everybody takes their flags back, because a wrong one keeps the game going (NEW-8).
      const flag = i > 150 && p.game.cells.find((c) => c.state === "flagged" && c.owner === p.game.me);
      const actions = i > 150 ? [0, 1, 2, 2, 3, 4, 2, 2, 6] : [0, 1, 2, 2, 3, 4, 5, 5, 6];
      if (flag) p.mouse(flag.x, flag.y, Action.Flag, 0);
      else p.mouse(r.next() % 9, r.next() % 9, actions[r.next() % 9]!, r.next() % 4);
      if (p.game.cells.some((c, i) => c.state === "open" && t.board().cells[i]!.state !== "open")) guessed++;
      for (let n = r.next() % 4; n > 0; n--) pending.shift()?.();
    }
    await t.net.settle();
    const host = t.board().cells.map((c) => `${c.state} ${c.owner}`);
    const totals = (t.host as any).game.totals.slice(1, 4);
    for (const p of t.players) {
      p.mouse(-1, -1, Action.Move, 0); // lets go of any held cells
      expect(p.game.cells.map((c) => `${c.state} ${c.owner}`)).toEqual(host);
      expect([1, 2, 3].map((n) => p.game.totals[n === p.game.me ? 0 : n])).toEqual(totals);
      expect(p.game.flagCounter).toBe(t.board().cells.filter((c) => c.state === "flagged" && c.owner === p.game.me).length);
      expect(p.game.cellsLeft).toBe(t.board().cells.filter((c) => !c.mine && c.state !== "open").length); // NEW-9
      if (isOver(t)) expect(p.game.cellsLeft).toBe(0);
    }
    if (isOver(t)) games++;
  }
  expect(games).toBeGreaterThan(5);
  if (trust) expect(guessed).toBeGreaterThan(100);
  else expect(guessed).toBe(0);
}, 60_000);

const isOver = (t: Awaited<ReturnType<typeof table>>) => t.players[0]!.game.over;

describe("full trust", () => {
  const start = async (trust: number) => {
    const t = await table(["Ann", "Bob"]);
    const got: any[] = [];
    const inbox = (t.players[1] as any).connection.inbox;
    const pass = inbox.message.bind(inbox);
    inbox.message = (m: any) => (got.push(m), pass(m));
    t.host.pickTrust(trust);
    await t.begin();
    return { t, got, ann: t.players[0]!, bob: t.players[1]!, cell: t.board().cells.find((c) => !c.mine && c.number > 0)! };
  };

  test("your own click shows at once; in zero trust it waits for the host", async () => {
    for (const trust of [0, 1]) {
      const { t, bob, cell } = await start(trust);
      bob.mouse(cell.x, cell.y, Action.Open, 0);
      expect(bob.game.at(cell.x, cell.y)!.state).toBe(trust ? "open" : "closed");
      await t.net.settle();
      expect(bob.game.at(cell.x, cell.y)).toMatchObject({ state: "open", number: cell.number, owner: 2 });
      expect(bob.game.totals[0]).toBe(cell.number);
    }
  });

  test("only full trust sends the seed", async () => {
    expect((await start(1)).got.find((m) => m.type === 13)).toMatchObject({ mines: 10, seed: expect.any(Number) });
    const { got } = await start(0);
    expect(got.find((m) => m.type === 13)).toMatchObject({ mines: 10, seed: null });
    expect(JSON.stringify(got).replace('"seed":null', "")).not.toContain("seed");
  });

  test("when two players clash, the host's answer replaces the guess", async () => {
    const { t, ann, bob, cell } = await start(1);
    ann.mouse(cell.x, cell.y, Action.Open, 0); // reaches the host first
    bob.mouse(cell.x, cell.y, Action.Flag, 0);
    expect(bob.game.at(cell.x, cell.y)!.state).toBe("flagged");
    expect(bob.game.flagCounter).toBe(1);
    await t.net.settle();
    expect(bob.game.at(cell.x, cell.y)).toMatchObject({ state: "open", owner: 1 });
    expect(bob.game.flagCounter).toBe(0);
    expect(bob.game.totals[0]).toBe(0);
  });

  test("clicks that arrive after the end never happened", async () => {
    const { t, bob, cell } = await start(1);
    t.host.pressStart(); // stops the game
    bob.mouse(cell.x, cell.y, Action.Open, 0);
    expect(bob.game.at(cell.x, cell.y)!.state).toBe("open");
    await t.net.settle();
    expect(bob.game.at(cell.x, cell.y)!.state).toBe("closed");
  });
});
