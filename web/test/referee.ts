import type { ScoreSettings } from "../src/rules/game.ts";

/**
 * A second scorer, written from docs/rulebook.md and not from src/rules, to check the real one.
 * It is plain and slow on purpose. The names in brackets are the rulebook's.
 */
export class Referee {
  /** Row by row from the top left. A mine has number -1. */
  readonly numbers: number[];
  readonly state: ("closed" | "flagged" | "open")[];
  /** Who flagged or opened each cell: 0 for nobody, -1 for a player who left. */
  readonly owner: number[];
  readonly totals = new Map<number, number>();
  readonly free = new Map<number, number>();
  over = false;
  /** Mines each player opened for nothing. */
  readonly freed = new Map<number, number>();
  private paidAreas = new Set<number>();
  private readonly areas: number[];
  private readonly points: ScoreSettings;

  constructor(readonly width: number, readonly height: number, readonly mines: Set<number>, readonly mode: number, boxes: ScoreSettings, players: number[]) {
    const size = width * height;
    this.points = mode === 0 ? { flagPoints: 5, minePenalty: 20, wrongFlagPenalty: 30, endPenalty: 40, multiplier: 1 } : boxes; // SCORE-10
    this.state = new Array(size).fill("closed");
    this.owner = new Array(size).fill(0);
    this.numbers = Array.from({ length: size }, (_, i) => (mines.has(i) ? -1 : this.beside(i).filter((j) => mines.has(j)).length)); // BOARD-5
    // Empty areas: every empty cell takes the lowest name around it until nothing changes.
    this.areas = this.numbers.map((n, i) => (n === 0 ? i : -1));
    for (let changed = true; changed; ) {
      changed = false;
      for (let i = 0; i < size; i++)
        if (this.areas[i]! >= 0)
          for (const j of this.beside(i))
            if (this.areas[j]! >= 0 && this.areas[j]! < this.areas[i]!) {
              this.areas[i] = this.areas[j]!;
              changed = true;
            }
    }
    for (const n of players) this.joined(n);
  }

  joined(n: number): void {
    this.totals.set(n, 0); // NET-5
    this.free.set(n, 5); // NEW-7
    this.freed.set(n, 0);
  }

  /** The cells around one, left column first and each column from the top (CLICK-17). */
  beside(i: number): number[] {
    const [x, y] = [i % this.width, Math.floor(i / this.width)];
    const found: number[] = [];
    for (const dx of [-1, 0, 1])
      for (const dy of [-1, 0, 1])
        if ((dx || dy) && x + dx >= 0 && x + dx < this.width && y + dy >= 0 && y + dy < this.height) found.push((y + dy) * this.width + x + dx);
    return found;
  }

  /** The board's 3BV: its empty areas, and the numbers that touch none (SCORE-6). */
  get bv(): number {
    return new Set(this.areas.filter((a) => a >= 0)).size + this.numbers.filter((n, i) => n > 0 && this.lonely(i)).length;
  }
  get left(): number {
    return this.numbers.filter((n, i) => n >= 0 && this.state[i] !== "open").length; // NEW-9
  }
  get wrongFlags(): number[] {
    return this.numbers.flatMap((n, i) => (n >= 0 && this.state[i] === "flagged" ? [i] : [])); // NEW-4
  }
  private lonely(i: number): boolean {
    return this.beside(i).every((j) => this.numbers[j] !== 0);
  }
  private add(who: number, points: number): void {
    if (who > 0) this.totals.set(who, this.totals.get(who)! + points); // nobody pays for a player who left (NET-6)
  }

  /** False when the click does nothing. */
  click(who: number, action: "open" | "chord" | "flag", i: number): boolean {
    if (this.over) return false;
    const done = action === "flag" ? this.flag(who, i) : action === "open" ? this.open(who, i) : this.chord(who, i);
    if (this.left === 0) this.over = true; // END-1, NEW-8
    if (!this.state.includes("closed")) this.over = true; // BUG-32
    return done;
  }

  private flag(who: number, i: number): boolean {
    if (this.state[i] === "closed") {
      this.state[i] = "flagged";
      this.owner[i] = who;
      this.add(who, this.points.flagPoints);
    } else if (this.state[i] === "flagged" && this.owner[i] === who) {
      this.state[i] = "closed";
      this.owner[i] = 0;
      this.add(who, -this.points.flagPoints);
    } else return false; // CLICK-6
    return true;
  }

  private open(who: number, i: number): boolean {
    if (this.state[i] === "open" || (this.state[i] === "flagged" && this.owner[i] === who)) return false; // CLICK-4
    if (this.numbers[i] === -1 && this.free.get(who)! > 0) {
      this.free.set(who, this.free.get(who)! - 1); // NEW-7
      this.freed.set(who, this.freed.get(who)! + 1);
      this.state[i] = "open";
      this.owner[i] = who;
      return true;
    }
    this.free.set(who, 0);
    this.won = 0;
    this.reveal(who, i, true);
    this.add(who, this.won);
    return true;
  }

  private chord(who: number, i: number): boolean {
    if (this.state[i] !== "open" || this.numbers[i]! < 0) return false;
    const around = this.beside(i);
    const known = around.filter((j) => this.state[j] === "flagged" || (this.state[j] === "open" && this.numbers[j] === -1)).length;
    if (known !== this.numbers[i]) return false; // CLICK-7
    this.won = 0;
    let opened = false;
    for (const j of around)
      if (this.state[j] === "closed") {
        this.reveal(who, j, true, false); // CLICK-8. What spreads from it is not next to the clicked cell.
        opened = true;
      }
    if (!opened) return false;
    this.free.set(who, 0);
    this.add(who, this.won);
    return true;
  }

  /** What this click has won for the clicker. */
  private won = 0;

  /**
   * Pays for the clicked cell, for the cells a chord opens, and for the 8 cells next to an empty
   * cell that was clicked (SCORE-4). A cell under another player's flag always pays (NEW-1).
   */
  private reveal(who: number, i: number, pays: boolean, clicked = pays): void {
    const n = this.numbers[i]!;
    if (this.state[i] === "flagged") {
      if (n >= 0) this.add(this.owner[i]!, -this.points.wrongFlagPenalty);
      pays = true;
    }
    this.state[i] = "open";
    this.owner[i] = who;
    if (n === -1) this.won -= this.points.minePenalty;
    if (n === 0 && this.mode === 2 && !this.paidAreas.has(this.areas[i]!)) {
      this.paidAreas.add(this.areas[i]!);
      this.won += Math.trunc(this.points.multiplier); // SCORE-6, SCORE-7
    }
    if (n === 0)
      for (const j of this.beside(i))
        if (this.state[j] === "closed" || (this.state[j] === "flagged" && this.owner[j] !== who)) this.reveal(who, j, clicked, false);
    if (n <= 0 || !pays) return;
    if (this.mode === 0) this.won += n;
    if (this.mode === 1) this.won = Math.trunc(this.won + n * this.points.multiplier); // SCORE-5
    if (this.mode === 2 && this.lonely(i)) this.won += Math.trunc(this.points.multiplier);
  }

  playerLeft(n: number): void {
    this.owner.forEach((o, i) => o === n && (this.owner[i] = -1));
  }

  /** The game is over, or stopped by the host. Gives the winners. */
  end(players: number[]): number[] {
    this.over = true;
    for (const i of this.wrongFlags) this.add(this.owner[i]!, -this.points.endPenalty);
    const best = Math.max(...players.map((n) => this.totals.get(n)!));
    return players.filter((n) => this.totals.get(n) === best); // NEW-3
  }
}
