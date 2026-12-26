import type { OpenGame } from "../program/transport.ts";

/**
 * What browsers and the go-between server say to each other. The server only passes game
 * messages along. The host's browser still decides everything.
 */
export type Up =
  | { k: "listen"; port: number }
  | { k: "unlisten"; port: number }
  /** What the list of open games says about it. */
  | ({ k: "describe" } & OpenGame)
  | { k: "connect"; port: number; id: string }
  | { k: "data"; id: string; m: object }
  | { k: "bye"; id: string };

export type Down =
  | { k: "listening"; port: number; ok: boolean }
  /** To the host: a player connected. */
  | { k: "open"; port: number; id: string }
  /** To the player. */
  | { k: "connected"; id: string }
  | { k: "refused"; id: string }
  | { k: "data"; id: string; m: unknown }
  | { k: "gone"; id: string; how: "closed" | "broken" };

/** One line of the stream. `s` counts up by one, so nothing is lost or repeated. */
export interface Line {
  s: number;
  f: Down;
}

/** People type it with spaces or capitals. Only the letters count. */
export const passwordLetters = (text: string) => text.toLowerCase().replace(/[^a-z]/g, "");
export const PASSWORD_LENGTH = 12;
