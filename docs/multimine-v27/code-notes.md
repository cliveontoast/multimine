# Multimine v27 code notes

How the C++ v27 program in `src/` is built. The rules are in the [rulebook](../rulebook.md) and the messages in [network-protocol.md](network-protocol.md).

## Overview

Multimine is one Windows program that is both the game and the server. It uses the plain Windows API, GDI+ for drawing and WinSock for the network. There is no database, installer or outside service. About 8,500 lines of C++ in 25 `.cpp` and 27 `.h` files make up the whole thing.

It runs on one thread. Mouse, network and timer events all arrive as Windows messages, so rule code never runs twice at once. Any message box holds up the code that opened it.

```mermaid
flowchart TD
    W[multimine.cpp: windows, dialogs, mouse, menus] --> C[GameControllerClient]
    W --> S[GameControllerServer, host only]
    C --> G[GameController: shared state]
    S --> G
    G --> M[Minefield and Cell]
    M --> R[Score]
    G --> N[Network]
    N --> K[MMPSocket and ListeningSocket]
    C --> U[GUI: top bar, field, smiley, digits]
```

In words: `multimine.cpp` receives every event and passes it to the client controller, the server controller, or both when hosting. Both controllers share a base class, a minefield and the scoring code. Only the client draws.

When hosting, the program holds **two** full copies of the game: the server's and the host's own client. They talk over a real connection to `localhost`.

## Parts

| Part | Files | What it does |
|---|---|---|
| Start-up and windows | multimine.cpp, multimine.h | `WinMain`, the main window, all dialogs, the menu, mouse handling, constants |
| Shared controller | GameController | Players, board, presets, timer, chat text, random names and colours |
| Client controller | GameControllerClient | Practice board, joining and leaving, showing the server's messages, `.nfo` files |
| Server controller | GameControllerServer | Hosting, starting and ending games, official board and scores |
| Board | Minefield, Cell | Placing mines, opening, spreading, flags, chords, checksum, end test |
| Scoring | Score | Points for each event and mode |
| Player | Player | Number, name, colour, score and the score display |
| Network | Network | Message types, accepting players, handing messages to a controller |
| Sockets | MMPSocket, ListeningSocket | Sending, receiving, queues, error texts |
| Drawing | GUI, MinefieldGUI, CellGUI, BlockGUI, DBlock, DBlockGUI, Topbar, DigitalDisplay, DigitalDisplayGUI, Digits, Smilie, SmilieGUI | Everything on screen |
| Helpers | SLList, Exception.h | A simple linked list and an error holder |
| Resources | Script1.rc, resource.h, bitmaps, icon1.ico | Dialogs, menu, pictures and control numbers |
| Empty | bling.cpp, createFileOfSize.h | Nothing |

## Main data

- **Cell:** mine or not, number, owner, current state, previous state, and whether it can still pay in 3BV. States are untouched, pressed, flagged and open.
- **Owner:** 0 is nobody on the server, or "me" on a client. -1 is a player who has left.
- **Minefield:** one list of (width + 2) x (height + 2) cells. Cell (x, y) is at `(x+1) * (height+2) + (y+1)` (Minefield.cpp:219).
- **Players:** a list of player limit + 1. On a client, entry 0 is you, and your own number also has an entry.
- **Score sheet:** clicker and change, flagger and change. The server turns the changes into totals before sending.
- **Score settings:** global values, shared by the server and client halves of the host's program. They are used only by the server's copy in practice.

## Main flows

**A click.** `WndProc` turns the button into an action, `GUI::mouseEvent` finds the cell, and `GameControllerClient::mouseEventMinefield` plays it on the local board. If something changed, it sends the click. The server plays it on the official board, adds the points, sends it to all, and checks for the end. Every client then replays it and copies the totals.

**A new game.** `GameControllerServer::beginNewGame` reads the settings boxes, builds the board, sends the seed and starts a 5 second timer. `GameOn` drops anyone whose board did not match, then lets clicks count.

**Leaving.** Closing the chat window calls `GameControllerClient::leaveServer`, which closes the connection, goes back to one player and makes a new board of the same size. That board does not respond (BUG-15).

## Windows and dialogs

| Dialog | Use |
|---|---|
| Player Settings | Name and colour |
| Client Settings | Where to join. The "Lan Games" list is never filled. |
| Chatty Window | Settings, player list and chat, for host and joiners |
| Get ready | Shown before each game |
| About, Contact, Luigi | Information and the Luigi vote |

The menu has Game (Join Server, Create Server, Player Settings, Exit) and Help (Help topics, greyed out, About, Find other Multiminers).

## Tools and outside parts

| Item | Detail |
|---|---|
| Language | C++ from the Visual C++ 6 and .NET era. It relies on loop variables living on after the loop. |
| Project files | `multimine.dsp`/`.dsw` (Visual C++ 6) and `multimine.vcproj`/`.sln` (Visual Studio .NET) |
| Windows API | Windows, dialogs, timers |
| GDI+ (`gdiplus.dll`) | Drawing. Windows 98, ME and 2000 needed it added. |
| WinSock 2.2 | Network, using `WSAAsyncSelect` |
| Web page | `www.csse.uwa.edu.au/~luigi/...` for the Luigi vote. I did not check whether it still exists. |

The project's own notes say it builds today with Visual Studio 2019 after small changes. I did not build the full game for this work.

## Quality

**Good**

- Rules, network and drawing are mostly in separate classes, so the rule code can be compiled and tested alone.
- The server keeps the official scores.
- Many headers have careful comments.

**Weak**

- `src/` has no tests. The only automated check is on the branch `claude/project-thread-4ofsry`.
- Clients replay clicks and never receive the real state of the board. Once a screen is wrong it stays wrong (BUG-3, 4 and 14).
- Little that arrives from the network is checked.
- Memory is managed by hand, with several leaks. For example, sent chat history text and the `Servers.nfo` file handle are never released (GameControllerClient.cpp:246, multimine.cpp:181).
- `~Minefield` does not free the previous-cell point, and the first `Minefield` constructor builds a temporary object and leaves the real one empty (Minefield.cpp:9). That constructor is not used.
- For ports 32768 to 55536, the port text is one byte longer than its buffer (MMPSocket.cpp:153). Joining on such a port still finds the right address, which I checked with the same Windows function.
- `getPointsFromBadFlagging` sets the flag points to 8 for no clear reason (Score.cpp:117). It has no effect, because the value is read again before the next game.
- Death match code runs on into Tournament and 3BV code for spread cells (Score.cpp:26-37). It does no harm today but is easy to break.

## Unused code

- Capture the flag, message types 17 and 23, and the "game in progress" refusal.
- The count of connected players is set to 0 and never changed (Network.cpp:61), so the "server full" checks that use it never work.
- The dead smiley and the wrong-flag picture.
- `Network::closeSocket`, `GameController::getGameType` and `ListeningSocket::incomingEvent`.

## Advice for a remake

1. Put the board and scoring in a library with no windows or network, and use the rulebook ids in its tests.
2. Let the server send results, not clicks, unless it must play with v27.
3. Decide first whether it must play with v27, because that settles the random numbers and messages.
4. Check every value that arrives from the network.
