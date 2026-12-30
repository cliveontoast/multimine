# Version 25: what changed since version 22

Worked out in Dec 2026 from `multimine-25-debug.zip` (24 Oct 2006). The source
of version 25 was never kept. `src/` on this branch is a reconstruction of it,
so the difference between this `src/` and version 22's is the list below in code.

## How sure this is

Very sure about what the program does, less so about how the code was typed.

- Version 25 was built in debug mode with Visual C++ 7.1. Versions 22, 26 and 27
  also survive as debug builds from the same compiler, and the source of 22 and
  27 survives. The same source gives the same machine code, so the builds were
  compared function by function.
- From 22 to 25, 26 of the game's own functions changed. All are accounted for below.
- The reconstruction is version 27's source with everything taken out that the
  builds show arrived in 26 or 27.
- A debug build records the line number of each network error report. The 29
  that could be read from version 25 all match the reconstruction.
- The reconstruction has not been built with Visual C++ 7.1, so it is not proven
  to give the same exe. GCC's syntax check reports the same errors for it as for
  version 27's real source (old Visual C++ habits), and no new ones.

Comments, blank lines and unused names leave no trace in an exe. Those come from
version 27 and could be later than 25. Two files need no guessing: `Network.h`
and `GameControllerClient.h` were last saved on 23 Oct 2006 at 18:47, half an
hour before the version 25 exe was built.

## Changes in version 25

**Tournament game type.** A second game type after Death match, where the server
sets the points.

| Setting | Starts at |
| --- | --- |
| Previous player incorrectly flagged cell penalty | 30 |
| Revealed mine cell | 20 |
| Multiplier for neighbouring mines | 1 |
| Flagged cell | 0 |
| Incorrectly flagged cell at end of game | 40 |

- `Score.cpp`, `Score.h`: `TOURNAMENT` cases in the three scoring functions, and
  static variables for the five settings. Death match scoring did not change.
- `Script1.rc`, `resource.h`: five text boxes; the server window is taller.
- `GameControllerServer.cpp`: fills in, reads, sends, locks and unlocks the boxes.
- `Network.h`, `Network.cpp`, `GameControllerClient.cpp`: the server details
  message carries the five settings, growing from 60 to 80 bytes.
- `getPointsFromBadFlagging` sets `Score::FlaggedCell = 8` each time it runs. It
  looks like a leftover from testing. The next game reads the boxes again, so it
  does no lasting harm. It is still there in 27.

**The game ends when every safe square is open.** `Minefield::isEndOfGame` now
skips squares with mines, so they no longer all need a flag.

**Chat.** `sendChatMessage` fills the rest of the message with zeros, and "Danno,
you're computer is so annoying" became "Your computer cannot get the text from
the message box. Sorry you cannot chat".

**Other.**

- Version number 25, which only plays with 25 or later (22 accepted 19 or later).
- Help > Contact shows the clive.id.au web and email addresses.

## Changes that were already in version 24

`multimine.old.versions.zip` has a version 24, built on 8 Nov 2006. It is version
22 plus the following, all of which are in 25 too. No version 23 was found.

- Default port 14988 instead of 4987. `history/README.md` on
  `history/src-evolution` says this came with version 27. The builds show 24.
- The "Could not start the server, this only happens on ICMS computers" message,
  shown when sending fails with "connection reset" (`WSAECONNRESET`).
- "Unknown error" became "Unknown error. Tell the author to document it."
- The server window ignores network events when there is no server.
- `connectToServer` returns `bool`; `drawPlayerListBox` and `addMMPSocket` return
  nothing. Many other functions gained a `void`, which an exe cannot show. File
  dates put much of that on 4 Sep 2005.

## What came later, so is not in 25

- **26:** the 3BV game type, and scoring boxes that lock outside Tournament mode
  (`comboGameTypeChange`), as promised in the version 25 notes.
- **27:** `getaddrinfo` in place of `gethostbyname` (`MMPSocket::Connect2`), the
  "GCC says net is NULL" check, checking that the server's own client connected,
  and "Multimine" instead of "Multi-Mine" as the window title.

## Not explained

- Versions 25 to 27 contain some standard library text output code that 22 does
  not have there and that nothing calls directly.
- `multimine.sln` and `multimine.vcproj` are version 22's. The surviving later
  copies were saved after version 25.
