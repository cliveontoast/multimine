import type { Board } from "../src/rules/board.ts";
import type { Clock } from "../src/program/clock.ts";
import { Files, type Store } from "../src/program/files.ts";
import { Host } from "../src/program/host.ts";
import { MemoryNetwork } from "../src/program/memory-transport.ts";
import { Player } from "../src/program/player.ts";
import { Random } from "../src/rules/random.ts";
import type { Transport } from "../src/program/transport.ts";

/** Seeds that are the same in every run. */
const seeds = (from: number) => () => from++;

export class FakeClock implements Clock {
  now = 1000;
  private jobs: { at: number; run: () => void }[] = [];
  ticks = () => this.now;
  after(ms: number, run: () => void) {
    const job = { at: this.now + ms, run };
    this.jobs.push(job);
    return () => void (this.jobs = this.jobs.filter((j) => j !== job));
  }
  pass(ms: number) {
    this.now += ms;
    const due = this.jobs.filter((j) => j.at <= this.now);
    this.jobs = this.jobs.filter((j) => j.at > this.now);
    due.forEach((j) => j.run());
  }
}

export function memoryStore(start: Record<string, string> = {}): Store & { data: Record<string, string> } {
  const data = { ...start };
  return { data, getItem: (k) => data[k] ?? null, setItem: (k, v) => void (data[k] = v) };
}

export function makePlayer(transport: Transport, clock: Clock, name: string, colour = 0x0000ff) {
  const log: string[] = [];
  const store = memoryStore({ "Player.nfo": `${name}\n${colour.toString(16)}` });
  const note = (what: string) => () => void log.push(what);
  const player = new Player(
    transport,
    new Files(store),
    {
      message: (title, text) => void log.push(`${title}|${text}`),
      changed() {},
      accepted: note("accepted"),
      getReady: note("getReady"),
      play: note("play"),
      end: () => void log.push("end"),
      cancelled: note("cancelled"),
      left: note("left"),
      otherLeft: note("otherLeft"),
    },
    clock,
    seeds(name.length),
  );
  return { player, log, store };
}

export function makeHost(transport: Transport, clock: Clock) {
  const log: string[] = [];
  const dice = new Random(1000);
  const host = new Host(transport, { message: (title, text) => void log.push(`${title}|${text}`), changed() {} }, clock, seeds(1000), () => dice.next());
  return { host, log };
}

/** A host with its own player, and other players, all joined. */
export async function table(names: string[], limit = "4") {
  const net = new MemoryNetwork();
  const clock = new FakeClock();
  const { host, log: hostLog } = makeHost(net, clock);
  host.maximumPlayers = limit;
  await host.start();
  const people = names.map((n, i) => makePlayer(net, clock, n, 0x100000 + i));
  for (const [i, p] of people.entries()) {
    await p.player.join("localhost", i > 0);
    await net.settle();
  }
  const begin = async () => {
    host.pressStart();
    await net.settle();
    clock.pass(5000);
    await net.settle();
  };
  /** The real board, which players never get. */
  const board = () => (host as any).game.board as Board;
  return { net, clock, host, hostLog, board, people, players: people.map((p) => p.player), begin };
}
