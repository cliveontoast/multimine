import { expect, test } from "bun:test";
import { existsSync, readFileSync } from "node:fs";
import { Board } from "../src/rules/board.ts";
import { Action, Game } from "../src/rules/game.ts";
import { counts, playGames } from "./play-games.ts";

// 6,000 random games through the whole program, each scored a second time by referee.ts.
// `bun test random-games -t part1` plays a sixth of them.
for (let part = 0; part < 6; part++)
  test(`part${part + 1}: 1,000 random games, every score checked against the rulebook`, async () => {
    const seen = await playGames(part * 1000, 1000);
    expect(seen.games).toBe(1000);
    // They really tried everything.
    const least = {
      finished: 800, stopped: 40, clicks: 20_000, chords: 300, minesOpened: 2000, freeMines: 300, flagsHit: 1000, spreadHits: 200,
      wrongAtEnd: 30, ties: 50, left: 20, late: 20, presets: 25, negative: 50,
    } satisfies Partial<ReturnType<typeof counts>>;
    for (const [what, wanted] of Object.entries(least)) expect({ what, times: seen[what as keyof typeof least] >= wanted }).toEqual({ what, times: true });
    expect(Math.min(...seen.mode)).toBeGreaterThan(300);
    expect(Math.min(...seen.trust)).toBeGreaterThan(300);
  }, 120_000);

// Games played by the real C++ code: the same clicks must give the same scores here.
// The format is described in vectors/README.md.
const file = new URL("./vectors/cpp-games.txt", import.meta.url);
test.skipIf(!existsSync(file))("the games that the C++ version played end the same way here", () => {
  const lines = readFileSync(file, "utf8").split(/\r?\n/).filter(Boolean);
  expect(lines.length).toBeGreaterThanOrEqual(6000);
  const different: string[] = [];
  for (const line of lines) {
    const again = replay(line);
    if (again !== line.split(" ").slice(-3).join(" ")) different.push(`game ${line.split(" ")[0]}: ${again}`);
  }
  expect(different).toEqual([]);
}, 60_000);

/** Plays one line's clicks. Gives its last three fields: scores, cells and winners. */
export function replay(line: string): string {
  const [, mode, width, height, , , flagPoints, minePenalty, wrongFlagPenalty, endPenalty, multiplier, players, picture, events] = line.split(" ") as string[];
  const board = Board.make(Number(width), Number(height), 0, 0)!;
  [...picture!].forEach((c, i) => {
    if (c !== "*") return;
    board.cells[i]!.mine = true;
    for (const d of board.around(board.cells[i]!)) d.number++;
  });
  const scores = {
    flagPoints: Number(flagPoints), minePenalty: Number(minePenalty), wrongFlagPenalty: Number(wrongFlagPenalty),
    endPenalty: Number(endPenalty), multiplier: parseFloat(multiplier!) || 0,
  };
  const count = Number(players);
  const game = new Game(board, Number(mode), scores, count);
  let there = Array.from({ length: count }, (_, i) => i + 1);
  for (const [, who, what, x, y] of events!.matchAll(/(.)(.)(.)(.)/g)) {
    const n = Number(who);
    if (what === "s") break;
    if (what === "l") {
      game.playerLeft(n);
      there = there.filter((p) => p !== n);
    } else game.click(n, { o: Action.Open, f: Action.Flag, c: Action.Chord }[what!]!, parseInt(x!, 36), parseInt(y!, 36));
  }
  const { wrongFlags, winners } = there.length ? game.end(there) : { wrongFlags: [], winners: [] };
  const cells = board.cells.map((c) => {
    const owner = Math.max(0, c.owner);
    return c.state === "closed" ? "." : c.state === "open" ? String(owner) : (wrongFlags.includes(c) ? "abcde" : "ABCDE")[owner];
  });
  return [game.totals.slice(1).map((n) => n + 0).join(), cells.join(""), winners.join() || "-"].join(" ");
}

test("a line of the C++ version's file is read as it is described", () => {
  // Player 2 flags a safe cell; player 1 opens a mine for nothing, then a 1; player 3 flags a safe cell and leaves; stopped.
  expect(replay("7 0 3 2 1 5 5 20 30 40 1 3 *..... 2f201o001o103f213l000s00")).toBe("1,-35,5 11c..a 1");
});
