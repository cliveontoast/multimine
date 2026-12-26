#ifndef _HAVE_GAMECONTROLLERCLIENT_H
#define _HAVE_GAMECONTROLLERCLIENT_H 1

#include "multimine.h"
/*
#include "GameController.h"
#include "Smilie.h"
#include "GUI.h"
#include "SLList.h"
*/

/** Game Controller for a client. Adds extra bits that the Client requires, such as a gui!
*
*/
class GameControllerClient : public GameController {
public:

	static char* last_player_file;
	static char* recent_servers_file;

	Smilie*	s;	/**<	The smilie for the game.	*/

	HWND hWndClient;
	HWND hWndGameBeginning;
	string refusalTitle, refusalReason;
	bool practice;	/**< the board on the screen is the practice board. nobody else sees it */
	bool playing;	/**< in the current game, or in the one about to start */
	bool gameBeginning;	/**< the "Get ready" window should be showing */
	//HWND hWnd;	//im not to sure if this is actually necessary
	GUI* gui;	/**<	The GUI of this game controller */
	int playerNum;	/**<	The client's player number. */
	
	/** Adds extra information required by client guis
	*	@param dwStyle Sets the GUI's dwStyle to this value.
	*	@param bMenu Sets the GUI's bMenu to this value.
	*	@param dwExStyle Sets the GUI's dwExStyle to this value.
	*	@param maxPlayres sets the clients maxPlayers to this value.
	*/
	GameControllerClient(HWND hWnd, BOOL bMenu, DWORD dwStyle, DWORD dwExStyle);
	~GameControllerClient();

	/**	Takes the inputs and sends them to the minefield, if the minefield returns
	*	a message, if this is important, it sends it along to the GCS.
	*/
	void mouseEventMinefield(int player, Point* cell, GUI::Mouse_Action mouse_action, int button_state);

	/**	Takes the inputs and sends them to the smilie, if the smilie returns
	*	a message, if this is important, it sends it along to the GCS.
	*/
	void mouseEventSmilie(bool inSmilie, GUI::Mouse_Action mouse_action, int button_state);

	/**	Tells the GUI that it's SmilieGUI needs to be updated.
	*/
	void redrawSmilie();

	/**	Tells the GUI that it's minefield's cell needs to be redrawn.
	*/
	void redrawMinefieldCell(Point *cell);

	void revealCells(SLList* cells);

	/** A click that the server has not answered yet */
	struct UnansweredClick {
		int serial;
		GUI::Mouse_Action mouse_action;
		Point p;
	};
	vector<UnansweredClick> unanswered;
	int lastSerial;
	bool catchingUp;	/**< nothing is drawn while this is true */

	/** The server tells us what some cells really look like
	*/
	void confirmCells(Network::mmpMSG_server_broadcast_cells* msg);

	/** Says in the chat who won.
	*/
	void announceWinner(int player, int winners);

	/** The server has dealt with a click, and has sent all the cells it changed
	*/
	void clickAnswered(int player, int serial);

	/** Goes back to the board as the server knows it, does our unanswered clicks on it
	*	again, and draws the cells that look different from before.
	*/
	void catchUpWithServer();

	/** Does our own click on our own board, as far as we can.
	*	In a zero trust game only the server can open cells.
	*	@return a Minefield::mfReturnMessage
	*/
	int tryClick(Point* p, GUI::Mouse_Action mouse_action, int button_state);

	DigitalDisplay* ddcl;	/**< the digits that show how many cells are left */
	int mines;	/**< how many mines there are. mf doesn't know this in zero trust, only the server does */

	/** The game ends when every cell without a mine is open.
	*	@return how many of them are not open yet, wrong flags included. 999 if there are more.
	*/
	int countCellsLeft();
	void showCellsLeft();	/**< puts the count of cells left on the screen */
	void countFlags();	/**< sets the flag counter to the number of our flags on the board */

	/**	i dont know why the fuck i need this, i should be able to have direct
	*	access to the end game attribute, because i inherited it!!!
	*	endGame' : cannot access public member declared in class 'GameController
	*/
	bool getEndGame();

	bool isClient();

	void processErrorMessage(Exception e);
	
	void changeMaxPlayers(int _maxPlayers);
	void setMaxPlayers(int _maxPlayers);
	void leaveServer();
	void startPracticeBoard();

	/** The server will not let us in. Closes the connection, and tells the player why once
	*	the network code has finished with it.
	*/
	void refusedByServer(const char* title, const char* reason);
	void showRefusal();

	bool beginNewGame(int x, int y, int bombs, int seed, int gameType);

	void GameOn();

	void CARGameOff();

	void updatePlayerScore(int player, int score);

	int GameControllerClient::getmaxplayers();

	Player* GameControllerClient::getplayer(int i);

	void ServerAcceptedClient(COLORREF colour, char* name, int playerNo);
	void ServerAcceptedConnection(int _server_hash, int maxPlayers);
	void ServerSendingDetails(char* _serverTitle, int port, int combo_size,
					int combo_game_type, int combo_trust, int height, int width, int mines, bool endGame,
					int incorrectFlagPenalty, int flaggedCell, int previousPlayerFlagPenalty, int revealMine, char* cellMultiplier);
	bool connectToServer(char* ip, int port);
	void addPlayer(COLORREF colour, char* name, short playerNo);
	void initChatDialog(HWND hWndChat);
	void variableChange(int variable, int value);
	void requestServerInformation();
	void closeGameBeginningDialog();

	void changeMyColour(COLORREF colour);
	void changeMyName(char* newName);

	void changePlayerName(int player, char* name);
	void changePlayerColour(int player, COLORREF colour);
	void PlayerHasLeft(int player);

	void addPlayerToList(int player);

	void deletePlayerFromList(int player);

	void ServerHashTest(bool accepted);

	void oneSecondHasPassed();

	void unableToDisplayMinefield();

	void writePlayerSettings();
	void sendChatMessage();

	void drawPlayerListBox(DRAWITEMSTRUCT* bling);

};

#endif /* _HAVE_GAMECONTROLLERCLIENT_H */