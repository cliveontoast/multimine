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
	GameControllerServer(HWND hWnd, int maxPlayers);
	~GameControllerServer();

	void mouseEventMinefield(Point* cell, GUI::Mouse_Action mouse_action, int button_state);
	void mouseEventSmilie(bool inSmilie, GUI::Mouse_Action mouse_action, int button_state);
	void redrawSmilie();
	void redrawMinefieldCell(Point *cell);

	bool getEndGame();	/*i dont know why the fuck i need this, i should be able to have direct
						access to the end game attribute, because i inherited it!!!
						endGame' : cannot access public member declared in class 'GameController
						*/

	void processErrorMessage(Exception e);

};

#endif