# Multimine rulebook

This explains the rules in plain words. The exact steps of version 27 are in [spec-rules.md](multimine-v27/spec-rules.md).

**This file moves on with the game.** It starts as the rules of version 27, with its bugs in section 8 and the new ideas in section 12. When a bug is fixed or an idea is built, the same commit takes it off its list and changes the rule. The other documents in [multimine-v27](multimine-v27/README.md) stay as the record of version 27.

"Where" gives line numbers in the version 27 source, which is on the branch `release/v27-2007-04`. Rules that have changed since then name the function instead.

The rules were first written down from the C++ version 27 source (last changed 12 April 2007). The C# port was not read.

**How sure each rule is**

- **Run**: the original rule code was compiled and played through the case. Most of these runs come from the earlier document's check (`tests/v27-rules` on branch `claude/project-thread-4ofsry`). Those marked **Run (new)** were run for this rulebook with [extra-checks.cpp](multimine-v27/extra-checks.cpp).
- **Run (v29)**: tried in the running version 29 program, under Wine.
- **Read**: the code says so directly, but it was not run.
- **Likely**: worked out from the code and from how Windows normally behaves. It needs a test with the real game.

Ids from the earlier document (`multimine-v27-rules.md`) are kept. Ids marked † are new. Paths are in `src/`.

## 1. The game in short

Several players share one minefield over the network and all click at the same time. There are no turns and nobody dies. Points come from opening numbered cells and, in Death match, from placing flags. Opening mines and leaving wrong flags cost points. The game ends when every safe cell is open. The highest score wins, and the game names the winner.

## 2. The board

| Id | Rule | Where | Sure |
|---|---|---|---|
| BOARD-1 | Presets, as width x height / mines: Beginner 9x9/10, Intermediate 16x16/40, Expert 30x16/99, Super Duper 30x30/200. Beginner is selected first. | GameController.cpp:14, 106 | Run |
| BOARD-2 | The host may type any width, height and mine count, up to 3 digits each. Width and height must be at least 1. Zero mines is allowed. | GameController.cpp:63-65, 133 | Run |
| BOARD-3 | Each mine picks a random x, then a random y. If the spot is taken it picks again. Eleven taken spots in a row for one mine cancels the start with "Please choose a larger arena, or fewer mines". | Minefield.cpp:61-104, GameControllerServer.cpp:361 | Run |
| BOARD-4 | Your first click is safe. Left clicks that open mines cost nothing until you open a safe cell, for 5 mines at most. The mines are not moved. See the end of section 4. | GameControllerServer.cpp, checkFirstClick | Run (v29) |
| BOARD-5 | A number is the count of mines in the 8 cells around it. | Minefield.cpp:93 | Run |
| BOARD-6 | The host chooses who knows where the mines are, in the box "Who knows where the mines are". In a **zero trust** game only the host's program knows. In a **full trust** game every program builds the board itself from the same seed, which is the server's Windows tick count. | GameControllerServer.cpp, beginNewGame | Run (v29) |
| BOARD-7 | Boards are compared with a checksum of every cell, so that any two different boards should give different sums. It is the 32 bit FNV-1a hash of the width, the height, and a 1 or 0 for each cell, column by column. | Minefield.cpp, getHash | Run (v29) |
| BOARD-8 † | The field has a hidden border one cell wide, already open, so edge cells need no special handling. It never holds mines. | Minefield.cpp:43-56 | Read |
| BOARD-9 † | One extra position is always drawn after the last mine. It is not used, but a remake that shares the random stream must allow for it. | Minefield.cpp:98 | Read |
| BOARD-10 † | Opening an empty area works through a list, so a board of any size opens without running out of stack. | Minefield.cpp, revealSurroundings | Run (v29) |

**Random numbers.** To build the same boards, use Microsoft's old `rand()`: `state = state * 214013 + 2531011` (32 bit), result `(state >> 16) & 0x7fff`. Then x is `rand() % width` and y is `rand() % height`. Test value: seed 12345, 9x9, 10 mines gives mines at (3,0) (6,1) (1,3) (6,3) (0,4) (1,4) (2,4) (5,5) (4,6) (2,7).

**When BOARD-3 fails.** It never failed in 20,000 tries for each preset. On 16x16 it failed about 0.5% of the time at 50% mines, 26% at 70%, 74% at 80% and nearly always at 90%.

**Zero trust and full trust (NEW-2).** Asked for by Clive on 24 December 2026.

- In both, the host decides, and the first click to reach the host gets the cell (CLICK-11). In full trust a cell may change on your screen when the host's answer differs from what you saw.
- In full trust a changed program could show the mines. Use it with people you trust. v27 was always full trust.
- Scores and other players' clicks still arrive when the host sends them.
- The choice can't change during a game. The box starts on zero trust.
- In zero trust the mines come from Windows' random numbers for security, not from a seed, so they can't be worked out from the time.

## 3. Clicking

### Buttons

| Id | Rule | Where | Sure |
|---|---|---|---|
| CLICK-1 | Left opens a cell on **release**, on the cell under the pointer at that moment. | multimine.cpp:897, Minefield.cpp:244 | Read |
| CLICK-2 | Right places or removes a flag on **press**. | multimine.cpp:933, Minefield.cpp:282 | Read |
| CLICK-3 | Middle, or left and right together, is a chord. It acts when the first of the buttons is released. | multimine.cpp:889, 904, 925, 939, 953 | Read |
| CLICK-13 † | With left and right, the order matters. Pressing **right first** also flags or unflags the cell, because the flag happens before left is pressed. Pressing left first does not. | multimine.cpp:889, 939-943 | Read |
| CLICK-14 † | After a two-button chord, the second release is an ordinary release. If left is released last, it opens the cell under the pointer. | multimine.cpp:912, 956 | Read |
| CLICK-15 † | Holding left shows the cell pressed, and holding a chord shows the closed cells around it pressed. Dragging moves this along. None of it is sent to anyone. | Minefield.cpp:238, 251, 292, GameControllerClient.cpp:305 | Read |
| CLICK-16 † | Releasing outside the field does nothing. The mouse is captured, so the game sees the release even outside its window. | GameControllerClient.cpp:300, multimine.cpp:886 | Read |

### What a click does

| Id | Rule | Where | Sure |
|---|---|---|---|
| CLICK-4 | You cannot open a cell with your own flag. Unflag it first. | Cell.cpp:59 | Run |
| CLICK-5 | You **can** open a cell with another player's flag, with one left click. | Cell.cpp:59 | Run |
| CLICK-6 | Only the owner can remove a flag. A right click on someone else's flag does nothing. | Cell.cpp:41 | Run |
| CLICK-7 | A chord works on an open, safe cell when the flags plus open mines around it equal its number. Anyone's flags count. | Minefield.cpp:255-272 | Run |
| CLICK-8 | A chord opens every unflagged cell around it. If a flag was wrong this opens mines, and each one costs you. | Minefield.cpp:346 | Run |
| CLICK-9 | Opening a cell with no mines around it opens its neighbours, and spreads. It also opens cells that other players have flagged, but never your own flags. See below. | Minefield.cpp, revealSurroundings | Run (v29) |
| CLICK-10 | Opening a mine only costs points, or nothing while your first click is safe (BOARD-4). You keep playing. | Score.cpp, getPointsFromRevealing | Run (v29) |
| CLICK-11 | If two players go for one cell, the first click to reach the server gets it. | GameControllerServer.cpp:154 | Run |
| CLICK-12 | In full trust your own click shows on your screen at once, before the server answers. If the answer is different, your screen is put right. In zero trust an opened cell shows when the answer arrives. Flags show at once in both. | GameControllerClient.cpp, tryClick, catchUpWithServer | Run (v29) |
| CLICK-17 † | The spread goes left to right, and top to bottom within each column. It finishes each empty neighbour completely before moving to the next. This order decides who is paid what (SCORE-4). | Minefield.cpp:356-366 | Read |
| CLICK-18 † | There are no question marks and no double click. | whole source | Read |

**Spreading over flags (NEW-1).** Asked for by Clive on 24 December 2026. In version 27 a spread left every flag alone, so a row of flags worked as a wall.

- The flag's owner pays the wrong-flag penalty for each flag opened: 30 in Death match. A spread only ever reaches safe cells, so these flags are always wrong.
- The player who opened the area gets the number under each flag, at any distance from the click. Other cells still pay as in SCORE-4. In 3BV the area is paid once (SCORE-6).
- The spread carries on through a flagged empty cell, so flags no longer work as a wall.
- Your own flags stay, as in CLICK-4, and still block the spread.
- Nobody pays for the flag of a player who left.
- A chord still leaves every flag beside it alone (CLICK-8). If it opens an empty cell, the spread from that cell follows this rule.

## 4. Scoring

The server keeps the scores and sends new totals with each click, so everyone sees the same scores. Scores can go below zero.

| Event | Death match | Tournament | 3BV |
|---|---|---|---|
| Place a flag, right or wrong | +5 | + *Flagged Cell* (default 0) | same as Tournament |
| Remove your flag | -5 | - *Flagged Cell* | same as Tournament |
| Open a mine | -20 | - *Revealed Mine Cell* (default 20) | same as Tournament |
| Another player opens your wrong flag | you lose 30 | you lose *Previous Player Incorrectly Flagged Cell Penalty* (default 30) | same as Tournament |
| Each wrong flag of yours at the end of the game (END-2) | -40 | - *Incorrectly Flagged Cell at End of Game* (default 40) | same as Tournament |
| Open a cell with number n | +n | n x *Multiplier* (default 1) | see SCORE-6 |

All of the table is **Run**. The code is Score.cpp:10, 86 and 116. The defaults are in multimine.h:25-29 and GameControllerServer.cpp:114-118.

| Id | Rule | Where | Sure |
|---|---|---|---|
| SCORE-1 | Nothing says whether a flag was right when you place it. The points are paid either way. | Score.cpp:92 | Run |
| SCORE-2 | Whoever opens a wrongly flagged cell also gets the points for its number. | Score.cpp:15-34 | Run |
| SCORE-3 | A chord pays for every cell it opens and charges for every mine it opens. | Score.cpp:21-29 | Run |
| SCORE-4 | When an empty cell spreads, only the 8 cells next to the one you clicked can pay. A neighbour pays nothing if the spread reached it before its own turn. | Score.cpp:26-30, Minefield.cpp:349-360 | Run |
| SCORE-5 | Tournament points are cut towards zero. With 1.5: 1, 3, 4, 6, 7, 9, 10, 12 for numbers 1 to 8. With 0.5: 0, 1, 1, 2, 2, 3, 3, 4. The cut is made on the running total of one click, not on each cell. | Score.cpp:49, 55 | Run |
| SCORE-6 | 3BV pays the true 3BV. Opening the whole board pays exactly the board's 3BV, times the multiplier. | Score.cpp, getPointsFromRevealing | Run (v29) |
| SCORE-11 † | The point for each 3BV is only paid in 3BV games. Opening an empty area pays nothing for its empty cells in Death match and Tournament. | Score.cpp, getPointsFromRevealing | Run (v29) |
| SCORE-7 † | In 3BV the multiplier is cut to a whole number, so 1.5 pays 1 and 0.5 pays nothing. | GameControllerServer.cpp:347 | Run (new) |
| SCORE-8 † | The multiplier box takes any 3 characters, so a negative works: -1 in Tournament charges you for opening numbers. Text that is not a number counts as 0. The other boxes take digits only, and an empty box counts as 0. | Script1.rc:131, GameControllerServer.cpp:337-347 | Run (new) for -1, Read for the rest |
| SCORE-9 † | The settings are read once, when the host presses "Start game". | GameControllerServer.cpp:337-347 | Read |
| SCORE-10 † | Death match ignores the boxes and always uses 5, 20, 30, 40 and 1. | Score.cpp:15-36, 90, 120 | Run |

**SCORE-4 in practice.** On random Intermediate boards, 3,546 of 4,895 clicks on empty cells (72%) paid less than the 8 neighbours add up to, by at most 9 points. On this board, clicking (2,1) pays 0 although its neighbours add up to 6:

```text
 0 0 0 2 *
 0 0 0 2 *
 1 1 0 1 1
 * 1 0 0 0
 1 1 0 0 0
```

**SCORE-6 in detail (NEW-5).** Asked for by Clive on 24 December 2026.

- An empty area pays the multiplier once, to whoever first opens one of its empty cells.
- A number that touches no empty cell pays the multiplier once.
- A number that touches an empty cell pays nothing, even if it is opened first.
- The multiplier is still cut to a whole number (SCORE-7).

**Safe first click (NEW-7).** Asked for by Clive on 24 December 2026.

- It applies to each player, in each game, in every mode.
- It ends when that player opens a safe cell. The 6th mine costs as usual.
- The mines don't move, and they open for everyone to see.
- Placing flags doesn't use it up.
- A chord that opens anything ends it, and is charged as usual.
- The chat tells the player how many free mines are left.

## 5. Start and end of a game

| Id | Rule | Where | Sure |
|---|---|---|---|
| START-1 † | Only the host can start. One player is enough. Nobody has to say they are ready: the "Ready" button on a joiner's window does nothing. | multimine.cpp:706, 529-535, GameControllerClient.cpp:181 | Read |
| START-2 † | The server builds the board, then sends its height, width, mines, mode and trust, and in full trust the seed. In full trust each player builds the same board. Then every player sends back a checksum. In zero trust it only covers the size. | GameControllerServer.cpp, beginNewGame, checkClientHash | Run (v29) |
| START-3 † | Players whose checksum matches see "The server will begin in a few moments. Get ready...". Its Cancel button leaves the server. | GameControllerClient.cpp:480, multimine.cpp:361 | Read |
| START-4 † | The wait is always 5 seconds, even if everyone has answered. Then anyone without a matching checksum is dropped and clicks start to count. "Stop game" or "Stop Server" during the wait cancels the start. | multimine.h:35, GameControllerServer.cpp:382, 397 | Read |
| START-5 † | At the start, scores show 0, the smiley smiles, "Game On!" appears and the game window comes to the front. | GameControllerClient.cpp:491 | Read |
| END-1 | The game ends when every safe cell is open. Mines need not be flagged. It can also end as END-2 says. | Minefield.cpp, isEndOfGame | Run (v29) |
| END-2 | The game also ends when every cell is open or has a flag, mines included. At least one flag is then wrong. The wrong flags are shown and paid for, in every mode. While one cell is closed without a flag, a wrong flag ends nothing. | Minefield.cpp, isEndOfGame | Run (v29) |
| END-3 | At the end, clicks stop, then the wrong-flag penalties are taken, then final scores are sent. | GameControllerServer.cpp:182-196 | Run |
| END-4 | "Stop game" takes the wrong-flag penalties too. It ends the game in the same way as opening the last safe cell. | GameControllerServer.cpp, finishGame | Run (v29) |
| END-5 | Wrong flags are shown at the end, on every screen. Leftover mines are not. The winner is named in the chat. | Minefield.cpp, markWrongFlags; GameControllerServer.cpp, announceWinner | Run (v29) |
| END-6 | There is no time limit and no penalty for doing nothing. | whole source | Read |
| END-7 † | The end is only checked after a click reaches the server. If a player leaves, that alone never ends a game. | GameControllerServer.cpp:182 | Read |
| END-8 † | Players who left pay no end penalty. | GameControllerServer.cpp:188 | Read |

**A wrong flag doesn't count as an open cell (NEW-8).** Clive reported on 24 December 2026 that a game ended while a closed cell was left that someone could have clicked. In version 27 a flagged cell counted as done, even when the flag was wrong.

**Every cell claimed (BUG-32).** Clive reported on 26 December 2026 that a game went on after every cell was open or flagged, because some of the flags were wrong. Nothing on the screen said so.

- The game ends with the click that leaves no closed cell without a flag. That click can be the flag itself.
- It then goes as every end does: the wrong flags are shown (NEW-4), their owners pay the end penalty, and the winner is named.
- A closed mine without a flag keeps the game going, even if every other cell is claimed and only wrong flags are left to open. The players can't tell that it is a mine.
- Only the server decides this, because in zero trust the players don't know which flags are wrong.
- Chosen by Clive on 26 December 2026. The other choice was to cross out the wrong flags and play on until they are opened.

**Cells left (NEW-9).** Asked for by Clive on 26 December 2026, because near the end it was hard to see what was left to do.

- Three digits at the right end of the top row, after the timer, show how many safe cells are not open yet. The game ends when they reach 0 (END-1), or earlier as END-2 says.
- The count is width x height - mines - open safe cells. Mines never count, opened or not.
- A safe cell under a flag still counts, right up to the moment it is opened. So if it is higher than the number of closed cells without a flag, some flag is wrong.
- Everyone sees the same count, apart from clicks that the server has not answered yet.
- With more than 999 cells left it shows 999.
- It works on the practice board too, but reaching 0 there ends nothing (UI-1).
- If the game ends in another way than END-1, it keeps the count that was left.

**Wrong flags at the end (NEW-4).** Asked for by Clive on 24 December 2026.

- It covers every wrong flag, whoever placed it. The picture is `cell_wrong_bomb.bmp` in the flag owner's colour, or grey if the owner left.
- Right flags and unopened mines stay as they are.
- The order at the end is: clicks stop, wrong flags are shown, penalties are taken, final scores are sent, the winner is named.

**"Stop game" (NEW-6).** Asked for by Clive on 24 December 2026.

- It shows the wrong flags (NEW-4), takes the penalties and names the winner (NEW-3).
- Stopping during the 5 second countdown scores nothing and names nobody. "Stop Server" also does neither.

**The winner (NEW-3).** Asked for by Clive on 24 December 2026.

- The chat says "System: Alice wins with 45 points". On a tie, each of them "shares first place with 45 points".
- Everyone who played gets sunglasses, not only the winners (NEW-10).
- Only players who started the game and are still there count. A negative score can win.

**Sunglasses (NEW-10).** Asked for by Clive on 26 December 2026.

- Every player's smiley puts its sunglasses on when a game ends, also after "Stop game". It takes them off when the next game begins.
- A game that is stopped during the 5 second countdown never began, so the smiley keeps smiling.
- A player who sat the game out gets none.

## 6. Hosting, joining and leaving

| Id | Rule | Where | Sure |
|---|---|---|---|
| NET-1 | The host's program is server and player in one. It joins its own server first, so it is normally player 1. | multimine.cpp:672-679 | Read |
| NET-2 | Defaults: 4 players, port 14988, name "A nameless server". The player limit is 2 digits. | GameControllerServer.cpp:56-65, GameController.cpp:62 | Read |
| NET-3 | A joiner and the host must both be version 29 or later. Anyone older is told that the versions differ. Joiners get the lowest free player number. | Network.cpp, processPendingMessage; GameControllerClient.cpp, ServerAcceptedConnection | Run (v29) |
| NET-4 | See START-2 to START-4. | | |
| NET-5 | Scores go back to 0 at the start of each game. | GameController.cpp:140 | Run |
| NET-6 | If a player leaves during a game, their flags and open cells stay but belong to nobody. The flags turn grey and can't be removed, only opened. Their open cells lose their tint. Nobody pays when one of the wrong flags is opened. | GameController.cpp:203, MinefieldGUI.cpp:59, 140 | Run (ownership), Read (display) |
| NET-7 | If the host leaves, the game is over for everyone. They see "Server closed", and so does the host's own player. | Network.cpp:240-248 | Read |
| NET-8 | You can't change colour during a network game. You can change your name. Two players may share a name or colour. An empty name is refused. | GameControllerClient.cpp:89, 106, multimine.cpp:143 | Read |
| NET-9 | The scoring boxes matter only in Tournament and 3BV. Picking Death match locks them, but starting the server or ending a game unlocks them. All settings lock while a game is on. | GameControllerServer.cpp:108, 124, 372, 423 | Read |
| NET-10 | Chat messages are up to 99 characters and go to everyone, including the sender. The server fills in who sent it. | GameController.cpp:61, GameControllerServer.cpp:451 | Read |
| NET-11 † | A place is typed as `name` or `name:port`. Without a port, 14988 is used. Only what is in the box counts. | multimine.cpp, ClientProc | Run (v29) |
| NET-12 † | The join list offers `localhost`, then recent places, then `toast.hopto.org`. | multimine.cpp:181-200 | Read |
| NET-13 † | Before connecting, everyone (the host too) must close a leftover test message: "This client successfully connected to server (above)...". It appears before the connection is tried, so it can be wrong. | MMPSocket.cpp:184 | Read |
| NET-14 † | The host's changes to size, mode and scores show live on other players' screens. The label "Score for each 3BV" does not, so joiners always see "Multiplier For Neighbouring Mines". | GameControllerServer.cpp:69, 136-141 | Read |
| NET-15 † | A player who leaves loses their score. If they come back they are a new player with 0. The old total stays stored under their number until a new player takes it, which sets it to 0. | GameController.cpp:193 | Read |
| NET-16 † | There is no check for a player who has gone silent. A lost connection is only noticed when Windows reports it, or at the next start. | GameControllerServer.cpp:400 | Read |
| NET-17 † | Messages go out in player number order, so the host and low numbers are sent each click slightly earlier. A shuffle was planned but is commented out. | Network.cpp:654-662 | Read |
| NET-18 † | Port 0 to 65535 is accepted when hosting. A player limit that is empty or 0 is refused. | GameControllerServer.cpp:76-90 | Read |
| NET-19 | A player who joins a full server is told that it is full, and can try again. | Network.cpp, denyClient; GameControllerClient.cpp, showRefusal | Run (v29) |
| NET-20 | A player who joins during a game sees "A game is being played. You will be in the next one." Until then their clicks do nothing. | GameControllerServer.cpp, isPlaying | Run (v29) |

## 7. Practice board and display

| Id | Rule | Where | Sure |
|---|---|---|---|
| UI-1 | On starting the program you get a 10x10 board with 20 mines. You can open, flag and chord cells (NEW-12), but there is no score, timer or end. It comes back when you leave a server. | GameControllerClient.cpp:23 | Run (score, flag), Read (rest) |
| UI-2 | The counter goes **up** with your own flags. It does not show mines left. | GameControllerClient.cpp:315-323 | Run |
| UI-3 | The timer counts up in seconds from the start of play. Each computer runs its own. | GameController.cpp:158, 224 | Read |
| UI-4 | Scores show 4 digits. The timer, the flag counter and the cells left (NEW-9) show 3. Higher digits are cut off. A minus sign takes the first place. | DigitalDisplayGUI.cpp:20, Topbar.cpp:26, GameController.cpp:24 | Read |
| UI-5 | Every player has a colour. The green background of the cell pictures is a marker and must never be seen: an open cell shows the opener's colour there, as a light tint one sixth of the way from the window's grey. The red of the flag picture is a marker too, and is replaced by the flag owner's full colour. | MinefieldGUI.cpp:56, 138 | Read |
| UI-6 | Cells are 16x16 pixels. If the board does not fit the screen, the player gets a message and sits that game out. They stay on the server. | GUI.cpp, fitsScreen; GameControllerClient.cpp, beginNewGame | Run (v29) |
| UI-7 | The smiley only reacts to the mouse. It never restarts a game. The "dead" face is never used. | Smilie.cpp:15 | Read |
| UI-8 | Name and colour are kept in `Player.nfo`, recent places in `Servers.nfo`. A new player is called "Player" plus the tick count, with a random colour. A name is up to 31 characters. | GameControllerClient.cpp:32-86, GameController.cpp:241-254 | Read |
| UI-9 | Typing l, u, i, g, i in the main window opens the Luigi vote. Yes and No each open a web page. | multimine.cpp:990, 332 | Read |
| UI-10 † | Other keys typed in between do not spoil the Luigi sequence. After it has opened once, pressing i opens it again. | multimine.cpp:993-1003 | Read |
| UI-11 † | Top row, left to right: your score, smiley, flag counter, timer, cells left (NEW-9). Under the last three are the words "flagged", "timer" and "remaining" (NEW-11, asked for by Clive on 26 December 2026). Other players' scores are on rows below, in their own colours. The top row needs 15 columns, so with a narrower board the window is wider than the board. | Topbar.cpp, setDisplayCoordinates | Run (v29) |
| UI-12 † | The colour box has 48 entries. The first is your current colour, which replaces black, so black can't be picked. Black in `Player.nfo` is also replaced with a random colour. | multimine.cpp:39, 68, GameControllerClient.cpp:59 | Read |
| UI-13 † | The scoring summary shown on joining is always the Death match one. It also says an empty cell pays 0 for the squares it reveals. Its last line says how the game ends (END-1, END-2). | GameControllerClient.cpp:247 | Read |
| UI-14 † | On your screen your own score is number 0, and your real player number is only used for messages. | GameControllerClient.cpp:220-233, 342 | Read |

**Flags on the practice board (NEW-12).** Asked for by Clive on 26 December 2026. A right click there places and removes a flag, as in a game, and the counter counts them. In versions 20 to 27 no flag appeared.

**Files.** `Player.nfo` holds the name, then the colour as hexadecimal blue-green-red. `Servers.nfo` holds one place per line, the last used first. Both are in the working folder. The code that wrote `chat-log.txt` is commented out in v27.

## 8. Bugs that change the game

All of them are fixed. To read about one, search the history: `git log --grep="BUG-5[:,]"`.

## 9. Where the documents and the code disagree

| Topic | Document | Code |
|---|---|---|
| Spreading from an empty cell | `SCORING.txt`: points for all 8 neighbours. The joining message: 0. | Between the two (SCORE-4). |
| Scoring message on joining | Lists Death match points in every mode. | Wrong for Tournament and 3BV. |
| Where to start a server | `HOW_TO_PLAY.txt`: File menu. | The menu is called Game (Script1.rc). |
| Scoring boxes in Death match | v25 notes: version 26 will lock them. | Only partly done (NET-9). |
| Capture the flag | Named in the code. | Commented out. Never playable. |

## 10. How the rules changed

This comes from the earlier document and `history/README.md`. I did not re-read the older source.

| Version | Change |
|---|---|
| 23 July 2003 | No network and no scoring. Mines were never placed in the first row or column. |
| v20, September 2003 | Death match scoring with today's values. Every mine had to be flagged or opened to finish. Port 4987. |
| v22, October 2003 | No rule changes. |
| v25, October 2006 | Tournament mode. The game ends once the safe cells are done. |
| v27, November 2006 | 3BV mode. Port 14988. Accepts version 26 and later. |
| v27, April 2007 | One change to right clicks on the practice board. |
| v29, December 2026 | Version 27 with its bugs fixed and new rules added. Only plays with version 29 or later. |

## 11. Questions and decisions

1. Should a remake pay the odd spread scoring as it is (SCORE-4), or all 8 neighbours as `SCORING.txt` says?
2. Should a flag still pay straight away, before anyone knows if it is right?
3. Should pressing right first in a two-button chord still place a flag?

**Decided by Clive on 24 December 2026:**

- A new version need not match v27 or play against it, and should fix its bugs.
- The C++ is fixed one bug at a time, and becomes the new reference version.
- The game carries on until every safe square is really open, in the C++ and the online version (NEW-8). On 26 December Clive added the end in END-2 (BUG-32).
- The game offers both trust modes (NEW-2).

**Chosen by Claude while building it.** Clive has seen these and can change them:

- The new C++ version is version 29, because 28 was the C# version.
- The box for NEW-2 starts on zero trust.
- The 5 free mines in NEW-7 include the first click, and the mines stay where they are.
- "Stop game" also names a winner, and ties are shared (NEW-3, NEW-6).

## 12. New ideas

None are waiting. NEW-1 to NEW-12 are in the game, and are described with the rules above.
