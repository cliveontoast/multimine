import { GONE, type Board, type Cell } from "./board.ts";

export const Mode = { DeathMatch: 0, Tournament: 1, ThreeBV: 2 } as const;
export const Action = {
  Move: 0,
  LeftDown: 1,
  Open: 2,
  ChordDown: 3,
  Chord: 4,
  Flag: 5,
  RightUp: 6,
} as const;
export const LEFT = 1;
export const MIDDLE = 2;

export interface ScoreSettings {
  flagPoints: number;
  minePenalty: number;
  wrongFlagPenalty: number;
  endPenalty: number;
  multiplier: number;
}
/** Death match always uses these. */
export const DEATH_MATCH: ScoreSettings = {
  flagPoints: 5,
  minePenalty: 20,
  wrongFlagPenalty: 30,
  endPenalty: 40,
  multiplier: 1,
};

/** What one click changed. */
export interface Outcome {
  player: number;
  /** What the cells became. */
  state: Cell["state"];
  cells: Cell[];
  /** New totals of the players whose score may have changed. */
  totals: [player: number, total: number][];
}

/**
 * The real game. Only the host has one, and its answer is final. The rules are those of
 * spec-rules sections 5 to 8, with v27's scoring bugs fixed and Clive's own changes (NEW-1).
 */
export class Game {
  over = false;
  /** By player number. Everyone starts at 0, the last player too (BUG-2). */
  readonly totals: number[];
  private readonly scores: ScoreSettings;

  constructor(readonly board: Board, readonly mode: number, scores: ScoreSettings, playerLimit: number) {
    this.scores = mode === Mode.DeathMatch ? DEATH_MATCH : scores;
    this.totals = new Array(playerLimit + 1).fill(0);
  }

  /** Null when the click does nothing. */
  click(who: number, action: number, x: number, y: number): Outcome | null {
    const p = this.board.at(x, y);
    if (this.over || !p) return null;
    const outcome =
      action === Action.Open ? this.open(p, who) : action === Action.Chord ? this.chord(p, who) : action === Action.Flag ? this.flag(p, who) : null;
    if (outcome && this.board.cleared) this.finish(outcome);
    return outcome;
  }

  /** Cells of a player who left belong to nobody. */
  playerLeft(n: number): void {
    for (const c of this.board.cells) if (c.owner === n) c.owner = GONE;
  }

  private flag(p: Cell, who: number): Outcome | null {
    if (p.state === "open" || (p.state === "flagged" && p.owner !== who)) return null;
    const placed = p.state === "closed";
    p.state = placed ? "flagged" : "closed";
    p.owner = placed ? who : 0;
    this.totals[who]! += placed ? this.scores.flagPoints : -this.scores.flagPoints;
    return { player: who, state: p.state, cells: [p], totals: [[who, this.totals[who]!]] };
  }

  private open(p: Cell, who: number): Outcome | null {
    if (p.state === "open" || (p.state === "flagged" && p.owner === who)) return null;
    const opening = new Opening(this.board, this.mode, this.scores, who);
    opening.clicked(p);
    return this.opened(opening, who);
  }

  private chord(p: Cell, who: number): Outcome | null {
    if (p.state !== "open" || p.mine) return null;
    const known = this.board.around(p).filter((c) => c.state === "flagged" || (c.state === "open" && c.mine)).length;
    if (known !== p.number) return null;
    const opening = new Opening(this.board, this.mode, this.scores, who);
    opening.around(p, false);
    return opening.cells.length > 0 ? this.opened(opening, who) : null;
  }

  private opened(opening: Opening, who: number): Outcome {
    this.totals[who]! += opening.points;
    // Always charged, on an empty cell too (BUG-1). Nobody pays for a player who left (BUG-13).
    const flaggers = opening.wrongFlags.filter((n) => n !== GONE);
    for (const n of flaggers) this.totals[n]! -= this.scores.wrongFlagPenalty;
    const totals = [...new Set([who, ...flaggers])].map((n): [number, number] => [n, this.totals[n]!]);
    return { player: who, state: "open", cells: opening.cells, totals };
  }

  /** The end penalties, added to the totals of the last click. */
  private finish(outcome: Outcome): void {
    this.over = true;
    const totals = new Map(outcome.totals);
    for (const c of this.board.cells)
      if (c.state === "flagged" && !c.mine && c.owner !== GONE) {
        this.totals[c.owner]! -= this.scores.endPenalty;
        totals.set(c.owner, this.totals[c.owner]!);
      }
    outcome.totals = [...totals];
  }
}

/** The cells that one click opens, and what they pay. */
class Opening {
  readonly cells: Cell[] = [];
  /** Owners of the wrong flags that were opened, once for each flag. */
  readonly wrongFlags: number[] = [];
  points = 0;

  constructor(private board: Board, private mode: number, private scores: ScoreSettings, private who: number) {}

  clicked(p: Cell): void {
    this.open(p);
    if (p.number === 0) this.around(p, true);
    this.pay(p);
  }

  /**
   * Opens what is around `c`, and spreads. A list instead of recursion, so that a huge empty
   * board can't run out of stack (BUG-27). An empty cell is paid after everything it opened.
   *
   * Spreading from an empty cell opens other players' flags too, scored as if each had been
   * clicked (NEW-1). A chord itself (`spreading` = no) leaves every flag beside it alone.
   */
  around(c: Cell, spreading: boolean): void {
    interface Entry {
      cell: Cell;
      cells: Cell[];
      next: number;
      spreading: boolean;
      /** Whether cells opened from here are next to the clicked cell. Only those pay. */
      direct: boolean;
      /** For a cell that was itself reached by spreading: its own `direct`. */
      own: boolean;
    }
    const waiting: Entry[] = [{ cell: c, cells: this.board.around(c), next: 0, spreading, direct: true, own: false }];
    while (waiting.length > 0) {
      const e = waiting[waiting.length - 1]!;
      if (e.next === e.cells.length) {
        waiting.pop();
        if (e.own) this.pay(e.cell);
        continue;
      }
      const d = e.cells[e.next++]!;
      const flag = d.state === "flagged" && d.owner !== this.who;
      if (d.state !== "closed" && !(flag && e.spreading)) continue;
      this.open(d);
      const own = e.direct || flag;
      if (d.number === 0) waiting.push({ cell: d, cells: this.board.around(d), next: 0, spreading: true, direct: false, own });
      else if (own) this.pay(d);
    }
  }

  private open(c: Cell): void {
    if (c.state === "flagged" && !c.mine) this.wrongFlags.push(c.owner);
    c.state = "open";
    c.owner = this.who;
    this.cells.push(c);
    // An empty area is paid as it is reached, before its edge can use up another area (BUG-24).
    if (this.mode === Mode.ThreeBV && c.number === 0) this.payOnce(c);
  }

  private pay(c: Cell): void {
    if (c.mine) this.points -= this.scores.minePenalty;
    else if (this.mode === Mode.DeathMatch) this.points += c.number;
    else if (this.mode === Mode.Tournament) this.points = Math.trunc(this.points + c.number * this.scores.multiplier);
    else this.payOnce(c);
  }

  /** 3BV: one payment for an area, or for a number, which uses up the areas it touches. */
  private payOnce(c: Cell): void {
    if (!c.payable) return;
    this.points += Math.trunc(this.scores.multiplier);
    c.payable = false;
    const waiting = this.board.around(c).filter((d) => d.number === 0 && d.payable);
    if (c.number === 0) waiting.push(c);
    for (const d of waiting) d.payable = false;
    while (waiting.length > 0)
      for (const e of this.board.around(waiting.pop()!)) {
        if (e.number === 0 && e.payable) waiting.push(e);
        e.payable = false;
      }
  }
}
