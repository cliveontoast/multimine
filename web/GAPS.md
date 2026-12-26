# Gaps in the notes

> **Answered on 24 December 2026.** The notes in `multimine-v27` now cover these, from the old source. This list is kept as it was written. Guesses that were wrong: 5 (timer and flag counter go to 0, and the smiley wears shades if a game was on), 6 (the host also sees the message when closing the window), 7 (Join blocks nothing, "Get ready" blocks the main window), 8 (a random name is not saved) and 10 (the lists are not reset). This version now follows v27 on 5 and 8. The other differences are in the README.

What was unclear, missing or contradictory when building this version without the old source. The gaps were noticed while reading and building, and written up here at the end. "Matters" is judged for someone who wants a faithful copy.

**In short:** the rules notes had no gap that stopped the work. The engine matched all 104 recordings on its first run. The gaps are in what happens around the game and in the windows, where nothing recorded can show whether a guess is right.

## Matters most

| # | Where | Unclear | Chosen | Matters |
|---|---|---|---|---|
| 1 | spec-rules 8 "Start, stop and leaving"; rulebook NET-15 | **Contradiction.** NET-15 says a leaver loses their score and starts again at 0. The spec says nothing about clearing a total, and in recorded game 3 the leaver's total stays. So a new player who takes the number during a game would inherit it. | The total stays when someone leaves. It is set to 0 when a new player takes the number, on the server and on every screen. | High: changes scores |
| 2 | spec-program 5, "The server"; BUG-6, BUG-20 | A new server should send type 3 and close. But a v27 player does nothing on type 3, and what it does if the connection then closes before it was accepted is not said. No text is given for "full" by type 3. | The player is told "Server full", with the player limit as the number, and can try again. | High for playing with v27 |
| 3 | spec-program 6, BUG-10 | Pressing "Stop game" in the 5 second wait starts another game. Is the first timer replaced, or do both run? Two timers would start play early. | Replaced, so play starts 5 seconds after the last press. | Medium |
| 4 | spec-program 5 and 6 | What happens to someone who joins during the 5 second wait is never stated. Following the steps, they get no type 13, so they are dropped when play starts. | Followed the steps: they are dropped and see "Server closed". | Medium |
| 5 | spec-program 7, "Leaving" | The new board has "the last size", but its number of mines is not given. Nor is what happens to the timer, flag counter, smiley and window title. | Same number of mines. The timer stops at its value. Counter, smiley and title stay. | Medium: visible, but the board is dead |
| 6 | spec-program 4, "Stop Server" | Does the host's own player, whose connection also closes, see "Server closed"? NET-7 says "everyone". | Yes after "Stop Server". No when the host closes the window. | Medium |
| 7 | spec-screens 8 | Which windows block the others is not said. You must be able to play with the chat window open, but the rest is open. | Message boxes, Join, Player Settings, About, Luigi and Contact block. Chat and "Get ready" don't. | Medium |

## Program

| # | Where | Unclear | Chosen | Matters |
|---|---|---|---|---|
| 8 | spec-program 2, `Player.nfo` | Is a random name and colour saved at once, or only when the player changes it? If not saved, you get a new name every start. | Saved at once. | Medium |
| 9 | spec-program 2 and 4 | The host joins "exactly as in section 5", which rewrites `Servers.nfo`. There is no list open then, so what is written? | The host writes nothing. | Low |
| 10 | spec-program 4, "Start Server" | Starting again after a stop resets the boxes to 9x9 with 10 mines. Do the two lists go back to their first entry? If not, the list may say Expert over a 9x9 board. | Both go back. | Low |
| 11 | spec-program 4 | An empty port box is not mentioned. | Counts as 0, like the other boxes. | Low |
| 12 | spec-program 5, type 0 | For "server full", what the extra number counts is not said. The text is "The server now has `<extra>` and is full". | Number of players connected. | Low |
| 13 | spec-program 5, type 4 | "Writes the scoring text into the chat history": with `System:` in front, or without? | Without. | Low |
| 14 | spec-program 6, step 4 | Is the checksum answer from an earlier game forgotten when a new one starts? If not, someone who failed could stay. | Forgotten. | Low |
| 15 | spec-program 5, type 26 | The title changes to "Connected to...", but nothing says if it changes back. | It stays. | Low |
| 16 | spec-program 6, "Multiplier text" | "The first character that doesn't fit" does not say if `1e2` or leading spaces fit. `1e2` would be 100. | Both fit. | Low |
| 17 | spec-program 8, network errors | The text ends with a source file, line and Windows error number, which a new version doesn't have. | Only "Socket Error: `<what>`". | Low |

## Rules

| # | Where | Unclear | Chosen | Matters |
|---|---|---|---|---|
| 18 | spec-rules 6; spec-screens 6 | Action 6 (right released) also uses the held buttons, but the mouse table gives buttons only for moves. | None are passed. | Low: needs right and middle held together |
| 19 | spec-rules 8 | The spare total for players who left has no starting value or reset. The recordings pass with 0 and no reset, but each covers one game only. Clients ignore it. | 0 when the server starts, never reset. | None in play |

## Screens

| # | Where | Unclear | Chosen | Matters |
|---|---|---|---|---|
| 20 | spec-screens 8 | Dialog units are given in letter sizes, but the letter size is not given. Without it nothing has a pixel size. | 6 by 13 pixels, from general Windows knowledge. | Medium: everyone needs it |
| 21 | spec-screens 8, Player settings | What an entry in the colour list looks like: a block of colour, a name or a number? | A block of colour. | Low |
| 22 | spec-screens 8, Server window | "Start Server" is "starts disabled", and name, port and limit are "starts read-only". spec-program 4 says the host can change them before starting. When they are switched on is not said. | On as soon as Create Server opens the window. | Low |
| 23 | spec-screens 8; spec-program 4 | Do the settings boxes show anything before the server starts? | Empty. | Low |
| 24 | spec-screens 1 | Face, Light and Dark are given for Windows 10 and 11. The game is from 2003, when the usual colours were different. | The given values. | Low, but it changes the look |
| 25 | spec-screens 7, Luigi | Do capital letters count? | Yes. | Low |
| 26 | spec-screens 4 | The colour of a cell whose owner is not in the player list is not given. | Grey, as for a player who left. | Low |
| 27 | rulebook BUG-19; spec-program 6 | How "too big for the screen" is measured is not given. | Not needed: the page scrolls. | Low here |

## Not gaps, but worth knowing

- **Instructions for a new version are spread out.** Which bugs to keep is in the rulebook, "Close is what a new server should do" is in spec-program, and the checks a new server needs are in network-protocol under "Weak spots". One list would help.
- **network-protocol.md is needed even without v27.** The README says it is only for playing with v27, but it holds the message numbers, bodies and control numbers that spec-program uses.
- **A browser is not covered.** Storage shared between tabs, tabs that vanish without a goodbye, and touch all had to be worked out.
- **My project instructions had a short summary of version 20.** It was not used where the notes speak.
