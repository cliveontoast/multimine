/** Positions in the main window (spec-screens section 3). */
export const CELL = 16;

export interface Layout {
  width: number;
  height: number;
  barWidth: number;
  barHeight: number;
  fieldX: number;
  fieldY: number;
  fieldWidth: number;
  fieldHeight: number;
  smileyX: number;
  smileyY: number;
  timerX: number;
  flagsX: number;
  /** The safe cells left to open, after the time (NEW-9). */
  leftX: number;
  /** What each number to the right of the smiley counts, and the middle of the word (NEW-11). */
  words: { text: string; middle: number }[];
  /** One for each other player, in order. */
  scores: { x: number; y: number }[];
}

export function layout(columns: number, rows: number, otherPlayers: number): Layout {
  const fieldWidth = 6 + CELL * columns;
  const fieldHeight = 6 + CELL * rows;
  const barWidth = Math.max(241, fieldWidth); // 194 in v27, without the cells left

  const scores: { x: number; y: number }[] = [];
  let row = 2;
  let used = 0;
  let carry = 0;
  let fresh = true;
  let place = 0;
  for (let i = 0; i < otherPlayers; i++) {
    if (fresh) {
      used = 6 + carry;
      fresh = false;
    }
    used += 60;
    if (used > barWidth - 4) {
      row++;
      place = 0;
      carry = 54;
      fresh = true;
    }
    scores.push({ x: 17 + 60 * place++, y: 29 + 31 * (row - 1) });
  }
  // 12 more than v27, for the words under the numbers (NEW-11).
  const barHeight = 22 + 31 * (otherPlayers === 0 ? 1 : row);
  const [flagsX, timerX, leftX] = [barWidth - 134, barWidth - 87, barWidth - 40];
  return {
    width: barWidth + 14,
    height: barHeight + fieldHeight + 21,
    barWidth,
    barHeight,
    fieldX: 9,
    fieldY: 16 + barHeight,
    fieldWidth,
    fieldHeight,
    smileyX: Math.min(barWidth - 164, Math.trunc(barWidth / 2) - 15),
    smileyY: 17,
    timerX,
    flagsX,
    leftX,
    words: [
      { text: "flagged", middle: flagsX + 20.5 },
      { text: "timer", middle: timerX + 20.5 },
      { text: "remaining", middle: leftX + 20.5 },
    ],
    scores,
  };
}

/** The characters of a number display. "-" is the dash. */
export function digits(value: number, places: number): string {
  const size = value < 0 ? places - 1 : places;
  const text = String(Math.abs(value)).padStart(size, "0").slice(-size);
  return (value < 0 ? "-" : "") + text;
}

/** Column or row under the pointer. Outside the field it is no real one (BUG-11). */
export const cellAt = (mouse: number, field: number): number => Math.floor((mouse - field - 3) / CELL);
