import { desk, make, onOpened, type Win } from "./windows.ts";
import { Gestures, fitted, kept, type Box, type Place } from "./touch.ts";

/** The three mouse buttons, numbered as in a MouseEvent. */
const MODES = [
  { button: 0, name: "Left click", does: "open" },
  { button: 1, name: "Middle click", does: "open around" },
  { button: 2, name: "Right click", does: "flag" },
];

export interface Clicks {
  /** Is this spot on the minefield window's picture? */
  over(target: EventTarget | null): boolean;
  press(button: number, x: number, y: number): void;
  /** Lets go without clicking. */
  cancel(): void;
  release(button: number, x: number, y: number): void;
}

/** Turned on by the first finger, or at once where fingers are the main way to point. */
export class Phone {
  on = false;
  private mode = 0;
  private place: Place = { x: 0, y: 0, scale: 1 };
  private bar = make("div", { className: "bar" });
  private modes = make("div", { className: "modes" }, this.bar);
  /** Goes from the game to the server window and back. */
  private swap = make("button", { hidden: true, onclick: () => this.look(this.shown === this.main ? this.otherWindow! : this.main) }, this.bar);
  private otherWindow: Win | null = null;
  /** The window that was last brought into view. */
  shown: Win;
  private onCanvas = false;

  constructor(private main: Win, private note: HTMLElement, private clicks: Clicks) {
    this.shown = main;
    const gestures = new Gestures(() => this.place, {
      down: (x, y) => {
        // A flag is placed when a button goes down, so that waits until this is surely a tap.
        if (this.onCanvas && this.mode !== 2) clicks.press(this.mode, x, y);
      },
      cancel: () => this.onCanvas && clicks.cancel(),
      tap: (x, y) => {
        if (!this.onCanvas) return;
        if (this.mode === 2) clicks.press(2, x, y);
        clicks.release(this.mode, x, y);
      },
      view: (p) => this.show(kept(p, this.content(), this.screen())),
    });
    const fingers = new Set<number>();
    const mine = (e: PointerEvent) => e.pointerType === "touch";
    window.addEventListener("pointerdown", (e) => {
      if (!mine(e)) return;
      this.turnOn();
      // Lists and text scroll by themselves. Boxes in front of everything stay put.
      const target = e.target as Element;
      if (!desk.contains(target) && target !== document.body && target !== document.documentElement) return;
      if (!fingers.size) {
        if (target.closest("textarea, .list, select")) return;
        this.onCanvas = clicks.over(target);
      }
      fingers.add(e.pointerId);
      gestures.down(e.pointerId, e.clientX, e.clientY);
    });
    window.addEventListener("pointermove", (e) => mine(e) && gestures.move(e.pointerId, e.clientX, e.clientY));
    window.addEventListener("pointerup", (e) => {
      if (fingers.delete(e.pointerId)) gestures.up(e.pointerId);
    });
    window.addEventListener("pointercancel", (e) => {
      if (fingers.delete(e.pointerId)) gestures.lost(e.pointerId);
    });
    // Otherwise the browser would also send mouse events for a tap on the minefield.
    window.addEventListener("touchstart", (e) => clicks.over(e.target) && e.preventDefault(), { passive: false });
    window.addEventListener("resize", () => this.on && this.show(kept(this.place, this.content(), this.screen())));
    onOpened((win) => this.on && this.look(win));
    if (matchMedia("(pointer: coarse)").matches) this.turnOn();
  }

  /** The server window, while there is one. */
  set other(win: Win | null) {
    this.otherWindow = win;
    this.swap.hidden = win === null;
    this.name();
  }
  private name(): void {
    this.swap.replaceChildren(make("b", { textContent: "Show" }), make("span", { textContent: this.shown === this.main ? "server" : "game" }));
  }

  /** Brings a window into view. */
  look(win: Win = this.main): void {
    if (!this.on) return;
    const e = win.element;
    // It may have closed again already, and then it has no size to fit.
    if (!e.isConnected) return;
    if (win.modal) {
      e.style.setProperty("zoom", String(Math.min(1.5, (innerWidth - 12) / e.offsetWidth)));
      return;
    }
    this.shown = win;
    this.name();
    win.raise();
    this.show(fitted(win.area, this.screen(), win === this.main ? 1.25 : 0.7));
  }

  private turnOn(): void {
    if (this.on) return;
    this.on = true;
    document.body.classList.add("phone");
    this.modes.setAttribute("role", "radiogroup");
    this.modes.setAttribute("aria-label", "What a tap does");
    for (const m of MODES) {
      const b = make("button", { onclick: () => this.pick(m.button) }, this.modes);
      b.setAttribute("role", "radio");
      make("b", { textContent: m.name }, b);
      make("span", { textContent: m.does }, b);
    }
    document.body.append(this.bar);
    this.pick(0);
    this.look();
  }
  private pick(mode: number): void {
    this.mode = mode;
    [...this.modes.children].forEach((b, i) => b.setAttribute("aria-checked", String(i === mode)));
  }

  private show(place: Place): void {
    this.place = place;
    desk.style.transform = `translate(${place.x}px, ${place.y}px) scale(${place.scale})`;
  }
  /** What is left between the note at the top and the buttons at the bottom. */
  private screen(): Box {
    const top = this.note.offsetHeight ? this.note.offsetTop + this.note.offsetHeight + 6 : 6;
    return { left: 6, top, width: innerWidth - 12, height: Math.max(80, innerHeight - this.bar.offsetHeight - top - 6) };
  }
  private content(): Box {
    const all = [...desk.children] as HTMLElement[];
    const left = Math.min(...all.map((e) => e.offsetLeft));
    const top = Math.min(...all.map((e) => e.offsetTop));
    const right = Math.max(...all.map((e) => e.offsetLeft + e.offsetWidth));
    const bottom = Math.max(...all.map((e) => e.offsetTop + e.offsetHeight));
    return { left, top, width: right - left, height: bottom - top };
  }
}
