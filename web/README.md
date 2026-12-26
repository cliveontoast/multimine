# Multimine in a browser

Multimine, written again in TypeScript from the written notes about v27 alone. Several tabs of one browser can play together. What the notes left open is in [GAPS.md](GAPS.md).

## Run and test

You need [Bun](https://bun.sh) 1.4. There are no packages to install.

| Command | Does |
|---|---|
| `bun test` | Runs every test, 6,000 random games included. [test/README.md](test/README.md) says what is covered. |
| `bun serve.ts` | Builds the page and serves it at `http://127.0.0.1:8027`, to this computer only. `PORT` changes the port. |
| `bun build.ts` | Makes `dist/`, a plain static site |

To play, choose Game, Create Server, Start Server. In a second tab, follow "open another player", then choose Game, Join Server, pick the game in the list and press Join. Back in the first tab, press Start game.

All tabs must use the same address: `localhost` and `127.0.0.1` can't see each other.

`?folder=2` in the address stands for the folder the old program was started from. Each folder has its own `Player.nfo` and `Servers.nfo` in browser storage.

## Can two computers connect?

[connection-test.html](connection-test.html) checks whether two computers can connect straight to each other over WebRTC. It is one file, separate from the game. Open it from disk on two different networks and swap the two codes by chat. Two tabs on one computer only show that the page works.

## Where things are

| Folder | Holds |
|---|---|
| `src/rules` | Random numbers, board, the real game (`game.ts`) and what one player sees (`view.ts`) |
| `src/program` | Hosting, joining, chat, files, and the two transports |
| `src/ui` | Drawing, mouse, menu and dialogs |
| `test/vectors` | The recorded data, unchanged |
| `test/v27` | A model of v27 with its bugs, only for the tests |

For WebRTC, write a new `Transport` (`src/program/transport.ts`) and pass it to `Host` and `Player` in `src/ui/main.ts`.

## Play from anywhere

`bun build-online.ts` makes `dist-online/`: the page and a small go-between server that needs only Node.js 20 or later. Every player's browser talks to it over ordinary web requests. The host's browser still runs the game. The server only passes messages on, and forgets everything when it stops.

- **Password:** the server needs `MULTIMINE_PASSWORD`, at least 12 letters, and will not start without it. Capitals and spaces don't matter. Never put it in the repo.
- **Azure:** see [Put it on Azure](#put-it-on-azure).
- **At home:** set `MULTIMINE_PASSWORD` and `PORT`, then run `bun dist-online/server.mjs`. This is plain http, so the password can be read on the way.
- **Several games at once.** The Join window lists the open games, with their names, players and whether they are playing. Start Server takes the next free port when somebody else is hosting on the one in the box, so nobody can keep the others from playing. The C++ version has no such list, because there each host has a computer and a port of their own.

A six-player game used about 2 KB of the daily allowance per click on a test PC, before Azure adds its own headers.

## Put it on Azure

You need an Azure subscription. The site uses only the Free F1 plan, which stops at its daily limit (60 minutes of processing, 165 MB sent) and doesn't charge.

### 1. Build the zip

Commit your changes first, because the About page shows the commit. A `+` after it means that something in `web/` wasn't committed. Then, in Command Prompt, from the repo's folder:

```bat
cd web
bun build-online.ts
C:\Windows\System32\tar.exe -a -c -f multimine-online.zip -C dist-online .
```

Use that `tar.exe` by its full name, because the one that comes with Git doesn't make zips. On Linux or a Mac, the last line is `(cd dist-online && zip -qr ../multimine-online.zip .)`, after deleting any older zip.

### 2. Upload it

1. Open [Azure Cloud Shell](https://portal.azure.com/#cloudshell/) and sign in.
2. If it asks, choose **Bash**, then **No storage account required** and your subscription. If it's already open in PowerShell, switch to Bash.
3. Choose **Manage files**, **Upload**, and pick `multimine-online.zip`. You can also drag the file into the window.

### 3. Put it online

The first time, run this in Cloud Shell:

```sh
unzip -o multimine-online.zip -d multimine && bash multimine/setup-azure.sh
```

It makes the site, then shows its address and password. Keep the password out of the repo.

To update the site, build and upload a new zip, then run the same command. The address and password stay the same. To say which site to overwrite, add its name. The script stops if that site isn't there:

```sh
unzip -o multimine-online.zip -d multimine && bash multimine/setup-azure.sh multimine-xxxxxx
```

To check an update, reload the page and choose Help, About Multi-mine. It shows the commit that the zip was built from.

### Take it off again

Upload the zip again if Cloud Shell no longer has it, because a session without storage forgets its files. Then run this. It shows what it will delete and asks first:

```sh
unzip -o multimine-online.zip -d multimine && bash multimine/remove-azure.sh
```

## On a phone

The first touch turns this on. Tap to click, slide one finger to move the view, and use two fingers to zoom and move. Three buttons at the bottom choose what a tap does: left click (open), middle click (open around) or right click (flag). A slide or a zoom never clicks. In a server, a fourth button goes from the game to the server window and back.

On a computer the server window sits beside the board, or below it when the screen is too narrow for both, and then the page scrolls. A window that you have dragged stays where you put it, unless the board covers it.

## Different from v27 on purpose

Clive decided on 24 December 2026 that this version need not match v27, so its bugs are fixed. That covers BUG-1 to BUG-27 in the rulebook.

- **The host decides.** v27 sent everyone the board and each program replayed the clicks, so screens could drift apart. Here the host sends the cells that changed and the new scores.
- **Trust (NEW-2)** is the host's choice in the server window. In a zero-trust game only the host's page knows where the mines are, and a cell you open shows when the host answers. Your flags show at once. Its mines come from the browser's random numbers for security, not from a seed, so nobody can work them out. In a full-trust game every page knows, and your click shows at once. If the host's answer differs, it replaces what you saw.
- **A spread opens other players' flags (NEW-1)**, scored as if you had clicked on them.
- **Version 29's other new rules** are here too: the winner is named (NEW-3), wrong flags are crossed out at the end (NEW-4), 3BV games pay the true 3BV (NEW-5), "Stop game" takes the wrong-flag penalties (NEW-6), and up to 5 mines are free until you open your first safe cell (NEW-7).
- **The game ends when every safe cell is open (NEW-8).** In v27 a wrong flag on the last safe cell also ended it.
- **It also ends when every cell is claimed (BUG-32)**, open or flagged, mines included, even if a flag is wrong. The wrong flags are crossed out and pay the end-of-game penalty, in all three game types. A closed cell without a flag keeps the game going.
- **Cells left (NEW-9).** The number after the time, at the right end of the top row, is how many safe cells are still to be opened. The game ends at 0. A safe cell under a wrong flag still counts, and more than 999 shows as 999. A window for a board narrower than 15 columns is 47 pixels wider than v27's, to make room.
- **A word under each number (NEW-11)** to the right of the smiley: "flagged", "timer" and "remaining", as text that stays sharp when zoomed. The top bar is 12 pixels taller to make room.
- **Everyone gets sunglasses when the game ends (NEW-10)**, as in v27, also after "Stop game". For a few days only the winner did.
- **Scoring is otherwise v27's**, odd spread scoring included (SCORE-4). `test/rules.test.ts` plays 1,500 random games against a model of v27, kept in `test/v27`, to check it, each until NEW-1 first matters. In 3BV it compares only the cells, because NEW-5 changes the scores.
- **Joining during the countdown** gets you into that game. Joining later means waiting, with a practice board that works.
- **The practice board takes flags (NEW-12).** A right click there places and removes a flag, as in a game, the counter counts them, and an open-around click uses them. The board works again after you leave a server.
- **A board too big for the screen** scrolls (BUG-19).
- **Its own messages:** this can't play with the C++ program. Both show version 29, but joining checks a separate number (`JOIN_VERSION`). The About page also shows the commit it was built from. A `+` after that means `web/` had changes that weren't committed.
- **Hosting:** Start Server puts both lists back to their first entry. The host sees no "Server closed" message when closing the server window.
- **Windows:** Join, "Get ready" and message boxes don't block the same windows as in v27.
- **Luigi's buttons** only close the box. They don't open the old web page.

## Missing

- A type check in `bun test`. The code in `src` passed one by hand on 24 December 2026, with TypeScript 6.0.3.
