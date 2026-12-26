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
  /** The safe cells left to open, right under the time (NEW-9). */
  leftX: number;
  leftY: number;
  /** One for each other player, in order. */
  scores: { x: number; y: number }[];
}

export function layout(columns: number, rows: number, otherPlayers: number): Layout {
  const fieldWidth = 6 + CELL * columns;
  const fieldHeight = 6 + CELL * rows;
  const barWidth = Math.max(194, fieldWidth);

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
    // The second row ends where the counter of cells left begins (NEW-9).
    if (used > barWidth - (row === 2 ? 52 : 4)) {
      row++;
      place = 0;
      carry = 54;
      fresh = true;
    }
    scores.push({ x: 17 + 60 * place++, y: 17 + 31 * (row - 1) });
  }
  const barHeight = 10 + 31 * row;
  return {
    width: barWidth + 14,
    height: barHeight + fieldHeight + 21,
    barWidth,
    barHeight,
    fieldX: 9,
    fieldY: 16 + barHeight,
    fieldWidth,
    fieldHeight,
    smileyX: Math.min(barWidth - 117, Math.trunc(barWidth / 2) - 15),
    smileyY: 17,
    timerX: barWidth - 40,
    flagsX: barWidth - 87,
    leftX: barWidth - 40,
    leftY: 48,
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
