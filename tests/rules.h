/** A second copy of the rules, to check the game against.
*
*	It is written from docs/rulebook.md (sections 2 to 5) and uses none of the game's code, on
*	purpose. If the game and this copy give different scores, then one of them is wrong.
*	When a rule changes, change it here too.
*/
#ifndef RULES_H
#define RULES_H

#include <string>
#include <vector>

/** Random numbers that are the same on every computer. The game uses rand() for its boards,
*	so the tests must not.
*/
class Random {
public:
	explicit Random(unsigned int seed);
	int below(int limit);	/**< 0 to limit-1 */
	bool chance(int percent);
private:
	unsigned int state;
};

/** What the host chooses before a game */
struct GameSettings {
	enum { deathMatch, tournament, threeBV };
	int mode;
	int width, height, mines;
	unsigned int seed;
	int flagPoints, minePenalty, wrongFlagPenalty, endPenalty;
	std::string multiplier;
	int players;
};

/** One thing that a player does. The host's "Stop game" is player 0. */
struct Event {
	int player;
	char kind;	/**< o open, f flag, c chord, l leave, s stop */
	int x, y;
};

class Rules {
public:
	/** Builds a board in the way that BOARD-3 says.
	*	@param board 1 for a mine, row by row
	*	@return false if there was no room for all the mines
	*/
	static bool makeBoard(const GameSettings& settings, std::vector<char>* board);

	void start(const GameSettings& settings, const std::vector<char>& board);
	void play(const Event& event);

	bool over;
	std::vector<int> score;	/**< player 1 is at 1 */
	std::vector<char> playing;	/**< player 1 is at 1 */
	std::vector<int> freeMines;	/**< player 1 is at 1 */

	enum State { closed, flagged, open, wrongFlag };
	int width, height, mines;
	bool isMine(int x, int y) const { return mine[y*width+x] != 0; }
	int number(int x, int y) const { return numbers[y*width+x]; }
	int state(int x, int y) const { return states[y*width+x]; }
	int owner(int x, int y) const { return owners[y*width+x]; }	/**< 0 if they left */
	bool canChord(int x, int y) const;
	int cellsLeft() const;
	bool allClaimed() const;	/**< every cell is open or has a flag, right or wrong */
	int flagsOf(int player) const;
	int threeBV() const;	/**< the fewest left clicks that open every safe cell */
	std::vector<int> winners() const;

	/** The board row by row, as in games.txt */
	std::string cellsText() const;
	static char cellText(int state, int owner);
private:
	GameSettings settings;
	std::vector<char> mine;
	std::vector<int> numbers, states, owners;
	std::vector<int> area;	/**< which empty area a cell is in, or -1 */
	std::vector<char> areaPaid;

	int points;	/**< what the click has earned so far */
	std::vector<int> fines;	/**< how many wrong flags of each player the click has opened */

	bool inside(int x, int y) const { return 0 <= x && x < width && 0 <= y && y < height; }
	void openCell(int player, int x, int y, bool paid);
	void openAround(int player, int x, int y, bool nextToClick, bool overFlags);
	void end();
};

#endif
