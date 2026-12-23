# Multimine v27: the rules, from the code

This is every rule I could find in the C++ version 27 source (`src/`, last changed 12 April 2007). It is the reference for any remake. The C# port was not used as a source.

**How each rule was checked**

- **Run** means I compiled the original `Cell.cpp`, `Score.cpp`, `Minefield.cpp` and the original server and client click handlers, and played the case through them. The check is in [`tests/v27-rules`](../../../../../tests/v27-rules/README.md).
- **Read** means I only read it in the code. The full game with its windows and network was not run for this document.

Rules have ids (such as SCORE-3) so that later requirements and tests can point at them. Line numbers are for the files in `src/` on this branch.

## 1. The game in short

Up to N players share one minefield over the network and all click at the same time. There are no turns, and nobody dies. You score by opening numbers and (in Death match) by flagging, and you lose points for opening mines and for wrong flags. The game ends when no safe cell is left closed. The highest score wins, though the game itself never announces a winner.

## 2. The board

| Id | Rule | Where | Check |
|---|---|---|---|
| BOARD-1 | Presets, width x height / mines: Beginner 9x9/10, Intermediate 16x16/40, Expert 30x16/99, Super Duper 30x30/200. | GameController.cpp:106 | Run |
| BOARD-2 | The host can type any width, height and mine count, up to 3 digits each. Width and height must be at least 1. Zero mines is allowed. | GameController.cpp:63, 132 | Run |
| BOARD-3 | Mines are placed one at a time at random: x first, then y. If a spot already has a mine, it tries again. Eleven taken spots in a row for one mine cancels the game with "Please choose a larger arena, or fewer mines". | Minefield.cpp:61-104 | Run |
| BOARD-4 | There is no first-click safety. The first click can be a mine. | Minefield.cpp:66 | Run |
| BOARD-5 | A cell's number is the count of mines in the 8 cells around it. | Minefield.cpp:93 | Run |
| BOARD-6 | Every computer builds the same board from the same seed. The seed is the server's Windows tick count. | GameControllerServer.cpp:335 | Read |
| BOARD-7 | Computers compare boards with a checksum: the sum of x times y over all mines, counting from 0. Mines in the first column or row add nothing, so it can miss differences there. | Minefield.cpp:105 | Run |

BOARD-3 never failed in 20,000 tries for each preset. On a 16x16 board it failed about 0.5% of the time at 50% mines, 26% at 70%, 74% at 80%, and nearly always at 90%.

**Same boards on another platform.** The random numbers are Microsoft's old `rand()`: `state = state * 214013 + 2531011` (32 bit), and the result is `(state >> 16) & 0x7fff`. I reproduced it in JavaScript and got the same board. Test value: seed 12345, 9x9, 10 mines gives checksum 102 and mines at (3,0) (6,1) (1,3) (6,3) (0,4) (1,4) (2,4) (5,5) (4,6) (2,7).

## 3. Clicking

| Id | Rule | Where | Check |
|---|---|---|---|
| CLICK-1 | Left button opens a cell when you **release** it, on whichever cell the pointer is over then. | multimine.cpp:897, Minefield.cpp:244 | Read |
| CLICK-2 | Right button flags or unflags as soon as you **press** it. | multimine.cpp:933, Minefield.cpp:282 | Read |
| CLICK-3 | Middle button, or left and right together, is a "chord" and acts on release. | multimine.cpp:889, 904, 925, 939, 953 | Read |
| CLICK-4 | You cannot open a cell that has your own flag. Unflag it first. | Cell.cpp:59 | Run |
| CLICK-5 | You **can** open a cell that has another player's flag, with one left click. | Cell.cpp:59 | Run |
| CLICK-6 | Only the owner can remove a flag. | Cell.cpp:41 | Run |
| CLICK-7 | A chord works on an open, safe cell when the flags plus open mines around it equal its number. Anyone's flags count. | Minefield.cpp:255-272 | Run |
| CLICK-8 | A chord opens every unflagged cell around it. If a flag was wrong, that opens mines, and each mine costs you. | Minefield.cpp:346 | Run |
| CLICK-9 | Opening a cell with no mines around it opens its neighbours, and spreads. It never opens flagged cells. | Minefield.cpp:124, Cell.cpp:56 | Run |
| CLICK-10 | Opening a mine only costs points. You keep playing. | Score.cpp:21 | Run |
| CLICK-11 | When two players go for one cell, the first click to reach the server gets it. The other gets nothing. | GameControllerServer.cpp:154 | Run |
| CLICK-12 | Your own click shows on your screen at once, before the server answers. | GameControllerClient.cpp:299 | Run |

When you let go of left and right one after the other, the second release is a normal button release. If left is released last, it opens the cell under the pointer (Read).

## 4. Scoring

The server keeps the scores and sends the new total with each click, so all players see the same scores. Scores can go below zero.

| Event | Death match | Tournament | 3BV |
|---|---|---|---|
| Put down a flag, right or wrong | +5 | + *flag points* (default 0) | same as Tournament |
| Take your flag back | -5 | - *flag points* | same as Tournament |
| Open a mine | -20 | - *mine penalty* (default 20) | same as Tournament |
| Another player opens your wrong flag | you lose 30 | you lose *wrong flag penalty* (default 30) | same as Tournament |
| Each wrong flag of yours still there at the end | -40 | - *end penalty* (default 40) | same as Tournament |
| Open a cell with number n | +n | n x *multiplier* (default 1) | see SCORE-6 |

All of that table is **Run**. The code is in Score.cpp:7, 86 and 116.

| Id | Rule | Where | Check |
|---|---|---|---|
| SCORE-1 | Nothing tells you whether a flag was right when you place it. The +5 is paid either way. | Score.cpp:92 | Run |
| SCORE-2 | The player who opens a wrongly flagged cell also gets the points for its number. | Score.cpp:15-34 | Run |
| SCORE-3 | A chord pays for every cell it opens, and charges for every mine it opens. | Score.cpp:21-29 | Run |
| SCORE-4 | When an empty cell spreads, you are paid only for the 8 cells next to the one you clicked. Cells further out pay nothing. | Score.cpp:25 | Run |
| SCORE-5 | Tournament points are rounded towards zero. With x1.5: 1, 3, 4, 6, 7, 9, 10, 12 for numbers 1 to 8. With x0.5: 0, 1, 1, 2, 2, 3, 3, 4. | Score.cpp:49, 55 | Run |
| SCORE-6 | 3BV mode pays the multiplier, cut to a whole number, once per whole empty area, and once for each number that does not touch an empty area. | Score.cpp:59, Minefield.cpp:138 | Run |

**SCORE-4 usually pays less than the scoring notes say.** `SCORING.txt` says you get the points for all 8 neighbours. In the code, a neighbour pays nothing if the spread reached it before its own turn. The scan goes left to right, and top to bottom within each column. In a test on random Intermediate boards, 3,546 of 4,895 clicks on empty cells (72%) paid less than the 8 neighbours add up to, by at most 9 points. Example: on this board, clicking (2,1) pays 0, although its neighbours add up to 6.

```text
 0 0 0 2 *
 0 0 0 2 *
 1 1 0 1 1
 * 1 0 0 0
 1 1 0 0 0
```

**SCORE-5 detail.** Rounding happens on the running total for one click. If a chord opens a mine and then numbers, the player can end up a point or so better off per number than if each were rounded alone.

**SCORE-6 detail.** Clicking a number on the edge of an empty area takes that area's point. A number that touches two areas uses up both for one point. Over 400 random boards cleared with left clicks, the total matched the true 3BV on 301 and was lower on 99. It was never higher.

## 5. End of the game

| Id | Rule | Where | Check |
|---|---|---|---|
| END-1 | The game ends when no safe cell is still closed and unflagged. Mines need not be flagged. | Minefield.cpp:181 | Run |
| END-2 | A safe cell with a wrong flag counts as finished, so a wrong flag on the last safe cell ends the game. The flagger then pays the end penalty. | Minefield.cpp:183 | Run |
| END-3 | At the end, clicks stop, then the penalties for wrong flags are taken, then final scores are sent. | GameControllerServer.cpp:182-196 | Run |
| END-4 | If the host presses "Stop game", the game ends **without** those penalties. | multimine.cpp:712 | Read |
| END-5 | No winner is announced. Leftover mines and wrong flags are not shown. The smiley puts on sunglasses for everyone. | GameControllerClient.cpp:510, MinefieldGUI.cpp:159 | Read |
| END-6 | There is no time limit and no penalty for doing nothing. | - | Read |

## 6. Hosting, joining and leaving

| Id | Rule | Where | Check |
|---|---|---|---|
| NET-1 | The host's game is server and player in one. The host joins its own server first, so is normally player 1. | multimine.cpp:672-679 | Read |
| NET-2 | Defaults: 4 players, port 14988, name "A nameless server". The player limit is 2 digits and is not checked. | GameControllerServer.cpp:56, 76 | Read |
| NET-3 | A joining player must have version 26 or later. They get the lowest free player number. | Network.cpp:535, 548 | Read |
| NET-4 | Starting a game sends seed, size, mines and mode. There is always a 5 second "Get ready" wait. Anyone whose board checksum has not matched by then is dropped. | GameControllerServer.cpp:380-410 | Read |
| NET-5 | Scores go back to 0 at the start of each game. | GameController.cpp:140 | Run |
| NET-6 | If a player leaves during a game, their flags and open cells stay but belong to nobody. Their flags turn grey. | GameController.cpp:203, MinefieldGUI.cpp:62 | Run (ownership), Read (grey) |
| NET-7 | If the host leaves, the game is over for everyone. | Network.cpp:240 | Read |
| NET-8 | You cannot change colour during a network game. You can change your name. Two players may have the same name or colour. | GameControllerClient.cpp:89, 106 | Read |
| NET-9 | The scoring boxes only matter in Tournament and 3BV. Picking Death match locks them, but they unlock again after a server start or a game end. All settings lock while a game is on. Changes show live on the other players' screens. | GameControllerServer.cpp:69, 108, 124, 365, 423 | Read |
| NET-10 | Chat messages are up to 99 characters and go to everyone. The server fills in who sent it. | GameController.cpp:61, GameControllerServer.cpp:451 | Read |

## 7. Practice board and display

| Id | Rule | Where | Check |
|---|---|---|---|
| UI-1 | Before joining a game you get a 10x10 board with 20 mines. You can open cells, but there is no score, timer, flags or end. | GameControllerClient.cpp:23 | Run (no score, no flag), Read (rest) |
| UI-2 | The counter goes **up** with your own flags. It does not show mines left. | GameControllerClient.cpp:315 | Run |
| UI-3 | The timer counts up in seconds from the start of play. | GameController.cpp:158, 224 | Read |
| UI-4 | Scores show 4 digits, the timer and counter 3. Higher digits are cut off. A minus sign takes the first place. | DigitalDisplayGUI.cpp:20 | Read |
| UI-5 | Open cells are tinted one sixth of the way from grey to the opener's colour. Flags are in the owner's colour. | MinefieldGUI.cpp:56, 138 | Read |
| UI-6 | Cells are 16x16 pixels. A board too big for the screen is refused with a message. | GUI.cpp:250, GameControllerClient.cpp:649 | Read |
| UI-7 | The smiley only reacts to clicks. It never restarts a game. | Smilie.cpp | Read |
| UI-8 | Name and colour are kept in `Player.nfo`, and recent servers in `Servers.nfo`. A new player gets the name "Player" plus a number, and a random colour. | GameControllerClient.cpp:32-86, multimine.cpp:181, 258 | Read |
| UI-9 | Typing l, u, i, g, i in the main window opens the Luigi vote. | multimine.cpp:990 | Read |

## 8. Bugs that change the game

Each has the choice I assumed for a remake. **These are assumptions for Clive to confirm or change.**

| Id | What v27 does | Check | Assumed for a remake |
|---|---|---|---|
| BUG-1 | If your wrong flag is on an **empty** cell and another player opens it, you normally keep your +5 and lose nothing. The spread overwrites who the flagger was. If the cells around it were already open, you do lose 30. | Run | Fix: always take the penalty. |
| BUG-2 | The player in the last slot keeps their score from the previous game. With a 2 player limit, scores of 11 and 22 started the next game as 0 and 22. | Run | Fix: everyone starts at 0. |
| BUG-3 | Screens can disagree after fast clicks. If you flag, unflag and flag again before the server answers, your screen shows no flag while everyone else sees one. | Run | Fix: the server's answer wins. |
| BUG-4 | If you chord just as another player removes a flag, your screen opens cells that stay closed for everyone else. You get no points, and clicking those cells again does nothing. | Run | Fix: the server's answer wins. |
| BUG-5 | A player who joins during a game is told to wait, but their clicks still count. They land on the real board while the player sees a different one. | Read | Fix: they wait for the next game. |
| BUG-6 | A full server never tells the player it is full. | Read | Fix: tell them. |
| BUG-7 | In Tournament and 3BV the timer and flag counter carry on from the last game. This is Bug 14 in the notes. | Read | Fix: reset both. |
| BUG-8 | On the practice board, a right click lowers the counter below zero and places no flag. The April 2007 edit to `Cell.cpp` did this. In November 2006 nothing happened. | Run (2007), Read (2006) | Fix: nothing happens. |
| BUG-9 | The server trusts any click type it is sent. A cheating program can send "button pressed" for each cell and end the game. | Run | Fix: accept only open, flag and chord. |
| BUG-10 | Pressing "Stop game" during the 5 second wait starts another new game. | Read | Fix: cancel the start. |
| BUG-11 | Clicks up to 15 pixels left of or above the field count as the first column or row. | Read | Fix: ignore them. |
| BUG-12 | Changing the multiplier sends a number where other players' games expect text, which probably crashes them. | Read | Fix. |
| BUG-13 | Opening a wrong flag left by a player who has gone writes outside the score list. | Run | Fix: no penalty to anyone. |

## 9. Where the documents and the code disagree

| Topic | Document | Code |
|---|---|---|
| Spreading from an empty cell | `SCORING.txt`: points for all 8 neighbours. The message shown on joining: 0 points. | Between the two. See SCORE-4. |
| Scoring message on joining | Always lists the Death match points. | It is the same text in Tournament and 3BV, where it is wrong. |
| Flagging offline | `HOW_TO_PLAY.txt`: you cannot flag. | Right, but see BUG-8. |
| "Capture the flag" mode | Named in the code. | Commented out. It never existed as a playable mode. |

## 10. How the rules changed

| Version | Change |
|---|---|
| 23 July 2003 | No network and no scoring. Mines were never placed in the first row or column. Open mines did not count towards a chord. |
| v20, September 2003 | Death match scoring with today's values. Mines can be anywhere, and open mines count in a chord. The game ended only when **every** cell was open or flagged, so all mines had to be dealt with. Port 4987. |
| v22, October 2003 | No rule changes. |
| v25 | Tournament mode, and the game ends once the safe cells are done. This is from the release notes, as the v25 source is not in the repo. |
| v27, November 2006 | 3BV mode. Port 14988. Accepts version 26 and later. |
| v27, April 2007 | Only BUG-8 changed. |

Ideas in the 2003 design notes that were never built: growing penalties for each wrong flag, extra points for opening a cell someone else flagged, a double click to open another player's flag, question marks, banning grey as a player colour, team games, and a penalty or "give up" button for idle players.

## 11. Network messages

Each message is a 4 byte type (little endian) and then a fixed size body. There is no length field. An unknown type ends the connection. Sizes were measured with the compiler. The types are in Network.h:179.

| Type | Message | Body bytes | Type | Message | Body bytes |
|---|---|---|---|---|---|
| 0 | refuse player | 8 | 14 | clicks now accepted | 0 |
| 1 | ask for player data | 8 | 15 | game ended | 0 |
| 2 | player data | 44 | 16 | score change | 16 |
| 3 | server full | 0 | 17 | leave (never used) | - |
| 4 | player accepted | 40 | 18 | player left | 4 |
| 5 | new player | 40 | 19 | board checksum | 4 |
| 6 | existing player | 40 | 20 | checksum answer | 1 |
| 7 | change name | 32 | 21 | chat to server | 108 |
| 8 | change colour | 4 | 22 | chat to all | 108 |
| 9 | name changed | 36 | 23 | bad packet (never used) | - |
| 10 | colour changed | 8 | 24 | setting changed | 8 |
| 11 | click | 12 | 25 | ask for server details | 0 |
| 12 | click for all, with scores | 28 | 26 | server details | 80 |
| 13 | game starting | 20 | | | |

A click is action, x, y (4 bytes each). Actions: 0 move, 1 left down, 2 left up, 3 middle down, 4 middle up, 5 right down, 6 right up. The game only sends 2, 4 and 5. Scores are clicker, clicker's total, flagger, flagger's total. "Setting changed" uses the Windows control numbers in `resource.h` (for example 1025 height, 1028 width, 1027 mines, 1029 mode).

## 12. Other assumptions

1. Version 27 as of April 2007 is the reference, not an earlier version.
2. Everything in sections 2 to 7 is kept as it is, including no first-click safety, flags paying before they are proved right, and no winner message.
3. The uneven spread scoring in SCORE-4 is kept, because it is how the game has scored since 2003. The other choice is to pay all 8 neighbours, as `SCORING.txt` intended.
4. The 3BV shortfall in SCORE-6 is kept for the same reason.

## 13. Source files covered

All 52 files in `src/` ending in `.cpp` or `.h` are accounted for.

- **Rules:** Cell, Score, Minefield, GameController, GameControllerServer, GameControllerClient, Player.
- **Network:** Network, MMPSocket, ListeningSocket.
- **Input, windows and drawing:** multimine, GUI, MinefieldGUI, CellGUI, BlockGUI, DBlock, DBlockGUI, DigitalDisplay, DigitalDisplayGUI, Digits, Topbar, Smilie, SmilieGUI.
- **Support, no rules:** SLList, Exception.h, resource.h.
- **Empty files:** bling.cpp, createFileOfSize.h.
