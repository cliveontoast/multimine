/** Everything the tests use to run the game and to play it.
*
*	A Program is the whole game, as if it was started on one computer. The game keeps itself in a
*	few global variables, so one real program can only be one player. The tests swap those
*	variables, which lets many Programs live in this one.
*
*	A Bot is a player without a window. It only speaks the network messages.
*/
#ifndef PROGRAMS_H
#define PROGRAMS_H

#include "multimine.h"

struct Program {
	// the global variables of multimine.cpp
	HWND hWndServer, hWndClient, hWndClientChat, hWndMain;
	bool editHasFocus;
	char lastButtonPress;
	GUI* gui;
	GameControllerClient* gcc;
	GameControllerServer* gcs;
	Bitmap* mini_me;

	// hosting and joining, through the same windows that a player uses
	void openServerWindow();
	void startServer();
	void host();	/**< both of the above, with the usual settings */
	void openJoinWindow();
	void join(const char* place);	/**< opens the window, types a place and presses Join */
	void startGame();	/**< presses "Start game" */
	void stopGame();	/**< presses "Stop game" */
	void countdownIsOver();
	void begin();	/**< startGame, and the 5 seconds */
	void aSecondPasses();	/**< on this computer's clock */
	void choose(int combo, int item);
	void set(int box, const char* text);
	void set(int box, int number);
	void board(int width, int height, int mines, unsigned int seed);
	void say(const char* text);	/**< types it in the chat, and presses Enter */
	void leave();	/**< closes the chat window, which leaves the server */
	void crash();	/**< the program is gone, and all its connections break */

	// the mouse
	void mouse(UINT message, int x, int y);	/**< a position in the window */
	void mouseOnCell(UINT message, int x, int y);
	void leftClick(int x, int y);
	void rightClick(int x, int y);
	void middleClick(int x, int y);
	void chord(int x, int y);	/**< left and right together */
	WPARAM buttons;	/**< which mouse buttons are down */
	void key(char letter);

	HWND chatWindow();
	std::string chat();	/**< all the text in the chat */
	bool chatHas(const char* text);
	int number();	/**< this player's number on the server */

	// what is on the screen
	void paint();
	COLORREF pixel(int x, int y);
	int shown(DigitalDisplayGUI* digits);	/**< the number that the digits show. -99999 if they can't be read */
	int scoreShown(int player);	/**< 0 is this player */
	int smiley();	/**< which picture, as in Smilie::STATE. -1 if it is none of them */
	bool cellLooksLike(int x, int y, int bitmap, COLORREF background, COLORREF flag);
	std::string cells();	/**< the board as in games.txt, from this program's memory */
};

extern Program* currentProgram;
void switchTo(Program* program);

/** Starts the game on another computer */
Program* startProgram();
/** Only the server, without the host's own player. All the players are Bots. */
Program* startServerAlone(int maxPlayers);

/** Lets every program and bot work until there is nothing left to do */
void settle();
/** The same, when only the network is needed */
void settleNetwork();

/** Presses a button. The test fails if it is greyed out. */
void press(HWND dialog, int button);
bool isLocked(HWND dialog, int box);
void typeText(HWND dialog, int box, const char* text);	/**< key by key, so that limits count */
std::string textOf(HWND dialog, int box);

struct Bot {
	SOCKET s;
	std::string name;
	bool answersBoard;	/**< send back the checksum when a game starts, as the game does */

	// what the server has said
	bool connected, invited, accepted, denied, gameOn, inGame, hashAccepted;
	int denyReason, denyInformation;
	int serverHash, maxPlayers;
	int number;
	Network::mmpMSG_server_details details;
	Network::mmpMSG_server_broadcast_begin_game game;
	Network::mmpMSG_server_variable_change change;	/**< the last one */
	std::vector<char> board;	/**< full trust only: the mines, row by row */
	struct SeenCell {
		int state, player, number;
		bool mine;
	};
	std::vector<SeenCell> seen;	/**< the board as this player sees it, row by row */
	std::map<int, int> scores;
	std::map<int, std::string> names;	/**< of the other players */
	std::map<int, COLORREF> colours;
	std::vector<int> winners;
	std::vector<std::string> chat;
	std::vector<int> chatFrom;
	std::vector<int> messages;	/**< the kind of every message, in order */
	int answered;	/**< the serial number of the last click that the server has answered */
	int cellsSent;	/**< cells in the last answer */

	explicit Bot(const char* name = "Bot");
	~Bot();
	void dial(int port = DEFAULT_PORT);
	void hangUp();
	void introduce(int version = MULTI_MINE_VERSION, int hashChange = 0);
	void tell(int kind, const void* data);	/**< sends a message */
	void tellRaw(const void* data, int length);
	void click(int x, int y, int action);
	void open(int x, int y) { click(x, y, GUI::ma_left_up); }
	void flag(int x, int y) { click(x, y, GUI::ma_right_down); }
	void chord(int x, int y) { click(x, y, GUI::ma_middle_up); }
	void say(const char* text);
	bool listenOnce();	/**< reads what has arrived. @return false if nothing had */
	bool chatHas(const char* text);
	std::string cells();	/**< as in games.txt */
	int serial;
private:
	std::string arrived;
	void hear(int kind, const char* data);
	Bot(const Bot&);
	void operator=(const Bot&);
};

/** A bot that has joined */
Bot* joinBot(const char* name = "Bot", int port = DEFAULT_PORT);

/** Starts a game on a board of your choice, and gets past the 5 seconds.
*	@param layout the rows with / between them, * for a mine and . for a safe cell. It looks for a
*	seed that gives this board, so keep it small: at most 4 mines, or a few cells.
*/
void deal(Program* server, const char* layout, int gameType = DEATHMATCH, int trust = FULL_TRUST);

/** Closes everything, so that the next test starts fresh */
void closeEverything();

#endif
