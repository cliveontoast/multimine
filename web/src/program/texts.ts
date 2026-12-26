/** The version people see, the same as the C++ version's. */
export const VERSION = 29;
/** The number that joining checks. Add one when the messages change. Pages already went out with 30 and 31. */
export const JOIN_VERSION = 31;
export const DEFAULT_PORT = 14988;
export const START_DELAY = 5000;

export const PRESETS = [
  { name: "Beginner", width: 9, height: 9, mines: 10 },
  { name: "Intermediate", width: 16, height: 16, mines: 40 },
  { name: "Expert", width: 30, height: 16, mines: 99 },
  { name: "Super Duper", width: 30, height: 30, mines: 200 },
];
export const MODES = ["Death match", "Tournament", "3BV"];
/** Who knows where the mines are. New: v27 was always full trust. */
export const Trust = { Zero: 0, Full: 1 } as const;
export const TRUSTS = [
  { name: "Zero trust", text: "Only the host knows where the mines are. Cells you open show when the host answers." },
  { name: "Full trust", text: "Every player's game knows where the mines are. Your clicks show at once." },
];

type Message = [title: string, text: string];

/** Texts keep the original wording and spelling. */
export const MESSAGES = {
  emptyName: ["Small name no?", "Your chosen name... is so small!"],
  playerFile: [
    "Average Error",
    "Could not write player settings to the file.\n\nThis just your player settings will not be remembered next time you load Multimine.",
  ],
  serversFile: [
    "Mini Error",
    "The server could not be written to its storage location. Do not worry too much, it just means more typing for you.",
  ],
  playing: ["Server is currently playing a game.. give it a few minutes", "Try again soon"],
  gameInProgress: ["Game in progress", "Wait a bit.. maybe the game will end."],
  serverClosed: ["server closed", "Server closed"],
  serverBroke: ["Server stopped", "Server closed connection"],
  badLimit: ["Please enter a valid number", "bad input"],
  badPort: ["Please enter a valid port (0 - 65535)", "bad input"],
  failedChecks: ["Could not start server", "Failed pre-system checks."],
  failedListen: ["Could not start server", "Failed to Start Server"],
  badBoard: ["Game creation error", "Please choose a larger arena, or fewer mines"],
} satisfies Record<string, Message>;

export const beforeConnecting = (place: string): Message => [
  place,
  "This client successfully connected to server (above).\nFor testing, load a new multimine and connect to the\nserver text on the title of this window.",
];
export const networkError = (what: string): Message => ["Network Error", `Socket Error: ${what}`];

export function refusal(reason: number, extra: number): Message {
  switch (reason) {
    case 0:
      return ["Server full", `The server now has ${extra} and is full. Please try again later`];
    case 1:
      return [
        "Server uses different version",
        `The server is multimine version ${extra}. You are using version ${JOIN_VERSION} Please get the ${extra > JOIN_VERSION ? "newer" : "older"} version or find another server.`,
      ];
    case 2:
      return [
        "Server rejects hash",
        `The server has a different hash to ${extra}. The most likely cause is bad transmittion. If you are paranoid, perhaps someone is packet sniffing or something.`,
      ];
    default:
      return MESSAGES.playing as Message;
  }
}

export const won = (name: string, score: number, shared: boolean) =>
  `${name} ${shared ? "shares first place" : "wins"} with ${score} ${score === 1 ? "point" : "points"}`;
export const freeMine = (left: number) =>
  `That mine cost you nothing. ${left === 0 ? "The next one will." : `Free mines left until you open a safe cell: ${left}`}`;

export const SCORING_TEXT = `5 pts for flagging a square
-40 for an incorrect flag at the end of the game
-30 if someone clicks on your flag at it turns out the cell does not contain a mine
-20 for clicking on a mine
+x if you reveal a cell with x neighbouring mines.
0 pts for revealing a nothing square and any squares it reveals.
That also opens other players' flags, as if you had clicked on them.
Mines are free until you open your first safe square, for 5 mines at most.
The game ends when every safe square is open, or when every square is open or flagged, even if a flag is wrong.
The number after the time is how many safe squares are left to open.`;
