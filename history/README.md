# Multimine history

This folder keeps what is known about how Multimine came to be, rebuilt in
Dec 2026 from old backups in OneDrive. Every file copied from a backup is
listed in [`file-metadata.csv`](file-metadata.csv) with where it came from,
its size, its original timestamps and a SHA-256 hash. Git does not keep file
timestamps, so the CSV is the record of them.

Each version is one commit on top of the last, with the author date set to
when that version was made. The original archives are kept unchanged under
`archives/`, so their own internal timestamps survive too.

## 2002 to 2003: from an email to version 20

Sources: `history.php` on the Multimine website (in a later commit),
the design documents in `design-2003/`, and the code snapshot that is
`src/` in the first commit of this branch.

- **13 Dec 2002.** Clive emails a group of UWA Computer Science graduates
  (the "UWA spam" list): "How cool would playing minesweeper with multiple
  sweepers!" Quin suggests a scoring system (a point for each mine next to
  each square you uncover), Conrad and Tone join in, and Clive decides to
  make it his "learn C++ project", using C++ and the Windows API.
- **Early 2003.** The three meet a few times to choose WinAPI or GLUT and
  argue about the name. The plan: Clive does the GUI and game engine, Tone
  the networking, Conrad the server. Then Tone starts his PhD, Conrad starts
  a job, and the project stops for six months.
- **18 Jun 2003.** `multimine.dsw` is created (its timestamp is still
  2003-06-18). Clive sets up a CVS server for the team (see the `CVS/`
  folders, which point at `toast.hopto.org`) and documents functions with
  doxygen (`Multi-mine.dox`).
- **24 to 28 Jun 2003.** Design documents: `design-2003/documentation.doc`,
  `Gameplay ideas yet to be put into documentation.doc` and
  `inoutput.html` (how input and output flow through the objects).
- **30 Jun 2003.** Earliest surviving build: `archives/2003-06-30/multimine.exe`.
- **23 Jul 2003.** The first commit's `src/`: the minefield,
  GUI and smiley work, and `GameControllerClient`/`GameControllerServer`
  exist, but there is no `Network`, `MMPSocket` or `ListeningSocket` yet.
  `multimine.cpp` is 9.6 KB here against 26 KB in version 20. The build of
  that day is in `archives/2003-07-23/multimine.zip`.
- **2 Aug 2003.** The second commit's `src/` (from `Multi-Mine-zip-me.zip`,
  found in Clive's iiNet web space and kept in `archives/2003-08-02/`):
  the networking code (`Network`, `MMPSocket`, `ListeningSocket`) has
  appeared, 11 days before the first network game.
- **August 2003.** Networking with plain WinSock sockets (MFC's CSocket
  could not be used in a non-MFC program).
- **13 Aug 2003, 2:04.** The first ever game of Multimine, on intermediate.
  It was over by 2:05. Tone's build hashed the minefield differently and kept
  being rejected, which is why the game has version numbers.
- **29 Aug 2003.** Version 18, "adult multimine": most bugs fixed with help
  from beta testers Quin, Tone, Conrad, Richard, Cindy and Swan.
- **Version 19** fixes the scoring (bug 5) and adds backwards compatibility.
- **Version 20** is the source that was first put on GitHub in 2021
  (`multimine-source.zip`), and the third commit's `src/`.

## Versions 21 and 22 (Sep to Oct 2003)

Sources: `archives/v22/multimine-version22.source.zip` (from
`OneDrive\Clive-Dell-Net\Cruizer`, an identical copy is on the
`clive_usbflash_backup` USB backup), `archives/v22/multimine-22.zip` (the
release download from the website) and `website-2003/` (the first
Multimine website, Sep 2003, hosted at `~clive/multimine`).

- **How v22 was identified.** `multimine.h` in the source zip says
  `#define MULTI_MINE_VERSION 22`. The release zip's `multimine.exe`
  (built 13 Oct 2003) is byte for byte the same exe as the one in
  `multimine.zip` that was put on GitHub in 2021.
- **Version 21** fixed the default cancel button (`Script1.rc`).
- **Version 22** made the Luigi easter egg vote for real: the Yes and No
  buttons open `www.csse.uwa.edu.au/~luigi/multimine/luigiEasterEgg.php`
  ("Thanks goes to Luigi for donating his webspace"). It also added a
  Help > Contact dialog and `bitmaps/luigi.bmp`, and doxygen comments in
  `GameController.h`, `Cell.h` and `DigitalDisplay.h`.
- The source zip's file dates are all 4 Sep 2005, the day it was zipped, so
  the version number, not the dates, is what dates this code. IDE caches
  (`.ncb`, `.opt`, `.aps`, `~VC*.tmp`), an unrelated 2002 Java project
  (`java.zip`) and a copy of the older source zip are left out of `src/`
  but are still inside the archived zip.
- The 2003 website's download page offers version 19, and its development
  page says the game is in the "it's done as far as I'm concerned" phase.
  Its visitor log (`multimineRequestLog.txt`) is left out because it holds
  visitors' IP addresses.

## 2005: v22 moved to Visual Studio .NET

Source: `OneDrive\Backup\clive.multimine\MM.net` (copied there on
4 Sep 2005, so the move happened on or before that day).

- The only code change is `#include <iostream.h>` to `#include <iostream>`
  in `multimine.h`, which the newer compiler needed. `multimine.vcproj` and
  `multimine.sln` were added next to the VC6 `.dsp`/`.dsw`.
- `src/CVS/Entries` is the CVS working copy's record of the last revision of
  each file. It shows the busy weeks: `multimine.cpp` reached revision 1.23
  and `GUI.cpp` 1.15, with most files last committed between 11 and 15 Aug
  2003, right around the first network game on 13 Aug. The CVS server
  itself (`:pserver:clive@localhost:/home/clive/cvs`) was not found in any
  backup, so the per-revision history is lost.

## 2006: the comeback, versions 23 to 27

Sources: `OneDrive\Clive-Dell-Net\Cruizer\MM.net` and
`OneDrive\Backup\OLD_D\F 250\MM.net` (two copies of the same working
folder), the 2006 website in `website-2006/` (from
`OneDrive\Documents\bur.st\public_html\clive.id.au`), the v25 release notes
in `release-notes-v25/`, and the builds in `archives/cpp-v20-v27/`.

- From the website's development page: "Since 2003 up until October 16th
  2006 there was very little done on multimine. At one stage the source code
  was thought to have been lost!" Then Andrew McCauley (Schu) got in touch:
  there was a minesweeper community (Planet Minesweeper, the Authoritative
  Minesweeper site, `#minesweeper` on irc.initialized.org) that wanted to
  play it, and a "First ever multimine tournament" was organised on
  planete-demineur.com.
- **Versions 23 and 24**: "What happened to versions 23 and 24. Who knows!"
  (v25 WHATS_NEW). A v24 build exists in `multimine.old.versions.zip`.
- **Version 25 (24 Oct 2006, debug build)**: a new Tournament mode where the
  server sets the points for each kind of click (`release-notes-v25/SCORING.txt`),
  and a game now ends when all non-mine squares are uncovered, without
  flagging every mine ("thanks to Schu for telling me that's how the pro's
  play").
- **Version 26** was current on the download page on 28 Oct 2006. The v25
  notes promised it would stop the scoring boxes doing anything outside
  tournament mode; no v26 source survives to confirm it.
- **Version 27 (9 to 10 Nov 2006, "27test" builds)**: `MULTI_MINE_VERSION 27`,
  minimum compatible version 26, default port moved from 4987 to 14988, and
  a "3BV" game type (`THREE_BEE_VEE`). `CAPTURE_THE_FLAG` moved from 1 to 99
  to make room for `TOURNAMENT` as 1.
- **Nov 2006 test builds.** `multimine.old.versions.zip` holds v20, v22,
  v24 and v26 rebuilt on 8 Nov 2006 on virtual machines (Windows 2000 and
  2003, VC++ 6.0 and 7.1) and on Clive's work computers ("icms"), while
  chasing bug 13 (the server failing to start on Windows 2003 at work).
- **Apr 2007.** The two copies of the folder had drifted by one line each in
  `Cell.cpp` (12 Apr) and `Network.cpp` (10 Apr). The version 27 commit uses
  the Nov 2006 copy of both; the next commit applies the Apr 2007 changes.
- `archives/2003-08-23/multimine.rar` is a build from 23 Aug 2003 (version 18
  era) found next to the 2005 backups.

## 2007: the C# port

Sources: `OneDrive\Clive-Dell-Net\Cruizer\multimine` (3 Apr 2007) and
three folders in `OneDrive\Backup\OLD_D\F 250`: `multimine.2007.04.11`,
`multimine.vs2005.15-dec-2007` (newest file 20 May 2007, despite its name)
and `multimine` (newest file 24 Dec 2007). Each is one commit, in date
order, in `csharp/`. The C++ code stays in `src/` as version 27.

- **1 to 3 Apr 2007.** A Visual Studio 2005 solution: `board` (the game,
  ported class by class from the C++, with the same file names and doxygen
  comments, still `MULTI_MINE_VERSION = 27`), `multimine` (a Windows Forms
  app) and `Structs` (a C++/CLI project for the network structs).
- **10 Apr 2007** (`archives/csharp/2007-04-10-multimine.zip`, a full zip
  of the solution whose newest file is from 9 Apr): its own commit between
  the 3 Apr snapshot and version 28.
- Left out of `csharp/` in every snapshot: build output (`bin`, `obj`),
  Visual SourceSafe and ReSharper files, IDE caches, a ClickOnce signing key
  (`multimine_TemporaryKey.pfx`), duplicate `Backup*` folders, and two
  third-party libraries the later snapshots include: CompactFormatter
  (Angelo Scotto, LGPL) and RawSerializer (Marc Clifton, BSD licence).
- **4 to 11 Apr 2007.** Chat, join-server and player-settings dialogs,
  a `PlatformSDKWrapper` project (Win32 calls from C#), and hand-written
  network structs (`NetworkStructures.cs`) so the C# client can talk to the
  C++ wire format. **12 Apr 2007:** released on clive.id.au as
  `multimine.v28.zip` (`archives/csharp/`): a .NET exe with `board.dll`,
  `PlatformSDKWrapper.dll` and log4net. The source constant still says 27.
- **27 Apr 2007** (`archives/csharp/multimine.2007.04.27.ace`, opened with
  the pure-Python `acefile` package because 7-Zip no longer reads ACE):
  `MULTI_MINE_VERSION = 28`, log4net logging (`Logger.cs`), a TCP client
  class (`TcpClientMM.cs`), the network structs in their own
  `NetworkStructures` project, the C++/CLI `Structs` project back in the
  solution, and a client waiting dialog.
- **29 Apr 2007** (`archives/csharp/multimine.ace`, dated 3 May 2007 but
  its newest file is from 29 Apr): the TCP client is split into synchronous
  and asynchronous versions (`TcpClientMMSync.cs`, `TcpClientMMAsync.cs`),
  game variables are added (`GameVariable.cs`), and the Windows Forms
  project moves to the top of the solution folder. Serialisation now uses
  the third-party CompactFormatter and RawSerializer libraries.
- **20 May 2007** (folder `multimine.vs2005.15-dec-2007`, whose name is
  the date it was copied): small changes to drawing (`Drawer.cs`),
  `MMPSocket.cs` and the solution and project files.
- **Dec 2007** (folder `multimine`, newest file 24 Dec 2007): the solution
  is upgraded to Visual Studio 2008 (`UpgradeLog3.XML`, `ToolsVersion 3.5`),
  a player settings dialog is added, and a `Version` project sets the
  assembly version to 2.0.0. This is the last Multimine code found.

## Still missing

- The CVS repository from 2003 (`/home/clive/cvs` on Clive's Linux box).
- Source for versions 23 to 26 (only builds survive).

## Copies from the 2003 websites

Added from the old Linux home server backup and the iiNet web space, dated
by what is inside them, since the backup copies only keep 2016 copy dates:

- `archives/website-2003/iinet/multimine.zip`: a build of 4 Sep 2003,
  five days before version 20, with its README, TODO and bug lists.
- `archives/website-2003/upload/multimine.zip` and
  `archives/website-2003/public_html/multimine.exe`: version 20 (9 Sep 2003).
- `archives/website-2003/iinet/Multi-mine.exe`: a WinRAR self-extractor
  packed 14 Sep 2003 with the version 20 exe and `gdiplus.dll`.
- The visitor logs of 15-16 Sep 2003 (IP addresses masked).
- `archives/website-2003/public_html/multimine.zip`: version 22 (13 Oct 2003).
- `archives/website-2003/home-server/multimine.tar(.gz)` and
  `website/2003-home-server/luigi-poll/`: the Luigi vote (20 Aug to 13 Oct 2003).
- `website/2003-home-server/htdocs/`: three style sheets that differ from the
  copies in `history/website-2003/`.
- `release-notes-v19/` (the 4 Sep 2003 build), `release-notes-v20/` and
  `release-notes-v22/`: the text files shipped in those zips. Only
  `WHATS_NEW.txt` changes between them. `release-notes-v22/` also has the
  `Player.nfo` and `Servers.nfo` saved in the 2021 upload, and
  `release-notes-v26/Servers.nfo` comes from `multimine.old.versions.zip`.
