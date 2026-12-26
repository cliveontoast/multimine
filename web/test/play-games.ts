import type { Game } from "../src/rules/game.ts";
import { Random } from "../src/rules/random.ts";
import { freeMine, won } from "../src/program/texts.ts";
import { makePlayer, table } from "./helpers.ts";
import { Referee } from "./referee.ts";

type Person = ReturnType<typeof makePlayer>;
const ACTIONS = { 2: "open", 4: "chord", 5: "flag" } as const;

/** What happened in the games, so that a test can tell that it really tried everything. */
export const counts = () => ({
  games: 0, finished: 0, stopped: 0, clicks: 0, chords: 0, minesOpened: 0, freeMines: 0, flagsHit: 0, spreadHits: 0, wrongAtEnd: 0, claimed: 0,
  ties: 0, left: 0, late: 0, presets: 0, negative: 0, mode: [0, 0, 0], trust: [0, 0],
});

function same(what: string, got: unknown, wanted: unknown): void {
  const [a, b] = [JSON.stringify(got), JSON.stringify(wanted)];
  if (a !== b) throw new Error(`${what}\n  game:    ${a}\n  rulebook: ${b}`);
}

/**
 * Plays random games through the real program: a host, up to five players, and every message
 * between them, some of them late. The referee follows each click that reaches the host, and
 * must agree about every cell and every score, and at the end so must every player's screen.
 */
export async function playGames(first: number, howMany: number) {
  const seen = counts();
  let t: Awaited<ReturnType<typeof table>> | null = null;
  let people: Person[] = [];
  for (let seed = first; seed < first + howMany; seed++) {
    const r = new Random(seed * 7919);
    const pick = <X>(list: readonly X[]): X => list[r.next() % list.length]!;
    // A server lasts for ten games, so what one game leaves behind would show in the next.
    if (!t || seed % 10 === 0) {
      const names = ["Ann", "Bob", "Cat", "Dan", "Eve"].slice(0, 1 + (r.next() % 5));
      t = await table(names, "5");
      people = [...t.people];
    }
    const { host, net, clock } = t;
    const seated = () => people.filter((p) => p.player.joined);
    const where = `Game ${seed}`;
    try {
      const mode = seed % 3;
      const trust = Math.floor(seed / 3) % 2;
      host.pickMode(mode);
      host.pickTrust(trust);
      if (seed % 40 === 0) {
        host.pickPreset(Math.floor(seed / 40) % 3);
        seen.presets++;
      } else {
        const [width, height] = [2 + (r.next() % 9), 1 + (r.next() % 9)];
        host.setBox("width", String(width));
        host.setBox("height", String(height));
        host.setBox("mines", String(r.next() % Math.ceil((width * height) / 3)));
      }
      const multiplier = pick(["1", "1", "2", "1.5", "0.5", "-1", "2.9", "", "abc"]);
      host.setBox("multiplier", multiplier);
      if (multiplier === "-1") seen.negative++;
      const boxes = { flagPoints: r.next() % 9, minePenalty: r.next() % 40, wrongFlagPenalty: r.next() % 50, endPenalty: r.next() % 60 };
      for (const [box, value] of Object.entries(boxes)) host.setBox(box as keyof typeof boxes, String(value));

      const talk = new Map(people.map((p) => [p, p.player.history.length]));
      await t.begin();
      const game = (host as any).game as Game;
      const { board } = game;
      const mines = new Set(board.cells.filter((c) => c.mine).map((c) => c.index));
      same(`${where}: number of mines`, mines.size, Number(host.boxes.mines));
      const playing = new Set(host.players);
      const referee = new Referee(board.width, board.height, mines, mode, { ...boxes, multiplier: parseFloat(multiplier) || 0 }, [...playing]);

      // Every click that the host accepts also goes to the referee.
      const click = game.click.bind(game);
      game.click = (who, action, x, y) => {
        const i = y * board.width + x;
        const what = `${where}, mode ${mode}, player ${who}: ${ACTIONS[action as 2]} (${x},${y})`;
        const flagged = referee.state.flatMap((s, j) => (s === "flagged" ? [j] : []));
        const before = referee.state.filter((s, j) => s === "open" && mines.has(j)).length;
        const did = referee.click(who, ACTIONS[action as 2], i);
        const outcome = click(who, action, x, y);
        same(`${what}: did something`, outcome !== null, did);
        same(`${what}: cells`, board.cells.map((c) => c.state), referee.state);
        same(`${what}: owners`, board.cells.map((c) => c.owner), referee.owner);
        same(`${what}: scores`, [...playing].map((n) => game.totals[n]), [...playing].map((n) => referee.totals.get(n)));
        same(`${what}: over`, game.over, referee.over);
        if (outcome?.freeMinesLeft !== undefined) same(`${what}: free mines`, outcome.freeMinesLeft, referee.free.get(who));
        seen.clicks++;
        if (did && action === 4) seen.chords++;
        seen.minesOpened += referee.state.filter((s, j) => s === "open" && mines.has(j)).length - before;
        const hit = flagged.filter((j) => referee.state[j] === "open");
        if (hit.includes(i)) seen.flagsHit++;
        if (hit.some((j) => j !== i)) seen.spreadHits++;
        return outcome;
      };
      let winners: number[] = [];
      const end = game.end.bind(game);
      game.end = (players) => {
        same(`${where}: who is there`, players, [...playing]);
        const wrong = referee.wrongFlags;
        winners = referee.end([...playing]);
        const result = end(players);
        same(`${where}: wrong flags`, result.wrongFlags.map((c) => c.index), wrong);
        same(`${where}: winners`, result.winners, winners);
        same(`${where}: final scores`, result.totals, [...playing].map((n) => [n, referee.totals.get(n)]));
        if (wrong.length) seen.wrongAtEnd++;
        return result;
      };

      const pending = (net as any).pending as (() => void)[];
      const stopAt = r.next() % 8 === 0 ? 1 + (r.next() % 60) : Infinity;
      const leaveAt = r.next() % 10 === 0 ? 1 + (r.next() % 40) : -1;
      const joinAt = r.next() % 10 === 0 ? 1 + (r.next() % 40) : -1;
      let stopped = false;
      for (let i = 1; !game.over; i++) {
        if (i > 20_000) throw new Error(`${where} never ends`);
        if (i === stopAt) {
          await net.settle();
          if (game.over) break;
          host.pressStart();
          stopped = true;
          break;
        }
        const others = seated().slice(1).filter((p) => playing.has(p.player.game.me));
        if (i === leaveAt && others.length) {
          await net.settle();
          if (game.over) break;
          const goer = pick(others);
          const n = goer.player.game.me;
          goer.player.leave();
          await net.settle();
          playing.delete(n);
          referee.playerLeft(n);
          people = people.filter((p) => p !== goer);
          seen.left++;
          same(`${where}: a player who leaves doesn't end it (END-7)`, game.over, false);
        }
        if (i === joinAt && host.players.length < 5) {
          await net.settle();
          if (game.over) break;
          const late = makePlayer(net, clock, `Late${seed}`);
          await late.player.join("localhost");
          await net.settle();
          people.push(late);
          talk.set(late, late.player.history.length);
          seen.late++;
        }
        const who = pick(seated().filter((p) => playing.has(p.player.game.me))).player;
        const cell = pick(board.cells.filter((c) => c.state !== "open").concat(i % 3 ? [] : board.cells));
        const own = cell.state === "flagged" && cell.owner === who.game.me;
        const action = own ? pick([2, 5, 5]) : i < 25 ? pick([2, 2, 4, 5, 5]) : pick([2, 2, 2, 2, 4, 5]);
        // A chord is aimed at an open number.
        const target = action === 4 ? pick(board.cells.filter((c) => c.state === "open").concat(cell)) : cell;
        who.mouse(target.x, target.y, action, 0);
        for (let n = r.next() % 12; n > 0; n--) pending.shift()?.();
      }
      await net.settle();

      // Every screen shows the referee's result.
      for (const p of seated()) {
        const { player } = p;
        const { game: view } = player;
        const played = playing.has(view.me);
        const who = `${where}, player ${view.me}'s screen`;
        const said = player.history.slice(talk.get(p)).split("\n");
        same(`${who}: over`, view.over, true);
        same(
          `${who}: winners in the chat`,
          said.filter((l) => /^System: .*( wins with | shares first place with )/.test(l)),
          winners.map((n) => `System: ${won(people.find((q) => q.player.game.me === n)!.player.me.name, referee.totals.get(n)!, winners.length > 1)}`),
        );
        for (const n of playing) same(`${who}: score of ${n}`, view.totals[n === view.me ? 0 : n], referee.totals.get(n));
        if (!played) {
          same(`${who}: sunglasses for someone who waited (NEW-10)`, p.log.at(-1) === "end", false);
          continue;
        }
        same(`${who}: cells`, view.cells.map((c) => c.state), referee.state);
        same(`${who}: owners`, view.cells.map((c) => c.owner), referee.owner);
        same(`${who}: open cells`, view.cells.map((c) => (c.state !== "open" ? null : c.mine ? -1 : c.number)), referee.numbers.map((n, i) => (referee.state[i] === "open" ? n : null)));
        same(`${who}: cells left (NEW-9)`, view.cellsLeft, referee.left);
        same(`${who}: own flags (UI-2)`, view.flagCounter, referee.owner.filter((o, i) => o === view.me && referee.state[i] === "flagged").length);
        same(`${who}: crossed-out flags (NEW-4)`, view.cells.flatMap((c, i) => (c.wrongFlag ? [i] : [])), referee.wrongFlags);
        same(`${who}: sunglasses (NEW-10)`, p.log.at(-1), "end");
        const free = said.filter((l) => l.startsWith("System: That mine cost you nothing."));
        same(`${who}: free mines in the chat (NEW-7)`, free, Array.from({ length: referee.freed.get(view.me)! }, (_, i) => `System: ${freeMine(4 - i)}`));
        seen.freeMines += free.length;
      }
      if (!stopped && referee.left > 0) {
        same(`${where}: every cell is claimed (BUG-32)`, referee.state.includes("closed"), false);
        seen.claimed++;
      }
      seen.games++;
      seen[stopped ? "stopped" : "finished"]++;
      seen.mode[mode]!++;
      seen.trust[trust]!++;
      if (winners.length > 1) seen.ties++;
    } catch (e) {
      throw new Error(`${(e as Error).message}\n  (play it again with playGames(${Math.floor(seed / 10) * 10}, ${(seed % 10) + 1}))`, { cause: e });
    }
  }
  return seen;
}
