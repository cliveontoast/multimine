import { Board, GONE, around, at, type Cell } from "./board.ts";
import { Action, DEATH_MATCH, Game, LEFT, MIDDLE, Mode, type Outcome } from "./game.ts";

/** A cell as one player sees it. `mine` and `number` mean something only when it is open. */
export interface SeenCell {
  readonly x: number;
  readonly y: number;
  state: Cell["state"] | "pressed";
  owner: number;
  mine: boolean;
  number: number;
}

/** What travels from the host. A mine is number 9. */
export interface Change {
  player: number;
  state: Cell["state"];
  /** Row by row from the top left, starting at 0. */
  cells: number[];
  numbers: number[];
  totals: [player: number, total: number][];
}
export const MINE = 9;

export const toChange = (o: Outcome): Change => ({
  player: o.player,
  state: o.state,
  cells: o.cells.map((c) => c.index),
  numbers: o.state === "open" ? o.cells.map((c) => (c.mine ? MINE : c.number)) : [],
  totals: o.totals,
});

/**
 * What one player sees. It holds only what the host said, plus the cells this player is
 * holding down, so no two screens can disagree (BUG-3, 4, 14 and 25).
 */
export class View {
  cells: SeenCell[] = [];
  me = 0;
  /** True unless this player is in a game on a server. */
  over = true;
  /** Own total at 0, the others by player number. */
  totals: number[] = [0, 0];
  flagCounter = 0;
  private held: SeenCell[] = [];
  /** The board to play on alone, until a game on a server starts. */
  private practice: Game | null = null;

  constructor(public width: number, public height: number, public playerLimit: number) {
    this.clear(width, height);
  }

  static practice(width: number, height: number, mines: number, seed: () => number): View {
    const view = new View(width, height, 1);
    const board = Board.random(width, height, mines, seed);
    if (board) view.practice = new Game(board, Mode.DeathMatch, DEATH_MATCH, 1);
    return view;
  }

  /** A server's player limit makes a fresh list of scores. */
  setLimit(limit: number): void {
    this.playerLimit = limit;
    this.totals = new Array(limit + 1).fill(0);
  }

  newGame(width: number, height: number): void {
    this.practice = null;
    this.clear(width, height);
    this.totals.fill(0);
  }

  private clear(width: number, height: number): void {
    this.width = width;
    this.height = height;
    this.flagCounter = 0;
    this.held = [];
    this.cells = [];
    for (let y = 0; y < height; y++)
      for (let x = 0; x < width; x++) this.cells.push({ x, y, state: "closed", owner: 0, mine: false, number: 0 });
  }

  at(x: number, y: number): SeenCell | undefined {
    return at(this.cells, this.width, this.height, x, y);
  }
  private around(c: SeenCell): SeenCell[] {
    return around(this.cells, this.width, this.height, c);
  }

  /** Returns true when the click must be sent to the host. */
  mouse(x: number, y: number, action: number, buttons: number): boolean {
    const p = this.at(x, y);
    if (!p || (this.over && !this.practice)) {
      this.hold([]);
      return false;
    }
    let useful = false;
    switch (action) {
      case Action.LeftDown:
        this.hold([p]);
        break;
      case Action.ChordDown:
        this.hold(this.around(p));
        break;
      case Action.Move:
        this.hold(buttons & MIDDLE ? this.around(p) : buttons & LEFT ? [p] : []);
        break;
      case Action.Open:
        this.hold([]);
        useful = p.state === "closed" || (p.state === "flagged" && !this.mine(p));
        break;
      case Action.Chord:
        this.hold([]);
        useful = p.state === "open" && !p.mine;
        break;
      case Action.Flag:
        useful = p.state !== "open" && (p.state !== "flagged" || this.mine(p));
        break;
    }
    if (!useful || !this.practice) return useful;
    const outcome = this.practice.click(0, action, x, y);
    if (outcome) this.show(toChange(outcome));
    return false;
  }

  private hold(cells: SeenCell[]): void {
    for (const c of this.held) if (c.state === "pressed") c.state = "closed";
    this.held = cells.filter((c) => c.state === "closed");
    for (const c of this.held) c.state = "pressed";
  }

  private mine(c: SeenCell): boolean {
    return c.owner === 0 || c.owner === this.me;
  }

  change(change: Change): void {
    this.show(change);
    for (const [n, total] of change.totals) this.setTotal(n, total);
  }

  private show(change: Change): void {
    change.cells.forEach((index, i) => {
      const c = this.cells[index];
      if (!c) return;
      if (c.state === "flagged" && this.mine(c)) this.flagCounter--;
      c.state = change.state;
      c.owner = change.state === "closed" ? 0 : change.player;
      if (c.state === "flagged" && this.mine(c)) this.flagCounter++;
      if (c.state === "open") {
        c.mine = change.numbers[i] === MINE;
        c.number = change.numbers[i] ?? 0;
      }
    });
  }

  setTotal(n: number, value: number): void {
    this.totals[n === this.me ? 0 : n] = value;
  }

  playerLeft(n: number): void {
    for (const c of this.cells) if (c.owner === n) c.owner = GONE;
  }
}
