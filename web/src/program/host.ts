import { Board, randomSeed, secretNumber } from "../rules/board.ts";
import { Action, Game, type Result, type ScoreSettings } from "../rules/game.ts";
import { toChange, type Change } from "../rules/view.ts";
import { realClock, type Clock } from "./clock.ts";
import {
  Control, T, cleanName, readToServer,
  type Box, type Boxes, type Identity, type ToPlayer, type ToServer,
} from "./messages.ts";
import { JOIN_VERSION, MESSAGES, PRESETS, START_DELAY, TRUSTS, Trust, freeMine } from "./texts.ts";
import { PortTaken, type Connection, type Listener, type Transport } from "./transport.ts";

export interface HostHooks {
  message(title: string, text: string): void;
  changed(): void;
}

interface Seat extends Identity {
  connection: Connection;
  /** False for someone who joined during the game: they wait for the next one (BUG-5). */
  playing: boolean;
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

/** How many ports to try when others are hosting too. */
const PORTS = 100;

/** The server half of the host's program (spec-program sections 4 to 7). */
export class Host {
  /** What is typed before the server starts. */
  name = "A nameless server";
  port = "14988";
  maximumPlayers = "4";

  preset = 0;
  mode = 0;
  trust: number = Trust.Zero;
  boxes: Boxes = { ...START_BOXES };
  scoresLocked = true;

  private listener: Listener | null = null;
  /** What the list of open games was last told. */
  private described = "";
  private starting = false;
  private serverNumber = 0;
  private limit = 0;
  private seats = new Map<number, Seat>();
  private waiting = new Set<Connection>();
  /** The last game, or the one about to start. */
  private game: Game | null = null;
  private gameOn = false;
  /** Whether players get the board of this game. */
  private boardShared = false;
  private cancelStart: (() => void) | null = null;

  constructor(
    private transport: Transport,
    private hooks: HostHooks,
    private clock: Clock = realClock,
    private seed = randomSeed,
    private secret = secretNumber,
  ) {}

  get running(): boolean {
    return this.listener !== null;
  }
  /** During the 5 second wait and the game. */
  get settingsLocked(): boolean {
    return !this.running || this.cancelStart !== null || this.gameOn;
  }
  get startLabel(): string {
    return this.cancelStart !== null || this.gameOn ? "Stop game" : "Start game";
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
      this.listener = await this.listen(port);
    } catch {
      this.hooks.message(...MESSAGES.failedListen);
      return false;
    } finally {
      this.starting = false;
    }
    this.name = cleanName(this.name);
    this.serverNumber = this.clock.ticks();
    this.limit = limit;
    this.game = null;
    this.preset = 0;
    this.mode = 0;
    this.trust = Trust.Zero;
    this.boxes = { ...START_BOXES };
    this.scoresLocked = false;
    this.changed();
    return true;
  }

  /** Takes the next free port when somebody else is hosting on this one. */
  private async listen(first: number): Promise<Listener> {
    for (let port = first; ; port++) {
      try {
        const listener = await this.transport.listen(port, (c) => this.connected(c));
        this.port = String(port);
        return listener;
      } catch (e) {
        if (!(e instanceof PortTaken) || port + 1 >= Math.min(65536, first + PORTS)) throw e;
      }
    }
  }

  private changed(): void {
    const info = { name: this.name, players: this.seats.size, limit: this.limit, playing: this.cancelStart !== null || this.gameOn };
    const text = JSON.stringify(info);
    if (this.listener && text !== this.described) this.listener.describe(info);
    this.described = this.listener ? text : "";
    this.hooks.changed();
  }

  stop(): void {
    if (!this.running) return;
    if (this.settingsLocked) this.gameEnded(null); // the timer too, which crashed v27 (BUG-18)
    this.listener!.close();
    this.listener = null;
    for (const c of this.waiting) c.close();
    this.waiting.clear();
    for (const s of this.seats.values()) s.connection.close();
    this.seats.clear();
    this.scoresLocked = true;
    this.changed();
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
    this.changed();
  }

  pickTrust(trust: number): void {
    if (this.settingsLocked || !TRUSTS[trust]) return;
    this.trust = trust;
    this.tellSetting(Control.trust, trust);
    this.changed();
  }

  setBox(box: Box, text: string): void {
    if (this.settingsLocked) return;
    text = (box === "multiplier" ? text : text.replace(/\D/g, "")).slice(0, 3);
    if (this.boxes[box] === text) return;
    this.boxes[box] = text;
    // v27 sent the multiplier as a number where players expect text (BUG-12, BUG-21).
    if (text !== "") this.tellSetting(Control[box], box === "multiplier" ? text : number(text));
    this.changed();
  }

  private tellSetting(control: number, value: number | string): void {
    for (const n of this.players) if (n !== 1) this.tell(n, { type: 24, control, value });
  }

  // Games --------------------------------------------------------------------------------

  /** The "Start game" / "Stop game" button. */
  pressStart(): void {
    if (!this.running) return;
    if (this.settingsLocked) this.finishGame();
    else this.startGame();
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
    const size = [box("width"), box("height"), box("mines")] as const;
    const board = this.trust === Trust.Full ? Board.random(...size, this.seed) : Board.secret(...size, this.secret);
    if (!board) {
      this.hooks.message(...MESSAGES.badBoard);
      return;
    }
    this.game = new Game(board, this.mode, scores, this.limit);
    this.boardShared = this.trust === Trust.Full;
    this.cancelStart = this.clock.after(START_DELAY, () => this.beginGame());
    for (const n of this.players) this.getReady(n);
    this.changed();
  }

  private getReady(n: number): void {
    const { width, height, mines, seed } = this.game!.board;
    this.tell(n, { type: 13, width, height, mines, seed: this.boardShared ? seed : null });
  }

  private beginGame(): void {
    this.cancelStart = null;
    this.gameOn = true;
    for (const s of this.seats.values()) s.playing = true;
    this.tellAll({ type: 14 });
    this.changed();
  }

  /** After the last safe cell, or by the host's button (NEW-6). In the wait nothing is scored (BUG-10). */
  private finishGame(): void {
    const players = this.players.filter((n) => this.seats.get(n)!.playing);
    this.gameEnded(this.gameOn ? this.game!.end(players) : null);
  }

  private gameEnded(result: Result | null): void {
    this.cancelStart?.();
    this.cancelStart = null;
    this.gameOn = false;
    const { totals, winners } = result ?? { totals: [], winners: [] };
    // Someone waiting for the next game doesn't have the board.
    for (const [n, seat] of this.seats)
      this.tell(n, { type: 15, wrongFlags: seat.playing && result ? result.wrongFlags.map((c) => c.index) : [], totals, winners });
    for (const s of this.seats.values()) s.playing = false;
    this.scoresLocked = false; // whatever the mode (NET-9)
    this.changed();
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
    if (m.version < JOIN_VERSION) return turnAway({ type: 0, reason: 1, extra: JOIN_VERSION });
    let n = 1;
    while (this.seats.has(n)) n++;
    if (n > this.limit) return turnAway({ type: 3 });

    const { colour, name } = m;
    this.seats.set(n, { colour, name, connection: c, playing: false });
    if (this.game) this.game.totals[n] = 0; // a returning player starts at 0 (NET-15)
    this.tell(n, { type: 4, colour, name, player: n });
    this.tellAll({ type: 5, colour, name, player: n });
    for (const other of this.players)
      if (other !== n) {
        const s = this.seats.get(other)!;
        this.tell(n, { type: 6, colour: s.colour, name: s.name, player: other });
      }
    if (this.cancelStart !== null) this.getReady(n); // in time for this game
    else if (this.gameOn) this.tell(n, { type: 12, answered: 0, ...onlyTotals(this.players.map((p) => [p, this.game!.totals[p]!])) });
    this.changed();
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
          trust: this.trust,
          boxes: { ...this.boxes },
          noGameOn: !this.gameOn || seat.playing,
        });
        break;
    }
  }

  private clicked(n: number, m: Extract<ToServer, { type: 11 }>): void {
    // Any other action could be used to cheat (BUG-9).
    if (m.action !== Action.Open && m.action !== Action.Chord && m.action !== Action.Flag) return;
    if (!this.gameOn || !this.seats.get(n)!.playing) return;
    const outcome = this.game!.click(n, m.action, m.x, m.y);
    if (!outcome) return this.tell(n, { type: 12, answered: m.id, ...onlyTotals([]) });
    const change = toChange(outcome);
    // Someone waiting for the next game sees the scores, but not a board they don't have.
    for (const [player, seat] of this.seats)
      this.tell(player, { type: 12, answered: player === n ? m.id : 0, ...(seat.playing ? change : onlyTotals(change.totals)) });
    if (outcome.freeMinesLeft !== undefined) this.tell(n, { type: 22, player: 0, text: freeMine(outcome.freeMinesLeft) });
    if (this.game!.over) this.finishGame();
  }

  private lost(n: number): void {
    if (!this.seats.delete(n)) return;
    this.game?.playerLeft(n);
    this.tellAll({ type: 18, player: n });
    this.changed();
  }

  private tell(n: number, m: ToPlayer): void {
    this.seats.get(n)?.connection.send(m);
  }
  private tellAll(m: ToPlayer): void {
    for (const n of this.players) this.tell(n, m);
  }
}

const onlyTotals = (totals: Change["totals"]): Change => ({ player: 1, state: "closed", cells: [], numbers: [], totals });

/** Digits only; an empty box counts as 0. */
const number = (text: string) => parseInt(text, 10) || 0;

