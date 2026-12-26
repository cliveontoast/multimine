# Multimine

Multiplayer Minesweeper, in two versions that play by the same rules: the
Windows game in `src/` (C++) and the browser game in `web/` (TypeScript).
`docs/rulebook.md` has the rules.

## Changes go in both versions

Clive's standing rule, 26 December 2026: a change that affects both versions
goes into both `src/` and `web/`. That means everything both have, such as
rules, bug fixes, texts, the version number and the About page. Something that
only one version has, such as phone controls, goes only there.

A change to the game's rules is not done until all of these match:

1. The C++ game, with the scoring text in `src/GameControllerClient.cpp`.
2. The web game, with the scoring text in `web/src/program/texts.ts`.
3. The rulebook, where the rule gets its number, and the differences listed in
   `web/README.md`.
4. A test of the rule in each version, and the shared games: `tests/games.txt`,
   copied to `web/test/vectors/cpp-games.txt`.
