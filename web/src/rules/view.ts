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
  /** The game is over, and this flag was on a safe cell (NEW-4). */
  wrongFlag?: boolean;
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

/** This player's own copy of the board, to show their clicks at once. */
interface Guess {
  /** In zero trust its board has no mines, and only learns what the host opens. */
  game: Game;
  /** Zero trust: only flags can be shown before the host answers (CLICK-12). */
  onlyFlags: boolean;
  /** What the host has said about each cell. */
  truth: { state: Cell["state"]; owner: number }[];
  /** Own clicks that the host has not answered yet, and the cells they changed here. */
  waiting: { id: number; x: number; y: number; action: number; cells: Cell[] }[];
}

/**
 * What one player sees: what the host said, plus the cells this player is holding down, so
 * no two screens can disagree for long (BUG-3, 4, 14 and 25).
 *
 * The player's unanswered clicks are shown on top: all of them in full trust, where the player
 * also has the board, and only flags in zero trust. Each answer from the host takes those clicks
 * back, applies the answer, and plays what is still unanswered again. So a wrong guess corrects
 * itself, and the host always wins.
 */
export class View {
  cells: SeenCell[] = [];
  me = 0;
  /** True unless this player is in a game on a server. */
  over = true;
  /** Own total at 0, the others by player number. */
  totals: number[] = [0, 0];
  flagCounter = 0;
  private mines = 0;
  private held: SeenCell[] = [];
  /** The board to play on alone, until a game on a server starts. */
  private practice: Game | null = null;
  private guess: Guess | null = null;
  private lastId = 0;

  constructor(public width: number, public height: number, public playerLimit: number) {
    this.clear(width, height);
  }

  static practice(width: number, height: number, mines: number, seed: () => number): View {
    const view = new View(width, height, 1);
    const board = Board.random(width, height, mines, seed);
    if (board) {
      view.mines = mines;
      view.practice = new Game(board, Mode.DeathMatch, DEATH_MATCH, 1);
      view.practice.freeMines.fill(0); // only for games on a server, as in version 29
    }
    return view;
  }

  /** A server's player limit makes a fresh list of scores. */
  setLimit(limit: number): void {
    this.playerLimit = limit;
    this.totals = new Array(limit + 1).fill(0);
  }

  /** Safe cells still to open before the game ends (NEW-9). A flag doesn't make a cell count as open. */
  get cellsLeft(): number {
    let left = this.width * this.height - this.mines;
    for (const c of this.cells) if (c.state === "open" && !c.mine) left--;
    return left;
  }

  /** `board` is null in a zero-trust game. */
  newGame(width: number, height: number, mines: number, board: Board | null): void {
    this.mines = mines;
    this.practice = null;
    const known = board ?? Board.make(width, height, 0, 0)!;
    this.guess = {
      game: new Game(known, Mode.DeathMatch, DEATH_MATCH, this.playerLimit), // only its cells are used
      onlyFlags: board === null,
      truth: known.cells.map(() => ({ state: "closed", owner: 0 })),
      waiting: [],
    };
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

  /** The number of the click when it must be sent to the host, otherwise 0. */
  mouse(x: number, y: number, action: number, buttons: number): number {
    const p = this.at(x, y);
    if (!p || (this.over && !this.practice)) {
      this.hold([]);
      return 0;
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
    if (!useful) return 0;
    if (this.practice) {
      const outcome = this.practice.click(0, action, x, y);
      if (outcome) this.show(toChange(outcome));
      return 0;
    }
    const id = ++this.lastId;
    if (this.guess && (action === Action.Flag || !this.guess.onlyFlags)) {
      const cells = this.guess.game.click(this.me, action, x, y)?.cells ?? [];
      this.guess.waiting.push({ id, x, y, action, cells });
      this.showGuess(cells);
    }
    return id;
  }

  private hold(cells: SeenCell[]): void {
    for (const c of this.held) if (c.state === "pressed") c.state = "closed";
    this.held = cells.filter((c) => c.state === "closed");
    for (const c of this.held) c.state = "pressed";
  }

  private mine(c: SeenCell): boolean {
    return c.owner === 0 || c.owner === this.me;
  }

  /** `answered` is the number of the last own click that the host has dealt with. */
  change(change: Change, answered: number): void {
    if (this.guess) this.correct(this.guess, change, answered);
    else this.show(change);
    for (const [n, total] of change.totals) this.setTotal(n, total);
  }

  private correct(guess: Guess, change: Change, answered: number): void {
    const { game, truth } = guess;
    const { cells } = game.board;
    const touched = new Set(this.takeBack(guess));
    for (const [i, index] of change.cells.entries()) {
      const c = cells[index];
      if (!c) continue;
      if (change.state === "open") {
        c.mine = change.numbers[i] === MINE;
        c.number = change.numbers[i] ?? 0;
      }
      c.state = truth[index]!.state = change.state;
      c.owner = truth[index]!.owner = change.state === "closed" ? 0 : change.player;
      touched.add(c);
    }
    guess.waiting = guess.waiting.filter((w) => w.id > answered);
    for (const w of guess.waiting) {
      w.cells = game.click(this.me, w.action, w.x, w.y)?.cells ?? [];
      for (const c of w.cells) touched.add(c);
    }
    this.showGuess(touched);
  }

  /** Puts the cells of unanswered clicks back to what the host said. */
  private takeBack({ game, truth, waiting }: Guess): Cell[] {
    const cells = waiting.flatMap((w) => w.cells);
    for (const c of cells) ({ state: c.state, owner: c.owner } = truth[c.index]!);
    game.over = false;
    return cells;
  }

  /** The host ended the game. Clicks it didn't answer in time never happened. */
  end(wrongFlags: number[] = []): void {
    this.over = true;
    this.hold([]);
    if (this.guess) this.showGuess(this.takeBack(this.guess));
    this.guess = null;
    for (const index of wrongFlags) if (this.cells[index]?.state === "flagged") this.cells[index].wrongFlag = true;
  }

  private showGuess(cells: Iterable<Cell>): void {
    for (const c of cells) this.put(c.index, c.state, c.owner, c.mine ? MINE : c.number);
  }
  private show(change: Change): void {
    change.cells.forEach((index, i) => this.put(index, change.state, change.state === "closed" ? 0 : change.player, change.numbers[i] ?? 0));
  }
  private put(index: number, state: Cell["state"], owner: number, number: number): void {
    const c = this.cells[index];
    if (!c || (state === "closed" && c.state === "pressed")) return;
    if (c.state === "flagged" && this.mine(c)) this.flagCounter--;
    c.state = state;
    c.owner = owner;
    if (state === "flagged" && this.mine(c)) this.flagCounter++;
    if (state !== "open") return;
    c.mine = number === MINE;
    c.number = number;
  }

  setTotal(n: number, value: number): void {
    this.totals[n === this.me ? 0 : n] = value;
  }

  playerLeft(n: number): void {
    for (const c of [...this.cells, ...(this.guess?.truth ?? [])]) if (c.owner === n) c.owner = GONE;
    this.guess?.game.playerLeft(n);
  }
}
