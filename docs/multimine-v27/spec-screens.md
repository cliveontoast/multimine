# Exact screens: window, drawing, mouse and dialogs

This describes what v27 puts on the screen. Together with [spec-rules.md](spec-rules.md) and [spec-program.md](spec-program.md) it replaces the need to look at the old drawing code. All of it was **read** from the code. I did not compare it with the running game.

A new version can look different and still be Multimine. Use this if you want it to look the same.

## 1. Colours and pictures

| Name | Windows system colour | On Windows 10 and 11 | Used for |
|---|---|---|---|
| Face | button face | 240, 240, 240 | background of everything |
| Light | button highlight | 255, 255, 255 | light edges |
| Dark | button shadow | 160, 160, 160 | dark edges |

The timer and flag counter use light green (144, 238, 144). Each score uses its player's colour.

All pictures are in [pictures](pictures). They are used at their own size, one picture pixel to one screen pixel.

| Pictures | Size | How to draw |
|---|---|---|
| `cell_one` to `cell_eight` | 10x10 | Pure green (0, 255, 0) is see-through |
| `cell_bomb` | 13x13 | Pure green is see-through |
| `cell_flagged` | 8x10 | Pure green is see-through. Pure red (255, 0, 0) becomes the owner's colour. |
| `zero` to `nine`, `dash` | 13x23 | White becomes the display's colour. Black stays. Any other colour becomes the display's colour with each part halved. |
| `smile`, `scared`, `shades` | 17x17 | White is see-through |
| `year1` | 63x83 | White becomes Face. Shown in the About box. |
| `luigi` | 150x218 | As it is. Shown in the Luigi box. |
| `icon1.ico` | 32x32 and 16x16 | Program and window icon |
| `cell_wrong_bomb`, `dead`, `nothing` | | In the program but never shown |

These are the colours a player sees today. In 2003 the usual ones were 212, 208, 200 for Face and 128, 128, 128 for Dark (from general knowledge of Windows, not from the source).

## 2. Edges

Everything is built from rectangles with coloured edges. For a rectangle at (x, y), `w` wide and `h` high, with an edge `n` pixels thick, let `r = x + w - 1` and `b = y + h - 1`. For each i from 0 to n - 1, draw one-pixel lines, both ends included:

| Colour | From | To |
|---|---|---|
| first | (x+i, y+i) | (x+i, b-i-1) |
| first | (x+i, y+i) | (r-i-1, y+i) |
| second | (r-i, b-i) | (r-i, y+i+1) |
| second | (r-i, b-i) | (x+i+1, b-i) |

- **Raised:** first is Light, second is Dark.
- **Sunken:** first is Dark, second is Light.
- **Pressed:** only a one-pixel Dark line down the whole left side and along the whole top.

## 3. Layout of the main window

The title is "Multimine". The window can be minimised, but not maximised or resized. It has the menu from section 7. Its size always follows the board.

Positions are in pixels from the top left of the area below the menu.

```text
fieldWidth  = 6 + 16 * columns
fieldHeight = 6 + 16 * rows
barWidth    = the larger of 194 and fieldWidth
barHeight   = 10 + 31 * scoreRows

top bar     at (9, 9),                  barWidth x barHeight,     sunken, 2 thick
field       at (9, 16 + barHeight),     fieldWidth x fieldHeight, sunken, 3 thick
whole area  = (barWidth + 14) x (barHeight + fieldHeight + 21)
```

Two Light lines, 3 pixels thick, run along the left side and the top of the whole area.

If the board is narrower than the top bar, the board stays at the left.

### Inside the top bar

| Item | x | y | Size | Edge |
|---|---|---|---|---|
| Your score | 17 | 17 | 54x25 | sunken, 1 |
| Timer | barWidth - 40 | 17 | 41x25 | sunken, 1 |
| Flag counter | barWidth - 87 | 17 | 41x25 | sunken, 1 |
| Smiley | the smaller of barWidth - 117 and barWidth / 2 - 15 | 17 | 24x24 | raised, 2, with an extra Dark ring 1 pixel outside it |
| Other scores | 17, then 60 further for each one | 17 + 31 for each row down | 54x25 | sunken, 1 |

The number of rows depends on how many other players there are. They are in the order they joined.

```text
scoreRows = 1; row = 2; used = 0; carry = 0; fresh = yes
for each other player:
    if fresh: used = 6 + carry; fresh = no
    used = used + 60
    this player goes on `row`
    if used > barWidth - 4:
        row = row + 1; this player goes on `row` instead
        carry = 54; fresh = yes
scoreRows = 1 if there are no other players, otherwise row
```

At the narrowest width that is three to a row.

### Number displays

Scores have 4 digits, the timer and flag counter have 3. Digits are 13 pixels wide, starting 1 pixel in from the edge. Unused places show zeros, so 7 is `007`. For a negative number, the leftmost place shows the dash and the rest shows the number without its sign. Digits that don't fit are lost, so 12345 shows as `2345` and -1234 as `-234`.

## 4. Cells

Cell (x, y) is a 16x16 square at (field x + 3 + 16x, field y + 3 + 16y).

| State | Look |
|---|---|
| Closed | Face, raised 2 |
| Pressed | Face, pressed |
| Flagged | Closed, with the flag 4 right and 3 down. The flag is in the owner's colour, or grey (128, 128, 128) for owner -1. |
| Open | Pressed, with the inside (from 1 right and 1 down, 15x15) filled with the tint. A number goes 3 right and 3 down. A mine goes 2 right and 2 down. An empty cell has no picture. |

```text
tint, for red, green and blue separately:
    Face + (owner's colour - Face) / 6       cut towards zero
owner -1: Face
```

The pictures use two marker colours, which must be replaced before drawing:

| Marker | In | Becomes |
|---|---|---|
| Pure green (0, 255, 0) | every cell picture | see-through, so the tint of the player who opened the cell shows behind the number or mine |
| Pure red (255, 0, 0) | the flag picture only | the flag owner's full colour. Red in the picture of a 3 is just red. |

**In a browser**, read the pixels from the picture files themselves. Don't draw a picture on a canvas and read it back: Firefox can alter those pixels to stop tracking, and the markers then stay on screen.

Owner 0 on your own screen is you. At the end of a game nothing extra is drawn: closed mines stay closed and wrong flags stay flags.

## 5. Smiley

It is drawn as the smile, scared or shades picture, 4 right and 4 down from its corner. When pressed, the edge is drawn pressed and the picture is 5 right and 5 down.

It reacts to the mouse everywhere in the window, whether or not a game is on. "Inside" means within its 24x24 square. Moves that section 6 ignores don't count.

| Now | Event | Becomes |
|---|---|---|
| Smile, pressed | left released | Smile |
| Smile, pressed | mouse moves outside | Smile |
| Smile | left pressed inside, or moves inside with left held | Smile, pressed |
| Smile | left pressed outside | Scared |
| Smile | chord pressed | Scared |
| Scared | left or chord released | Smile |
| Scared | left pressed inside | Scared, pressed |
| Scared | chord pressed | Scared for a chord |
| Scared, pressed | left released | Smile |
| Scared, pressed | chord released | Scared |
| Scared, pressed | mouse moves outside | Scared, left the smiley |
| Scared, left the smiley | mouse moves inside | Scared, pressed |
| Scared, left the smiley | chord released | Scared |
| Scared, left the smiley | left released | Scared if middle is held, otherwise Smile |
| Scared for a chord | chord released | Smile if left is not held. Otherwise Scared if right is not held. Otherwise no change. |
| Shades | anything | no change |

The three Scared kinds look the same. When clicks start to count it becomes Smile. When a game ends it becomes Shades. Clicking it never does anything else.

## 6. Mouse

"Held" means held at that moment, not counting the button that caused the event.

| Windows event | Action (numbers from spec-rules section 6) |
|---|---|
| Left pressed | 3 if right is held, otherwise 1 |
| Left released | 4 if right is held, otherwise 2 |
| Middle pressed / released | 3 / 4 |
| Right pressed | 3 if left is held, otherwise 5 |
| Right released | 4 if left is held, otherwise 6 |
| Moved, only left held | 0 with LEFT |
| Moved, middle held, or exactly left and right | 0 with MIDDLE |
| Moved, anything else | ignored |

Holding Shift or Ctrl counts as "anything else" unless middle is held.

The first button pressed captures the mouse, so later events arrive even from outside the window. The last one released lets it go.

```text
column = (mouse x - field x - 3) / 16        cut towards zero
row    = (mouse y - field y - 3) / 16        cut towards zero
```

Cutting towards zero is BUG-11: up to 15 pixels left of or above the first cell still count as column or row 0. Rounding down fixes it.

Each event goes to the smiley first, then to the board.

## 7. Menu and keys

| Menu | Item | Does |
|---|---|---|
| Game | Join Server... | Opens "Client Settings" |
| | Create Server... | Opens the server window |
| | Player Settings... | Opens "Player Settings" |
| | Exit | Closes the program |
| Help | Help topics... | Always grey |
| | About Multi-mine | Opens the About box |
| | Find other Multiminers | Opens the Contact box |

Join Server and Create Server go grey while a server or chat window is open.

Typing l, u, i, g, i in the main window opens the Luigi box. Each letter moves the sequence on only if the one before it was the last to count. Pressing l always starts again. Other keys are ignored. Capitals count too. Nothing is reset when the box opens, so pressing i again afterwards opens it again.

## 8. Dialogs

Sizes and positions are in Windows dialog units with the font MS Sans Serif, 8 point. One unit is a quarter of the average letter width across, and an eighth of the letter height down. At normal screen scaling that letter is 6x13 pixels, so multiply across by 1.5 and down by 1.625 (from general knowledge of Windows).

| Window | Blocks |
|---|---|
| Player Settings, About, Contact, Luigi, Get ready | the main window, but not the chat window |
| Join, server and chat | nothing |
| Message boxes | the window they belong to. Network errors, "Server closed" and "Hash not accepted" block nothing. |

Each entry in the colour list is a block of that colour, 22 pixels high, with a thin white edge.

### Player settings

Size 181 x 54. Title "Player Settings".

| Kind | Text or purpose | x | y | width | height | Notes |
|---|---|---|---|---|---|---|
| text | Name | 7 | 7 | 21 | 12 |  |
| text | Colour | 7 | 25 | 24 | 11 |  |
| box | *name* | 34 | 7 | 84 | 12 |  |
| drop-down | *colour list* | 35 | 24 | 85 | 101 | pick only |
| button | OK | 130 | 7 | 44 | 13 |  |
| button | Cancel | 130 | 24 | 44 | 13 |  |

### Server and chat window

Size 328 x 245. Title "Chatty Window".

| Kind | Text or purpose | x | y | width | height | Notes |
|---|---|---|---|---|---|---|
| button | Start Server | 85 | 60 | 50 | 14 | starts disabled |
| button | Start game | 271 | 10 | 50 | 14 | starts disabled |
| text, right aligned | Maximum Players | 10 | 15 | 55 | 8 |  |
| frame | Minefield Options | 145 | 5 | 120 | 75 |  |
| box | *maximum players* | 70 | 15 | 25 | 12 | starts read-only, digits only |
| text, right aligned | Height | 151 | 50 | 20 | 8 |  |
| text, right aligned | Width | 150 | 65 | 20 | 8 |  |
| box | *height* | 180 | 50 | 20 | 12 | starts read-only, digits only |
| drop-down | *preset size* | 190 | 15 | 70 | 85 | starts disabled, pick only |
| text, right aligned | Preset Size | 150 | 15 | 35 | 8 |  |
| text, right aligned | Mines | 210 | 50 | 20 | 8 |  |
| box | *mines* | 235 | 50 | 20 | 12 | starts read-only, digits only |
| box | *width* | 180 | 65 | 20 | 12 | starts read-only, digits only |
| drop-down | *game type* | 190 | 30 | 70 | 96 | starts disabled, pick only |
| text, right aligned | Game Type | 147 | 30 | 38 | 8 |  |
| frame | Game Options | 5 | 5 | 135 | 75 |  |
| list | *players, each name in its colour* | 266 | 85 | 55 | 75 | sorted |
| box | *chat text* | 5 | 160 | 316 | 15 | starts read-only |
| box | *chat history* | 5 | 85 | 260 | 75 | starts read-only, many lines |
| text, right aligned | Port | 50 | 30 | 14 | 8 |  |
| box | *port* | 70 | 30 | 40 | 12 | starts read-only, digits only |
| text, right aligned | Name | 45 | 46 | 20 | 8 |  |
| box | *server name* | 70 | 46 | 65 | 12 | starts read-only |
| text | *"Game On!" during a game* | 277 | 26 | 36 | 10 |  |
| text, right aligned | Previous Player Incorrectly Flagged Cell Penalty | 7 | 178 | 156 | 8 |  |
| box | *revealed mine* | 171 | 187 | 20 | 12 | starts read-only, digits only |
| text, right aligned | Revealed Mine Cell | 7 | 189 | 156 | 8 |  |
| box | *previous player penalty* | 171 | 175 | 20 | 12 | starts read-only, digits only |
| text, right aligned | Multiplier For Neighbouring Mines | 7 | 202 | 156 | 8 |  |
| box | *multiplier* | 171 | 200 | 20 | 12 | starts read-only |
| text, right aligned | Flagged Cell | 7 | 215 | 156 | 8 |  |
| text, right aligned | Incorrectly Flagged Cell at End of Game | 7 | 226 | 156 | 8 |  |
| box | *flagged cell* | 171 | 212 | 20 | 12 | starts read-only, digits only |
| box | *end of game penalty* | 171 | 225 | 20 | 12 | starts read-only, digits only |

### Join a server

Size 202 x 74. Title "Client Settings".

| Kind | Text or purpose | x | y | width | height | Notes |
|---|---|---|---|---|---|---|
| text, right aligned | Location | 5 | 5 | 30 | 8 |  |
| list | *LAN games, never filled* | 10 | 30 | 180 | 35 | sorted |
| frame | Lan Games | 5 | 20 | 190 | 50 |  |
| default button | Join | 145 | 5 | 50 | 15 |  |
| drop-down | *places* | 41 | 5 | 90 | 65 | can be typed in |

### Get ready

Size 186 x 66. No title bar.

| Kind | Text or purpose | x | y | width | height | Notes |
|---|---|---|---|---|---|---|
| text, centred | The server will begin in a few moments.<br><br>Get ready... | 24 | 7 | 138 | 28 |  |
| button | Cancel | 67 | 40 | 50 | 14 |  |
| default button | Button2 | 7 | 45 | 50 | 14 | hidden |

### About

Size 275 x 140. Title "About Multimine".

| Kind | Text or purpose | x | y | width | height | Notes |
|---|---|---|---|---|---|---|
| default button | OK | 218 | 119 | 50 | 14 |  |
| icon | icon1.ico | 20 | 7 | 20 | 20 |  |
| text | Clivesoft (R) Multimine | 70 | 10 | 73 | 8 |  |
| text | Version 27 | 70 | 20 | 45 | 8 |  |
| text | Copyright (C) 1981-2003 Clivesoft Corp. | 70 | 30 | 125 | 8 |  |
| text | by Clive Gout - Boy genius | 70 | 40 | 84 | 8 |  |
| text | This product is licensed to: | 70 | 60 | 85 | 8 |  |
| text | No one | 70 | 70 | 24 | 8 |  |
| text | Mental recollection to porthole: Obscene amount of Terabytes | 70 | 100 | 195 | 8 |  |
| text | (Build 0000: Service Pack -0) | 115 | 20 | 110 | 8 |  |

In the About box, `year1.bmp` is drawn at 25, 50 in **pixels**.

### Luigi

Size 192 x 138. Title "Have you seen this man?".

| Kind | Text or purpose | x | y | width | height | Notes |
|---|---|---|---|---|---|---|
| picture | luigi.bmp | 0 | 0 | 100 | 134 | |
| text | This man claims partial credit to the creation of multimine because the real author made a Visual Basic version of minesweeper for a second year project in his BCM degree.<br><br>Luigi can claim credit for the first easter egg. | 105 | 0 | 85 | 95 |  |
| button | No, he couldn't make this! | 150 | 105 | 40 | 30 |  |
| button | Yes, luigi created multimine! | 105 | 105 | 40 | 30 |  |
| text | Does Luigi deserve credit? | 105 | 95 | 85 | 8 |  |

### Contact

Size 174 x 110. Title "Multimine around the world".

| Kind | Text or purpose | x | y | width | height | Notes |
|---|---|---|---|---|---|---|
| text | Visit the Multimine webpage at http://clive.id.au/multimine<br><br>One day when it becomes popular, find other Multimine enthusiasts at the multimine IRC channel on<br>#multimine@irc.austnet.org<br><br>Send praise to the author at multimine@clive.id.au | 7 | 5 | 160 | 98 |  |
