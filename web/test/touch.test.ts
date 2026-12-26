import { expect, test } from "bun:test";
import { besideOrBelow, outOfReach } from "../src/ui/arrange.ts";
import { Gestures, ZOOM, fitted, kept, type Place } from "../src/ui/touch.ts";

function hand(start: Place = { x: 0, y: 0, scale: 1 }) {
  const log: string[] = [];
  const state = { place: start };
  const g = new Gestures(() => state.place, {
    down: (x, y) => void log.push(`down ${x},${y}`),
    cancel: () => void log.push("cancel"),
    tap: (x, y) => void log.push(`tap ${x},${y}`),
    view: (p) => void (state.place = p),
  });
  return { g, log, state };
}

test("a tap clicks where the finger came down, even when it trembles", () => {
  const { g, log, state } = hand();
  g.down(1, 50, 60);
  g.move(1, 55, 64);
  g.up(1);
  expect(log).toEqual(["down 50,60", "tap 50,60"]);
  expect(state.place).toEqual({ x: 0, y: 0, scale: 1 });
});

test("a slide moves the view and never clicks", () => {
  const { g, log, state } = hand();
  g.down(1, 50, 60);
  g.move(1, 80, 60);
  g.move(1, 90, 40);
  g.up(1);
  expect(log).toEqual(["down 50,60", "cancel"]);
  expect(state.place).toEqual({ x: 40, y: -20, scale: 1 });
});

test("two fingers zoom around the point between them, and move", () => {
  const { g, log, state } = hand({ x: 10, y: 20, scale: 1 });
  g.down(1, 100, 100);
  g.down(2, 200, 100);
  g.move(1, 50, 100);
  g.move(2, 250, 100);
  expect(state.place.scale).toBeCloseTo(2);
  // The desk point that was in the middle (150, 100) is still there.
  expect((150 - state.place.x) / state.place.scale).toBeCloseTo(140);
  expect((100 - state.place.y) / state.place.scale).toBeCloseTo(80);
  const { x } = state.place;
  g.move(1, 70, 100);
  g.move(2, 270, 100);
  expect(state.place.scale).toBeCloseTo(2);
  expect(state.place.x - x).toBeCloseTo(20);
  g.up(1);
  g.up(2);
  expect(log).toEqual(["down 100,100", "cancel"]);
});

test("lifting one of two fingers doesn't jump or click", () => {
  const { g, log, state } = hand();
  g.down(1, 100, 100);
  g.down(2, 200, 200);
  g.up(1);
  const before = state.place;
  g.move(2, 201, 200);
  expect(state.place.x - before.x).toBeCloseTo(1);
  g.up(2);
  expect(log.filter((l) => l.startsWith("tap"))).toEqual([]);
});

test("a finger the browser takes away doesn't click, and the next one works", () => {
  const { g, log } = hand();
  g.down(1, 5, 5);
  g.lost(1);
  g.down(2, 6, 6);
  g.up(2);
  expect(log).toEqual(["down 5,5", "cancel", "down 6,6", "tap 6,6"]);
});

test("zooming stops at the limits", () => {
  const { g, state } = hand();
  g.down(1, 100, 100);
  g.down(2, 110, 100);
  g.move(2, 2000, 100);
  expect(state.place.scale).toBe(ZOOM.most);
  g.move(2, 101, 100);
  expect(state.place.scale).toBe(ZOOM.least);
});

test("a window is fitted to the screen, and can't be lost off it", () => {
  const screen = { left: 6, top: 40, width: 378, height: 500 };
  const p = fitted({ left: 20, top: 40, width: 214, height: 286 }, screen);
  expect(p.scale).toBeCloseTo(500 / 286);
  expect(40 * p.scale + p.y).toBeCloseTo(40);
  expect(fitted({ left: 0, top: 0, width: 500, height: 400 }, screen).scale).toBe(1.25);
  const lost = kept({ x: 9999, y: -9999, scale: 1 }, { left: 20, top: 40, width: 200, height: 200 }, screen);
  expect(20 + lost.x).toBe(6 + 378 - 60);
  expect(240 + lost.y).toBe(40 + 60);
});

test("the server window goes beside the board, or below it on a narrow screen", () => {
  const board = { left: 20, top: 40, width: 505, height: 370 }; // Expert
  expect(besideOrBelow(board, 500, 1366)).toEqual({ left: 533, top: 40 });
  expect(besideOrBelow(board, 500, 1033)).toEqual({ left: 533, top: 40 });
  expect(besideOrBelow(board, 500, 1032)).toEqual({ left: 20, top: 418 });
});

test("a dragged window is only moved back when its title can't be reached", () => {
  const board = { left: 20, top: 40, width: 505, height: 370 };
  const at = (left: number, top: number, width = 400) => outOfReach({ left, top, width, height: 420 }, board);
  expect(at(60, 60)).toBe(true); // its title is behind the board
  expect(at(60, 415)).toBe(false);
  expect(at(60, 20)).toBe(false);
  expect(at(300, 60)).toBe(false); // it sticks out at the right
  expect(at(140, 60)).toBe(true); // by 15 pixels only
  expect(at(-390, 500)).toBe(true); // off the left of the screen
});
