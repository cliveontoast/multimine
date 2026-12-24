import { Board } from "../rules/board.ts";
import { ClientGame } from "../rules/client-game.ts";
import { realClock, type Clock } from "./clock.ts";
import type { Files } from "./files.ts";
import {
  BOXES, Control, T, cleanChat, cleanName, readToPlayer,
  type Box, type Details, type Identity, type ToPlayer, type ToServer,
} from "./messages.ts";
import { DEFAULT_PORT, MESSAGES, PRESETS, SCORING_TEXT, VERSION, beforeConnecting, networkError, refusal } from "./texts.ts";
import type { Connection, Transport } from "./transport.ts";

export interface PlayerHooks {
  /** Shows a message box. The answer resolves when it is closed. */
  message(title: string, text: string): void | Promise<void>;
  changed(): void;
  /** The server took us: open the chat window and close the join window. */
  accepted(): void;
  /** The board was accepted: "Get ready". */
  getReady(): void;
  /** Clicks now count. */
  play(): void;
  end(): void;
  /** Not in a server any more. */
  left(): void;
  /** Somebody else left while no game was on. */
  otherLeft(): void;
}

/** One person's program without the windows (spec-program sections 3 and 5 to 7). */
export class Player {
  me: Identity;
  game: ClientGame;
  /** Other players in the order they arrived. */
  readonly others = new Map<number, Identity>();
  details: Details | null = null;
  history = "";
  gameOn = false;
  /** True from the start of a connection attempt until it fails. */
  connecting = false;

  private connection: Connection | null = null;
  private place: string | null = null;
  private timerBase = 0;
  private timerFrom: number | null = null;

  constructor(
    private transport: Transport,
    private files: Files,
    private hooks: PlayerHooks,
    private clock: Clock = realClock,
  ) {
    let board: Board | null = null;
    for (let seed = clock.ticks(); !board; seed++) board = Board.make(10, 10, 20, seed);
    this.game = new ClientGame(board, 0, 0, 1);
    this.me = files.readPlayer(clock.ticks()); // a random name is not saved until it is changed
  }

  get joined(): boolean {
    return this.game.me !== 0;
  }
  get seconds(): number {
    if (this.timerFrom === null) return this.timerBase;
    return this.timerBase + Math.floor(((this.clock.ticks() - this.timerFrom) >>> 0) / 1000);
  }
  /** Who owns a cell on this screen: the colour, or null for grey. */
  colourOf(owner: number): number | null {
    if (owner === 0 || owner === this.game.me) return this.me.colour;
    return this.others.get(owner)?.colour ?? null;
  }

  // Own settings -------------------------------------------------------------------------

  /** False when the name is empty. */
  changeSettings(name: string, colour: number): boolean {
    name = cleanName(name);
    if (name === "") {
      void this.hooks.message(...MESSAGES.emptyName);
      return false;
    }
    let different = false;
    if (colour !== this.me.colour && (!this.joined || this.game.over)) {
      this.me.colour = colour;
      this.send({ type: 8, colour });
      different = true;
    }
    if (name !== this.me.name) {
      this.me.name = name;
      this.send({ type: 7, name });
      different = true;
    }
    if (different) {
      this.savePlayer();
      this.hooks.changed();
    }
    return true;
  }
  private savePlayer(): void {
    if (!this.files.writePlayer(this.me)) void this.hooks.message(...MESSAGES.playerFile);
  }

  // Joining and leaving ------------------------------------------------------------------

  /** Joins `name` or `name:port`. `remember` is false for the host joining itself. */
  async join(place: string, remember = true): Promise<boolean> {
    if (this.connection || this.connecting) return false;
    place = place.slice(0, 100);
    const colon = place.indexOf(":");
    const host = colon < 0 ? place : place.slice(0, colon);
    const port = colon < 0 ? DEFAULT_PORT : parseInt(place.slice(colon + 1, colon + 6), 10) || 0;
    this.connecting = true;
    this.hooks.changed();
    try {
      await this.hooks.message(...beforeConnecting(place)); // NET-13
      this.connection = await this.transport.connect(host, port);
    } catch (e) {
      void this.hooks.message(...networkError((e as Error).message));
      return false;
    } finally {
      this.connecting = false;
      this.hooks.changed();
    }
    this.place = remember ? place : null;
    const connection = this.connection;
    connection.start({
      message: (raw) => {
        if (this.connection !== connection) return;
        const m = readToPlayer(raw, this.game.playerLimit);
        if (m) this.receive(m);
      },
      closed: (how) => {
        if (this.connection !== connection) return;
        this.disconnected();
        void this.hooks.message(...(how === "closed" ? MESSAGES.serverClosed : MESSAGES.serverBroke));
      },
    });
    return true;
  }

  leave(): void {
    if (!this.connection) return;
    this.connection.close();
    this.disconnected();
  }

  private disconnected(): void {
    const joined = this.joined;
    const playing = joined && !this.game.over;
    this.connection = null;
    if (!joined) {
      this.hooks.changed();
      return;
    }
    const { width, height, mineCells } = this.game.board;
    let board: Board | null = null;
    for (let i = 0; i < 100 && !board; i++) board = Board.make(width, height, mineCells.length, this.clock.ticks() + i);
    this.game = new ClientGame(board ?? Board.make(width, height, 0, 0)!, 0, 0, 1);
    this.game.over = true; // the new board does not respond (BUG-15)
    this.others.clear();
    this.details = null;
    this.gameOn = false;
    this.timerBase = 0;
    this.timerFrom = null;
    this.write("System: Left server");
    if (playing) this.hooks.end();
    this.hooks.left();
    this.hooks.changed();
  }

  private send(m: ToServer): void {
    if (this.joined || m.type === T.Reply) this.connection?.send(m);
  }

  // Playing ------------------------------------------------------------------------------

  mouse(x: number, y: number, action: number, buttons: number): void {
    if (this.game.localClick(x, y, action, buttons)) this.send({ type: 11, action, x, y });
  }

  chat(text: string): void {
    if (text !== "") this.send({ type: 21, text: cleanChat(text) });
  }
  private write(text: string): void {
    this.history += `\n${text}`;
  }
  private nameOf(n: number): string {
    if (n === 0) return "System";
    return n === this.game.me ? this.me.name : (this.others.get(n)?.name ?? "");
  }

  private stopTimer(): void {
    this.timerBase = this.seconds;
    this.timerFrom = null;
  }

  private receive(m: ToPlayer): void {
    const { game } = this;
    switch (m.type) {
      case T.Request:
        if (this.joined) return;
        game.setLimit(m.playerLimit);
        this.others.clear();
        this.connection!.send({ type: 2, ...this.me, serverNumber: m.serverNumber, version: VERSION } satisfies ToServer);
        break;
      case T.Refused:
        this.turnedAway(...refusal(m.reason, m.extra));
        break;
      case T.Full:
        // v27 said nothing and left the Join button dead (BUG-6, BUG-20).
        this.turnedAway(...refusal(0, game.playerLimit));
        break;
      case T.Accepted:
        if (this.joined || m.colour !== this.me.colour || m.name !== this.me.name) return;
        game.copy.me = m.player;
        if (this.place !== null && !this.files.rememberPlace(this.place)) void this.hooks.message(...MESSAGES.serversFile);
        this.hooks.accepted();
        this.send({ type: 25 });
        this.write(SCORING_TEXT);
        break;
      case T.NewPlayer:
      case T.AnotherPlayer:
        if (m.player === game.me) return;
        this.others.set(m.player, { name: m.name, colour: m.colour });
        game.setTotal(m.player, 0);
        break;
      case T.Details:
        this.details = m;
        game.over = m.noGameOn;
        if (!m.noGameOn) {
          this.gameOn = true;
          void this.hooks.message(...MESSAGES.gameInProgress);
        }
        break;
      case T.Setting:
        this.setting(m.control, m.value);
        break;
      case T.Name: {
        const other = this.others.get(m.player);
        if (other) other.name = m.name;
        break;
      }
      case T.Colour: {
        const other = this.others.get(m.player);
        if (other) other.colour = m.colour;
        break;
      }
      case T.Left:
        game.playerLeft(m.player);
        this.others.delete(m.player);
        if (game.over) this.hooks.otherLeft();
        break;
      case T.NewGame: {
        const board = Board.make(m.width, m.height, m.mines, m.seed);
        if (!board) return;
        game.newGame(board, m.mode);
        if (m.mode === 0) {
          // The other modes carry on from the last game (BUG-7).
          game.flagCounter = 0;
          this.timerBase = 0;
          this.timerFrom = null;
        }
        this.send({ type: 19, checksum: board.checksum });
        break;
      }
      case T.ChecksumReply:
        if (m.accepted) this.hooks.getReady();
        else void this.hooks.message(...MESSAGES.checksumRefused);
        break;
      case T.ClicksCount:
        game.over = false;
        this.gameOn = true;
        this.timerFrom = this.clock.ticks();
        this.hooks.play();
        break;
      case T.End:
        game.over = true;
        this.gameOn = false;
        this.stopTimer();
        this.hooks.end();
        break;
      case T.Clicked:
        game.remoteClick(m.action, m.x, m.y, m.sheet);
        break;
      case T.Score:
        game.setTotal(m.player, m.total);
        break;
      case T.Chatted:
        this.write(`${this.nameOf(m.player)}: ${m.text}`);
        break;
    }
    this.hooks.changed();
  }

  private turnedAway(title: string, text: string): void {
    if (this.joined) return;
    this.connection?.close();
    this.connection = null;
    void this.hooks.message(title, text);
  }

  private setting(control: number, value: number | string): void {
    const d = this.details;
    if (!d) return;
    if (control === Control.preset) {
      const size = PRESETS[Number(value)];
      if (!size) return;
      d.preset = Number(value);
      d.boxes.width = String(size.width);
      d.boxes.height = String(size.height);
      d.boxes.mines = String(size.mines);
    } else if (control === Control.mode) {
      d.mode = Number(value);
    } else {
      const box = BOXES.find((b: Box) => Control[b] === control);
      if (box) d.boxes[box] = String(value).slice(0, 3);
    }
  }
}
