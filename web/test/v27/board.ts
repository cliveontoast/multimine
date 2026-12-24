import { Random } from "../../src/rules/random.ts";

/** One cell (spec-rules section 2). */
export type CellState = "closed" | "pressed" | "flagged" | "open";

export interface Cell {
  readonly x: number;
  readonly y: number;
  mine: boolean;
  /** Mines in the 3x3 block, the cell itself included, so a mine is never 0. */
  number: number;
  state: CellState;
  before: CellState;
  /** 0 nobody (or "me, not confirmed yet" on a client), n player n, -1 a player who left. */
  owner: number;
  payable: boolean;
}

export const GONE = -1;

export class Board {
  readonly cells: Cell[] = [];
  readonly mineCells: Cell[] = [];

  private constructor(readonly width: number, readonly height: number) {
    for (let y = 0; y < height; y++)
      for (let x = 0; x < width; x++)
        this.cells.push({ x, y, mine: false, number: 0, state: "closed", before: "closed", owner: 0, payable: true });
  }

  /** Builds the board from a seed. Null when the board can't be made. */
  static make(width: number, height: number, mines: number, seed: number): Board | null {
    if (!(width >= 1 && height >= 1)) return null;
    const board = new Board(width, height);
    const random = new Random(seed);
    let px = 0;
    let py = 0;
    const pick = () => {
      px = random.next() % width;
      py = random.next() % height;
    };
    pick();
    for (let i = 0; i < mines; i++) {
      let tries = 0;
      while (board.at(px, py)!.mine) {
        tries++;
        pick();
        if (tries > 10) return null;
      }
      const cell = board.at(px, py)!;
      cell.mine = true;
      board.mineCells.push(cell);
      for (const d of board.around(cell)) d.number++;
      pick();
    }
    return board;
  }

  at(x: number, y: number): Cell | undefined {
    if (x < 0 || y < 0 || x >= this.width || y >= this.height) return undefined;
    return this.cells[y * this.width + x];
  }

  /** The 3x3 block including the cell itself, x in the outer loop. The order decides scores. */
  around(c: Cell): Cell[] {
    const found: Cell[] = [];
    for (let x = c.x - 1; x <= c.x + 1; x++)
      for (let y = c.y - 1; y <= c.y + 1; y++) {
        const d = this.at(x, y);
        if (d) found.push(d);
      }
    return found;
  }

  get checksum(): number {
    return this.mineCells.reduce((sum, c) => sum + c.x * c.y, 0);
  }

  /** True when no cell is both closed and safe. A pressed cell counts as "not closed". */
  get cleared(): boolean {
    return !this.cells.some((c) => c.state === "closed" && !c.mine);
  }
}
