/** Random games: a host, 1 to 4 players, any settings, and random clicks. After every click the
*	server, and what it told each player, are compared with the second copy of the rules.
*/
#ifndef RANDOM_GAMES_H
#define RANDOM_GAMES_H

#include <string>

extern std::string savedGamesFile;
extern int randomGames;
extern unsigned int randomSeed;

void playSavedGames();
void playRandomGames();
void playRandomGamesOnScreen();

/** Makes games.txt. The scores in it come from the second copy of the rules, not from the game. */
bool writeGames(const char* file, int games, unsigned int seed);

#endif
