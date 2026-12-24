# Multimine v27 network messages

This is what a program must send and accept to play with v27. It comes from `Network.h`, `Network.cpp`, `MMPSocket.cpp` and the two controllers. Sizes marked "measured" were printed by the compiler in the earlier rule check.

## Basics

- TCP, one connection per player, to the host's program. The default port is 14988.
- Every message is a 4 byte type followed by a fixed size body. There is no length field.
- Numbers are little endian. Bodies are the C structures as they sit in memory on 32 bit Windows, including unused padding bytes.
- `int`, colours and enumerations are 4 bytes, `short` is 2 and `bool` is 1.
- Colours are Windows `COLORREF`: red in the lowest byte, then green, then blue.
- Names are 32 bytes, filled up with zeros. Chat text is 100 bytes.
- There is no encryption, password or keep-alive.

## Message types

| Type | Name in code | Direction | Body bytes (measured) |
|---|---|---|---|
| 0 | `server_deny_new_client` | to player | 8 |
| 1 | `server_request_client_data` | to player | 8 |
| 2 | `client_reply_client_data` | to server | 44 |
| 3 | `server_full` | to player | 0 |
| 4 | `server_accept_new_client` | to player | 40 |
| 5 | `server_broadcast_new_client` | to all | 40 |
| 6 | `server_send_another_client` | to player | 40 |
| 7 | `client_change_name` | to server | 32 |
| 8 | `client_change_colour` | to server | 4 |
| 9 | `server_broadcast_client_name` | to all | 36 |
| 10 | `server_broadcast_client_colour` | to all | 8 |
| 11 | `client_minefield_click` | to server | 12 |
| 12 | `server_broadcast_minefield_click` | to all | 28 |
| 13 | `server_broadcast_begin_game` | to all | 20 |
| 14 | `server_broadcast_accepting_clicks` | to all | 0 |
| 15 | `server_broadcast_end_game` | to all | 0 |
| 16 | `server_broadcast_player_change_score` | to all | 16 |
| 17 | `client_leave_server` | never sent | no size, treated as unknown |
| 18 | `server_broadcast_client_leaving` | to all | 4 |
| 19 | `client_returns_minefield_hash` | to server | 4 |
| 20 | `server_hash_reply` | to player | 1 |
| 21 | `client_chat_message` | to server | 108 |
| 22 | `server_broadcast_chat_message` | to all | 108 |
| 23 | `server_received_bad_packet` | never sent | no size, treated as unknown |
| 24 | `server_variable_change` | to all but player 1 | 8 |
| 25 | `client_request_server_details` | to server | 0 |
| 26 | `server_details` | to player | 80 |

Names in the code start with `mmp_`.

## Bodies

Each entry is offset, then field.

| Type | Layout |
|---|---|
| 0 | 0 reason, 4 extra number |
| 1 | 0 server number, 4 player limit |
| 2 | 0 colour, 4 name, 36 server number (echoed), 40 version |
| 4, 5, 6 | 0 colour, 4 name, 36 player number (`short`), 38 padding |
| 7 | 0 name |
| 8 | 0 colour |
| 9 | 0 player, 4 name |
| 10 | 0 player, 4 colour |
| 11 | 0 action, 4 x, 8 y |
| 12 | 0 action, 4 x, 8 y, 12 clicker, 16 clicker's total, 20 flagger, 24 flagger's total (meaningless when the flagger is 0) |
| 13 | 0 seed, 4 **height**, 8 **width**, 12 mines, 16 mode |
| 16 | 0 player, 4 total, 8 zero, 12 zero |
| 18 | 0 player |
| 19 | 0 checksum |
| 20 | 0 accepted (1 or 0) |
| 21, 22 | 0 text length including the final zero, 4 player, 8 text |
| 24 | 0 control number, 4 value |
| 26 | 0 server name, 32 multiplier text (3 bytes), 35 padding, 36 port, 40 preset, 44 mode, 48 height, 52 width, 56 mines, 60 no game on (`bool`), 61 padding, 64 end penalty, 68 flag points, 72 previous player penalty, 76 mine penalty |

**Reasons (type 0):** 0 server full, 1 wrong version, 2 wrong server number, 3 game in progress. Reason 3 is understood but never sent. For reason 1 the extra number is the server's version, and for reason 2 it is the number the player sent.

**Actions:** 0 move, 1 left down, 2 left up (open), 3 middle down, 4 middle up (chord), 5 right down (flag), 6 right up. The game only ever sends 2, 4 and 5.

**Modes:** 0 Death match, 1 Tournament, 2 3BV.

**Presets:** 0 Beginner, 1 Intermediate, 2 Expert, 3 Super Duper.

**Control numbers (type 24):** 1025 height, 1026 preset, 1027 mines, 1028 width, 1029 mode, 1030 mine penalty, 1033 previous player penalty, 1034 multiplier (see BUG-12), 1035 flag points, 1036 end penalty.

## Joining

```mermaid
sequenceDiagram
    participant P as Player
    participant S as Server
    participant O as Other players
    P->>S: connect
    S->>P: 1 ask for player data
    P->>S: 2 colour, name, server number, version
    alt refused
        S->>P: 0 reason
    else no free place
        S->>P: 3 server full
    else accepted
        S->>P: 4 accepted, with player number
        S->>P: 5 new player
        S->>O: 5 new player
        S->>P: 6 one for each existing player
        P->>S: 25 ask for server details
        S->>P: 26 server details
    end
```

In words: the server speaks first. The player echoes the server number and gives a version of at least 26. The server then accepts, tells everyone about the new player, and tells the new player about everyone else.

Before a player is accepted, the server ignores every known message except type 2 (Network.cpp:508-577).

## A game

```mermaid
sequenceDiagram
    participant H as Host's settings
    participant S as Server
    participant P as Every player
    H->>S: Start game
    S->>P: 13 seed, size, mines, mode
    P->>S: 19 checksum
    S->>P: 20 accepted or not
    Note over S: 5 seconds after type 13
    S->>P: 14 clicks now count
    loop until the board is done
        P->>S: 11 click
        S->>P: 12 click with new totals
    end
    S->>P: 15 game ended
    S->>P: 16 final total, one for each player
```

In words: the board itself is never sent, only its seed. Clicks are sent, not their results. Every program replays each click on its own copy of the board, so all copies must follow the same rules in the same order.

A click that changes nothing on the server is not sent on, and the player who made it is not told. The exception is a chord whose flag count matches: it is always sent on, even if nothing was left to open.

## Things a compatible program must get right

1. Use Microsoft's `rand()` and the same drawing order (BOARD-3 and BOARD-9 in the [rulebook](../rulebook.md)).
2. Answer type 13 with the checksum within 5 seconds.
3. In type 13, height comes before width.
4. Use totals from types 12 and 16. Do not add up scores yourself.
5. In types 12 and 16, a flagger of 0 means nobody.
6. Never send an unknown type to a v27 server, because it stops the server (BUG-17).
7. Send only actions 2, 4 and 5.

## Weak spots

These come from reading the code and were not attacked in a test.

- An unknown type stops the server (Network.cpp:710, GameController.cpp:51).
- The length in a chat message is trusted when making room for the text (GameController.cpp:257).
- Player numbers from the server are used without checks by the player's program (Network.cpp:452-464).
- Names are assumed to end with a zero (GameController.cpp:195).
- If someone connects and closes before being accepted, the server treats a negative player number as having left, and writes outside its player list (Network.cpp:242-250, GameController.cpp:207).

A new server should check all of these before it is put on the internet.
