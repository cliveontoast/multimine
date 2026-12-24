#ifndef _HAVE_GAMECONTROLLERSERVER_H
#define _HAVE_GAMECONTROLLERSERVER_H 1


#include "multimine.h"
/*
#include "GUI.h"
#include "GameController"
*/

/** A game controller that adds the requirements of a sever. such as.. i dunno yet.
*
*/
class GameControllerServer : public GameController {
public:

	enum PlayerState {
		ps_waiting,	/**< in the server, but not in this game */
		ps_asked,	/**< the game has been sent to them, and they have not answered with the right board yet */
		ps_playing,
	};

	PlayerState* playerStates;	/**< player 1 is at 0 */

	bool starting;	/**< a new game has been sent to the players, but clicks do not count yet */

	GameControllerServer(HWND hWnd, int maxPlayers, int port);
	~GameControllerServer(); 

	/** Does what a player's click asks for, and tells the players what it changed.
	*	The server's minefield is the real one. The players show whatever it says.
	*/
	void playerClicked(int player, Network::mmpMSG_client_minefield_click* click);
	void mouseEventSmilie(bool inSmilie, GUI::Mouse_Action mouse_action, int button_state);
	void redrawSmilie();
	void redrawMinefieldCell(Point *cell);
	void revealCells(SLList* cells);

	vector<Point> changedCells;	/**< the cells that the current click has changed */
	vector<int> freeMines;	/**< mines each player can still open for nothing. 0 after their first safe cell */
	/** Forgives a player's first click if it opened a mine, and the next ones, until they open a safe cell
	*/
	void checkFirstClick(int player, Network::mmpMSG_client_minefield_click* click, Score::scoreSheet* score);
	void sendChangedCells();
	void sendToPlaying(Network::MMP head, void* data);
	void changeScore(int player, int points);

	bool getEndGame();	/*i dont know why the fuck i need this, i should be able to have direct
						access to the end game attribute, because i inherited it!!!
						endGame' : cannot access public member declared in class 'GameController
						*/

	void processErrorMessage(Exception e);

	/** does client side stuff when adding the player
	*	
	*/
	void addPlayer(COLORREF colour, char* name, short playerNo); 

	static initChatDialog(HWND hWndChat);

	static bool preloadChecks(HWND hWnd, int* port, int* maxPlayers);
	void postloadSettings(HWND hWndMain);
	void variableChange(int variable, int value);
	void multiplierChange();
	void GameControllerServer::sendServerDetails(int playerNo);

	void changePlayerName(int player, char* name);
	void changePlayerColour(int player, COLORREF colour);
	void PlayerHasLeft(int player);


	void closeServer();
	void beginNewGame();

	void GameOn();

	void setMaxPlayers(int maxPlayers);
	bool isPlaying(int player);
	void checkClientHash(int player, int hash, bool canPlay);

	/** Ends the game the way the players see it: wrong flags are shown and paid for,
	*	and the winner is announced.
	*	CARGameOff only stops it.
	*/
	void finishGame();
	void announceWinner();
	void CARGameOff();

	void comboGameTypeChange(int selectedGameType);

	void oneSecondHasPassed();

	void incommingChatMessage(int player, Network::mmpMSG_chat_message* msg);

};

#endif