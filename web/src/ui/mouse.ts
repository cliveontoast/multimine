import { Action, LEFT, MIDDLE } from "../rules/copy.ts";
import type { SmileyEvent } from "./smiley.ts";

/** The parts of a browser MouseEvent that matter. */
export interface MouseFacts {
  type: "mousedown" | "mouseup" | "mousemove";
  button: number;
  buttons: number;
  shiftKey: boolean;
  ctrlKey: boolean;
}

export interface GameMouse {
  action: number;
  buttons: number;
  smiley(inside: boolean): SmileyEvent | null;
}

const [B_LEFT, B_RIGHT, B_MIDDLE] = [1, 2, 4];

/** Turns a mouse event into an action (spec-screens section 6). Null means it is ignored. */
export function translate(e: MouseFacts): GameMouse | null {
  // "Held" does not count the button that caused the event.
  const own = e.type === "mousemove" ? 0 : ([B_LEFT, B_MIDDLE, B_RIGHT][e.button] ?? 0);
  const held = e.buttons & ~own;
  const left = (held & B_LEFT) !== 0;
  const right = (held & B_RIGHT) !== 0;
  const middle = (held & B_MIDDLE) !== 0;

  const chordDown: GameMouse = { action: Action.ChordDown, buttons: 0, smiley: () => ({ kind: "chordDown" }) };
  const chordUp: GameMouse = {
    action: Action.Chord,
    buttons: 0,
    smiley: () => ({ kind: "chordUp", leftHeld: left, rightHeld: right }),
  };

  if (e.type === "mousemove") {
    const plain = !e.shiftKey && !e.ctrlKey;
    const buttons = middle || (plain && left && right) ? MIDDLE : plain && left ? LEFT : 0;
    if (buttons === 0) return null;
    return { action: Action.Move, buttons, smiley: (inside) => ({ kind: "move", inside, leftHeld: left }) };
  }
  const down = e.type === "mousedown";
  switch (own) {
    case B_LEFT:
      if (right) return down ? chordDown : chordUp;
      return down
        ? { action: Action.LeftDown, buttons: 0, smiley: (inside) => ({ kind: "leftDown", inside }) }
        : { action: Action.Open, buttons: 0, smiley: () => ({ kind: "leftUp", middleHeld: middle }) };
    case B_MIDDLE:
      return down ? chordDown : chordUp;
    case B_RIGHT:
      if (left) return down ? chordDown : chordUp;
      return { action: down ? Action.Flag : Action.RightUp, buttons: 0, smiley: () => null };
    default:
      return null;
  }
}
