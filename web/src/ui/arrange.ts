import type { Box } from "./touch.ts";

const GAP = 8;

/** Where the server window goes: beside the board, or below it when the screen is too narrow for both. */
export function besideOrBelow(board: Box, width: number, screenWidth: number): { left: number; top: number } {
  const right = board.left + board.width + GAP;
  return right + width <= screenWidth ? { left: right, top: board.top } : { left: board.left, top: board.top + board.height + GAP };
}

/** True when so little of a window's title shows that nobody could take hold of it. */
export function outOfReach(win: Box, board: Box, least = 40): boolean {
  const right = win.left + win.width;
  if (right < least) return true;
  const title = win.top + 10;
  if (title < board.top || title > board.top + board.height) return false;
  const leftPart = Math.min(right, board.left) - Math.max(0, win.left);
  const rightPart = right - Math.max(win.left, board.left + board.width);
  return Math.max(leftPart, rightPart) < least;
}
