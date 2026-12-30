# Multimine

Multiplayer Minesweeper for Windows, by Clive Gout (2003 to 2007).
Several players share one minefield over the network and race to score.

**This release:** version 25 (24 Oct 2006), the original debug build.
Its own source is lost. [`bin/`](bin/) holds the
files of the 2006 download exactly as they were, and the download itself is
[`multimine-25-debug.zip`](archives/cpp-v20-v27/multimine-25-debug.zip).
This may not be the newest version: see [Releases](#releases).

**`src/` is a reconstruction of version 25**, worked out in 2026 from the program
and from the source of versions 22 and 27. See
[`history/version-25.md`](history/version-25.md) for what changed and how sure it is.

New in version 25: the Tournament game type, where the server sets the points
for each action, and a game ends once every safe square is uncovered. See
[`bin/WHATS_NEW.txt`](bin/WHATS_NEW.txt) and [`bin/SCORING.txt`](bin/SCORING.txt).

## Releases

| Date | Version | Language | Download |
| --- | --- | --- | --- |
| 23 Jul 2003 | 0 (before networking) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v0-2003-07-23/bin/multimine.exe) |
| 2 Aug 2003 | 0 (first networking) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v0-2003-08-02-network/bin/multimine.exe) |
| Sep 2003 | 20 | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v20/bin/multimine.exe) |
| Oct 2003 | 22 | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v22/bin/multimine.exe) · [original 2003 build](https://github.com/cliveontoast/multimine/raw/release/v22/archives/2021-upload/multimine-22.zip) |
| Sep 2005 | 22 (Visual Studio .NET) | C++ | [multimine.exe](https://github.com/cliveontoast/multimine/raw/release/v22-vsnet/bin/multimine.exe) |
| Oct 2006 | **25 (debug)** (this release) | C++ | [original 2006 build](https://github.com/cliveontoast/multimine/raw/release/v25-debug/archives/cpp-v20-v27/multimine-25-debug.zip) |

## Licence

MIT, see [LICENSE](LICENSE).
