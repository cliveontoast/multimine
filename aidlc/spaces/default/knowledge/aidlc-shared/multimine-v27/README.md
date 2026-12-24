# Multimine v27, reverse engineered

Notes on the C++ version 27 game in `src/`, written on 24 December 2026 from commit 9f6607e.

| Document | What is in it |
|---|---|
| [rulebook.md](rulebook.md) | Every game rule, the bugs, disagreements between documents and code, and questions for Clive |
| [network-protocol.md](network-protocol.md) | Every network message, byte by byte, and the order they are sent |
| [code-notes.md](code-notes.md) | How the program is built, its quality and its unused code |
| [extra-checks.cpp](extra-checks.cpp) | The extra test games run for the rulebook |

## How it was made

- **Not through AI-DLC.** Claude did this directly. The AI-DLC reverse-engineering stage has not been run, so its nine standard documents, its records and its approval step do not exist.
- **Read in full:** every `.cpp` file, the dialogs and menu in `Script1.rc`, and the headers that hold game constants, message layouts or controller code.
- **Skimmed:** the comments in the other headers, `resource.h`, the project files, `history/README.md` and the version 25 release notes.
- **Not read:** the C# port, older versions of the source, and the 2003 design documents.
- **Not run:** the full game with its windows and network. Rules marked Run used the original rule code on its own.

- **Checked again:** the earlier rule check was re-run on 24 December 2026 and gave exactly its expected output. Every line reference was compared with the source.

## Running the extra checks

Get `tests/v27-rules` from the branch `claude/project-thread-4ofsry`, replace its `main.cpp` with `extra-checks.cpp`, and run `build.bat`. The output on 24 December 2026 was:

```text
3BV two openings, top-left first: 1 then total 2
3BV same board, bottom-right first: 1 then total 1
FLAG while other player holds left on the cell: server flagged, holder's screen pressed
  holder releases: server revealed scores -25/1
right click on other's flag: flagged counter 0
wrong flag then counter 1, after another player opens it, flagger's counter 1
FlaggedCell static after a bad flag at the end: 3 over=1 score 3
3BV with 1.5 pays 1, with 0.5 pays 0, Tournament with -1 pays -1
```

The `FlaggedCell` line proves nothing: that test game ended before the flag was placed. The code-notes entry about it comes from reading only.
