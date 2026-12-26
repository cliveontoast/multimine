import { describe, expect, test } from "bun:test";
import { readBmp } from "../src/ui/bmp.ts";
import { cellAt, digits, layout } from "../src/ui/layout.ts";
import { LuigiKeys } from "../src/ui/luigi-keys.ts";
import { translate, type MouseFacts } from "../src/ui/mouse.ts";
import { nextSmiley, type Smiley, type SmileyEvent } from "../src/ui/smiley.ts";

test("layout of a Beginner board", () => {
  const l = layout(9, 9, 0);
  expect(l).toMatchObject({ barWidth: 194, barHeight: 72, fieldY: 88, fieldWidth: 150, width: 208, height: 243, smileyX: 77 });
  expect([l.leftX, l.leftY]).toEqual([l.timerX, 48]); // right under the time (NEW-9)
});

test("two other scores fit beside the cells left at the narrowest, three below", () => {
  const at = (n: number) => layout(9, 9, n).scores.map((s) => [s.x, s.y]);
  expect(at(7)).toEqual([[17, 48], [77, 48], [17, 79], [77, 79], [137, 79], [17, 110], [77, 110]]);
  expect(layout(9, 9, 7).barHeight).toBe(10 + 31 * 4);
  expect(layout(30, 16, 3).barHeight).toBe(10 + 31 * 2);
});

test("no score covers the cells left or leaves the bar (NEW-9)", () => {
  for (let columns = 1; columns <= 60; columns++)
    for (let others = 0; others <= 19; others++) {
      const l = layout(columns, 9, others);
      expect(l.scores.length).toBe(others);
      expect(new Set(l.scores.map((s) => `${s.x} ${s.y}`)).size).toBe(others);
      for (const s of l.scores) {
        expect(s.x + 54).toBeLessThanOrEqual(s.y === l.leftY ? l.leftX - 6 : 9 + l.barWidth - 2);
        expect(s.y + 25).toBeLessThan(9 + l.barHeight);
      }
    }
});

test("number displays", () => {
  expect(digits(7, 3)).toBe("007");
  expect(digits(12345, 4)).toBe("2345");
  expect(digits(-1234, 4)).toBe("-234");
  expect(digits(-5, 3)).toBe("-05");
});

test("left of or above the field is no cell (BUG-11)", () => {
  expect(cellAt(12, 9)).toBe(0);
  expect(cellAt(11, 9)).toBe(-1);
  expect(cellAt(-4, 9)).toBe(-1);
  expect(cellAt(28, 9)).toBe(1);
});

describe("mouse", () => {
  const act = (type: MouseFacts["type"], button: number, buttons: number, keys = {}) => {
    const m = translate({ type, button, buttons, shiftKey: false, ctrlKey: false, ...keys });
    return m && [m.action, m.buttons];
  };
  test("one button", () => {
    expect(act("mousedown", 0, 1)).toEqual([1, 0]);
    expect(act("mouseup", 0, 0)).toEqual([2, 0]);
    expect(act("mousedown", 1, 4)).toEqual([3, 0]);
    expect(act("mouseup", 1, 0)).toEqual([4, 0]);
    expect(act("mousedown", 2, 2)).toEqual([5, 0]);
    expect(act("mouseup", 2, 0)).toEqual([6, 0]);
  });
  test("two buttons make a chord", () => {
    expect(act("mousedown", 2, 3)).toEqual([3, 0]);
    expect(act("mousedown", 0, 3)).toEqual([3, 0]);
    expect(act("mouseup", 0, 2)).toEqual([4, 0]);
    expect(act("mouseup", 2, 1)).toEqual([4, 0]);
  });
  test("moves", () => {
    expect(act("mousemove", 0, 0)).toBeNull();
    expect(act("mousemove", 0, 2)).toBeNull();
    expect(act("mousemove", 0, 1)).toEqual([0, 1]);
    expect(act("mousemove", 0, 3)).toEqual([0, 2]);
    expect(act("mousemove", 0, 4)).toEqual([0, 2]);
    expect(act("mousemove", 0, 1, { shiftKey: true })).toBeNull();
    expect(act("mousemove", 0, 4, { ctrlKey: true })).toEqual([0, 2]);
  });
});

test("the smiley", () => {
  const run = (from: Smiley, ...events: SmileyEvent[]) => events.reduce(nextSmiley, from);
  const down = (inside: boolean): SmileyEvent => ({ kind: "leftDown", inside });
  const up: SmileyEvent = { kind: "leftUp", middleHeld: false };
  const move = (inside: boolean): SmileyEvent => ({ kind: "move", inside, leftHeld: true });
  expect(run("smile", down(true))).toBe("smilePressed");
  expect(run("smile", down(true), move(false))).toBe("smile");
  expect(run("smile", down(false))).toBe("scared");
  expect(run("smile", down(false), up)).toBe("smile");
  expect(run("smile", down(false), { kind: "chordDown" })).toBe("scaredChord");
  expect(run("scaredChord", { kind: "chordUp", leftHeld: false, rightHeld: true })).toBe("smile");
  expect(run("scaredChord", { kind: "chordUp", leftHeld: true, rightHeld: false })).toBe("scared");
  expect(run("shades", down(true), up, move(true))).toBe("shades");
});

test("the pictures have the exact marker colours that are swapped", async () => {
  const seen = async (name: string) => {
    const p = readBmp(await Bun.file(new URL(`../public/pictures/${name}.bmp`, import.meta.url)).arrayBuffer());
    const colours = new Set<string>();
    for (let i = 0; i < p.pixels.length; i += 4) colours.add(p.pixels.slice(i, i + 3).join());
    return { size: [p.width, p.height], colours };
  };
  for (const n of ["one", "two", "three", "four", "five", "six", "seven", "eight"]) {
    const { size, colours } = await seen(`cell_${n}`);
    expect(size[1]).toBe(10);
    expect(colours.has("0,255,0")).toBe(true); // green becomes see-through, so the opener's tint shows
    expect(colours.size).toBe(2);
  }
  expect([...(await seen("cell_flagged")).colours].sort()).toEqual(["0,0,0", "0,255,0", "255,0,0"]);
  expect((await seen("one")).size).toEqual([13, 23]);
  expect((await seen("smile")).size).toEqual([17, 17]);
});

test("luigi", () => {
  const opens = (keys: string) => {
    const k = new LuigiKeys();
    return [...keys].filter((c) => k.press(c)).length;
  };
  expect(opens("luigi")).toBe(1);
  expect(opens("lxuxixgxi")).toBe(1);
  expect(opens("luigiii")).toBe(3);
  expect(opens("luig")).toBe(0);
  expect(opens("uigi")).toBe(0);
  expect(opens("luiglui")).toBe(0);
});
