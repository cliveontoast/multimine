import type { Sheet } from "../rules/copy.ts";

/** Message numbers from network-protocol.md. Bodies travel as plain objects, not v27 bytes. */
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
  Score: 16,
  Left: 18,
  Checksum: 19,
  ChecksumReply: 20,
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
  | { type: 12; action: number; x: number; y: number; sheet: Sheet }
  | { type: 13; seed: number; height: number; width: number; mines: number; mode: number }
  | { type: 14 }
  | { type: 15 }
  | { type: 16; player: number; total: number }
  | { type: 18; player: number }
  | { type: 20; accepted: boolean }
  | { type: 22; player: number; text: string }
  | { type: 24; control: number; value: number | string }
  | ({ type: 26 } & Details);

export type ToServer =
  | ({ type: 2; serverNumber: number; version: number } & Identity)
  | { type: 7; name: string }
  | { type: 8; colour: number }
  | { type: 11; action: number; x: number; y: number }
  | { type: 19; checksum: number }
  | { type: 21; text: string }
  | { type: 25 };

const int = (v: unknown): v is number => Number.isInteger(v);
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
      return int(m.action) && int(m.x) && int(m.y) ? { type: 11, action: m.action, x: m.x, y: m.y } : null;
    case T.Checksum:
      return int(m.checksum) ? { type: 19, checksum: m.checksum } : null;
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
  const ok = (good: boolean) => (good ? (raw as ToPlayer) : null);
  switch (m.type) {
    case T.Refused:
      return ok(int(m.reason) && int(m.extra));
    case T.Request:
      return ok(int(m.serverNumber) && int(m.playerLimit) && m.playerLimit >= 1 && m.playerLimit <= 99);
    case T.Full:
    case T.ClicksCount:
    case T.End:
      return ok(true);
    case T.Accepted:
    case T.NewPlayer:
    case T.AnotherPlayer:
      return ok(player(m.player) && int(m.colour) && text(m.name));
    case T.Name:
      return ok(player(m.player) && text(m.name));
    case T.Colour:
      return ok(player(m.player) && int(m.colour));
    case T.Clicked: {
      const s = m.sheet ?? {};
      return ok(
        [2, 4, 5].includes(m.action) && int(m.x) && int(m.y) && player(s.clicker) && int(s.clickerPoints) &&
          (s.flagger === 0 || player(s.flagger)) && int(s.flaggerPoints),
      );
    }
    case T.NewGame:
      return ok([m.seed, m.height, m.width, m.mines, m.mode].every(int) && m.height <= 999 && m.width <= 999 && m.mines <= 999);
    case T.Score:
      return ok(player(m.player) && int(m.total));
    case T.Left:
      return ok(player(m.player));
    case T.ChecksumReply:
      return ok(typeof m.accepted === "boolean");
    case T.Chatted:
      return ok(int(m.player) && text(m.text));
    case T.Setting:
      return ok(int(m.control) && (int(m.value) || text(m.value)));
    case T.Details:
      return ok(
        text(m.serverName) && int(m.port) && int(m.preset) && int(m.mode) && typeof m.noGameOn === "boolean" &&
          typeof m.boxes === "object" && m.boxes !== null && BOXES.every((b) => text(m.boxes[b])),
      );
    default:
      return null;
  }
}

export const cleanName = (name: string) => name.replace(/[\0-\x1f]/g, "").slice(0, 31);
export const cleanChat = (chat: string) => chat.replace(/[\0-\x1f]/g, " ").slice(0, 99);
