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
