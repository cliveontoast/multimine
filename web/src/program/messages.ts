import type { Change } from "../rules/view.ts";

/**
 * Message numbers from network-protocol.md. Bodies travel as plain objects, not v27 bytes.
 * The host's answers decide everything, so v27's board check (19, 20) is not needed (BUG-26).
 * Players get the seed only in a full-trust game.
 */
export const T = {
  Refused: 0,
  Request: 1,
  Reply: 2,
  Full: 3,
  Accepted: 4,
  NewPlayer: 5,
  AnotherPlayer: 6,
  ChangeName: 7,
  ChangeColour: 8,
  Name: 9,
  Colour: 10,
  Click: 11,
  Clicked: 12,
  NewGame: 13,
  ClicksCount: 14,
  End: 15,
  Left: 18,
  Chat: 21,
  Chatted: 22,
  Setting: 24,
  AskDetails: 25,
  Details: 26,
} as const;

/** Numbers of the controls in message 24. */
export const Control = {
  height: 1025,
  preset: 1026,
  mines: 1027,
  width: 1028,
  mode: 1029,
  minePenalty: 1030,
  wrongFlagPenalty: 1033,
  multiplier: 1034,
  flagPoints: 1035,
  endPenalty: 1036,
  /** New: v27 had no such setting. */
  trust: 1037,
} as const;

/** The settings that are typed in boxes. They are kept as text, as in the original windows. */
export const BOXES = [
  "height",
  "width",
  "mines",
  "minePenalty",
  "wrongFlagPenalty",
  "multiplier",
  "flagPoints",
  "endPenalty",
] as const;
export type Box = (typeof BOXES)[number];
export type Boxes = Record<Box, string>;

export interface Identity {
  colour: number;
  name: string;
}
export interface NumberedIdentity extends Identity {
  player: number;
}
export interface Details {
  serverName: string;
  port: number;
  preset: number;
  mode: number;
  trust: number;
  boxes: Boxes;
  noGameOn: boolean;
}

export type ToPlayer =
  | { type: 0; reason: number; extra: number }
  | { type: 1; serverNumber: number; playerLimit: number }
  | { type: 3 }
  | ({ type: 4 | 5 | 6 } & NumberedIdentity)
  | { type: 9; player: number; name: string }
  | { type: 10; player: number; colour: number }
  /** `answered` is the number of the receiver's own click that this answers, or 0. */
  | ({ type: 12; answered: number } & Change)
  | { type: 13; width: number; height: number; board: { mines: number; seed: number } | null }
  | { type: 14 }
  /** Nobody wins when the game never began or the server stops. */
  | { type: 15; wrongFlags: number[]; totals: Change["totals"]; winners: number[] }
  | { type: 18; player: number }
  | { type: 22; player: number; text: string }
  | { type: 24; control: number; value: number | string }
  | ({ type: 26 } & Details);

export type ToServer =
  | ({ type: 2; serverNumber: number; version: number } & Identity)
  | { type: 7; name: string }
  | { type: 8; colour: number }
  | { type: 11; id: number; action: number; x: number; y: number }
  | { type: 21; text: string }
  | { type: 25 };

const int = (v: unknown): v is number => Number.isInteger(v);
const ints = (v: unknown): v is number[] => Array.isArray(v) && v.every(int);
const text = (v: unknown): v is string => typeof v === "string";

/** Checks a message that came from outside. Null means unknown or damaged. */
export function readToServer(raw: unknown): ToServer | null {
  if (typeof raw !== "object" || raw === null) return null;
  const m = raw as Record<string, unknown>;
  switch (m.type) {
    case T.Reply:
      return int(m.colour) && text(m.name) && int(m.serverNumber) && int(m.version)
        ? { type: 2, colour: m.colour & 0xffffff, name: cleanName(m.name), serverNumber: m.serverNumber, version: m.version }
        : null;
    case T.ChangeName:
      return text(m.name) ? { type: 7, name: cleanName(m.name) } : null;
    case T.ChangeColour:
      return int(m.colour) ? { type: 8, colour: m.colour & 0xffffff } : null;
    case T.Click:
      return int(m.id) && int(m.action) && int(m.x) && int(m.y) ? { type: 11, id: m.id, action: m.action, x: m.x, y: m.y } : null;
    case T.Chat:
      return text(m.text) ? { type: 21, text: cleanChat(m.text) } : null;
    case T.AskDetails:
      return { type: 25 };
    default:
      return null;
  }
}

/** The same for a player, who also must not trust numbers from the server. */
export function readToPlayer(raw: unknown, playerLimit: number): ToPlayer | null {
  if (typeof raw !== "object" || raw === null) return null;
  const m = raw as Record<string, any>;
  const player = (v: unknown): v is number => int(v) && v >= 1 && v <= playerLimit;
  const totals = (v: unknown) => Array.isArray(v) && v.every((t: unknown) => ints(t) && t.length === 2 && player(t[0]));
  const ok = (good: boolean) => (good ? (raw as ToPlayer) : null);
  switch (m.type) {
    case T.Refused:
      return ok(int(m.reason) && int(m.extra));
    case T.Request:
      return ok(int(m.serverNumber) && int(m.playerLimit) && m.playerLimit >= 1 && m.playerLimit <= 99);
    case T.Full:
    case T.ClicksCount:
      return ok(true);
    case T.End:
      return ok(ints(m.wrongFlags) && totals(m.totals) && ints(m.winners) && m.winners.every(player));
    case T.Accepted:
    case T.NewPlayer:
    case T.AnotherPlayer:
      return ok(player(m.player) && int(m.colour) && text(m.name));
    case T.Name:
      return ok(player(m.player) && text(m.name));
    case T.Colour:
      return ok(player(m.player) && int(m.colour));
    case T.Clicked:
      return ok(
        int(m.answered) && player(m.player) && ["closed", "flagged", "open"].includes(m.state) && ints(m.cells) && ints(m.numbers) &&
          m.numbers.length === (m.state === "open" ? m.cells.length : 0) && m.numbers.every((n) => n >= 0 && n <= 9) &&
          totals(m.totals),
      );
    case T.NewGame:
      return ok(
        [m.width, m.height].every((v) => int(v) && v >= 1 && v <= 999) &&
          (m.board === null || (int(m.board?.seed) && int(m.board.mines) && m.board.mines >= 0 && m.board.mines < m.width * m.height)),
      );
    case T.Left:
      return ok(player(m.player));
    case T.Chatted:
      return ok(int(m.player) && text(m.text));
    case T.Setting:
      return ok(int(m.control) && (int(m.value) || text(m.value)));
    case T.Details:
      return ok(
        text(m.serverName) && int(m.port) && int(m.preset) && int(m.mode) && int(m.trust) && typeof m.noGameOn === "boolean" &&
          typeof m.boxes === "object" && m.boxes !== null && BOXES.every((b) => text(m.boxes[b])),
      );
    default:
      return null;
  }
}

export const cleanName = (name: string) => name.replace(/[\0-\x1f]/g, "").slice(0, 31);
export const cleanChat = (chat: string) => chat.replace(/[\0-\x1f]/g, " ").slice(0, 99);
