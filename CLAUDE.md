# Multimine

Multiplayer Minesweeper for Windows, written by Clive Gout. Several players
share one minefield over the network, race to reveal cells, and score points
("deathmatch"). Chat, player colours and a Luigi easter egg (type `luigi`
while the minefield has focus) are built in.

This file is a reminder of where the project stands. Read it before changing
anything.

## Changes go in both versions

Clive's standing rule, 26 December 2026: a change that affects both versions
goes into both `src/` (C++) and `web/`. That means everything both have, such
as rules, bug fixes, texts, the version number and the About page. Something
that only one version has, such as phone controls, goes only there.

For the game's rules (24 December 2026): every change to the game's rules must
be made in **both** the C++ version and the web version, and the text must
always be updated with it. A rule change is not done until all of these match:

1. The C++ game (`src/`), with the scoring text in `GameControllerClient.cpp`.
2. The web game (`web/src/rules/`), with the scoring text in
   `web/src/program/texts.ts`.
3. The rulebook, `docs/rulebook.md`, where the rule gets its number (NEW-9 and
   so on), and the differences listed in `web/README.md`.
4. A test of the new rule.

If one thread can only change one version, it must hand the other half over,
with the exact wording, and tell Clive which version is still missing the change.
Notes that record what v27 really did keep the old rule.

## History

- **2003 (early): conceived.** The bundled README says the game was conceived
  in early 2003 as a way to learn C++ properly, along with the Win32 SDK and
  WinSock. Source file dates in the zip run from 2003-06-18 to 2003-09-09, and
  the LICENSE says "Copyright (c) 2003". (Clive remembers it as 2001/2002; the
  files themselves say 2003.)
- **Released versions 18 to 22.** `WHATS_NEW.txt` in `multimine.zip` lists
  versions 18 (first properly playable release, chat working) through 22
  (Luigi easter-egg voting). The repo has a `v22` tag on the binaries commit.
- **Hosting at the time.** Pages lived on the UWA student server
  (`tartarus.uwa.edu.au/~clive`). The source was kept in CVS on Clive's home
  machine (`toast.hopto.org`, see `bitmaps/CVS/Root` in the source zip). In
  Dec 2026 the Wayback Machine had only one capture of `~clive/` (25 Dec
  2003), and that capture is a 404. Its URL index was down, so other pages
  under `~clive/` could not be listed. Worth another look later.
- **C# port: not in this repo.** Clive later tried porting it to C#, and
  remembers that attempt possibly failing. No C# code is in this repository,
  on any branch, as of Dec 2026. If the port still exists it is somewhere
  else (another repo or a local folder).
- **2021-06-21: put on GitHub.** Three commits: LICENSE (MIT), the zipped
  original source, and the zipped original binaries.

## What is in the repo now

| Path | What it is |
| --- | --- |
| `src/` | The original C++ source, unzipped from `multimine-source.zip` (Dec 2026, unchanged, CRLF line endings kept): about 8,000 lines of `.cpp`/`.h`, a Visual C++ 6 project (`multimine.dsp`, `multimine.dsw`), resource script `Script1.rc`, an icon and `bitmaps/*.bmp` (with a leftover `bitmaps/CVS/` folder). |
| `multimine-source.zip` | The same source, as originally committed. Kept for reference. |
| `multimine.zip` | Built `multimine.exe` (Win32, about 212 KB) plus README, AUTHOR, BUGS, SQUASHED_BUGS, TODO, WHATS_NEW, REQUIREMENTS and sample `Player.nfo` / `Servers.nfo`. |
| `LICENSE` | MIT, 2003. |

The binaries and the 2003 text files are still only in `multimine.zip`. To
read them:

```sh
mkdir -p /tmp/mm && unzip -q multimine.zip -d /tmp/mm
```

Branches: `main` holds the untouched 2021 upload. Modernisation work goes
into `feature/modernise`; Clive wants `main` to get only something that
works well.

### Version mismatch

The source zip defines `MULTI_MINE_VERSION 20` (minimum compatible 19) in
`multimine.h`, but the binary and `WHATS_NEW.txt` are version 22. So the
source is a snapshot from slightly before the last release. Versions 21 and
22 changes (default cancel button fix, Luigi voting) may be missing from it.

### Code layout (`src/`)

Plain Win32 API, no MFC. Rendering uses GDI and GDI+ (`gdiplus.dll`).
Networking uses WinSock 2 with window-message notifications; the default
port is 4987.

- `multimine.cpp` / `multimine.h`: `WinMain`, window procs, dialogs, global
  constants (game types, difficulty levels, message IDs, port).
- Game model: `Minefield`, `Cell`, `DBlock`, `Score`, `Player`, `Smilie`,
  `DigitalDisplay`, `Digits`.
- Drawing: `GUI`, `BlockGUI`, `DBlockGUI`, `CellGUI`, `MinefieldGUI`,
  `SmilieGUI`, `DigitalDisplayGUI`, `Topbar`.
- Networking and game flow: `Network`, `MMPSocket`, `ListeningSocket`,
  `GameController` with `GameControllerServer` and `GameControllerClient`.
  One player hosts; the server holds the authoritative score.
- `SLList`: hand-rolled singly linked list.
- `bling.cpp` is empty.

Largest files: `multimine.cpp` (about 1,000 lines), `Network.cpp`,
`GameControllerClient.cpp`, `MMPSocket.cpp`, `GUI.cpp`.

### How a game works (things a port must keep)

- **Shared minefield by seed.** The server sends `seed`, size, mine count and
  game type (`mmpMSG_server_broadcast_begin_game` in `Network.h`). Each
  client calls `srand(seed)` and places mines with `rand()`
  (`Minefield::populate`), then sends a hash of its field back for the
  server to accept. So every client must use the same `rand()`. A port in
  another language or C runtime cannot play against the old exe unless it
  copies MSVC's `rand()`.
- **Wire format is raw C structs.** Messages in `Network.h` are sent as
  in-memory structs over TCP (an `MMP` enum names each type), so padding,
  `bool` size and byte order are part of the protocol. Chat is a fixed
  `char[100]`; names are 32 characters.
- **Server is authoritative for score.** Clicks go to the server, which
  broadcasts each click with the updated score sheet (the fix for bug 5).
- **Files in the working folder.** `Player.nfo` (last name and colour),
  `Servers.nfo` (recent servers) and `chat-log.txt` are read and written
  next to the exe.
- **Luigi dialog is a stub here.** In this source the yes/no buttons only
  close the dialog (the "connect to toast.hopto.org" is a comment). The
  real voting arrived in v22, which this source predates.

## Build state

- **Not built since 2003.** The only build files are the Visual C++ 6
  `.dsp`/`.dsw`. There is no CMake, no Makefile, no CI and no tests.
- Building today would mean importing the `.dsp` into a modern Visual
  Studio, or writing a CMake file, on Windows. Known blockers:
  - `multimine.h` includes `<iostream.h>`, the pre-standard header that
    modern MSVC no longer ships.
  - The `.dsp` links WinSock from a hard-coded path,
    `D:\Microsoft SDK\Lib\WS2_32.Lib`. Use `ws2_32.lib` instead. GDI+ is
    linked with `#pragma comment(lib, "gdiplus")`.
  - Expect other old-compiler fixes (string literals passed as `char*`,
    loose casts in window procs).
- It is Windows-only. On Linux or macOS, the shipped `multimine.exe` may run
  under Wine; that has not been tried.

## Known issues and ideas (from the 2003 text files)

- `BUGS.txt` is empty; `SQUASHED_BUGS.txt` records bugs 1 to 10 as fixed.
- `TODO.txt`: team game modes (a `CAPTURE_THE_FLAG` constant exists but is
  unused), a dedicated server in ANSI C, a central server, and handling
  players who stop clicking.
- 256 and 16-bit colour modes are untested.

## AI-DLC

PR #1 (merged into `feature/modernise`) added AI-DLC 2.11.5
(awslabs/aidlc-workflows) under `.claude/` and `aidlc/`, including its own
`.claude/CLAUDE.md`. This root `CLAUDE.md` is separate
and describes the project; the AI-DLC one describes the workflow. Its setup
step had not been run as of Dec 2026.

## Open questions

- Where is the C# port, and how far did it get?
- Is there a later copy of the source at version 22? (`src/` is version 20.)
- Next step: decide whether to revive the C++ (modern VS or CMake build),
  restart the C# port, or rewrite in something else.
