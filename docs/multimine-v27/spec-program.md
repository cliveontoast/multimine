# Exact program behaviour: hosting, joining, playing and files

This describes everything around the board: what happens when, which messages are sent and what the player is told. Message numbers and layouts are in [network-protocol.md](network-protocol.md). Board steps are in [spec-rules.md](spec-rules.md). Windows are in [spec-screens.md](spec-screens.md).

All of it was **read** from the code, not watched in the running game. Bug numbers refer to the [rulebook](../rulebook.md).

## 1. Starting the program

1. Make a 10x10 board with 20 mines, seeded from the clock, in Death match, with `over` = no. This is the practice board. No timer runs.
2. Set the player limit to 1 and read the player's name and colour from `Player.nfo`.
3. Show the window.

On the practice board `me` is 0 and nothing is connected, so cells open, no points are shown, and the game never ends.

## 2. Files

All files are plain text in the folder the program is started from.

### Player.nfo

```text
Clive
FF8040
```

Line 1 is the name, up to 31 characters. Line 2 is the colour in hexadecimal: blue * 65536 + green * 256 + red. It is written in capitals without leading zeros, and there is no line end after it.

| Problem | Result |
|---|---|
| No file, or it is empty | Random name and colour |
| Line 1 is empty | Random name |
| Line 2 is missing, is not a number, or is 0 | Random colour |

A random name is `Player ` followed by the number of milliseconds since Windows started. A random colour has red, green and blue each from 0 to 255.

The file is rewritten whenever the player changes the name or colour. A random name or colour is not saved, so without a change the next start gives new ones.

### Servers.nfo

One place per line, exactly as typed or picked, last used first, no line end after the last. It is rewritten when a server accepts the player: first the chosen place, then every place in the list from the top, leaving out the chosen one. If the chosen one was at the top of the list, it is written twice. That does no harm, because duplicates are skipped when reading.

The host joining their own server does not touch this file.

## 3. Player settings

- The name box starts with the current name and the colour list starts on the current colour.
- OK with an empty name shows a message and stays open.
- OK otherwise changes the colour, then the name. Each is done only if it is different.
- **Colour:** allowed when not connected, or when connected and `over`. Otherwise it is ignored without a message. If connected, sends type 8.
- **Name:** always allowed. If connected, sends type 7.
- The server stores the change and sends type 9 or 10 to everyone, including the sender. It does no checks.

The 48 colours, as red-green-blue in hexadecimal. The first is replaced by the current colour each time.

```text
000000 400000 800000 804040 FF0000 FF8080 FFFF80 FFFF00
FF8040 FF8000 804000 808000 808040 004000 008000 00FF00
80FF00 80FF80 00FF80 00FF40 008080 008040 004040 808080
408080 000080 0000FF 004080 00FFFF 80FFFF 0080FF 0080C0
8080FF 0000A0 000040 C0C0C0 400040 400040 800080 800040
8080C0 FF80C0 FF80FF FF00FF FF0080 8000FF 400080 FFFFFF
```

## 4. Hosting

### The window before the server starts

Name "A nameless server", 4 maximum players and port 14988 can be changed. Presets are Beginner, Intermediate, Expert and Super Duper. Game types are Death match, Tournament and 3BV. Both lists start on their first entry and are disabled. All other boxes are read-only and empty. "Start Server" is enabled as soon as the window opens.

Character limits: name 31, port 5, maximum players 2, width, height and mines 3, each scoring box 3, chat 99.

### Start Server

1. Read the port and maximum players. Refuse if maximum players is empty, or the port is 65536 or more. An empty port box counts as 0. Windows then picks a free port, and the host's own player fails to join. Refuse it in a new version.
2. Listen on the port, on all IPv4 addresses.
3. Pick the **server number**: the number of milliseconds since Windows started.
4. Set the scoring boxes to 40, 0, 30, 20 and 1, and the board boxes to 9x9 with 10 mines. The two lists keep whatever was picked before, so after a restart the list can say Expert over a 9x9 board. In a new version, set both back to their first entry.
5. Lock name, port and maximum players. Unlock everything else and "Start game". The button now says "Stop Server".
6. Join `localhost` on that port as a player, exactly as in section 5.

### Changing settings between games

- Picking a preset fills in width, height and mines.
- Picking Death match locks the scoring boxes. The other two unlock them. Picking Tournament or 3BV changes the multiplier's label to "Multiplier For Neighbouring Mines" or "Score for each 3BV".
- Each change sends type 24 to every player except number 1, once for the list and once for each box it changed. Nothing is sent when a box is empty.
- Never send control 1034 (the multiplier) to a v27 player (BUG-12).

### Stop Server, or closing the window

If a game is on, it ends first. Then every connection is closed. The host's own player sees "Server closed", also when closing the window. The boxes lock again and the button says "Start Server". Closing the window does the same and then closes it.

## 5. Joining

### The player

1. The list offers `localhost`, then each new place in `Servers.nfo`, then `toast.hopto.org` if it is not there yet. The first is selected. A place can also be typed, up to 100 characters.
2. Join reads `name` or `name:port`. The port is the up to 5 characters after the first colon. Without one it is 14988.
3. Look up the name (IPv4 only), show the leftover test message (NET-13), and connect. The Join button is grey until this step returns.

Then the player answers messages:

| Receives | Does |
|---|---|
| 1 request | Sets the player limit from the message, which makes a fresh player list. Sends type 2 with colour, name, the same server number, and version 27. |
| 0 refused | Shows a message from section 8 and stops listening. |
| 3 full | Nothing (BUG-6). |
| 4 accepted | Checks that colour and name are its own. If not, it does nothing more. Stores its player number as `me`. Rewrites `Servers.nfo`, opens the chat window, closes the join window, sends type 25, and writes the scoring text below into the chat history, without a name in front. |
| 5, 6 another player | Adds them to the player list and the top bar, unless the number is its own. |
| 26 details | Fills in the boxes. Sets the chat window's title to `Connected to -= NAME =-`. It stays until that window is closed. Sets `over` from the message. If a game is on, shows "Game On!" and a message to wait. |
| 24 setting | Changes that box or list. A preset also fills in width, height and mines. |
| 9, 10 | Changes that player's name or colour. |
| 18 left | See spec-rules section 9. Takes them off the list and the top bar. If `over`, brings the chat window to the front. |

The scoring text, always the same, whatever the mode:

```text
5 pts for flagging a square
-40 at the end of the game for an incorrect flag
-30 if someone clicks on your flag at it turns out the cell does not contain a mine
-20 for clicking on a mine
+x if you reveal a cell with x neighbouring mines.
0 pts for revealing a nothing square and any squares it reveals.
```

A joiner's chat window has all settings locked. The button says "Ready", is enabled, and does nothing.

### The server

Keep one place for each player number from 1 to the limit, and the same number of waiting places.

```text
new connection:
    no free waiting place: send type 0, close                        (crashes in v27, BUG-16)
    otherwise: take the first free waiting place, send type 1 (server number, player limit)

type 2 from a waiting connection:
    server number differs:       send type 0 (reason 2, the number they sent), close
    version below 26:            send type 0 (reason 1, 27), close
    no free player number:       send type 3, close
    otherwise:
        take the lowest free player number n
        send them type 4 (colour, name, n)
        send everyone, them included, type 5 (colour, name, n)
        send them type 6 for every other player, lowest number first
any other type from a waiting connection: ignore

type 25 from a player: send type 26
```

Version 27 and later are treated alike. Joining during a game is allowed (BUG-5). Someone who joins during the 5 second wait has no board, so they are disconnected when play starts.

The extra number in "server full" is the number of players. v27 never manages to send it.

"Close" is what a new server should do. v27 leaves the waiting place used up (BUG-16).

A v27 player ignores type 3. If the server then closes, they see "Server closed". They must close the join window and open it again before joining, otherwise they are let in but no chat window appears. Type 0 is worse for a v27 player: it shows a message, but the Join button then does nothing until the program is restarted (BUG-20). So send type 3 and close.

## 6. A game

| Step | Server | Each player |
|---|---|---|
| 1 | Host presses "Start game". Reads all boxes. An empty box counts as 0. The seed is the number of milliseconds since Windows started. | |
| 2 | Makes the board. If that fails, tells the host and stops here. | |
| 3 | Forgets all checksum answers from the last game. Locks all settings. The button says "Stop game". Sends type 13. Starts a 5 second timer. | |
| 4 | | Makes the same board and sends its checksum (type 19). If the board fails, sends nothing. |
| 5 | Compares and sends type 20. | Accepted: resizes the window, draws the board, and shows "Get ready". Refused: shows a message. |
| 6 | After 5 seconds, disconnects every player without a matching checksum and sends type 18 for each. Then `over` = no and sends type 14. | `over` = no. Closes "Get ready". Shows "Game On!". Smiley smiles. Timer starts. Own score shows 0. Window comes to the front. |
| 7 | Handles clicks (spec-rules section 8). | Handles clicks (spec-rules section 9). |
| 8 | At the end, sends type 15 and then the final scores. Unlocks the settings. The button says "Start game". | `over` = yes. "Game On!" goes. Smiley wears shades. Timer stops. |

- **Multiplier text:** read as a decimal number from the start of the text. Only the first 4 characters are read. Spaces in front and an exponent such as `1e2` are allowed. Reading stops at the first character that doesn't fit. No number at all counts as 0.
- **Timer:** adds 1 every second from step 6 on each player's own computer.
- **Resetting:** the timer and flag counter go back to 0 at step 4 only in Death match (BUG-7).
- **Cancel** on "Get ready" leaves the server.
- **Window too small for the board:** this means the whole window, with its borders and menu, is wider or taller than the screen without the taskbar. The player sees a message, gets an empty board, and stays in the game (BUG-19).
- The host's button looks at `over`, which is still yes during step 5. So pressing "Stop game" then starts again from step 1 (BUG-10). The 5 seconds start again too: there is only one timer.

## 7. Chat, leaving and lost connections

**Chat.** Enter sends the box and clears it. An empty box sends nothing. The text is sent as type 21 with its length plus 1, filled with zeros to 100 bytes. The server replaces the player number with the real one and sends type 22 to everyone. Each player adds this to the end of the history:

```text
<new line>NAME: TEXT
```

Player number 0 is shown as `System`. Players see their own text only when it comes back.

**Leaving.** Closing the chat window closes the connection. There is no goodbye message. The player goes back to a limit of 1 and gets a new board of the last size and number of mines, which does not respond (BUG-15). The timer stops, and the timer and flag counter go to 0. If a game was on, the smiley wears shades, otherwise it stays as it was. The history gets `System: Left server`.

**The server loses a player.** It frees the number, does "Player n leaves" from spec-rules section 8, and sends type 18.

**The player loses the server.** The same as leaving, then a message. The chat window stays open, and the menu items stay grey until it is closed.

## 8. Messages shown to the player

Format: title, then text. `<...>` is filled in.

| When | Title | Text |
|---|---|---|
| Empty name | Small name no? | Your chosen name... is so small! |
| Player.nfo can't be opened | Average Error | Could not write player settings to the storage device.<br><br>This just your player settings will not be remembered next time you load Multimine. |
| Player.nfo can't be written | Average Error | Could not write player settings to the file.<br><br>This just your player settings will not be remembered next time you load Multimine. |
| Servers.nfo can't be written | Mini Error | The server could not be written to its storage location. Do not worry too much, it just means more typing for you. |
| Before connecting | `<place>` | This client successfully connected to server (above).<br>For testing, load a new multimine and connect to the<br>server text on the title of this window. |
| Any network error | Network Error, or Server Error on the server | Socket Error: `<what>`. Then the source file, the line and the Windows error number. |
| Refused, reason 0 | Server full | The server now has `<extra>` and is full. Please try again later |
| Refused, reason 1 | Server uses different version | The server is multimine version `<extra>`. You are using version 27 Please get the newer version or find another server. ("older" if theirs is not newer) |
| Refused, reason 2 | Server rejects hash | The server has a different hash to `<extra>`. The most likely cause is bad transmittion. If you are paranoid, perhaps someone is packet sniffing or something. |
| Refused, reason 3 | Server is currently playing a game.. give it a few minutes | Try again soon |
| Joined during a game | Game in progress | Wait a bit.. maybe the game will end. |
| Checksum refused | boob tube | Hash not accepted, expect to leave soon |
| Board too big for the screen | Could not begin game | The minefield was too large to display on your screen.<br>Please increase your resolution or protest to the<br>server's owners about your small maximum screen size. |
| Server closes the connection | server closed | Server closed |
| Connection to the server breaks | Server stopped | Server closed connection |
| Host: maximum players empty | Please enter a valid number | bad input |
| Host: port too high | Please enter a valid port (0 - 65535) | bad input |
| Host: after either of those two | Could not start server | Failed pre-system checks. |
| Host: can't listen | Could not start server | Failed to Start Server |
| Host: board can't be made | Game creation error | Please choose a larger arena, or fewer mines |

The Luigi buttons open `http://www.csse.uwa.edu.au/~luigi/multimine/luigiEasterEgg.php?vote=yes` or `?vote=no` in the browser and close the box.

## 9. Left out on purpose

These are accidents of the old code that no player would want back, so they are not spelled out here:

- The exact wording of each network error. The common ones are: Host not found, Could not connect to server, Connection refused, Failed to bind the socket to port. Try another.
- What happens in memory after a crash or an out-of-range write. The rulebook says when these happen.
- The host's program asking for the server details once too early. The server ignores that first request.
- Messages for Windows failures, such as a timer that can't be started.
