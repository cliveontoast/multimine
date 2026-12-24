import { Board } from "./board.ts";
import { Action, GameCopy, emptySheet, type Sheet } from "./copy.ts";

/** A client's copy (spec-rules section 9). Its own total and mouse use player number 0. */
export class ClientGame {
  copy: GameCopy;
  totals: number[] = [0, 0];
  flagCounter = 0;

  constructor(board: Board, mode: number, me: number, public playerLimit: number) {
    this.copy = new GameCopy(board, mode, me);
    this.totals = new Array(playerLimit + 1).fill(0);
  }

  get board(): Board {
    return this.copy.board;
  }
  get me(): number {
    return this.copy.me;
  }
  get over(): boolean {
    return this.copy.over;
  }
  set over(value: boolean) {
    this.copy.over = value;
  }

  /** A server's player limit makes a fresh list of scores. */
  setLimit(limit: number): void {
    this.playerLimit = limit;
    this.totals = new Array(limit + 1).fill(0);
  }

  /** Puts a new board in place. `over` keeps its value until clicks count. */
  newGame(board: Board, mode: number): void {
    const over = this.copy.over;
    this.copy = new GameCopy(board, mode, this.copy.me);
    this.copy.over = over;
    this.totals.fill(0, 0, this.playerLimit);
  }

  /** Returns true when the click must be sent to the server. */
  localClick(x: number, y: number, action: number, buttons: number): boolean {
    const copy = this.copy;
    const p = copy.board.at(x, y);
    if (copy.over || !p) {
      if (action === Action.Move && copy.last) {
        // Taking the pointer off the board lifts what was held down.
        copy.release(copy.last, buttons);
        copy.last = null;
      }
      return false;
    }
    const result = copy.act(0, p, action, buttons, emptySheet());
    if (result === "flagged") this.flagCounter += p.state === "flagged" ? 1 : -1;
    return result !== "nothing";
  }

  remoteClick(action: number, x: number, y: number, sheet: Sheet): void {
    const p = this.copy.board.at(x, y);
    if (!this.copy.over && p) this.copy.act(sheet.clicker, p, action, 0, emptySheet(sheet.clicker));
    this.setTotal(sheet.clicker, sheet.clickerPoints);
    if (sheet.flagger !== 0) this.setTotal(sheet.flagger, sheet.flaggerPoints);
  }

  setTotal(n: number, value: number): void {
    this.totals[n === this.me ? 0 : n] = value;
  }

  playerLeft(n: number): void {
    this.copy.playerLeft(n);
  }
}
