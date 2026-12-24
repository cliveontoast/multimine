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

Several players share one minefield over the network and all click at the same time. There are no turns and nobody dies. Points come from opening numbered cells and, in Death match, from placing flags. Opening mines and leaving wrong flags cost points. The game ends when no safe cell is still closed and unflagged. The highest score wins, but the game never announces a winner.

## 2. The board

| Id | Rule | Where | Sure |
|---|---|---|---|
| BOARD-1 | Presets, as width x height / mines: Beginner 9x9/10, Intermediate 16x16/40, Expert 30x16/99, Super Duper 30x30/200. Beginner is selected first. | GameController.cpp:14, 106 | Run |
| BOARD-2 | The host may type any width, height and mine count, up to 3 digits each. Width and height must be at least 1. Zero mines is allowed. | GameController.cpp:63-65, 133 | Run |
| BOARD-3 | Each mine picks a random x, then a random y. If the spot is taken it picks again. Eleven taken spots in a row for one mine cancels the start with "Please choose a larger arena, or fewer mines". | Minefield.cpp:61-104, GameControllerServer.cpp:361 | Run |
| BOARD-4 | There is no first-click safety. | Minefield.cpp:66 | Run |
| BOARD-5 | A number is the count of mines in the 8 cells around it. | Minefield.cpp:93 | Run |
| BOARD-6 | Every computer builds the board itself from the same seed. The seed is the server's Windows tick count. | GameControllerServer.cpp:335, GameControllerClient.cpp:459 | Read |
| BOARD-7 | Boards are compared with a checksum: the sum of x times y over all mines, counting from 0. Mines in the first row or column add nothing, so differences there can be missed (BUG-26). | Minefield.cpp:105-111 | Run |
| BOARD-8 † | The field has a hidden border one cell wide, already open, so edge cells need no special handling. It never holds mines. | Minefield.cpp:43-56 | Read |
| BOARD-9 † | One extra position is always drawn after the last mine. It is not used, but a remake that shares the random stream must allow for it. | Minefield.cpp:98 | Read |
| BOARD-10 † | Opening an empty area works by functions calling themselves. A large, nearly empty board runs out of stack and crashes (BUG-27). The presets are safe. | Minefield.cpp:124, 346 | Run (new) |

**Random numbers.** To build the same boards, use Microsoft's old `rand()`: `state = state * 214013 + 2531011` (32 bit), result `(state >> 16) & 0x7fff`. Then x is `rand() % width` and y is `rand() % height`. Test value: seed 12345, 9x9, 10 mines gives checksum 102 and mines at (3,0) (6,1) (1,3) (6,3) (0,4) (1,4) (2,4) (5,5) (4,6) (2,7).

**When BOARD-3 fails.** It never failed in 20,000 tries for each preset. On 16x16 it failed about 0.5% of the time at 50% mines, 26% at 70%, 74% at 80% and nearly always at 90%.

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
| CLICK-16 † | Releasing outside the field does nothing, except in the strip described in BUG-11. The mouse is captured, so the game sees the release even outside its window. | GameControllerClient.cpp:300, multimine.cpp:886 | Read |

### What a click does

| Id | Rule | Where | Sure |
|---|---|---|---|
| CLICK-4 | You cannot open a cell with your own flag. Unflag it first. | Cell.cpp:59 | Run |
| CLICK-5 | You **can** open a cell with another player's flag, with one left click. | Cell.cpp:59 | Run |
| CLICK-6 | Only the owner can remove a flag. A right click on someone else's flag does nothing. | Cell.cpp:41 | Run |
| CLICK-7 | A chord works on an open, safe cell when the flags plus open mines around it equal its number. Anyone's flags count. | Minefield.cpp:255-272 | Run |
| CLICK-8 | A chord opens every unflagged cell around it. If a flag was wrong this opens mines, and each one costs you. | Minefield.cpp:346 | Run |
| CLICK-9 | Opening a cell with no mines around it opens its neighbours, and spreads. It never opens flagged cells, whoever owns the flag. See the check below. | Minefield.cpp:124-129, Cell.cpp:56 | Run |
| CLICK-10 | Opening a mine only costs points. You keep playing. | Score.cpp:21 | Run |
| CLICK-11 | If two players go for one cell, the first click to reach the server gets it. | GameControllerServer.cpp:154 | Run |
| CLICK-12 | Your own click shows on your screen at once, before the server answers. | GameControllerClient.cpp:299-312 | Run |
| CLICK-17 † | The spread goes left to right, and top to bottom within each column. It finishes each empty neighbour completely before moving to the next. This order decides who is paid what (SCORE-4, BUG-24). | Minefield.cpp:356-366 | Read |
| CLICK-18 † | There are no question marks and no double click. | whole source | Read |

**Check: does the spread open cells that opponents have flagged, and pay for them?** Asked by Clive on 24 December 2026. **No.** The original rule code was run in all three modes, with player 2's flags on one empty cell and one number inside the area that player 1 opens.

| Player 1 does | Player 2's flag | Player 1 gets | Player 2 loses |
|---|---|---|---|
| Opens an empty cell, and the spread reaches the flags | Both stay | Nothing for the flagged cells | Nothing |
| Then left clicks the flagged empty cell | Goes | 0, because everything around it is open or flagged | 30 |
| Then left clicks the flagged number, a 3 | Goes | 3 (in 3BV 0, because that area was already paid) | 30 |
| Left clicks the flagged empty cell first, before anything is open | Goes, and the area opens | The usual spread points | Nothing, which is BUG-1 |

So in v27 an opponent's flag is only opened by clicking that cell directly. **New versions change this: see NEW-1 in section 12.** Flags also stop the spread: a full column of flags kept everything behind it closed. The 30 is the Death match value, and the default in the other modes. The check is [flag-spread-check.cpp](multimine-v27/flag-spread-check.cpp).

## 4. Scoring

The server keeps the scores and sends new totals with each click, so everyone sees the same scores. Scores can go below zero.

| Event | Death match | Tournament | 3BV |
|---|---|---|---|
| Place a flag, right or wrong | +5 | + *Flagged Cell* (default 0) | same as Tournament |
| Remove your flag | -5 | - *Flagged Cell* | same as Tournament |
| Open a mine | -20 | - *Revealed Mine Cell* (default 20) | same as Tournament |
| Another player opens your wrong flag | you lose 30 | you lose *Previous Player Incorrectly Flagged Cell Penalty* (default 30) | same as Tournament |
| Each wrong flag of yours at the end | -40 | - *Incorrectly Flagged Cell at End of Game* (default 40) | same as Tournament |
| Open a cell with number n | +n | n x *Multiplier* (default 1) | see SCORE-6 |

All of the table is **Run**. The code is Score.cpp:10, 86 and 116. The defaults are in multimine.h:25-29 and GameControllerServer.cpp:114-118.

| Id | Rule | Where | Sure |
|---|---|---|---|
| SCORE-1 | Nothing says whether a flag was right when you place it. The points are paid either way. | Score.cpp:92 | Run |
| SCORE-2 | Whoever opens a wrongly flagged cell also gets the points for its number. | Score.cpp:15-34 | Run |
| SCORE-3 | A chord pays for every cell it opens and charges for every mine it opens. | Score.cpp:21-29 | Run |
| SCORE-4 | When an empty cell spreads, only the 8 cells next to the one you clicked can pay. A neighbour pays nothing if the spread reached it before its own turn. | Score.cpp:26-30, Minefield.cpp:349-360 | Run |
| SCORE-5 | Tournament points are cut towards zero. With 1.5: 1, 3, 4, 6, 7, 9, 10, 12 for numbers 1 to 8. With 0.5: 0, 1, 1, 2, 2, 3, 3, 4. The cut is made on the running total of one click, not on each cell. | Score.cpp:49, 55 | Run |
| SCORE-6 | 3BV pays the multiplier once per whole empty area, and once for each number that does not touch an empty area. **New versions change this: see NEW-5.** | Score.cpp:59-82, Minefield.cpp:138-169 | Run |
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

**SCORE-6 in practice.** Clicking a number on the edge of an empty area takes that area's point. A number touching two areas uses up both for one point. Over 400 random boards cleared with left clicks, the total matched the true 3BV on 301 and was lower on 99. It was never higher. Part of the shortfall is BUG-24.

## 5. Start and end of a game

| Id | Rule | Where | Sure |
|---|---|---|---|
| START-1 † | Only the host can start. One player is enough. Nobody has to say they are ready: the "Ready" button on a joiner's window does nothing. | multimine.cpp:706, 529-535, GameControllerClient.cpp:181 | Read |
| START-2 † | The server builds the board, then sends seed, height, width, mines and mode. Each player builds the same board and sends back its checksum. | GameControllerServer.cpp:327-380 | Read |
| START-3 † | Players whose checksum matches see "The server will begin in a few moments. Get ready...". Its Cancel button leaves the server. | GameControllerClient.cpp:480, multimine.cpp:361 | Read |
| START-4 † | The wait is always 5 seconds, even if everyone has answered. Then anyone without a matching checksum is dropped and clicks start to count. | multimine.h:35, GameControllerServer.cpp:382, 397 | Read |
| START-5 † | At the start, scores show 0, the smiley smiles, "Game On!" appears and the game window comes to the front. | GameControllerClient.cpp:491 | Read |
| END-1 | The game ends when no safe cell is still closed and unflagged. Mines need not be flagged. | Minefield.cpp:181 | Run |
| END-2 | A wrong flag on the last safe cell ends the game. Its owner then pays the end penalty. | Minefield.cpp:183 | Run |
| END-3 | At the end, clicks stop, then the wrong-flag penalties are taken, then final scores are sent. | GameControllerServer.cpp:182-196 | Run |
| END-4 | "Stop game" ends the game **without** the wrong-flag penalties. **New versions change this: see NEW-6.** | multimine.cpp:712 | Read |
| END-5 | No winner is announced. Leftover mines and wrong flags are not shown. The smiley wears sunglasses for everyone, not only the winner. **New versions change this: see NEW-3 and NEW-4.** | GameControllerClient.cpp:510, MinefieldGUI.cpp:159 | Read |
| END-6 | There is no time limit and no penalty for doing nothing. | whole source | Read |
| END-7 † | The end is only checked after a click reaches the server. If a player leaves, that alone never ends a game. | GameControllerServer.cpp:182 | Read |
| END-8 † | Players who left pay no end penalty. | GameControllerServer.cpp:188 | Read |

## 6. Hosting, joining and leaving

| Id | Rule | Where | Sure |
|---|---|---|---|
| NET-1 | The host's program is server and player in one. It joins its own server first, so it is normally player 1. | multimine.cpp:672-679 | Read |
| NET-2 | Defaults: 4 players, port 14988, name "A nameless server". The player limit is 2 digits. | GameControllerServer.cpp:56-65, GameController.cpp:62 | Read |
| NET-3 | A joiner must be version 26 or later. Any newer version is accepted. They get the lowest free player number. | Network.cpp:535, 548 | Read |
| NET-4 | See START-2 to START-4. | | |
| NET-5 | Scores go back to 0 at the start of each game, except as in BUG-2. | GameController.cpp:140 | Run |
| NET-6 | If a player leaves during a game, their flags and open cells stay but belong to nobody. The flags turn grey and can't be removed, only opened. Their open cells lose their tint. | GameController.cpp:203, MinefieldGUI.cpp:59, 140 | Run (ownership), Read (display) |
| NET-7 | If the host leaves, the game is over for everyone. They see "Server closed", and so does the host's own player. | Network.cpp:240-248 | Read |
| NET-8 | You can't change colour during a network game. You can change your name. Two players may share a name or colour. An empty name is refused. | GameControllerClient.cpp:89, 106, multimine.cpp:143 | Read |
| NET-9 | The scoring boxes matter only in Tournament and 3BV. Picking Death match locks them, but starting the server or ending a game unlocks them. All settings lock while a game is on. | GameControllerServer.cpp:108, 124, 372, 423 | Read |
| NET-10 | Chat messages are up to 99 characters and go to everyone, including the sender. The server fills in who sent it. | GameController.cpp:61, GameControllerServer.cpp:451 | Read |
| NET-11 † | A place is typed as `name` or `name:port`. Without a port, 14988 is used. | multimine.cpp:225-245 | Read |
| NET-12 † | The join list offers `localhost`, then recent places, then `toast.hopto.org`. | multimine.cpp:181-200 | Read |
| NET-13 † | Before connecting, everyone (the host too) must close a leftover test message: "This client successfully connected to server (above)...". It appears before the connection is tried, so it can be wrong. | MMPSocket.cpp:184 | Read |
| NET-14 † | The host's changes to size, mode and scores show live on other players' screens. The label "Score for each 3BV" does not, so joiners always see "Multiplier For Neighbouring Mines". | GameControllerServer.cpp:69, 136-141 | Read |
| NET-15 † | A player who leaves loses their score. If they come back they are a new player with 0. The old total stays stored under their number until a new player takes it, which sets it to 0. | GameController.cpp:193 | Read |
| NET-16 † | There is no check for a player who has gone silent. A lost connection is only noticed when Windows reports it, or at the next start. | GameControllerServer.cpp:400 | Read |
| NET-17 † | Messages go out in player number order, so the host and low numbers are sent each click slightly earlier. A shuffle was planned but is commented out. | Network.cpp:654-662 | Read |
| NET-18 † | Port 0 to 65535 is accepted when hosting. An empty player limit is refused. | GameControllerServer.cpp:76-90 | Read |

## 7. Practice board and display

| Id | Rule | Where | Sure |
|---|---|---|---|
| UI-1 | On starting the program you get a 10x10 board with 20 mines. You can open cells, but there is no score, timer, flags or end. | GameControllerClient.cpp:23 | Run (score, flag), Read (rest) |
| UI-2 | The counter goes **up** with your own flags. It does not show mines left. | GameControllerClient.cpp:315-323 | Run |
| UI-3 | The timer counts up in seconds from the start of play. Each computer runs its own. | GameController.cpp:158, 224 | Read |
| UI-4 | Scores show 4 digits, the timer and counter 3. Higher digits are cut off. A minus sign takes the first place. | DigitalDisplayGUI.cpp:20, Topbar.cpp:26, GameController.cpp:24 | Read |
| UI-5 | Every player has a colour. The green background of the cell pictures is a marker and must never be seen: an open cell shows the opener's colour there, as a light tint one sixth of the way from the window's grey. The red of the flag picture is a marker too, and is replaced by the flag owner's full colour. | MinefieldGUI.cpp:56, 138 | Read |
| UI-6 | Cells are 16x16 pixels. If the board does not fit the screen, the player gets a message and an empty board. See BUG-19. | GUI.cpp:250, 328, GameControllerClient.cpp:649 | Read |
| UI-7 | The smiley only reacts to the mouse. It never restarts a game. The "dead" face is never used. | Smilie.cpp:15 | Read |
| UI-8 | Name and colour are kept in `Player.nfo`, recent places in `Servers.nfo`. A new player is called "Player" plus the tick count, with a random colour. | GameControllerClient.cpp:32-86, GameController.cpp:241-254 | Read |
| UI-9 | Typing l, u, i, g, i in the main window opens the Luigi vote. Yes and No each open a web page. | multimine.cpp:990, 332 | Read |
| UI-10 † | Other keys typed in between do not spoil the Luigi sequence. After it has opened once, pressing i opens it again. | multimine.cpp:993-1003 | Read |
| UI-11 † | Top row, left to right: your score, smiley, flag counter, timer. Other players' scores are on rows below, in their own colours. | Topbar.cpp:134 | Read |
| UI-12 † | The colour box has 48 entries. The first is your current colour, which replaces black, so black can't be picked. Black in `Player.nfo` is also replaced with a random colour. | multimine.cpp:39, 68, GameControllerClient.cpp:59 | Read |
| UI-13 † | The scoring summary shown on joining is always the Death match one. It also says an empty cell pays 0 for the squares it reveals. | GameControllerClient.cpp:247 | Read |
| UI-14 † | On your screen your own score is number 0, and your real player number is only used for messages. | GameControllerClient.cpp:220-233, 342 | Read |

**Files.** `Player.nfo` holds the name, then the colour as hexadecimal blue-green-red. `Servers.nfo` holds one place per line, the last used first. Both are in the working folder. The code that wrote `chat-log.txt` is commented out in v27.

## 8. Bugs that change the game

The last column of BUG-1 to BUG-13 is the earlier document's assumption, and the rest are mine. Clive asked for BUG-26 and BUG-27 to be listed on 24 December 2026, and for BUG-27 to be fixed with a list instead of recursion. **Later that day Clive decided that future versions need not match v27, and that its bugs should be fixed.** They have not commented on each suggestion. The browser version follows them all with two differences: its practice board takes real flags (BUG-8), and a board too big for the screen scrolls (BUG-19).

| Id | What v27 does | Where | Sure | Suggested for a remake |
|---|---|---|---|---|
| BUG-1 | If your wrong flag is on an **empty** cell and another player opens it, you normally lose nothing. The spread overwrites who the flagger was. | Cell.cpp:68 | Run | Always take the penalty. |
| BUG-2 | The player in the last slot keeps their score from the game before. | GameController.cpp:140 | Run | Everyone starts at 0. |
| BUG-3 | If you flag, unflag and flag again before the server answers, your screen shows no flag while others see one. | Cell.cpp:23-50 | Run | The server's answer wins. |
| BUG-4 | If you chord just as another player removes a flag, your screen opens cells that stay closed for everyone else. The same happens if your spread runs just as another player places a flag in that area: your screen shows the cell open, while everyone else sees the flag. | Minefield.cpp:255, Cell.cpp:56 | Run, Run (new) | The server's answer wins. |
| BUG-5 | A player who joins during a game is told to wait, but their clicks count on the real board while they see a different one. | GameControllerClient.cpp:280 | Read | They wait for the next game. |
| BUG-6 | A full server never tells the player it is full. | Network.cpp:568, 423 | Read | Tell them. |
| BUG-7 | In Tournament and 3BV the timer and flag counter carry on from the last game (Bug 14 in the 2006 notes). | GameController.cpp:148 | Read | Reset both. |
| BUG-8 | On the practice board a right click lowers the counter below zero and places no flag. | Cell.cpp:24 | Run | Nothing happens. |
| BUG-9 | The server accepts any click type. A cheating program can send "button pressed" for each cell and end the game. | Network.cpp:601, Minefield.cpp:238 | Run | Accept only open, flag and chord. |
| BUG-10 | Pressing "Stop game" during the 5 second wait starts another new game. | multimine.cpp:707 | Read | Cancel the start. |
| BUG-11 | Clicks up to 15 pixels left of or above the field count as the first column or row. | MinefieldGUI.cpp:179 | Read | Ignore them. |
| BUG-12 | Changing the multiplier to a whole number sends a number where other players' games expect text, which probably crashes them. | GameControllerServer.cpp:69, GameControllerClient.cpp:426 | Likely | Send text. |
| BUG-13 | Opening a wrong flag left by a player who has gone writes outside the score list. | GameControllerServer.cpp:163 | Run | No penalty to anyone. |
| BUG-14 † | If you are holding left (or a chord) on a cell when another player flags it, your screen never shows the flag. | Cell.cpp:23-49 | Run (new) | Show the flag. |
| BUG-15 † | Once you have joined a server, the practice board stops responding, and it stays dead after you leave. | GameControllerClient.cpp:280, 441-453 | Read | Give a working practice board. |
| BUG-16 † | Each player refused or turned away as full holds one waiting place while their program stays open. When none are left, the next connection crashes the host. | Network.cpp:290-325, 568, 626, MMPSocket.cpp:204 | Likely | Close refused connections. |
| BUG-17 † | One message of an unknown type from anyone stops the whole server for everyone. Any program that connects and sends something else can do it. | Network.cpp:710, GameController.cpp:51 | Read | Drop only that connection. |
| BUG-18 † | Pressing "Stop Server" during the 5 second wait leaves the timer running, and the host then crashes. | multimine.cpp:696-702, 729 | Likely | Cancel the timer. |
| BUG-19 † | A player whose screen is too small for the board stays in the game with no board, because the checksum was sent first. | GameControllerClient.cpp:467, 480, 649 | Read | Check the size first. |
| BUG-20 † | After being turned away as full, the Join button does nothing until the program is restarted or that server closes. After any refusal with a message, it does nothing until the program is restarted. | GameControllerClient.cpp:191, Network.cpp:418, 423 | Likely | Let them try again. |
| BUG-21 † | A multiplier such as 1.5 shows as "1." to someone who joins, and changing it to 1.5 is not sent at all. The scoring itself is right. | GameControllerServer.cpp:264, multimine.cpp:627 | Read | Show the real value. |
| BUG-22 † | When a player leaves, the wrong name may go from the player list. The version 20 notes report the same thing. | GameControllerClient.cpp:143 | Likely | Remove the right name. |
| BUG-23 † | A player limit of 0 is accepted, and the host crashes as it joins itself. | GameControllerServer.cpp:80, Network.cpp:289, 322 | Likely | Require at least 1. |
| BUG-24 † | In 3BV, opening an empty area can use up a second area nearby without paying for it, depending on which you open first. On one board, opening the two areas paid 2 in one order and 1 in the other. | Score.cpp:71-73 | Run (new) | Pay each area once. |
| BUG-25 † | The flag counter is not put right if another player opens your flagged cell, or beats you to the flag. | GameControllerClient.cpp:315 | Run (new), Run | Recount. |
| BUG-26 † | The board check can pass two different boards (BOARD-7). Mines in the first row or column add nothing, and different boards can add up to the same sum: a mine at (2,3) counts the same as one at (3,2). A player with the wrong board could then stay in the game. | Minefield.cpp:105-111, GameControllerServer.cpp:437 | Run (the sum), Read | Compare every mine position. |
| BUG-27 † | **Stack overflow.** One click on a large empty area crashes the program, because each empty cell calls the opening functions again (BOARD-10). The host and every player who has the board run the same code, so all of them can crash. In 3BV the marking of used areas has the same fault. | Minefield.cpp:124, 163, 346 | Run (new) | Use a list instead: spec-rules sections 6 and 7. |

**Found while fixing the others** in the C++, on 24 December 2026:

| Id | What v27 does | Where | Sure | Suggested |
|---|---|---|---|---|
| BUG-28 | Names and chat text from another computer are trusted to have an end, and the space for a chat line is one byte too small. A made-up message, or a 31 letter name, writes past the end of memory. | GameController.cpp:256, Network.cpp:501 | Read | Always end them, and measure the text. |
| BUG-29 | A message that arrives in pieces can end the connection, and messages that Windows can't take yet can get stuck. | MMPSocket.cpp:218, 329 | Read | Wait for the rest, and send everything once Windows can. |

**BUG-24 in detail.** Score.cpp:71 has an `if` without braces. The line that marks nearby areas as used is indented as if it belongs to the `if`, but it always runs. The matching code for a plain click, at line 77, does have braces. The board was 4x3 with mines at (3,0) and (0,2).

**BUG-27 in detail.** The original rule files were compiled with Visual Studio 2019 and the normal 1 MB stack, then one corner cell was clicked on boards of several sizes. With no mines, 30x30, 60x60 and 80x80 opened fully. 100x100 and everything larger that was tried crashed with a stack overflow. So did 200x200 with 800 mines and 999x999 with 999. The exact limit in the released program may differ. The host can type up to 999x999. A board that size does not fit on a screen, but the server keeps it anyway (BUG-19).

## 9. Where the documents and the code disagree

| Topic | Document | Code |
|---|---|---|
| Spreading from an empty cell | `SCORING.txt`: points for all 8 neighbours. The joining message: 0. | Between the two (SCORE-4). |
| Scoring message on joining | Lists Death match points in every mode. | Wrong for Tournament and 3BV. |
| Where to start a server | `HOW_TO_PLAY.txt`: File menu. | The menu is called Game (Script1.rc). |
| Scoring boxes in Death match | v25 notes: version 26 will lock them. | Only partly done (NET-9). |
| Capture the flag | Named in the code. | Commented out. Never playable. |

**Against the earlier v27 document**

| Earlier text | Correction |
|---|---|
| "An unknown type ends the connection." | On the server it stops the server for everyone (BUG-17). |
| UI-6: a board too big for the screen is refused. | The player is not refused. They stay in the game without a board (BUG-19). |
| UI-1: before joining you can play the practice board. | True only until you first join a server (BUG-15). |
| SCORE-6: the 3BV shortfall comes from numbers touching two areas. | That is one cause. BUG-24 is another. |

Everything else checked in that document agreed with the code.

## 10. How the rules changed

This comes from the earlier document and `history/README.md`. I did not re-read the older source.

| Version | Change |
|---|---|
| 23 July 2003 | No network and no scoring. Mines were never placed in the first row or column. |
| v20, September 2003 | Death match scoring with today's values. Every mine had to be flagged or opened to finish. Port 4987. |
| v22, October 2003 | No rule changes. |
| v25, October 2006 | Tournament mode. The game ends once the safe cells are done. |
| v27, November 2006 | 3BV mode. Port 14988. Accepts version 26 and later. |
| v27, April 2007 | Only BUG-8 changed. |

## 11. Questions and decisions

1. Should a remake pay the odd spread scoring as it is (SCORE-4), or all 8 neighbours as `SCORING.txt` says?
2. Should 3BV pay the true 3BV, or keep the shortfall? **Answered on 24 December 2026: pay the true 3BV (NEW-5).**
3. Should a flag still pay straight away, before anyone knows if it is right?
4. Should "Stop game" skip the wrong-flag penalties? **Answered: no, take them (NEW-6).**
5. Should the game announce a winner, and show leftover mines and wrong flags? The 2006 to-do list wanted wrong flags shown. **Answered: yes to a winner and wrong flags (NEW-3, NEW-4). Leftover mines stay hidden.**
6. Should the first click be safe? **Answered: yes, free of charge (NEW-7).**
7. Should pressing right first in a two-button chord still place a flag?
8. Do you agree with each suggested fix in section 8? They are in the browser version now, so you can try them.

**Decided by Clive on 24 December 2026:**

- A new version need not match v27 or play against it, and should fix its bugs.
- The C++ is fixed one bug at a time, and becomes the new reference version.
- The game offers both trust modes (NEW-2).

**Chosen by Claude while building it.** Clive has seen these and can change them:

- The new C++ version is version 29, because 28 was the C# version.
- The box for NEW-2 starts on zero trust.
- The 5 free mines in NEW-7 include the first click, and the mines stay where they are.
- "Stop game" also names a winner, and ties are shared (NEW-3, NEW-6).

## 12. New rules, not in v27

Asked for by Clive on 24 December 2026. The browser version has NEW-1 and NEW-2. NEW-3 to NEW-7 were asked for in the new C++ version, and the browser version doesn't have them.

| Id | Rule |
|---|---|
| NEW-1 | **A spread opens other players' flags.** When opening an empty cell spreads to a cell that another player has flagged, that cell is opened too, and scored as if the player had clicked on it. |
| NEW-2 | **The host chooses who knows where the mines are.** In a **zero-trust** game only the host's program knows. In a **full-trust** game every player's program knows, so your own clicks show at once, however slow the connection is. |
| NEW-3 | **The winner is announced.** After the final scores, the host's program names the player with the highest score. Replaces the winner part of END-5. |
| NEW-4 | **Wrong flags are shown at the end.** Every flag on a safe cell changes to the crossed-out mine, on every screen. Replaces the wrong-flag part of END-5. |
| NEW-5 | **3BV pays the true 3BV.** Opening the whole board pays exactly the board's 3BV, times the multiplier. Replaces SCORE-6. |
| NEW-6 | **"Stop game" takes the wrong-flag penalties.** It ends the game in the same way as opening the last safe cell. Replaces END-4. |
| NEW-7 | **Your first click is safe.** Left clicks that open mines cost nothing until you open a safe cell, for 5 mines at most. |

**NEW-1 in detail.**

- The flag's owner pays the wrong-flag penalty for each flag opened: 30 in Death match. A spread only ever reaches safe cells, so these flags are always wrong.
- The player who opened the area gets the number under each flag, at any distance from the click. Other cells still pay as in SCORE-4. In 3BV the area is paid once (SCORE-6, or NEW-5 where that is used).
- The spread carries on through a flagged empty cell, so flags no longer work as a wall.
- Your own flags stay, as in CLICK-4, and still block the spread.
- Nobody pays for the flag of a player who left.
- A chord still leaves every flag beside it alone (CLICK-8). If it opens an empty cell, the spread from that cell follows NEW-1.

**NEW-2 in detail.**

- In both, the host decides, and the first click to reach the host gets the cell (CLICK-11). In full trust a cell may change on your screen when the host's answer differs from what you saw.
- In full trust a changed program could show the mines. Use it with people you trust. v27 was always full trust.
- Scores and other players' clicks still arrive when the host sends them.
- The choice can't change during a game. The browser version starts on zero trust, which was Claude's choice.

**NEW-3 in detail.**

- The chat says "System: Alice wins with 45 points". On a tie, each of them "shares first place with 45 points".
- Only the winners' smileys wear sunglasses. The others smile.
- Only players who started the game and are still there count. A negative score can win.

**NEW-4 in detail.**

- It covers every wrong flag, whoever placed it. The picture is `cell_wrong_bomb.bmp` in the flag owner's colour, or grey if the owner left.
- Right flags and unopened mines stay as they are.
- The order at the end is: clicks stop, wrong flags are shown, penalties are taken, final scores are sent, the winner is named.

**NEW-5 in detail.**

- An empty area pays the multiplier once, to whoever first opens one of its empty cells.
- A number that touches no empty cell pays the multiplier once.
- A number that touches an empty cell pays nothing, even if it is opened first.
- The multiplier is still cut to a whole number (SCORE-7).

**NEW-6 in detail.**

- It shows the wrong flags (NEW-4), takes the penalties and names the winner (NEW-3).
- Stopping during the 5 second countdown scores nothing and names nobody. "Stop Server" also does neither.

**NEW-7 in detail.**

- It applies to each player, in each game, in every mode.
- It ends when that player opens a safe cell. The 6th mine costs as usual.
- The mines don't move, and they open for everyone to see.
- Placing flags doesn't use it up.
- A chord that opens anything ends it, and is charged as usual.
- The chat tells the player how many free mines are left.
