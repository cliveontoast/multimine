# Multimine in a browser

Multimine v27, written again in TypeScript from the written notes alone. Several tabs of one browser can play together. What the notes left open is in [GAPS.md](GAPS.md).

## Run and test

You need [Bun](https://bun.sh) 1.4. There are no packages to install.

| Command | Does |
|---|---|
| `bun test` | Runs every test, including the 70 recorded games and 34 recorded boards |
| `bun serve.ts` | Builds the page and serves it at `http://127.0.0.1:8027`, to this computer only. `PORT` changes the port. |
| `bun build.ts` | Makes `dist/`, a plain static site |

To play, choose Game, Create Server, Start Server. In a second tab, follow "open another player", then choose Game, Join Server, Join. Back in the first tab, press Start game.

All tabs must use the same address: `localhost` and `127.0.0.1` can't see each other.

`?folder=2` in the address stands for the folder the old program was started from. Each folder has its own `Player.nfo` and `Servers.nfo` in browser storage.

## Where things are

| Folder | Holds |
|---|---|
| `src/rules` | Random numbers, board, clicks, scores, server and client copies |
| `src/program` | Hosting, joining, chat, files, and the two transports |
| `src/ui` | Drawing, mouse, menu and dialogs |
| `test/vectors` | The recorded data, unchanged |

For WebRTC, write a new `Transport` (`src/program/transport.ts`) and pass it to `Host` and `Player` in `src/ui/main.ts`.

## Different from v27 on purpose

- **Crashes and security holes are closed:** BUG-9, 12, 13, 16, 17, 18, 23 and BOARD-10, and messages are checked on both sides.
- **Also changed:** a full server says so (BUG-6) and you can try again (BUG-20). Joiners see a multiplier such as 1.5 (BUG-21). The right name leaves the player list (BUG-22). A board too big for the screen scrolls (BUG-19).
- **Every other listed bug is kept.**
- **Not v27 bytes:** messages have v27's numbers and order, but travel as objects. This can't play with the old program.
- **Hosting:** Start Server puts both lists back to their first entry. The host sees no "Server closed" message when closing the server window.
- **Windows:** Join, "Get ready" and message boxes don't block the same windows as in v27.
- **Luigi's buttons** only close the box. They don't open the old web page.

## Missing

- Play between computers.
- Touch screens.
- A type check in `bun test`. The code in `src` passed one by hand on 24 December 2026, with TypeScript 6.0.3.
