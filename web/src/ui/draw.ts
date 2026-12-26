import type { SeenCell } from "../rules/view.ts";
import type { Player } from "../program/player.ts";
import { readBmp, type Picture } from "./bmp.ts";
import { CELL, digits, layout, type Layout } from "./layout.ts";
import type { Smiley } from "./smiley.ts";

type RGB = readonly [number, number, number];
const FACE: RGB = [240, 240, 240];
const LIGHT: RGB = [255, 255, 255];
const DARK: RGB = [160, 160, 160];
const LIGHT_GREEN: RGB = [144, 238, 144];
const GREY: RGB = [128, 128, 128];

const css = (c: RGB) => `rgb(${c.join()})`;
/** Colours travel as red + green * 256 + blue * 65536. */
export const fromColour = (c: number): RGB => [c & 255, (c >> 8) & 255, (c >> 16) & 255];
export const cssColour = (c: number) => css(fromColour(c));

const NUMBERS = ["one", "two", "three", "four", "five", "six", "seven", "eight"];
const DIGITS = ["zero", ...NUMBERS, "nine"];
const NAMES = [
  ...NUMBERS.map((n) => `cell_${n}`),
  "cell_bomb",
  "cell_flagged",
  "cell_wrong_bomb",
  ...DIGITS,
  "dash",
  "smile",
  "scared",
  "shades",
];

/** Loads the pictures and swaps their marker colours. */
export class Pictures {
  private made = new Map<string, HTMLCanvasElement>();
  private constructor(private pictures: Map<string, Picture>) {}

  static async load(folder: string): Promise<Pictures> {
    const pictures = new Map<string, Picture>();
    await Promise.all(
      NAMES.map(async (name) => {
        const answer = await fetch(`${folder}/${name}.bmp`);
        if (!answer.ok) throw new Error(`Could not load ${name}.bmp`);
        pictures.set(name, readBmp(await answer.arrayBuffer()));
      }),
    );
    return new Pictures(pictures);
  }

  /** `swap` gives the new colour of a pixel, or null for see-through. */
  get(name: string, colour: RGB, swap: (pixel: RGB, colour: RGB) => RGB | null): HTMLCanvasElement {
    const key = `${name} ${colour}`;
    let canvas = this.made.get(key);
    if (canvas) return canvas;
    const { width, height, pixels } = this.pictures.get(name)!;
    canvas = document.createElement("canvas");
    canvas.width = width;
    canvas.height = height;
    const d = pixels.slice();
    for (let i = 0; i < d.length; i += 4) {
      const to = swap([d[i]!, d[i + 1]!, d[i + 2]!], colour);
      if (to) [d[i], d[i + 1], d[i + 2]] = to;
      else d[i + 3] = 0;
    }
    canvas.getContext("2d")!.putImageData(new ImageData(d, width, height), 0, 0);
    this.made.set(key, canvas);
    return canvas;
  }
}

const same = (p: RGB, r: number, g: number, b: number) => p[0] === r && p[1] === g && p[2] === b;
const cellPixel = (p: RGB, colour: RGB) => (same(p, 0, 255, 0) ? null : same(p, 255, 0, 0) ? colour : p);
const plainCellPixel = (p: RGB) => (same(p, 0, 255, 0) ? null : p);
const facePixel = (p: RGB) => (same(p, 255, 255, 255) ? null : p);
const digitPixel = (p: RGB, colour: RGB): RGB => {
  if (same(p, 255, 255, 255)) return colour;
  if (same(p, 0, 0, 0)) return p;
  return [colour[0] >> 1, colour[1] >> 1, colour[2] >> 1];
};

export class Painter {
  layout: Layout = layout(1, 1, 0);
  private g: CanvasRenderingContext2D;
  /** What each cell looked like last time, so that only changes are drawn. */
  private drawn: string[] = [];
  private frameKey = "";

  constructor(readonly canvas: HTMLCanvasElement, private pictures: Pictures) {
    this.g = canvas.getContext("2d")!;
  }

  paint(player: Player, smiley: Smiley): void {
    const { width, height, cells, totals } = player.game;
    const others = [...player.others];
    const key = `${width} ${height} ${others.length}`;
    if (key !== this.frameKey) {
      this.frameKey = key;
      this.drawn = [];
      this.layout = layout(width, height, others.length);
      this.canvas.width = this.layout.width;
      this.canvas.height = this.layout.height;
      this.frame();
    }
    const l = this.layout;
    this.display(17, 17, totals[0] ?? 0, 4, fromColour(player.me.colour));
    others.forEach(([n, who], i) => {
      const at = l.scores[i]!;
      this.display(at.x, at.y, totals[n] ?? 0, 4, fromColour(who.colour));
    });
    this.display(l.timerX, 17, player.seconds, 3, LIGHT_GREEN);
    this.display(l.flagsX, 17, player.game.flagCounter, 3, LIGHT_GREEN);
    // The last three digits of a bigger number would mislead, so it stays at 999.
    this.display(l.leftX, 17, Math.min(player.game.cellsLeft, 999), 3, LIGHT_GREEN);
    this.smiley(smiley);

    cells.forEach((c, i) => {
      const colour = c.state === "flagged" || c.state === "open" ? player.colourOf(c.owner) : null;
      const look = `${c.state} ${colour} ${c.state === "open" ? (c.mine ? "*" : c.number) : c.wrongFlag ? "x" : ""}`;
      if (this.drawn[i] === look) return;
      this.drawn[i] = look;
      this.cell(c, colour === null ? null : fromColour(colour));
    });
  }

  private fill(x: number, y: number, w: number, h: number, c: RGB): void {
    this.g.fillStyle = css(c);
    this.g.fillRect(x, y, w, h);
  }
  /** A one-pixel line, level or upright, both ends included. */
  private line(x1: number, y1: number, x2: number, y2: number, c: RGB): void {
    this.fill(Math.min(x1, x2), Math.min(y1, y2), Math.abs(x2 - x1) + 1, Math.abs(y2 - y1) + 1, c);
  }
  private edge(x: number, y: number, w: number, h: number, n: number, first: RGB, second: RGB): void {
    const r = x + w - 1;
    const b = y + h - 1;
    for (let i = 0; i < n; i++) {
      this.line(x + i, y + i, x + i, b - i - 1, first);
      this.line(x + i, y + i, r - i - 1, y + i, first);
      this.line(r - i, b - i, r - i, y + i + 1, second);
      this.line(r - i, b - i, x + i + 1, b - i, second);
    }
  }
  private raised(x: number, y: number, w: number, h: number, n: number): void {
    this.edge(x, y, w, h, n, LIGHT, DARK);
  }
  private sunken(x: number, y: number, w: number, h: number, n: number): void {
    this.edge(x, y, w, h, n, DARK, LIGHT);
  }
  private pressed(x: number, y: number, w: number, h: number): void {
    this.line(x, y, x, y + h - 1, DARK);
    this.line(x, y, x + w - 1, y, DARK);
  }

  private frame(): void {
    const l = this.layout;
    this.fill(0, 0, l.width, l.height, FACE);
    this.fill(0, 0, 3, l.height, LIGHT);
    this.fill(0, 0, l.width, 3, LIGHT);
    this.sunken(9, 9, l.barWidth, l.barHeight, 2);
    this.sunken(l.fieldX, l.fieldY, l.fieldWidth, l.fieldHeight, 3);
    this.word("flagged", l.flagsX);
    this.word("timer", l.timerX);
    this.word("remaining", l.leftX);
  }

  /** What a three-digit number in the top row counts, centred in the 12 pixels under it (NEW-11). */
  private word(text: string, x: number): void {
    this.g.font = '11px "Microsoft Sans Serif", Arial, sans-serif';
    this.g.textAlign = "center";
    this.g.fillStyle = "black";
    this.g.fillText(text, x + 20.5, 52, 51);
  }

  private display(x: number, y: number, value: number, places: number, colour: RGB): void {
    this.sunken(x, y, 2 + 13 * places, 25, 1);
    [...digits(value, places)].forEach((d, i) => {
      const picture = this.pictures.get(d === "-" ? "dash" : DIGITS[Number(d)]!, colour, digitPixel);
      this.g.drawImage(picture, x + 1 + 13 * i, y + 1);
    });
  }

  private smiley(state: Smiley): void {
    const { smileyX: x, smileyY: y } = this.layout;
    const pressed = state === "smilePressed" || state === "scaredPressed";
    this.edge(x - 1, y - 1, 26, 26, 1, DARK, DARK);
    this.fill(x, y, 24, 24, FACE);
    if (pressed) this.pressed(x, y, 24, 24);
    else this.raised(x, y, 24, 24, 2);
    const name = state === "shades" ? "shades" : state.startsWith("smile") ? "smile" : "scared";
    const at = pressed ? 5 : 4;
    this.g.drawImage(this.pictures.get(name, FACE, facePixel), x + at, y + at);
  }

  private cell(c: SeenCell, owner: RGB | null): void {
    const x = this.layout.fieldX + 3 + CELL * c.x;
    const y = this.layout.fieldY + 3 + CELL * c.y;
    this.fill(x, y, CELL, CELL, FACE);
    if (c.state === "closed" || c.state === "flagged") {
      this.raised(x, y, CELL, CELL, 2);
      if (c.wrongFlag) this.g.drawImage(this.pictures.get("cell_wrong_bomb", owner ?? GREY, cellPixel), x + 2, y + 2);
      else if (c.state === "flagged") this.g.drawImage(this.pictures.get("cell_flagged", owner ?? GREY, cellPixel), x + 4, y + 3);
      return;
    }
    this.pressed(x, y, CELL, CELL);
    if (c.state === "pressed") return;
    if (owner) {
      const tint = FACE.map((f, i) => f + Math.trunc((owner[i]! - f) / 6)) as unknown as RGB;
      this.fill(x + 1, y + 1, 15, 15, tint);
    }
    if (c.mine) this.g.drawImage(this.pictures.get("cell_bomb", FACE, plainCellPixel), x + 2, y + 2);
    else if (c.number > 0)
      this.g.drawImage(this.pictures.get(`cell_${NUMBERS[c.number - 1]}`, FACE, plainCellPixel), x + 3, y + 3);
  }
}
