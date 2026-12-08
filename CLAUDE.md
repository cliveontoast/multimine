# Multimine

Multiplayer Minesweeper for Windows, written by Clive Gout. Several players
share one minefield over the network, race to reveal cells, and score points
("deathmatch"). Chat, player colours and a Luigi easter egg (type `luigi`
while the minefield has focus) are built in.

This file is a reminder of where the project stands. Read it before changing
anything.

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
| `multimine-source.zip` | Original C++ source: 91 files, about 8,000 lines of `.cpp`/`.h`, a Visual C++ 6 project (`multimine.dsp`, `multimine.dsw`), resource script `Script1.rc`, an icon and `bitmaps/*.bmp`. |
| `multimine.zip` | Built `multimine.exe` (Win32, about 212 KB) plus README, AUTHOR, BUGS, SQUASHED_BUGS, TODO, WHATS_NEW, REQUIREMENTS and sample `Player.nfo` / `Servers.nfo`. |
| `LICENSE` | MIT, 2003. |

Nothing is unzipped in the tree. To look at the code:

```sh
mkdir -p /tmp/mm && unzip -q multimine-source.zip -d /tmp/mm/src && unzip -q multimine.zip -d /tmp/mm/bin
```

### Version mismatch

The source zip defines `MULTI_MINE_VERSION 20` (minimum compatible 19) in
`multimine.h`, but the binary and `WHATS_NEW.txt` are version 22. So the
source is a snapshot from slightly before the last release. Versions 21 and
22 changes (default cancel button fix, Luigi voting) may be missing from it.

### Code layout (inside `multimine-source.zip`)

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

## Build state

- **Not built since 2003.** The only build files are the Visual C++ 6
  `.dsp`/`.dsw`. There is no CMake, no Makefile, no CI and no tests.
- Building today would mean importing the `.dsp` into a modern Visual
  Studio, or writing a CMake file, on Windows. Expect fixes for old-compiler
  C++ (pre-standard idioms, `char`/`wchar_t` mixing).
- It is Windows-only. On Linux or macOS, the shipped `multimine.exe` may run
  under Wine; that has not been tried.

## Known issues and ideas (from the 2003 text files)

- `BUGS.txt` is empty; `SQUASHED_BUGS.txt` records bugs 1 to 10 as fixed.
- `TODO.txt`: team game modes (a `CAPTURE_THE_FLAG` constant exists but is
  unused), a dedicated server in ANSI C, a central server, and handling
  players who stop clicking.
- 256 and 16-bit colour modes are untested.

## AI-DLC

PR #1 adds AI-DLC (awslabs/aidlc-workflows) under `.claude/` and `aidlc/`,
including its own `.claude/CLAUDE.md`. This root `CLAUDE.md` is separate
and describes the project; the AI-DLC one describes the workflow. Its setup
step had not been run as of Dec 2026.

## Open questions

- Where is the C# port, and how far did it get?
- Is there a later copy of the source at version 22?
- Next step: decide whether to revive the C++ (modern VS or CMake build),
  restart the C# port, or rewrite in something else.
