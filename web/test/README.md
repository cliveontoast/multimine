# What the tests cover

`bun test` runs everything in about a minute. The names in brackets in the tests are the rules in `docs/rulebook.md`.

| File | Checks |
|---|---|
| `random-games.test.ts` | 6,000 random games through the whole program: a host, up to five players, and late messages. `referee.ts` is a second scorer, written from the rulebook and not from the game's code. After every click it must agree about every cell and score, and at the end so must every player's screen. |
| `rules.test.ts` | Scoring and the new rules one at a time, 1,500 random games against v27's own rules, and screens that must agree when messages are late |
| `features.test.ts` | The features that the others leave out: presets, clicks and chords, every scoring table, starting, leaving, hosting, and what is drawn |
| `program.test.ts` | Joining, a full game, odd moments, chat and files |
| `browser.test.ts` | The real page in Edge or Chrome, without a window: menus, dialogs, two windows playing with the mouse, and where the server window goes. Skipped without a browser. `BROWSER` names another one. |
| `screens.test.ts`, `touch.test.ts` | Layout, digits, mouse buttons, the smiley, pictures, Luigi, and fingers on a phone |
| `relay.test.ts`, `broadcast.test.ts` | Games through the online server, its password, lost messages, and games between tabs |
| `vectors.test.ts` | 34 boards and 70 games recorded from v27 |

`random-games.test.ts` also replays 6,000 games that the C++ version played, and must get the same scores, cells and winners. [vectors/README.md](vectors/README.md) describes that file.

A random game that fails says how to play it again. `bun test random-games -t part1` plays a sixth of them.

## Not tested automatically

- A real phone, and real networks between homes.
- Azure itself. The setup and removal scripts were only tried against a stand-in, apart from Clive's own runs.
- How things look: the tests check what is drawn and where, not whether it looks right.
- Browsers other than Edge and Chrome.
- A game too long or too big to play in a test. The biggest tested board is 999x999, with no mines.

## Rules that work differently here

- BOARD-7, START-2 and the dropping of players in START-4: there are no checksums, because the host sends every change.
- UI-1: the practice board takes flags.
- UI-6: a board too big for the screen scrolls.
- UI-9: Luigi's buttons only close the box.
- NET-16: online, the server notices a player who has gone silent.
