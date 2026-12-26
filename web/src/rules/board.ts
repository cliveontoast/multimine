import { Random } from "./random.ts";

/** One cell of the real board, which only the host has. */
export interface Cell {
  readonly index: number;
  readonly x: number;
  readonly y: number;
  mine: boolean;
  /** Mines in the 3x3 block, the cell itself included, so a mine is never 0. */
  number: number;
  state: "closed" | "flagged" | "open";
  /** Who flagged or opened it. 0 is nobody, or the one player of a practice board. */
  owner: number;
  /** 3BV: the empty area that this cell is in has not been paid for yet. */
  payable: boolean;
}

/** The owner of what a player who left has behind. */
export const GONE = -1;

/** The 3x3 block including the cell itself, x in the outer loop. The order decides scores. */
export function around<C extends { x: number; y: number }>(cells: C[], width: number, height: number, c: C): C[] {
  const found: C[] = [];
  for (let x = Math.max(0, c.x - 1); x <= Math.min(width - 1, c.x + 1); x++)
    for (let y = Math.max(0, c.y - 1); y <= Math.min(height - 1, c.y + 1); y++) found.push(cells[y * width + x]!);
  return found;
}

export function at<C>(cells: C[], width: number, height: number, x: number, y: number): C | undefined {
  return x >= 0 && y >= 0 && x < width && y < height ? cells[y * width + x] : undefined;
}

export class Board {
  readonly cells: Cell[] = [];

  private constructor(readonly width: number, readonly height: number, readonly mines: number, readonly seed: number) {
    for (let y = 0; y < height; y++)
      for (let x = 0; x < width; x++)
        this.cells.push({ index: this.cells.length, x, y, mine: false, number: 0, state: "closed", owner: 0, payable: true });
  }

  /**
   * The same board as v27 for the same seed. Null when 11 tries in a row hit a mine, as in v27.
   * `random` replaces the seed's own numbers.
   */
  static make(width: number, height: number, mines: number, seed: number, random: { next(): number } = new Random(seed)): Board | null {
    if (!(width >= 1 && height >= 1)) return null;
    const board = new Board(width, height, mines, seed);
    const pick = () => {
      const x = random.next() % width;
      return board.at(x, random.next() % height)!;
    };
    let cell = pick();
    for (let i = 0; i < mines; i++) {
      for (let tries = 1; cell.mine; tries++) {
        cell = pick();
        if (tries > 10) return null;
      }
      cell.mine = true;
      for (const d of board.around(cell)) d.number++;
      cell = pick();
    }
    return board;
  }

  /** Tries other seeds when one is unlucky. Null when there is no room for the mines. */
  static random(width: number, height: number, mines: number, seed: () => number): Board | null {
    if (mines >= width * height) return null;
    for (let i = 0; i < 100; i++) {
      const board = Board.make(width, height, mines, seed());
      if (board) return board;
    }
    return null;
  }

  /** For zero trust: no seed, because somebody could try them all until one fits the open cells (BOARD-6). */
  static secret(width: number, height: number, mines: number, next: () => number): Board | null {
    if (mines >= width * height) return null;
    for (let i = 0; i < 100; i++) {
      const board = Board.make(width, height, mines, 0, { next });
      if (board) return board;
    }
    return null;
  }

  at(x: number, y: number): Cell | undefined {
    return at(this.cells, this.width, this.height, x, y);
  }
  around(c: Cell): Cell[] {
    return around(this.cells, this.width, this.height, c);
  }

  /** True when every safe cell is open. In v27 a flag on one counted too, even though it was wrong (NEW-8). */
  get cleared(): boolean {
    return !this.cells.some((c) => c.state !== "open" && !c.mine);
  }
  /** True when every cell, mines too, is open or flagged. If the board isn't also cleared, a flag is wrong (BUG-32). */
  get claimed(): boolean {
    return !this.cells.some((c) => c.state === "closed");
  }
}

/** Numbers that can't be guessed from earlier ones. */
export const secretNumber = (): number => crypto.getRandomValues(new Uint32Array(1))[0]!;
export const randomSeed = (): number => Math.floor(Math.random() * 2 ** 32);
