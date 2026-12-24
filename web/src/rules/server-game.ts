import { Board } from "./board.ts";
import { GameCopy, Mode, emptySheet, type ScoreSettings, type Sheet } from "./copy.ts";

export type ServerNews =
  | { kind: "click"; action: number; x: number; y: number; sheet: Sheet }
  | { kind: "end" }
  | { kind: "score"; player: number; total: number };

/** The server's copy, with the scores that count (spec-rules section 8). */
export class ServerGame {
  copy: GameCopy | null = null;
  readonly totals: number[];
  /** Penalties for flags of players who left. The original wrote outside its list (BUG-13). */
  private gone = 0;

  constructor(readonly playerLimit: number) {
    this.totals = new Array(playerLimit + 1).fill(0);
  }

  get over(): boolean {
    return this.copy === null || this.copy.over;
  }

  /** Makes the board. The game is not on until `begin`. False when the board can't be made. */
  prepare(width: number, height: number, mines: number, seed: number, mode: number, scores: ScoreSettings): boolean {
    const board = Board.make(width, height, mines, seed);
    if (!board) return false;
    this.copy = new GameCopy(board, mode, 0, scores);
    this.copy.over = true;
    this.totals.fill(0, 0, this.playerLimit); // the last player's total stays (BUG-2)
    return true;
  }

  begin(): void {
    if (this.copy) this.copy.over = false;
  }

  /** The host stops the game: no end penalties. */
  stop(): void {
    if (this.copy) this.copy.over = true;
  }

  playerLeft(n: number): void {
    this.copy?.playerLeft(n);
  }

  click(who: number, action: number, x: number, y: number, connected: number[]): ServerNews[] {
    const copy = this.copy;
    const p = copy?.board.at(x, y);
    if (!copy || copy.over || !p) return [];
    const sheet = emptySheet(who);
    const result = copy.act(who, p, action, 0, sheet);
    this.totals[who]! += sheet.clickerPoints;
    if (sheet.flagger === -1) this.gone += sheet.flaggerPoints;
    else this.totals[sheet.flagger]! += sheet.flaggerPoints;
    sheet.clickerPoints = this.totals[who]!;
    sheet.flaggerPoints = sheet.flagger === -1 ? this.gone : this.totals[sheet.flagger]!;
    if (sheet.flagger === -1) sheet.flagger = 0;

    const news: ServerNews[] = [];
    if (result !== "nothing") news.push({ kind: "click", action, x, y, sheet });
    if (copy.board.cleared) {
      copy.over = true;
      news.push({ kind: "end" });
      const each = copy.mode === Mode.DeathMatch ? 40 : copy.scores.endPenalty;
      for (const n of [...connected].sort((a, b) => a - b)) {
        const wrong = copy.board.cells.filter((c) => c.state === "flagged" && !c.mine && c.owner === n).length;
        this.totals[n]! -= each * wrong;
        news.push({ kind: "score", player: n, total: this.totals[n]! });
      }
    }
    return news;
  }
}
