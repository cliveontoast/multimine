# Version 26: what changed since version 25

Worked out in Dec 2026 from Clive's version 26 debug builds of Nov 2006. The
source of version 26 was never kept. `src/` on this branch is a reconstruction of
it. How the builds were compared is in [`version-25.md`](version-25.md).

## Which program this is

`bin/multimine.exe` was built on 3 Nov 2006 at 15:47, on a work computer. The
version 26 that the website offered on 28 Oct 2006 is lost, so whether it was the
same program can't be checked. The `multimine.zip` in the rebuilt website
(`feature/original-website`) is a stand-in made from this exe in 2026.

Two other debug builds from Visual C++ 7.1 survive, one from the same day and one
from 8 Nov 2006. All 1,445 functions are the same in all three.

## How sure this is

Surer than version 25. The version 27 source folder keeps the date each file was
last saved, and most of it was not touched after 25 Oct 2006. Those files are
version 26's own source, comments included.

Seven code files were saved again after this build, so they are version 27's with
the later changes taken out:

| File | What was taken out |
| --- | --- |
| `MMPSocket.cpp`, `MMPSocket.h` | `Connect2` and `getaddrinfo` |
| `GameControllerClient.cpp` | the "GCC says net is NULL" check |
| `multimine.cpp` | the check that the server's own client connected, and the "Multimine" window title |
| `multimine.h` | version number 27 |
| `Network.cpp`, `Score.cpp` | nothing: the builds of 26 and 27 have the same code here |

In those seven, a comment could be later than version 26. All 29 source line
numbers read from the exe match. It has not been built with Visual C++ 7.1. GCC's
syntax check reports the same errors as for version 27's real source, and no new
ones. `multimine.sln`, `multimine.vcproj` and `Player.nfo` are version 22's.

## Changes in version 26

**3BV game type**, the third in the list.

- Opening a square pays a fixed score that the server sets. An empty area pays
  once: opening any square in it or on its edge uses up the whole area.
- The penalties and flag points work as in Tournament.
- `Cell.scoreAvailable` remembers whether a square can still pay.
  `Minefield::changeScoreAvailability` and `setScoreToUnavailableToNeighbours`
  use up an area. `Score.cpp` has the new cases.
- The score shares the Tournament multiplier's text box, whose label changes to
  "Score for each 3BV". Decimals are cut off, so 1.5 pays 1.

**Scoring boxes lock in Death match**, as the version 25 notes promised
(`GameControllerServer::comboGameTypeChange`). It only happens when the server
picks a game type from the list. The boxes still start unlocked, and unlock again
after every game, even in Death match. They have no effect there.

**Version number 26**, which only plays with 26 or later. Version 27 also accepts
26, so those two can play each other.

Nothing else changed: 15 functions differ and 3 are new. Six of the 15 differ only
because a cell takes more memory.
