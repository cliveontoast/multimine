# Recorded games and boards

- `boards.jsonl` and `games.jsonl`: 34 boards and 70 games recorded from v27.
- `cpp-games.txt`: 6,000 random games played by the current C++ server's code. It is a copy of
  `tests/games.txt` in the C++ version. When a scoring rule changes, make the file again there and
  copy it here.

## `cpp-games.txt`

One game a line, with 17 fields and one space between them:

`id mode width height mines seed flagPoints minePenalty wrongFlagPenalty endPenalty multiplier players board events scores cells winners`

| Field | Meaning |
|---|---|
| mode | 0 Death match, 1 Tournament, 2 3BV |
| multiplier | As typed in its box, such as 1.5 |
| board | Row by row, `*` for a mine. Use this and not the seed. |
| events | Four characters each, with nothing between them: the player, then `o` open, `f` flag, `c` chord or `l` leave, then x and y in base 36. `0s00` at the end means the host pressed "Stop game". |
| scores | Final totals of players 1, 2 and so on, after the penalties. A leaver keeps their last total. |
| cells | Row by row: `.` closed, a digit for the player who opened it (0 if they left), `A` to `E` for a flag, `a` to `e` for a wrong flag. `A` and `a` belong to someone who left, `B` and `b` to player 1. |
| winners | Player numbers, or `-` if nobody is left |
