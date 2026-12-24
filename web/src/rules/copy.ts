import { Board, GONE, type Cell } from "./board.ts";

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

export const DEFAULT_SCORES: ScoreSettings = {
  flagPoints: 0,
  minePenalty: 20,
  wrongFlagPenalty: 30,
  endPenalty: 40,
  multiplier: 1,
};

/** What one click earned or cost. */
export interface Sheet {
  clicker: number;
  clickerPoints: number;
  flagger: number;
  flaggerPoints: number;
}

export const emptySheet = (clicker = 0): Sheet => ({ clicker, clickerPoints: 0, flagger: 0, flaggerPoints: 0 });

export type Result = "nothing" | "opened" | "chorded" | "flagged";

/** One copy of the game: the server has one and so has each client (spec-rules sections 5 to 7). */
export class GameCopy {
  over = false;
  last: Cell | null = null;

  constructor(
    public board: Board,
    public mode: number,
    public me: number,
    public scores: ScoreSettings = DEFAULT_SCORES,
  ) {}

  private press(c: Cell): void {
    if (c.state !== "closed") return;
    c.before = "closed";
    c.state = "pressed";
  }

  private unpress(c: Cell): void {
    if (c.state !== "pressed") return;
    c.state = "closed";
    c.before = "pressed";
  }

  private flag(c: Cell, who: number, sheet: Sheet): boolean {
    if (c.state === "closed") {
      if (who === this.me) return true; // BUG-3 and BUG-8
      c.before = "closed";
      c.state = "flagged";
      c.owner = who;
      this.scoreFlag(1, sheet);
      return true;
    }
    if (c.state !== "flagged") return false;
    if (c.owner === 0 && who !== 0) {
      c.before = "flagged";
      c.owner = who;
      this.scoreFlag(1, sheet);
      return true;
    }
    if (c.owner === who || c.owner === this.me) {
      c.before = "flagged";
      c.state = "closed";
      c.owner = 0;
      this.scoreFlag(-1, sheet);
      return true;
    }
    return false;
  }

  private open(c: Cell, who: number, spreading: boolean, sheet: Sheet): boolean {
    if (c.state === "open") return false;
    if (c.state === "flagged") {
      if (spreading) return false;
      if (who === c.owner || who === this.me || (who === 0 && c.owner === this.me)) return false;
    }
    c.before = c.state;
    c.state = "open";
    sheet.flagger = c.owner; // every opened cell overwrites it (BUG-1)
    c.owner = who;
    return true;
  }

  private reveal(c: Cell, who: number, sheet: Sheet): boolean {
    if (!this.open(c, who, false, sheet)) return false;
    if (c.number === 0) this.openAround(c, who, sheet);
    this.scoreOpen(c, false, false, sheet);
    return true;
  }

  /**
   * The recursion of the specification, written with a list of frames so that a huge empty
   * board can't run out of stack (BOARD-10). The order of opening and paying is the same.
   */
  private openAround(c: Cell, who: number, sheet: Sheet): void {
    interface Frame {
      cell: Cell;
      cells: Cell[];
      next: number;
      /** Whether cells opened from here are next to the clicked cell. */
      direct: boolean;
      /** For an empty cell that was itself reached by spreading: its own `direct`. */
      own: boolean | null;
    }
    const frames: Frame[] = [{ cell: c, cells: this.board.around(c), next: 0, direct: true, own: null }];
    while (frames.length > 0) {
      const f = frames[frames.length - 1]!;
      if (f.next === f.cells.length) {
        frames.pop();
        if (f.own !== null) this.scoreOpen(f.cell, true, f.own, sheet);
        continue;
      }
      const d = f.cells[f.next++]!;
      if (!this.open(d, who, true, sheet)) continue;
      if (d.number === 0) frames.push({ cell: d, cells: this.board.around(d), next: 0, direct: false, own: f.direct });
      else this.scoreOpen(d, true, f.direct, sheet);
    }
  }

  private scoreFlag(sign: 1 | -1, sheet: Sheet): void {
    sheet.clickerPoints += sign * (this.mode === Mode.DeathMatch ? 5 : this.scores.flagPoints);
  }

  private scoreOpen(c: Cell, spreading: boolean, direct: boolean, sheet: Sheet): void {
    const death = this.mode === Mode.DeathMatch;
    if (c.before === "flagged" && !c.mine) sheet.flaggerPoints -= death ? 30 : this.scores.wrongFlagPenalty;
    if (c.mine) {
      sheet.clickerPoints -= death ? 20 : this.scores.minePenalty;
      return;
    }
    if (spreading && !direct) return;
    if (death) {
      sheet.clickerPoints += c.number;
    } else if (this.mode === Mode.Tournament) {
      sheet.clickerPoints = Math.trunc(sheet.clickerPoints + c.number * this.scores.multiplier);
    } else {
      if (c.payable) sheet.clickerPoints += Math.trunc(this.scores.multiplier);
      if (c.payable || spreading) this.useUpAreas(c); // "or spreading" is BUG-24
    }
  }

  private useUpAreas(c: Cell): void {
    const waiting = this.board.around(c).filter((d) => d.number === 0 && d.payable);
    for (const d of waiting) d.payable = false;
    while (waiting.length > 0) {
      for (const e of this.board.around(waiting.pop()!)) {
        if (e.number === 0 && e.payable) waiting.push(e);
        e.payable = false;
      }
    }
  }

  /** Lifts the cells held down at `c` (used when the pointer goes off the board). */
  release(c: Cell, buttons: number): void {
    if (buttons & LEFT) this.unpress(c);
    if (buttons & MIDDLE) this.board.around(c).forEach((d) => this.unpress(d));
  }

  act(who: number, p: Cell, action: number, buttons: number, sheet: Sheet): Result {
    const { board, last } = this;
    let result: Result = "nothing";
    switch (action) {
      case Action.LeftDown:
        this.press(p);
        break;
      case Action.Open:
        if (this.reveal(p, who, sheet)) result = "opened";
        break;
      case Action.ChordDown:
        board.around(p).forEach((c) => this.press(c));
        break;
      case Action.Chord: {
        const around = board.around(p);
        const known = around.filter((c) => c.state === "flagged" || (c.state === "open" && c.mine)).length;
        if (p.state === "open" && !p.mine && known === p.number) {
          this.openAround(p, who, sheet);
          result = "chorded";
        } else around.forEach((c) => this.unpress(c));
        break;
      }
      case Action.Flag:
        if (this.flag(p, who, sheet)) result = "flagged";
        break;
      case Action.Move:
      case Action.RightUp:
        if (p !== last) {
          if (buttons & LEFT) {
            if (last) this.release(last, LEFT);
            this.press(p);
          }
          if (buttons & MIDDLE) {
            if (last) this.release(last, MIDDLE);
            board.around(p).forEach((c) => this.press(c));
          }
        }
        break;
    }
    this.last = p;
    return result;
  }

  /** Cells of a player who left belong to nobody. */
  playerLeft(n: number): void {
    if (this.over) return;
    for (const c of this.board.cells) if (c.owner === n) c.owner = GONE;
  }
}
