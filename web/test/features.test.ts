import { describe, expect, test } from "bun:test";
import { Board, secretNumber } from "../src/rules/board.ts";
import { Action, DEATH_MATCH, Game, Mode, type ScoreSettings } from "../src/rules/game.ts";
import type { Player } from "../src/program/player.ts";
import { PRESETS, SCORING_TEXT } from "../src/program/texts.ts";
import { Painter } from "../src/ui/draw.ts";
import { translate } from "../src/ui/mouse.ts";
import { makePlayer, table } from "./helpers.ts";
import { Referee } from "./referee.ts";

// The features in docs/rulebook.md that the other tests leave out. The names in brackets are the rulebook's.

const BOXES: ScoreSettings = { flagPoints: 2, minePenalty: 7, wrongFlagPenalty: 11, endPenalty: 13, multiplier: 1.5 };
const draw = (...rows: string[]): Board => {
  const board = Board.make(rows[0]!.length, rows.length, 0, 0)!;
  [...rows.join("")].forEach((c, i) => {
    if (c !== "*") return;
    board.cells[i]!.mine = true;
    for (const d of board.around(board.cells[i]!)) d.number++;
  });
  return board;
};
const states = (g: Game) => g.board.cells.map((c) => c.state[0]).join("");
const { Open, Flag, Chord } = Action;

describe("the board", () => {
  test("the four presets, with the right number of mines (BOARD-1)", async () => {
    const t = await table(["Ann"]);
    expect(PRESETS.map((p) => [p.name, p.width, p.height, p.mines])).toEqual([
      ["Beginner", 9, 9, 10], ["Intermediate", 16, 16, 40], ["Expert", 30, 16, 99], ["Super Duper", 30, 30, 200],
    ]);
    expect(t.host.preset).toBe(0);
    for (const [i, p] of PRESETS.entries()) {
      t.host.pickPreset(i);
      await t.begin();
      const { width, height, cells } = t.board();
      expect([width, height, cells.filter((c) => c.mine).length]).toEqual([p.width, p.height, p.mines]);
      expect(t.players[0]!.game.cellsLeft).toBe(p.width * p.height - p.mines);
      t.host.pressStart();
      await t.net.settle();
    }
  });

  test("any size up to 3 digits, and no mines at all (BOARD-2)", async () => {
    const t = await table(["Ann"]);
    t.host.setBox("width", "12345");
    expect(t.host.boxes.width).toBe("123");
    t.host.setBox("width", "7x");
    t.host.setBox("height", "1");
    t.host.setBox("mines", "0");
    expect(t.host.boxes.width).toBe("7");
    await t.begin();
    t.players[0]!.mouse(3, 0, Open, 0);
    await t.net.settle();
    expect(t.players[0]!.game.cellsLeft).toBe(0);
    expect(t.people[0]!.log.at(-1)).toBe("end");
  });

  test("a zero-trust board has no seed, and nobody can work one out (BOARD-6)", async () => {
    const t = await table(["Ann"]);
    await t.begin();
    const mines = (b: Board) => b.cells.map((c) => (c.mine ? "*" : ".")).join("");
    expect(t.board().seed).toBe(0);
    expect(mines(t.board())).not.toBe(mines(Board.make(9, 9, 10, 0)!));
    t.host.pressStart();
    await t.net.settle();
    t.host.pickTrust(1);
    await t.begin();
    expect(mines(t.board())).toBe(mines(Board.make(9, 9, 10, t.board().seed)!));
    // The numbers used in the real program: spread out, and never the same board twice.
    const boards = Array.from({ length: 300 }, () => mines(Board.secret(9, 9, 10, secretNumber)!));
    expect(new Set(boards).size).toBe(300);
    for (let i = 0; i < 81; i++) expect(boards.some((b) => b[i] === "*")).toBe(true);
    expect(Board.secret(9, 9, 81, secretNumber)).toBeNull();
  });
});

describe("clicking", () => {
  test("flags: your own block opening, others' don't, and only the owner takes one away (CLICK-4, 5, 6)", () => {
    const game = new Game(draw("*.*", "...", "*.*"), Mode.DeathMatch, BOXES, 3);
    game.click(1, Flag, 0, 1);
    expect(game.click(1, Open, 0, 1)).toBeNull();
    expect(game.click(2, Flag, 0, 1)).toBeNull();
    expect(game.totals).toEqual([0, 5, 0, 0]);
    expect(game.click(2, Open, 0, 1)!.cells.length).toBe(1);
    expect(game.totals).toEqual([0, 5 - 30, 2, 0]); // SCORE-2: the opener is paid for the number
    game.click(1, Flag, 1, 0);
    game.click(1, Flag, 1, 0);
    expect(game.totals[1]).toBe(-25);
    expect(states(game)).toBe("cccoccccc");
  });

  test("a chord needs the right count, and counts anyone's flags and open mines (CLICK-7, 8, SCORE-3)", () => {
    const game = new Game(draw("**.", "...", "..."), Mode.DeathMatch, BOXES, 3);
    game.click(1, Open, 1, 1);
    expect(game.click(1, Chord, 1, 1)).toBeNull();
    game.click(2, Flag, 0, 0);
    expect(game.click(1, Chord, 1, 1)).toBeNull();
    game.click(3, Open, 1, 0); // a free mine counts too
    const out = game.click(1, Chord, 1, 1)!;
    expect(states(game)).toBe("fo" + "o".repeat(7));
    expect(out.cells.length).toBe(6);
    expect(game.over).toBe(true);
    expect(game.click(1, Flag, 0, 0)).toBeNull(); // END-3: clicks stop
  });

  test("a chord on a closed cell, an open mine or a flag does nothing (CLICK-7)", () => {
    const game = new Game(draw("*..", "..."), Mode.DeathMatch, BOXES, 2);
    game.click(1, Open, 0, 0);
    game.click(1, Flag, 1, 0);
    for (const [x, y] of [[0, 0], [1, 0], [2, 1]] as const) expect(game.click(1, Chord, x, y)).toBeNull();
    expect(game.click(1, Open, 5, 5)).toBeNull();
  });

  test("nobody dies: a player goes on after opening mines (CLICK-10)", () => {
    const game = new Game(draw("**..", "...."), Mode.DeathMatch, BOXES, 2);
    game.click(1, Open, 0, 1);
    game.click(1, Open, 0, 0);
    game.click(1, Open, 1, 0);
    expect(game.totals[1]).toBe(2 - 20 - 20);
    expect(game.click(1, Open, 2, 0)).not.toBeNull();
  });

  /** Real button presses on a cell, through the mouse rules. `held` is every button that is down afterwards. */
  const hand = (p: Player) => {
    let held = 0;
    const bit = { left: 1, right: 2, middle: 4 };
    const act = (type: "mousedown" | "mouseup" | "mousemove", button: number, x: number, y: number) => {
      const m = translate({ type, button, buttons: held, shiftKey: false, ctrlKey: false });
      if (m) p.mouse(x, y, m.action, m.buttons);
    };
    const number = { left: 0, middle: 1, right: 2 };
    return {
      down: (b: keyof typeof bit, x: number, y: number) => ((held |= bit[b]), act("mousedown", number[b], x, y)),
      up: (b: keyof typeof bit, x: number, y: number) => ((held &= ~bit[b]), act("mouseup", number[b], x, y)),
      move: (x: number, y: number) => act("mousemove", 0, x, y),
    };
  };
  const field = async () => {
    const t = await table(["Ann"]);
    await t.begin();
    const [ann] = t.players as [Player];
    const see = (x: number, y: number) => ann.game.at(x, y)!.state;
    return { t, ann, see, mouse: hand(ann) };
  };

  test("left opens on release, where the pointer is by then; right flags on press (CLICK-1, 2)", async () => {
    const { t, see, mouse } = await field();
    const [a, b] = t.board().cells.filter((c) => !c.mine && c.number > 0) as any[];
    mouse.down("left", a.x, a.y);
    await t.net.settle();
    expect(see(a.x, a.y)).toBe("pressed");
    mouse.move(b.x, b.y); // CLICK-15
    expect([see(a.x, a.y), see(b.x, b.y)]).toEqual(["closed", "pressed"]);
    expect(t.board().cells.every((c) => c.state === "closed")).toBe(true); // nobody is told
    mouse.up("left", b.x, b.y);
    await t.net.settle();
    expect([see(a.x, a.y), see(b.x, b.y)]).toEqual(["closed", "open"]);
    mouse.down("right", a.x, a.y);
    await t.net.settle();
    expect(see(a.x, a.y)).toBe("flagged");
    mouse.up("right", a.x, a.y);
    await t.net.settle();
    expect(see(a.x, a.y)).toBe("flagged");
  });

  test("a held chord shows the closed cells around it, and letting go outside does nothing (CLICK-15, 16)", async () => {
    const { t, ann, mouse } = await field();
    const pressed = () => ann.game.cells.filter((c) => c.state === "pressed").length;
    mouse.down("middle", 4, 4);
    expect(pressed()).toBe(9);
    mouse.move(0, 0);
    expect(pressed()).toBe(4);
    mouse.move(-3, 2);
    expect(pressed()).toBe(0);
    mouse.up("middle", -3, 2);
    mouse.down("left", 1, 1);
    mouse.up("left", 50, 50);
    await t.net.settle();
    expect(ann.game.cells.every((c) => c.state === "closed")).toBe(true);
  });

  test("left and right together: right first also flags, and left last also opens (CLICK-3, 13, 14)", async () => {
    const { t, see, mouse } = await field();
    const [a, b] = t.board().cells.filter((c) => !c.mine && c.number > 0) as any[];
    mouse.down("right", a.x, a.y);
    mouse.down("left", a.x, a.y);
    mouse.up("left", a.x, a.y);
    mouse.up("right", a.x, a.y);
    await t.net.settle();
    expect(see(a.x, a.y)).toBe("flagged");
    mouse.down("left", b.x, b.y);
    mouse.down("right", b.x, b.y);
    mouse.up("right", b.x, b.y);
    await t.net.settle();
    expect(see(b.x, b.y)).toBe("closed"); // the chord came to nothing on a closed cell
    mouse.up("left", b.x, b.y);
    await t.net.settle();
    expect(see(b.x, b.y)).toBe("open");
  });
});

describe("flags in a zero-trust game show at once (CLICK-12)", () => {
  const start = async () => {
    const t = await table(["Ann", "Bob"]);
    await t.begin();
    const [ann, bob] = t.players as [Player, Player];
    return { t, ann, bob, number: t.board().cells.find((c) => !c.mine && c.number > 0)! };
  };
  const look = (p: Player) => p.game.cells.map((c) => `${c.state} ${c.owner} ${c.mine} ${c.number}`);

  test("placing and removing, before the host has heard of it, and right and wrong look the same", async () => {
    const { t, bob } = await start();
    const [corner, ...rest] = t.board().cells; // a flag on every cell would end the game (BUG-32)
    for (const c of rest) bob.mouse(c.x, c.y, Flag, 0);
    expect(new Set(look(bob).slice(1))).toEqual(new Set(["flagged 2 false 0"]));
    expect(bob.game.at(corner!.x, corner!.y)!.state).toBe("closed");
    expect(bob.game.flagCounter).toBe(80);
    expect(bob.game.totals[0]).toBe(0); // the points come from the host
    expect(t.board().cells.every((c) => c.state === "closed")).toBe(true);
    bob.mouse(3, 3, Flag, 0);
    expect(bob.game.at(3, 3)!.state).toBe("closed");
    await t.net.settle();
    expect(bob.game.flagCounter).toBe(79);
    expect(bob.game.totals[0]).toBe(395);
    expect(bob.game.at(3, 3)!.state).toBe("closed");
    expect(t.board().cells.filter((c) => c.state === "flagged").length).toBe(79);
  });

  test("an opened cell still waits for the host, and shows no number before", async () => {
    const { t, bob, number } = await start();
    bob.mouse(number.x, number.y, Open, 0);
    expect(bob.game.at(number.x, number.y)).toMatchObject({ state: "closed", number: 0 });
    await t.net.settle();
    expect(bob.game.at(number.x, number.y)).toMatchObject({ state: "open", number: number.number });
  });

  test("when somebody else was first, the flag gives way", async () => {
    const { t, ann, bob, number } = await start();
    ann.mouse(number.x, number.y, Open, 0);
    bob.mouse(number.x, number.y, Flag, 0);
    expect(bob.game.at(number.x, number.y)!.state).toBe("flagged");
    await t.net.settle();
    expect(bob.game.at(number.x, number.y)).toMatchObject({ state: "open", owner: 1, number: number.number });
    expect([bob.game.flagCounter, bob.game.totals[0]]).toEqual([0, 0]);
  });

  test("a flag placed too late is taken off when the game is stopped", async () => {
    const { t, bob, number } = await start();
    t.host.pressStart();
    bob.mouse(number.x, number.y, Flag, 0);
    expect(bob.game.at(number.x, number.y)!.state).toBe("flagged");
    await t.net.settle();
    expect(bob.game.at(number.x, number.y)!.state).toBe("closed");
    expect(bob.game.flagCounter).toBe(0);
  });
});

describe("every cell is claimed, but a flag is wrong (BUG-32)", () => {
  for (const trust of [0, 1])
    for (const mode of [0, 1, 2])
      test(`trust ${trust}, mode ${mode}: every screen ends with the wrong flags crossed out`, async () => {
        const t = await table(["Ann", "Bob"]);
        t.host.pickTrust(trust);
        t.host.pickMode(mode);
        await t.begin();
        const [ann, bob] = t.players as [Player, Player];
        const { cells } = t.board();
        const wrong = cells.filter((c) => !c.mine && c.number > 0).slice(0, 2);
        for (const c of wrong) ann.mouse(c.x, c.y, Flag, 0);
        for (const c of cells) if (c.mine) bob.mouse(c.x, c.y, Flag, 0);
        await t.net.settle();
        for (const c of cells) {
          if (c.state !== "closed") continue;
          expect([ann, bob].flatMap((p) => p.game.cells).some((d) => d.wrongFlag)).toBe(false); // not a moment too soon
          ann.mouse(c.x, c.y, Open, 0); // what spreads leaves her own flags alone
          await t.net.settle();
        }
        for (const p of [ann, bob]) {
          expect(p.game.over).toBe(true);
          expect(p.game.cells.filter((c) => c.wrongFlag).map((c) => [c.x, c.y])).toEqual(wrong.map((c) => [c.x, c.y]));
          expect(p.game.cellsLeft).toBe(2);
          expect(p.history).toMatch(/\nSystem: \w+ (wins|shares first place) with/);
        }
        for (const p of t.people) expect(p.log.at(-1)).toBe("end");
      });
});

describe("scoring", () => {
  // A cell with each number from 1 to 8 in the middle of a 3x3 board.
  const pays = (mode: number, multiplier: number) =>
    [1, 2, 3, 4, 5, 6, 7, 8].map((n) => {
      const spots = [0, 1, 2, 3, 5, 6, 7, 8].slice(0, n);
      const picture = Array.from({ length: 9 }, (_, i) => (spots.includes(i) ? "*" : ".")).join("");
      const game = new Game(draw(picture.slice(0, 3), picture.slice(3, 6), picture.slice(6)), mode, { ...BOXES, multiplier }, 1);
      game.click(1, Open, 1, 1);
      return game.totals[1]! + 0;
    });

  test("opening each number (the table, SCORE-5, 8, 10)", () => {
    expect(pays(Mode.DeathMatch, 1.5)).toEqual([1, 2, 3, 4, 5, 6, 7, 8]);
    expect(pays(Mode.Tournament, 1)).toEqual([1, 2, 3, 4, 5, 6, 7, 8]);
    expect(pays(Mode.Tournament, 1.5)).toEqual([1, 3, 4, 6, 7, 9, 10, 12]);
    expect(pays(Mode.Tournament, 0.5)).toEqual([0, 1, 1, 2, 2, 3, 3, 4]);
    expect(pays(Mode.Tournament, -1)).toEqual([-1, -2, -3, -4, -5, -6, -7, -8]);
  });

  test("3BV cuts the multiplier to a whole number (SCORE-7)", () => {
    // The 1 in the middle touches no empty cell only when there are enough mines.
    for (const [multiplier, points] of [[1, 1], [1.5, 1], [2.9, 2], [0.5, 0]] as const) expect(pays(Mode.ThreeBV, multiplier).at(-1)).toBe(points);
  });

  test("flags, mines and wrong flags take the boxes' points in Tournament and 3BV, and Death match ignores them", () => {
    for (const mode of [0, 1, 2]) {
      const s = mode === 0 ? DEATH_MATCH : BOXES;
      const game = new Game(draw("*.*", "...", "*.*"), mode, BOXES, 3);
      game.freeMines.fill(0);
      game.click(1, Flag, 1, 0); // wrong
      game.click(1, Flag, 0, 0); // right: paid the same (SCORE-1)
      expect(game.totals[1]).toBe(2 * s.flagPoints);
      game.click(2, Open, 2, 0);
      expect(game.totals[2]).toBe(-s.minePenalty);
      game.click(3, Open, 1, 0);
      expect(game.totals[1]).toBe(2 * s.flagPoints - s.wrongFlagPenalty);
      game.click(1, Flag, 0, 1); // wrong, and left there
      game.end([1, 2, 3]);
      expect(game.totals[1]).toBe(3 * s.flagPoints - s.wrongFlagPenalty - s.endPenalty);
    }
  });

  test("the rulebook's board where 6 points are missed (SCORE-4)", () => {
    const game = new Game(draw("....*", "....*", ".....", "*....", "....."), Mode.DeathMatch, BOXES, 1);
    game.click(1, Open, 2, 1);
    expect(game.totals[1]).toBe(0);
  });

  test("the area's point is only for 3BV games (SCORE-11, BUG-30)", () => {
    const play = (mode: number) => {
      const game = new Game(draw("....", "....", "...."), mode, { ...BOXES, multiplier: 1 }, 1);
      game.click(1, Open, 0, 0);
      return game.totals[1];
    };
    expect([0, 1, 2].map(play)).toEqual([0, 0, 1]);
  });

  test("the settings are read at the start and locked until the end, and odd text counts as 0 (SCORE-8, 9, NET-9)", async () => {
    const t = await table(["Ann"]);
    expect(t.host.scoresLocked).toBe(false); // starting the server unlocks them
    t.host.pickMode(0);
    expect(t.host.scoresLocked).toBe(true);
    t.host.pickMode(1);
    expect(t.host.scoresLocked).toBe(false);
    t.host.setBox("multiplier", "abcd");
    t.host.setBox("flagPoints", "");
    t.host.setBox("minePenalty", "-9");
    expect(t.host.boxes).toMatchObject({ multiplier: "abc", minePenalty: "9", flagPoints: "" });
    await t.begin();
    t.host.setBox("flagPoints", "99");
    t.host.pickMode(0);
    t.host.pickPreset(2);
    t.host.pickTrust(1);
    expect(t.host).toMatchObject({ mode: 1, preset: 0, trust: 0 });
    expect(t.host.boxes.flagPoints).toBe("");
    const [ann] = t.players as [Player];
    const { cells } = t.board();
    const number = cells.find((c) => !c.mine && c.number > 0)!;
    ann.mouse(number.x, number.y, Open, 0);
    const mine = cells.find((c) => c.mine)!;
    ann.mouse(mine.x, mine.y, Open, 0);
    ann.mouse(cells.findLast((c) => c.mine)!.x, cells.findLast((c) => c.mine)!.y, Flag, 0);
    await t.net.settle();
    expect(ann.game.totals[0]! + 0).toBe(-9);
    t.host.pickMode(0);
    t.host.pressStart();
    await t.net.settle();
    expect(t.host.scoresLocked).toBe(false);
  });

  test("the referee of the random games counts 3BV as the rulebook says", () => {
    const three = new Referee(8, 3, new Set([6, 14, 22]), 2, BOXES, [1]);
    expect(three.bv).toBe(1 + 3); // one empty area, and the column behind the mines
    expect(new Referee(3, 3, new Set([0, 8]), 2, BOXES, [1]).bv).toBe(2); // every number touches one of the two empty corners
  });
});

describe("starting and ending", () => {
  test("one player is enough, and the wait is 5 seconds (START-1, 4, 5)", async () => {
    const t = await table(["Ann"]);
    const [ann] = t.players as [Player];
    t.host.pressStart();
    await t.net.settle();
    t.clock.pass(4999);
    await t.net.settle();
    expect(t.people[0]!.log.at(-1)).toBe("getReady");
    expect(ann.game.over).toBe(true);
    t.clock.pass(1);
    await t.net.settle();
    expect(t.people[0]!.log.at(-1)).toBe("play");
    expect([ann.gameOn, ann.seconds, ann.game.totals[0]]).toEqual([true, 0, 0]);
  });

  test("only the host has a start button (START-1), and pressing it without a server does nothing", async () => {
    const t = await table(["Ann", "Bob"]);
    t.host.stop();
    await t.net.settle();
    t.host.pressStart();
    expect(t.host.startLabel).toBe("Start game");
    expect(t.hostLog).toEqual([]);
  });

  test("there is no time limit (END-6), and leaving never ends a game or costs the leaver (END-7, 8)", async () => {
    const t = await table(["Ann", "Bob"]);
    await t.begin();
    const [ann, bob] = t.players as [Player, Player];
    const wrong = t.board().cells.find((c) => !c.mine)!;
    bob.mouse(wrong.x, wrong.y, Flag, 0);
    t.clock.pass(5 * 3600_000);
    await t.net.settle();
    expect(ann.game.over).toBe(false);
    expect(ann.seconds).toBe(18_000);
    bob.leave();
    await t.net.settle();
    expect(ann.game.over).toBe(false);
    ann.mouse(wrong.x, wrong.y, Flag, 0); // a leaver's flag can't be taken away (NET-6)
    await t.net.settle();
    expect(ann.game.at(wrong.x, wrong.y)).toMatchObject({ state: "flagged", owner: -1 });
    expect(ann.colourOf(-1)).toBeNull(); // grey
    t.host.pressStart();
    await t.net.settle();
    expect((t.host as any).game.totals[2]).toBe(5);
    expect(ann.game.at(wrong.x, wrong.y)!.wrongFlag).toBe(true);
    expect(ann.history).toEndWith("\nSystem: Ann wins with 0 points");
  });

  test("a leaver who comes back gets the lowest free number and starts at 0 (NET-3, 15)", async () => {
    const t = await table(["Ann", "Bob", "Cat"]);
    await t.begin();
    const [ann, bob] = t.players as [Player, Player];
    const mine = t.board().cells.find((c) => c.mine)!;
    bob.mouse(mine.x, mine.y, Flag, 0);
    await t.net.settle();
    expect(ann.game.totals[2]).toBe(5);
    bob.leave();
    await t.net.settle();
    await bob.join("localhost");
    await t.net.settle();
    expect(bob.game.me).toBe(2);
    expect(ann.game.totals[2]).toBe(0);
    expect(ann.game.at(mine.x, mine.y)!.owner).toBe(-1); // the old flag is nobody's
  });
});

describe("hosting and joining", () => {
  test("what the server window starts with (NET-2)", async () => {
    const { host } = await table([]);
    expect(host).toMatchObject({ name: "A nameless server", port: "14988", mode: 0, trust: 0, preset: 0 });
    expect(host.boxes).toEqual({ height: "9", width: "9", mines: "10", endPenalty: "40", flagPoints: "0", wrongFlagPenalty: "30", minePenalty: "20", multiplier: "1" });
  });

  test("the host's changes show on other screens at once, the multiplier too (NET-14)", async () => {
    const t = await table(["Ann", "Bob"]);
    t.host.pickPreset(2);
    t.host.pickMode(2);
    t.host.pickTrust(1);
    t.host.setBox("multiplier", "2.5");
    t.host.setBox("endPenalty", "7");
    await t.net.settle();
    expect(t.players[1]!.details).toMatchObject({ preset: 2, mode: 2, trust: 1, boxes: { ...t.host.boxes } });
    expect(t.host.boxes).toMatchObject({ width: "30", height: "16", mines: "99", multiplier: "2.5", endPenalty: "7" });
  });

  test("when the host leaves, everyone is told and gets the practice board (NET-7, UI-1)", async () => {
    const t = await table(["Ann", "Bob"]);
    await t.begin();
    t.host.stop();
    await t.net.settle();
    for (const p of t.people) {
      expect(p.log).toContain("server closed|Server closed");
      expect(p.log.at(-2)).toBe("left"); // the smile comes back
      expect(p.player.joined).toBe(false);
      expect([p.player.game.width, p.player.game.height, p.player.game.cellsLeft]).toEqual([10, 10, 80]);
    }
  });

  test("the practice board has no score, timer or end (UI-1, NEW-9)", async () => {
    const t = await table([]);
    const { player, log } = makePlayer(t.net, t.clock, "Ann");
    const { game } = player;
    for (const c of game.cells) player.mouse(c.x, c.y, Open, 0);
    t.clock.pass(9000);
    expect(game.cellsLeft).toBe(0);
    expect(player.seconds).toBe(0);
    expect(log).toEqual([]);
    expect(player.history).toBe("");
  });

  test("two players may share a name and a colour (NET-8)", async () => {
    const t = await table(["Ann", "Ann"]);
    t.players[1]!.changeSettings("Ann", 0x100000);
    await t.net.settle();
    expect(t.players[0]!.others.get(2)).toEqual({ name: "Ann", colour: 0x100000 });
  });

  test("the rules shown on joining name every rule that needs explaining (UI-13)", () => {
    for (const words of ["5 pts", "-40", "-30", "-20", "+x", "for 5 mines at most", "every safe square is open", "every square is open or flagged", "how many safe squares are left"]) expect(SCORING_TEXT).toContain(words);
  });
});

describe("the picture of the game", () => {
  /** A canvas that writes down what is drawn on it. */
  const screen = (player: Player, smiley: "smile" | "shades" = "smile") => {
    const drawn: { what: string; x: number; y: number; colour?: string }[] = [];
    const g = {
      fillStyle: "", font: "", textAlign: "",
      fillRect: (x: number, y: number, w: number, h: number) => drawn.push({ what: `${w}x${h}`, x, y, colour: g.fillStyle }),
      drawImage: (p: { what: string; colour: string }, x: number, y: number) => drawn.push({ ...p, x, y }),
      fillText: (what: string, x: number, y: number) => drawn.push({ what, x, y, colour: g.fillStyle }),
    };
    const pictures = { get: (what: string, colour: number[]) => ({ what, colour: colour.join() }) };
    const canvas = { width: 0, height: 0, getContext: () => g };
    const painter = new Painter(canvas as any, pictures as any);
    painter.paint(player, smiley);
    const NAMES = ["zero", "one", "two", "three", "four", "five", "six", "seven", "eight", "nine"];
    /** The number whose first digit is at x, y. */
    const number = (x: number, y: number, places: number) =>
      Array.from({ length: places }, (_, i) => drawn.find((d) => d.x === x + 1 + 13 * i && d.y === y + 1 && (d.what === "dash" || NAMES.includes(d.what)))!)
        .map((d) => (d.what === "dash" ? "-" : NAMES.indexOf(d.what)))
        .join("");
    return { drawn, number, layout: painter.layout };
  };
  /** What is drawn inside a cell. */
  const inCell = ({ drawn, layout }: ReturnType<typeof screen>, x: number, y: number) => {
    const [left, top] = [layout.fieldX + 3 + 16 * x, layout.fieldY + 3 + 16 * y];
    return drawn.filter((d) => d.x >= left && d.x < left + 16 && d.y >= top && d.y < top + 16);
  };

  test("the numbers and their words (UI-2, 3, 4, 11, NEW-9, 11)", async () => {
    const t = await table(["Ann", "Bob"]);
    await t.begin();
    const [ann, bob] = t.players as [Player, Player];
    const mines = t.board().cells.filter((c) => c.mine);
    for (const c of mines.slice(0, 3)) ann.mouse(c.x, c.y, Flag, 0);
    bob.game.setTotal(1, -1234);
    t.clock.pass(1_075_000);
    await t.net.settle();
    const s = screen(ann);
    expect(s.number(17, 17, 4)).toBe("0015");
    expect(s.number(17, 60, 4)).toBe("0000"); // Bob, a row lower
    expect(s.number(s.layout.flagsX, 17, 3)).toBe("003");
    expect(s.number(s.layout.timerX, 17, 3)).toBe("075"); // higher digits are cut off
    expect(s.number(s.layout.leftX, 17, 3)).toBe("071");
    const words = s.drawn.filter((d) => ["flagged", "timer", "remaining"].includes(d.what));
    expect(words.map((w) => [w.what, w.x])).toEqual([
      ["flagged", s.layout.flagsX + 20.5], ["timer", s.layout.timerX + 20.5], ["remaining", s.layout.leftX + 20.5],
    ]);
    ann.game.setTotal(1, -1234);
    expect(screen(ann).number(17, 17, 4)).toBe("-234");
  });

  test("more than 999 cells left shows 999 (NEW-9)", async () => {
    const t = await table(["Ann"]);
    t.host.setBox("width", "50");
    t.host.setBox("height", "40");
    await t.begin();
    const s = screen(t.players[0]!);
    expect(t.players[0]!.game.cellsLeft).toBe(1990);
    expect(s.number(s.layout.leftX, 17, 3)).toBe("999");
  });

  test("owners' colours, a leaver's grey, crossed-out flags and sunglasses (UI-5, NEW-4, 10)", async () => {
    const t = await table(["Ann", "Bob"]);
    t.players[1]!.changeSettings("Bob", 0x0000f0); // red
    await t.begin();
    const [ann, bob] = t.players as [Player, Player];
    const { cells } = t.board();
    const [mine, other] = cells.filter((c) => c.mine) as any[];
    const [number, wrong] = cells.filter((c) => !c.mine && c.number > 0) as any[];
    bob.mouse(mine.x, mine.y, Flag, 0);
    bob.mouse(wrong.x, wrong.y, Flag, 0);
    bob.mouse(other.x, other.y, Open, 0);
    bob.mouse(number.x, number.y, Open, 0);
    await t.net.settle();
    let s = screen(ann);
    expect(inCell(s, mine.x, mine.y).at(-1)).toMatchObject({ what: "cell_flagged", colour: "240,0,0" });
    expect(inCell(s, other.x, other.y).at(-1)).toMatchObject({ what: "cell_bomb" });
    // A sixth of the way from the window's grey, 240, to the opener's colour.
    expect(inCell(s, number.x, number.y).some((d) => d.what === "15x15" && d.colour === "rgb(240,200,200)")).toBe(true);
    expect(s.drawn.some((d) => d.what === "smile")).toBe(true);
    bob.leave();
    await t.net.settle();
    s = screen(ann);
    expect(inCell(s, mine.x, mine.y).at(-1)).toMatchObject({ what: "cell_flagged", colour: "128,128,128" });
    expect(inCell(s, number.x, number.y).some((d) => d.what === "15x15")).toBe(false);
    t.host.pressStart();
    await t.net.settle();
    s = screen(ann, "shades");
    expect(inCell(s, wrong.x, wrong.y).at(-1)).toMatchObject({ what: "cell_wrong_bomb", colour: "128,128,128" });
    expect(inCell(s, mine.x, mine.y).at(-1)!.what).toBe("cell_flagged"); // a right flag stays as it is
    expect(s.drawn.some((d) => d.what === "shades")).toBe(true);
  });
});
