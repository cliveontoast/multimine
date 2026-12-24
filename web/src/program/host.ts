import { Action, type ScoreSettings } from "../rules/copy.ts";
import { ServerGame } from "../rules/server-game.ts";
import { realClock, type Clock } from "./clock.ts";
import {
  Control, T, cleanName, readToServer,
  type Box, type Boxes, type Identity, type ToPlayer, type ToServer,
} from "./messages.ts";
import { MESSAGES, OLDEST_VERSION, PRESETS, START_DELAY, VERSION } from "./texts.ts";
import type { Connection, Listener, Transport } from "./transport.ts";

export interface HostHooks {
  message(title: string, text: string): void;
  changed(): void;
}

interface Seat extends Identity {
  connection: Connection;
  boardMatches: boolean;
}

const START_BOXES: Boxes = {
  height: "9",
  width: "9",
  mines: "10",
  endPenalty: "40",
  flagPoints: "0",
  wrongFlagPenalty: "30",
  minePenalty: "20",
  multiplier: "1",
};

/** The server half of the host's program (spec-program sections 4 to 7). */
export class Host {
  /** What is typed before the server starts. */
  name = "A nameless server";
  port = "14988";
  maximumPlayers = "4";

  preset = 0;
  mode = 0;
  boxes: Boxes = { ...START_BOXES };
  scoresLocked = true;

  private listener: Listener | null = null;
  private starting = false;
  private serverNumber = 0;
  private limit = 0;
  private seats = new Map<number, Seat>();
  private waiting = new Set<Connection>();
  private game = new ServerGame(1);
  private cancelStart: (() => void) | null = null;

  constructor(private transport: Transport, private hooks: HostHooks, private clock: Clock = realClock) {}

  get running(): boolean {
    return this.listener !== null;
  }
  /** During the 5 second wait and the game. */
  get settingsLocked(): boolean {
    return !this.running || this.cancelStart !== null || !this.game.over;
  }
  get startLabel(): string {
    return this.cancelStart !== null || !this.game.over ? "Stop game" : "Start game";
  }
  get players(): number[] {
    return [...this.seats.keys()].sort((a, b) => a - b);
  }

  // Server -------------------------------------------------------------------------------

  async start(): Promise<boolean> {
    if (this.running || this.starting) return false;
    const limit = number(this.maximumPlayers);
    const port = number(this.port);
    // An empty limit is refused. So is 0, which crashed v27 (BUG-23).
    const bad = limit < 1 ? MESSAGES.badLimit : port >= 65536 ? MESSAGES.badPort : null;
    if (bad) {
      this.hooks.message(...bad);
      this.hooks.message(...MESSAGES.failedChecks);
      return false;
    }
    this.starting = true;
    try {
      this.listener = await this.transport.listen(port, (c) => this.connected(c));
    } catch {
      this.hooks.message(...MESSAGES.failedListen);
      return false;
    } finally {
      this.starting = false;
    }
    this.name = cleanName(this.name);
    this.serverNumber = this.clock.ticks();
    this.limit = limit;
    this.game = new ServerGame(limit);
    this.preset = 0;
    this.mode = 0;
    this.boxes = { ...START_BOXES };
    this.scoresLocked = false;
    this.hooks.changed();
    return true;
  }

  stop(): void {
    if (!this.running) return;
    this.cancelStart?.(); // v27 left the timer running and crashed (BUG-18)
    this.cancelStart = null;
    if (!this.game.over) this.endGame();
    this.listener!.close();
    this.listener = null;
    for (const c of this.waiting) c.close();
    this.waiting.clear();
    for (const s of this.seats.values()) s.connection.close();
    this.seats.clear();
    this.scoresLocked = true;
    this.hooks.changed();
  }

  // Settings -----------------------------------------------------------------------------

  pickPreset(preset: number): void {
    const size = PRESETS[preset];
    if (this.settingsLocked || !size) return;
    this.preset = preset;
    this.tellSetting(Control.preset, preset);
    this.setBox("width", String(size.width));
    this.setBox("height", String(size.height));
    this.setBox("mines", String(size.mines));
  }

  pickMode(mode: number): void {
    if (this.settingsLocked) return;
    this.mode = mode;
    this.scoresLocked = mode === 0;
    this.tellSetting(Control.mode, mode);
    this.hooks.changed();
  }

  setBox(box: Box, text: string): void {
    if (this.settingsLocked) return;
    text = (box === "multiplier" ? text : text.replace(/\D/g, "")).slice(0, 3);
    if (this.boxes[box] === text) return;
    this.boxes[box] = text;
    // v27 sent the multiplier as a number where players expect text (BUG-12, BUG-21).
    if (text !== "") this.tellSetting(Control[box], box === "multiplier" ? text : number(text));
    this.hooks.changed();
  }

  private tellSetting(control: number, value: number | string): void {
    for (const n of this.players) if (n !== 1) this.tell(n, { type: 24, control, value });
  }

  // Games --------------------------------------------------------------------------------

  /** The "Start game" / "Stop game" button. */
  pressStart(): void {
    if (!this.running) return;
    // `over` is still yes during the wait, so the button then starts another game (BUG-10).
    if (this.game.over) this.startGame();
    else this.endGame();
  }

  private startGame(): void {
    const box = (b: Box) => number(this.boxes[b]);
    const scores: ScoreSettings = {
      flagPoints: box("flagPoints"),
      minePenalty: box("minePenalty"),
      wrongFlagPenalty: box("wrongFlagPenalty"),
      endPenalty: box("endPenalty"),
      multiplier: parseFloat(this.boxes.multiplier) || 0,
    };
    const seed = this.clock.ticks();
    const [width, height, mines] = [box("width"), box("height"), box("mines")];
    if (!this.game.prepare(width, height, mines, seed, this.mode, scores)) {
      this.hooks.message(...MESSAGES.badBoard);
      return;
    }
    for (const s of this.seats.values()) s.boardMatches = false;
    this.cancelStart?.();
    this.cancelStart = this.clock.after(START_DELAY, () => this.beginGame());
    this.tellAll({ type: 13, seed, height, width, mines, mode: this.mode });
    this.hooks.changed();
  }

  private beginGame(): void {
    this.cancelStart = null;
    for (const n of this.players) {
      const seat = this.seats.get(n)!;
      if (seat.boardMatches) continue;
      seat.connection.close();
      this.lost(n);
    }
    this.game.begin();
    this.tellAll({ type: 14 });
    this.hooks.changed();
  }

  /** The host's button. No end penalties are taken (END-4). */
  private endGame(): void {
    this.game.stop();
    this.tellAll({ type: 15 });
    this.gameEnded();
  }

  private gameEnded(): void {
    this.scoresLocked = false; // whatever the mode (NET-9)
    this.hooks.changed();
  }

  // Connections --------------------------------------------------------------------------

  private connected(c: Connection): void {
    if (this.waiting.size >= this.limit) {
      c.send({ type: 0, reason: 0, extra: this.seats.size } satisfies ToPlayer);
      c.close();
      return;
    }
    this.waiting.add(c);
    let player = 0;
    c.start({
      message: (raw) => {
        const m = readToServer(raw);
        if (!m) {
          // One bad message stopped the whole server in v27 (BUG-17). Here it ends one connection.
          c.close();
          if (player) this.lost(player);
          else this.waiting.delete(c);
        } else if (player) this.fromPlayer(player, m);
        else if (m.type === T.Reply) player = this.welcome(c, m);
      },
      closed: () => {
        if (player) this.lost(player);
        else this.waiting.delete(c);
      },
    });
    c.send({ type: 1, serverNumber: this.serverNumber, playerLimit: this.limit } satisfies ToPlayer);
  }

  /** Answers message 2. Returns the player number, or 0 when turned away. */
  private welcome(c: Connection, m: Extract<ToServer, { type: 2 }>): number {
    const turnAway = (reply: ToPlayer) => {
      c.send(reply);
      c.close();
      return 0;
    };
    this.waiting.delete(c);
    if (m.serverNumber !== this.serverNumber) return turnAway({ type: 0, reason: 2, extra: m.serverNumber });
    if (m.version < OLDEST_VERSION) return turnAway({ type: 0, reason: 1, extra: VERSION });
    let n = 1;
    while (this.seats.has(n)) n++;
    if (n > this.limit) return turnAway({ type: 3 });

    const { colour, name } = m;
    this.seats.set(n, { colour, name, connection: c, boardMatches: false });
    this.game.totals[n] = 0; // a returning player starts at 0 (NET-15)
    this.tell(n, { type: 4, colour, name, player: n });
    this.tellAll({ type: 5, colour, name, player: n });
    for (const other of this.players)
      if (other !== n) {
        const s = this.seats.get(other)!;
        this.tell(n, { type: 6, colour: s.colour, name: s.name, player: other });
      }
    this.hooks.changed();
    return n;
  }

  private fromPlayer(n: number, m: ToServer): void {
    const seat = this.seats.get(n);
    if (!seat) return;
    switch (m.type) {
      case T.ChangeName:
        seat.name = m.name;
        this.tellAll({ type: 9, player: n, name: m.name });
        break;
      case T.ChangeColour:
        seat.colour = m.colour;
        this.tellAll({ type: 10, player: n, colour: m.colour });
        break;
      case T.Click:
        this.clicked(n, m);
        break;
      case T.Checksum:
        if (this.cancelStart === null) break;
        seat.boardMatches = m.checksum === this.game.copy!.board.checksum;
        this.tell(n, { type: 20, accepted: seat.boardMatches });
        break;
      case T.Chat:
        this.tellAll({ type: 22, player: n, text: m.text });
        break;
      case T.AskDetails:
        this.tell(n, {
          type: 26,
          serverName: this.name,
          port: number(this.port),
          preset: this.preset,
          mode: this.mode,
          boxes: { ...this.boxes },
          noGameOn: this.game.over,
        });
        break;
    }
  }

  private clicked(n: number, m: Extract<ToServer, { type: 11 }>): void {
    // Any other action could be used to cheat (BUG-9).
    if (m.action !== Action.Open && m.action !== Action.Chord && m.action !== Action.Flag) return;
    for (const news of this.game.click(n, m.action, m.x, m.y, this.players)) {
      if (news.kind === "click") this.tellAll({ type: 12, action: news.action, x: news.x, y: news.y, sheet: news.sheet });
      else if (news.kind === "end") {
        this.tellAll({ type: 15 });
        this.gameEnded();
      } else this.tellAll({ type: 16, player: news.player, total: news.total });
    }
  }

  private lost(n: number): void {
    if (!this.seats.delete(n)) return;
    this.game.playerLeft(n);
    this.tellAll({ type: 18, player: n });
    this.hooks.changed();
  }

  private tell(n: number, m: ToPlayer): void {
    this.seats.get(n)?.connection.send(m);
  }
  private tellAll(m: ToPlayer): void {
    for (const n of this.players) this.tell(n, m);
  }
}

/** Digits only; an empty box counts as 0. */
const number = (text: string) => parseInt(text, 10) || 0;

