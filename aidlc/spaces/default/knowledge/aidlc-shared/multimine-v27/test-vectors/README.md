# Test cases recorded from the original v27 code

Use these to check a new version in any language. Every value came from the original C++ rule files, compiled unchanged. Each line of a file is one JSON object.

## boards.jsonl

34 boards: the four presets, the practice board and two very crowded sizes, with several seeds. `boardOk` is false when the board can't be made. In `rows`, `*` is a mine and digits are the numbers.

## games.jsonl

70 random games with 1 to 4 players, all three modes and random settings. They include players leaving, delayed messages, wrong flags and dragging the mouse.

| Field | Meaning |
|---|---|
| `mode` | 0 Death match, 1 Tournament, 2 3BV |
| `board` | the whole board, row by row. Mines are `*`. |
| `events` | what happened, in order |
| `sent` | everything the server sent about clicks, scores and the end |
| `server`, `clients` | the final state of every copy. A client that left is `null`. |
| `cells` | row by row: `c` closed, `p` pressed, `f` flagged, `o` open |
| `owners` | row by row, as in spec-rules section 2 |
| `totals` | starting with player 0 |

| Event | Meaning |
|---|---|
| `["mouse", player, action, x, y, buttons]` | that player's own mouse. Buttons: 1 left, 2 middle. |
| `["server"]` | the server handles the oldest click waiting |
| `["client", player]` | that player handles their oldest message waiting |
| `["leave", player]` | that player's connection closes. Their waiting clicks are lost, and the others are told. |

| Sent | Meaning |
|---|---|
| `["click", action, x, y, clicker, total, flagger, total]` | type 12 |
| `["end"]` | type 15 |
| `["score", player, total]` | type 16 |

Before each game every total was set to 100 + the player number, to show which totals a new game clears.

## Recording more

`recorder` holds the program that made these. Put its three files in `tests/v27-rules` from the branch `claude/project-thread-4ofsry` and run `build.bat` (Visual Studio 2019). Then run `build\rules.exe <first> <count> <file>` for games, or `build\rules.exe <file>` for boards.

One value is not the original's: when the mouse moves with left held and no earlier cell is known, the original reads memory outside the board. The recorder skips that read.

`recorder/stack-overflow.cpp` shows BUG-27. Build it in place of `main.cpp`, then run `build\rules.exe <width> <height> <mines> <mode>`. It clicks one cell and prints how many opened, or crashes with a stack overflow (exit code 0xC00000FD).
