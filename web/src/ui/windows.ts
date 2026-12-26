/** A small desktop: windows with a title that can be dragged, and dialogs laid out in dialog units. */
import type { Box } from "./touch.ts";

// MS Sans Serif 8 point has an average letter of 6 by 13 pixels.
const X = 6 / 4;
const Y = 13 / 8;

export function make<K extends keyof HTMLElementTagNameMap>(
  tag: K,
  properties: Partial<HTMLElementTagNameMap[K]> = {},
  parent?: HTMLElement,
): HTMLElementTagNameMap[K] {
  const e = Object.assign(document.createElement(tag), properties);
  parent?.append(e);
  return e;
}

/** Holds every window that isn't in front of all the others. A phone moves and zooms it as a whole. */
export const desk = make("div", { className: "desk" }, document.body);
const watchers: ((win: Win) => void)[] = [];
export const onOpened = (run: (win: Win) => void) => void watchers.push(run);

let top = 1;

export interface WindowOptions {
  title: string | null;
  /** Blocks everything behind it. */
  modal?: boolean;
  /** The cross. Leave out for no cross. */
  onClose?: () => void;
  onMinimise?: () => void;
  at?: [number, number];
}

export class Win {
  readonly element = make("div", { className: "window" });
  readonly content = make("div", { className: "content" });
  /** The person has dragged it, so it stays where they put it. */
  dragged = false;
  private titleText: HTMLElement | null = null;
  private shade: HTMLElement | null = null;

  constructor(options: WindowOptions) {
    const { element } = this;
    element.tabIndex = -1;
    if (options.title !== null) {
      element.setAttribute("role", "dialog");
      element.setAttribute("aria-label", options.title);
      const bar = make("div", { className: "title" }, element);
      this.titleText = make("span", { textContent: options.title }, bar);
      if (options.onMinimise) make("button", { textContent: "_", title: "Minimise", onclick: options.onMinimise }, bar);
      if (options.onClose) make("button", { textContent: "×", title: "Close", onclick: options.onClose }, bar);
      this.draggable(bar);
    }
    element.append(this.content);
    element.addEventListener("mousedown", () => this.raise());
    if (options.modal) {
      this.shade = make("div", { className: "shade" }, document.body);
      this.shade.append(element);
      this.shade.style.zIndex = String(100000 + ++top);
    } else desk.append(element);
    if (options.modal && !options.at) {
      element.classList.add("centred");
    } else {
      const [x, y] = options.at ?? [20, 40];
      this.moveTo({ left: x, top: y });
    }
    this.raise();
    element.focus();
    // After the window has its contents.
    queueMicrotask(() => watchers.forEach((run) => run(this)));
  }

  /** In front of everything, and not on the desk. */
  get modal(): boolean {
    return this.shade !== null;
  }
  set title(text: string) {
    if (this.titleText) this.titleText.textContent = text;
    this.element.setAttribute("aria-label", text);
  }
  /** Its place on the desk. */
  get area(): Box {
    const { offsetLeft: left, offsetTop: top, offsetWidth: width, offsetHeight: height } = this.element;
    return { left, top, width, height };
  }
  moveTo({ left, top }: { left: number; top: number }): void {
    this.element.style.left = `${left}px`;
    this.element.style.top = `${top}px`;
  }
  raise(): void {
    if (!this.shade) this.element.style.zIndex = String(++top);
  }
  close(): void {
    (this.shade ?? this.element).remove();
  }

  private draggable(bar: HTMLElement): void {
    bar.addEventListener("pointerdown", (e) => {
      // A finger moves the whole view instead, except for boxes in front of everything.
      if (e.target instanceof HTMLButtonElement || (e.pointerType === "touch" && !this.shade)) return;
      const box = this.element.getBoundingClientRect();
      const [dx, dy] = [e.clientX - box.left, e.clientY - box.top];
      bar.setPointerCapture(e.pointerId);
      const move = (m: PointerEvent) => {
        this.dragged = true;
        this.element.classList.remove("centred");
        const base = this.shade ? { left: 0, top: 0 } : desk.getBoundingClientRect();
        const scale = box.width / this.element.offsetWidth;
        this.element.style.left = `${(m.clientX - dx - base.left) / scale}px`;
        this.element.style.top = `${Math.max(0, (m.clientY - dy - base.top) / scale)}px`;
      };
      bar.addEventListener("pointermove", move);
      bar.addEventListener("lostpointercapture", () => bar.removeEventListener("pointermove", move), { once: true });
    });
  }
}

type Place = [x: number, y: number, width: number, height: number];

/** A window whose controls are placed in dialog units. */
export class Dialog extends Win {
  constructor(options: WindowOptions, width: number, height: number) {
    super(options);
    this.content.classList.add("dialog");
    this.content.style.width = `${width * X}px`;
    this.content.style.height = `${height * Y}px`;
  }

  place<T extends HTMLElement>(control: T, [x, y, w, h]: Place): T {
    Object.assign(control.style, { left: `${x * X}px`, top: `${y * Y}px`, width: `${w * X}px`, height: `${h * Y}px` });
    this.content.append(control);
    return control;
  }
  text(text: string, at: Place, align = "left"): HTMLElement {
    const e = this.place(make("div", { className: "text", textContent: text }), at);
    e.style.textAlign = align;
    // One-line labels never wrap; a label too wide for its place spills out on its open side.
    if (at[3] <= 12) e.classList.add("one-line");
    if (align === "right") e.style.justifyContent = "flex-end";
    return e;
  }
  right(text: string, at: Place): HTMLElement {
    return this.text(text, at, "right");
  }
  frame(text: string, at: Place): void {
    const e = this.place(make("div", { className: "frame" }), at);
    make("span", { textContent: text }, e);
  }
  button(text: string, at: Place, onclick?: () => void): HTMLButtonElement {
    return this.place(make("button", { textContent: text, onclick: onclick ?? null }), at);
  }
  box(label: string, at: Place, maxLength: number, digitsOnly = false): HTMLInputElement {
    const e = this.place(make("input", { type: "text", maxLength, autocomplete: "off" }), at);
    e.setAttribute("aria-label", label);
    if (digitsOnly)
      e.addEventListener("input", () => {
        const only = e.value.replace(/\D/g, "");
        if (only !== e.value) e.value = only;
      });
    return e;
  }
  /** The height given in a dialog includes the open list, so only the width is used. */
  dropDown(label: string, [x, y, w]: Place, entries: string[]): HTMLSelectElement {
    const e = this.place(make("select"), [x, y, w, 13]);
    e.setAttribute("aria-label", label);
    entries.forEach((text, i) => make("option", { textContent: text, value: String(i) }, e));
    return e;
  }
}

/** A message box. The answer resolves when it is closed. */
export function messageBox(title: string, text: string): Promise<void> {
  return new Promise((done) => {
    const finish = () => {
      win.close();
      done();
    };
    const win = new Win({ title, modal: true, onClose: finish });
    win.content.classList.add("message");
    make("p", { textContent: text }, win.content);
    make("button", { textContent: "OK", onclick: finish }, win.content).focus();
  });
}
