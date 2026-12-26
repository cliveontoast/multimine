# Tests for the Windows version

One program, `multimine-tests.exe`, that checks the game. It is built from the game's own source files in `src/`, unchanged, so it tests the real thing. No windows appear and no network is used.

## Running them

1. Open `src/multimine-vs2026.sln` (or `src/multimine-vs2022.sln`), choose **Release** and **x86**, and build. This builds the game and the tests.
2. In Command Prompt, go to the folder that has `src` and `tests` in it, and run:

```text
tests\build\Release\multimine-tests.exe
```

Every line starts with `ok` or `FAILED`. A failed check gives the file, the line, what it should be and what it is. The last line counts them.

It can also do less:

| Type this after the name | To run |
|---|---|
| `rules` | only the tests of single rules |
| `rules NEW-8` | only the tests of one rule. `rules NEW` does a whole section |
| `saved` | only the 6,000 saved games |
| `random 500` | only 500 new random games, different each time |
| `random 500 7` | the same, from starting number 7. Use the number that a failed run printed to repeat it |

## What is tested

**Each rule.** The tests are named after the ids in the [rulebook](../docs/rulebook.md), such as `CLICK-7`. `NEW` is a rule that was added after version 27, and `BUG` is a bug that must not come back. They are in the files that end in `-tests.cpp`.

**6,000 saved random games**, in `games.txt`. The web version plays the same file, so both versions must give the same scores.

**6,000 new random games**, different on each run, with 1 to 4 players, any mode and any settings, in both zero trust and full trust.

**60 random games on the screen.** Three copies of the game are played with the mouse. The tests read the digits, cells and smileys from the picture that the game draws. In half of these games the messages arrive in a jumbled order, to see that every screen still ends up the same.

After every click in a random game, the scores and the board are compared with `rules.cpp`. That is a second copy of the rules, written from the rulebook and not from the game's code. If they differ, one of the two is wrong.

**Not tested:** a real network between two computers, the time that messages take, and how the windows look on the screen.

## When a rule changes

1. Change the rule in the game, the rulebook and `rules.cpp`.
2. Change or add its test.
3. If it changes any score, make the saved games again, and give the new file to the web version too:

```text
tests\build\Release\multimine-tests.exe write tests\games.txt 6000 27
```

## How it works

| File | What it does |
|---|---|
| `fake-windows` | Stands in for the parts of Windows that the game talks to: the network, message boxes, timers and the clock. The project reads `fake-windows.h` before each file of the game. |
| `programs` | Starts copies of the game and uses their mouse and buttons. Also has the bots, which are players without a window. |
| `rules` | The second copy of the rules |
| `random-games` | Makes up games, plays them, and reads and writes `games.txt` |
| `checks.h`, `main` | Runs the tests and prints the results |

## The format of games.txt

One game on each line, with a space between the parts:

```text
id mode width height mines seed flag mine wrongflag endflag multiplier players board events scores cells winners
```

| Part | Meaning |
|---|---|
| mode | 0 Death match, 1 Tournament, 2 3BV |
| seed | for the board (BOARD-3 in the rulebook). All these games are full trust. |
| flag, mine, wrongflag, endflag | the boxes *Flagged Cell*, *Revealed Mine Cell*, *Previous Player Incorrectly Flagged Cell Penalty* and *Incorrectly Flagged Cell at End of Game* |
| board | `*` a mine, `.` a safe cell, row by row |
| events | 4 characters each, in order: the player (1 to 4), then `o` open, `f` flag, `c` chord or `l` leave, then x and y as one character each (0 to 9, then a to z). `0s00` is the host pressing "Stop game". |
| scores | at the end, for player 1, 2 and so on. A player who left keeps their last score. |
| cells | at the end, row by row: `.` closed, a digit for a cell opened by that player, `A` to `E` a flag, `a` to `e` a wrong flag. `0`, `A` and `a` belong to a player who left, `B` and `b` to player 1, and so on. |
| winners | the players in first place, or `-` for nobody |
