# Multimine v27, reverse engineered

The aim: someone can write Multimine again in any language from this folder alone, without the old source.

Written on 24 December 2026 from the C++ version 27 source, commit 9f6607e.

**Bug numbers.** These documents describe version 27 as it was, and don't change. They mention bugs as BUG-1 and so on. The [rulebook](../rulebook.md) does change, and drops a bug once the C++ version has fixed it. To read about a fixed one, search the history: `git log --grep="BUG-5[:,]"`, or `git log -p -- docs/rulebook.md`.

## Writing a new version

Clive decided on 24 December 2026 that a new version need not match v27 or play against it, and should fix its bugs. Start with section 10 of [spec-rules.md](spec-rules.md).

| Order | Document | What it gives you |
|---|---|---|
| 1 | [rulebook.md](../rulebook.md) | The rules in plain words, the known bugs, and the questions still open |
| 2 | [spec-rules.md](spec-rules.md) | Exact steps for the board, clicks and scoring |
| 3 | [test-vectors](test-vectors/README.md) | 70 recorded games and 34 boards to check your version against |
| 4 | [spec-program.md](spec-program.md) | Hosting, joining, game flow, chat, files and every message shown |
| 5 | [network-protocol.md](network-protocol.md) | Every network message. You need the message and control numbers for spec-program. The byte positions matter only for playing with v27. |
| 6 | [spec-screens.md](spec-screens.md) | Layout, drawing, smiley, mouse and dialogs, with the [pictures](pictures) |

[reference/multimine_rules.py](reference/multimine_rules.py) is the rules part already written again, in Python. It has no windows or network. Check it with `python reference/check_vectors.py`.

[code-notes.md](code-notes.md) describes the old code. You don't need it for a new version.

## How far this is proved

| Part | Checked how |
|---|---|
| Board, clicks, scoring, end of game, delayed messages | The Python version was written from `spec-rules.md` and compared with the original code on 6,000 random games (1.2 million steps). No differences. |
| Checking the check | Ten mistakes were put into the Python version on purpose. The recorded games caught eight, and cases for the other two were then added. |
| Message sizes and some positions | Printed by the compiler from the original header |
| Program flow, texts, screens and other message positions | Read from the code only. The full game was not run. |

The specification and the Python version have the same author, Claude, who had also read the old source. So on the same day a separate Claude, which saw only these documents, wrote a playable TypeScript version. Its rules matched all 104 recordings on the first run. It listed 27 gaps, mostly in program flow and windows. They were answered from the old source and are now in these documents. No second blind test has been run since.

## How it was made

- Claude did this directly from the source.
- **Read in full:** every `.cpp` file, the dialogs and menu in `Script1.rc`, and the headers that hold game constants, message layouts or controller code.
- **Skimmed:** the comments in the other headers, `resource.h`, the project files, `history/README.md` and the version 25 release notes.
- **Not read:** the C# port, older versions of the source, and the 2003 design documents.

## Earlier checks

The rule check on the branch `claude/project-thread-4ofsry` was run again on 24 December 2026 and gave exactly its expected output. [extra-checks.cpp](extra-checks.cpp) holds eight more small cases, run by putting it in place of that check's `main.cpp`. Its `FlaggedCell` line proves nothing, because that test game ended before the flag was placed. [flag-spread-check.cpp](flag-spread-check.cpp) is run the same way. It answers whether a spread opens other players' flags.
