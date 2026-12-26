# Exact rules: board, clicks and scoring

This describes precisely what v27 does, bugs included, in steps that can be written in any language. Follow it literally and a new version will behave like the original. The [rulebook](../rulebook.md) explains the same rules in plain words and says which behaviours look like bugs. Bug numbers here refer to it.

[test-vectors](test-vectors/README.md) holds example games to check an implementation against.

## 1. Conventions

- Integers are 32 bit and signed. Division and conversion to integer cut towards zero.
- `x` counts columns from 0 at the left. `y` counts rows from 0 at the top.
- "Around a cell" means the 3x3 block centred on it, **including** the cell, limited to the board. Always visit it with x in the outer loop and y in the inner loop, both rising. The order matters.

There is one copy of the game on the server and one on each client. All copies use the same steps. They differ in one value, `me`:

| Copy | `me` | Number used for the local mouse |
|---|---|---|
| Server | 0 | none |
| Client in a game | the player number the server gave it, from 1 | 0 |
| Client not connected | 0 | 0 |

So on a client a player has two names: 0 for a click made with its own mouse, and its real number for the same click coming back from the server.

## 2. Data

Each cell has:

| Field | Values | At the start of a game |
|---|---|---|
| `mine` | yes or no | no |
| `number` | count of mines in the 3x3 block, itself included | 0 |
| `state` | closed, pressed, flagged, open | closed |
| `before` | the state before the last change | closed |
| `owner` | 0 nobody (or "me, not confirmed yet" on a client), n player n, -1 a player who left | 0 |
| `payable` | yes or no, used only by 3BV | yes |

Because a mine counts itself, a mine never has `number` 0. The number shown on a safe cell is the usual one.

The board has a border one cell wide on every side. Border cells are open, not mines, and never change. They matter only in that they can be looked at without harm.

Each copy also has: `mode` (0 Death match, 1 Tournament, 2 3BV), `over` (yes or no), a total for each player, and the last cell the mouse was on, `last`, which starts as "none".

The server also has the scoring settings:

| Setting | Type | Default |
|---|---|---|
| `flagPoints` | whole number | 0 |
| `minePenalty` | whole number | 20 |
| `wrongFlagPenalty` | whole number | 30 |
| `endPenalty` | whole number | 40 |
| `multiplier` | double | 1 |

`areaPoints` is `multiplier` cut to a whole number.

## 3. Random numbers

```text
seed(s):  r = s                                  (32 bit unsigned)
next():   r = (r * 214013 + 2531011) mod 2^32
          return (r >> 16) AND 0x7FFF
```

## 4. Making the board

```text
makeBoard(width, height, mines, s):
    if width < 1 or height < 1: fail
    reset every cell
    seed(s)
    pick()
    repeat `mines` times:
        tries = 0
        while cell(px, py) is a mine:
            tries = tries + 1
            pick()
            if tries > 10: fail
        make cell(px, py) a mine
        add 1 to `number` of all 9 cells of its 3x3 block
        pick()

pick():  px = next() mod width
         py = next() mod height        (x is always drawn first)
```

After 11 taken spots in a row for one mine, the board fails, even if the next spot would have been free.

`checksum` = the sum of x * y over all mines.

## 5. Changing one cell

These four steps are the only ways a cell changes. Each answers yes or no.

```text
press(c):
    if c is closed:  before = closed; state = pressed; yes
    no

unpress(c):
    if c is pressed:  state = closed; before = pressed; yes
    no

flag(c, who):
    1. if c is closed and who = me:
           change nothing; yes                                    (see note A)
    2. if c is closed:
           before = closed; state = flagged; owner = who; yes, "placed"
    3. if c is flagged and owner = 0 and who is not 0:
           before = flagged; owner = who; yes, "placed"           (see note B)
    4. if c is flagged and (owner = who or owner = me):
           before = flagged; state = closed; owner = 0; yes, "removed"
    5. no

open(c, who, spreading, sheet):
    1. if c is open: no
    2. if c is flagged and spreading: no
    3. if c is flagged and (who = owner or who = me or (who = 0 and owner = me)): no
    4. before = state; state = open
       sheet.flagger = owner                                      (see note C)
       owner = who; yes
```

- **Note A.** This happens on a client when its own flag comes back from the server but is no longer on the screen (BUG-3), and on the practice board, where flags never appear (BUG-8).
- **Note B.** This is the server confirming a flag the player has just placed. The 0 becomes the real number.
- **Note C.** This is set for **every** cell opened, not only flagged ones. A later cell in the same click overwrites it, which causes BUG-1.
- A pressed cell can't be flagged (BUG-14).

## 6. One click

Every click has a score sheet, all zero at the start: `clicker`, `clickerPoints`, `flagger`, `flaggerPoints`.

```text
reveal(c, who, sheet):
    if not open(c, who, spreading = no, sheet): no
    if c.number = 0: openAround(c, who, sheet)
    scoreOpen(c, spreading = no, direct = no, sheet)
    yes

openAround(c, who, sheet):
    waiting = a list holding one entry: (cell = c, direct = yes, own = none)
    while waiting is not empty:
        e = the LAST entry in waiting
        d = the next cell around e.cell that e has not looked at yet
        if there is none:
            remove e
            if e.own is not none: scoreOpen(e.cell, spreading = yes, direct = e.own, sheet)
        otherwise, if open(d, who, spreading = yes, sheet):
            if d.number = 0: add (cell = d, direct = no, own = e.direct) to the end of waiting
            otherwise:       scoreOpen(d, spreading = yes, direct = e.direct, sheet)
```

Each entry remembers how far it has got through the cells around it. `direct` is for the cells it opens. `own` is for scoring the entry's own cell.

Two things in this order decide the scores. An empty cell opens everything around it **before** its own points are counted. And only cells next to the clicked cell are "direct". Always work on the last entry: taking the first one instead opens the same cells but can change the scores.

The original did this with functions calling themselves, which crashes on large empty boards (BUG-27). `waiting` can be an array or a linked list. It never holds more entries than the board has cells, plus one.

### Mouse actions

| Number | Action |
|---|---|
| 0 | the mouse moved |
| 1 / 2 | left pressed / released |
| 3 / 4 | chord pressed / released |
| 5 / 6 | right pressed / released |

```text
act(who, p, action, buttons, sheet):          answers "nothing", "opened", "chorded" or "flagged"
    result = nothing
    1:  press(p)
    2:  if reveal(p, who, sheet): result = opened
    3:  press every cell around p
    4:  if p is open and not a mine
           and (flagged cells + open mines around p) = p.number:
               openAround(p, who, sheet);  result = chorded
        otherwise: unpress every cell around p
    5:  if flag(p, who): score it (section 7);  result = flagged
    0 or 6:
        if p is not `last`:
            if buttons has LEFT:    unpress(last); press(p)
            if buttons has MIDDLE:  unpress every cell around last; press every cell around p
    last = p
    return result
```

- `buttons` is what is held after the event, and only for the player's own mouse. The server and the replayed clicks always use no buttons.
- "chorded" is the answer whenever the count matches, even if nothing was left to open.
- If `last` is "none", skip the unpress steps.
- `last` is also changed by other players' clicks arriving from the server.

## 7. Points

```text
scoreOpen(c, spreading, direct, sheet):
    if c.before = flagged and c is not a mine:
        sheet.flaggerPoints -= (30 in Death match, otherwise wrongFlagPenalty)
    if c is a mine:
        sheet.clickerPoints -= (20 in Death match, otherwise minePenalty)
        stop
    if spreading and not direct: stop

    Death match:  sheet.clickerPoints += c.number
    Tournament:   sheet.clickerPoints = whole part of (sheet.clickerPoints + c.number * multiplier)
    3BV:          if c.payable: sheet.clickerPoints += areaPoints
                  if c.payable or spreading: useUpAreas(c)

scoreFlag(placed, sheet):
    n = 5 in Death match, otherwise flagPoints
    sheet.clickerPoints += n if placed, -n if removed
```

`useUpAreas` runs in 3BV when `spreading` is yes even if the cell did not pay. That is BUG-24.

```text
useUpAreas(c):
    for each cell d around c:
        if d.number = 0 and d.payable: useUp(d)

useUp(d):
    d.payable = no
    waiting = a list holding d
    while waiting is not empty:
        take any entry w out of waiting
        for each cell e around w:
            if e.number = 0 and e.payable: add e to waiting
            e.payable = no
```

`payable` of c itself is **not** cleared when c is a plain number. That does no harm, because a cell opens only once.

The order does not matter in `useUp`. It does in `openAround`, in section 6.

## 8. The server handles a click

```text
serverClick(who, action, p):
    if over, or p is off the board: ignore
    sheet = zeros; sheet.clicker = who
    result = act(who, p, action, no buttons, sheet)

    total[sheet.clicker] += sheet.clickerPoints
    total[sheet.flagger] += sheet.flaggerPoints
    sheet.clickerPoints = total[sheet.clicker]
    sheet.flaggerPoints = total[sheet.flagger]
    if sheet.flagger = -1: sheet.flagger = 0

    if result is not "nothing":
        send every player: click (action, p, sheet)

    if no cell on the board is both closed and safe:
        over = yes
        send every player: the game has ended
        for each connected player n, lowest first:
            total[n] -= (40 in Death match, otherwise endPenalty) for each flag owned by n on a safe cell
            send every player: score (n, total[n], 0, 0)
```

- `total[0]` belongs to nobody. It collects penalties lost through BUG-1, and its value is sent when `flagger` is 0. Clients ignore it.
- `total[-1]` is outside the list in the original (BUG-13). Keep a spare value for it: 0 when the server starts, never cleared. It is never shown to anyone.
- A pressed cell counts as "not closed" in the end test (BUG-9). Real players never press cells on the server.

### Start, stop and leaving

| Event | Server does |
|---|---|
| New game | Makes the board, sets totals 0 to (player limit - 1) to zero. The total of the last player number is **not** cleared (BUG-2). |
| Host stops the game | `over` = yes and sends "the game has ended". No end penalties. |
| Player n leaves | If not `over`: every cell owned by n gets owner -1. Then tells every player. `total[n]` is not changed. |
| Player n joins | `total[n]` = 0. Every client that is told about the new player does the same. |

## 9. A client handles a click

**Its own mouse:**

```text
localClick(p, action, buttons):
    if over or p is off the board:
        if action = 0 and `last` is not "none":
            if buttons has LEFT:    unpress(last)
            if buttons has MIDDLE:  unpress every cell around last
            last = none
        stop
    result = act(0, p, action, buttons, a sheet to throw away)
    if result is not "nothing" and connected: send the server: click (action, p)
    if result = flagged:
        flagCounter += 1 if p is now flagged, otherwise -1
```

The screen changes at once. The points do not. They come from the server.

**A click from the server:**

```text
remoteClick(action, p, sheet):
    if not over and p is on the board:
        act(sheet.clicker, p, action, no buttons, a sheet to throw away)
    setTotal(sheet.clicker, sheet.clickerPoints)
    if sheet.flagger is not 0: setTotal(sheet.flagger, sheet.flaggerPoints)

setTotal(n, value):
    if n = me: total[0] = value  otherwise total[n] = value
```

- A client never works out points. It copies totals.
- A client's own total is kept at 0, not at its real number.
- A score message is handled by the two `setTotal` lines alone.

**Other events on a client:** a new game makes the board from the seed and clears totals 0 to (player limit - 1). "Clicks now count" sets `over` = no. "The game has ended" sets `over` = yes. "Player n left" does what the server does in section 8, if not `over`.

The flag counter goes back to 0 at a new game only in Death match (BUG-7). The same is true of the timer.

## 10. If you do not need to match v27

**This is the plan.** Clive decided on 24 December 2026 that future versions need not match v27, and that its bugs should be fixed. Sections 1 to 9 stay as the exact record of v27.

A new version should do this instead:

- **Keep one real game, on the server.** Send players the cells each click changed and the new totals, and never make them replay other players' clicks. Then BUG-3, 4, 14 and 26 can't last, and there is no checksum (section 4).
- **Count flags from the cells shown** (BUG-25).
- **Wrong flags (BUG-1):** note the flagger from the clicked cell before anything opens. Opening a cell without a flag must not change it.
- **3BV areas (BUG-24):** unless you use NEW-5 below, pay an empty cell's area when the cell opens, before its neighbours are looked at. Only a cell that pays may use up areas.
- **Totals (BUG-2):** set all of them to 0, including the last player's.
- **Flags in a spread (NEW-1):** in `openAround` (section 6), give each entry a `spreads` mark. It is no for a chord's first entry and yes for all others. Then change one step:

```text
d = the next cell around e.cell
flag = d is flagged, and not by who
if d is closed, or (flag and e.spreads):
    open d
    if flag: its owner pays the wrong-flag penalty (nobody pays if the owner left)
    if d.number = 0: add (cell = d, spreads = yes, direct = no, own = e.direct or flag)
    otherwise, if e.direct or flag: pay d
```

- **Full trust (NEW-2):** send the seed and mines when the game starts, and give each player's program its own copy. Number each click a player sends. The host answers every click with its number, even when it did nothing. The player's program keeps what the host has said, and shows its unanswered clicks on top. When an answer comes: undo the unanswered clicks, apply the answer, drop the clicks it covers, and play the rest again. When the game ends, undo them all.
- **Zero trust (NEW-2):** send neither. A click shows when the host answers.
- **When it ends (NEW-8):** a flagged safe cell is not done yet. After every click:

```text
over = every cell that is not a mine is open
```

- **The end (NEW-3, 4 and 6):** use one `endGame` for the last safe cell and for "Stop game". Don't call it in the countdown or for "Stop Server":

```text
over = yes
for each flagged cell that is not a mine: tell everyone to show it as a wrong flag
take the wrong-flag penalty for each of those cells (nobody pays if the owner left)
send the final totals
best = the highest total among players who started and are still there
name everyone whose total is best
```

- **Sunglasses (NEW-10):** when `over` becomes yes, every player who played puts them on, winner or not. Not if the game was stopped in the countdown.
- **Cells left (NEW-9):** each player's program counts from its own screen, after every change to the board. It needs the number of mines in both trust modes, taken from the message that starts the game. The layout changes from [spec-screens.md](spec-screens.md) section 3 follow.

```text
left = width * height - mines - open cells that are not mines
show the smaller of left and 999, in 3 digits, in the timer's colour

barWidth     = the larger of 241 and fieldWidth
cells left   at x = barWidth - 40, y = 17, size 41x25, sunken 1
timer        at x = barWidth - 87
flag counter at x = barWidth - 134
smiley       at x = the smaller of barWidth - 164 and barWidth / 2 - 15
```

- **Labels (NEW-11):** the words `flagged`, `timer` and `remaining` go under the flag counter, timer and cells left. Each is centred under its number, in black. `remaining` is about 48 pixels wide, so it reaches a few pixels past its number on both sides. The bar has 6 there. The font is Windows' ordinary sans-serif (Microsoft Sans Serif), 11 pixels, not bold and not smoothed. They fill a strip 12 pixels high, from y = 43. So the rows of other scores start at y = 60, and:

```text
barHeight = 22 + 31 * scoreRows
```

- **True 3BV (NEW-5):** when the board is made, give each empty area its own number, using a list and not recursion (BUG-27). Joined empty cells, corners included, share an area. Ignore `payable` and `useUpAreas`. Then, for every cell the click opens, whether by the click, a chord or a spread:

```text
if c is a mine: charge as usual
if c.number = 0 and its area is not paid: mark the area paid, pay areaPoints
if c.number > 0 and no cell around c has number 0: pay areaPoints
```

- **Safe first click (NEW-7):** at the start of a game set `freeMines[p]` = 5 for each player. When p's click opens something:

```text
if it was a left click on a mine, and freeMines[p] > 0:
    don't charge for the mine
    freeMines[p] = freeMines[p] - 1, and tell p how many are left
otherwise: freeMines[p] = 0, and score as usual
```

- **Everything else in sections 5 to 8 can stay**, until the rule questions in section 11 of the rulebook are answered.

The browser version does all of this. NEW-3 to NEW-8 were added to it last. Before that, in 1,500 random games, it scored the same as v27, apart from the penalty that BUG-1 lost. Each game was compared until a spread first reached another player's flag, where NEW-1 changes the result. In 3BV only the cells were compared, because BUG-24 changes the scores.
