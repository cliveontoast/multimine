#include "GameControllerServer.h"

GameControllerServer::GameControllerServer(HWND hWnd, int _maxPlayers):
GameController(hWnd, _maxPlayers){
	realPlayer = 4;
	currentPlayer = &realPlayer;

	try {
		net = new Network(this, isClient(), NULL, "4987");
	}
	catch (MMPSocket::SocketException e){
		processErrorMessage(e);
	}
}

GameControllerServer::~GameControllerServer(){

}

void GameControllerServer::mouseEventMinefield(Point* p,  GUI::Mouse_Action mouse_action, int button_state){
	if(0 <= p->X && p->X < mf->getSizeX() && 0 <= p->Y && p->Y < mf->getSizeY()){
		mf->mouseEvent(p, mouse_action, button_state);
	}
}

void GameControllerServer::mouseEventSmilie(bool mouseInSmilie, GUI::Mouse_Action mouse_action, int button_state){

}

void GameControllerServer::redrawSmilie(){

}

void GameControllerServer::redrawMinefieldCell(Point *cell){

}

bool GameControllerServer::getEndGame(){
	return GameController::endGame;
}

void GameControllerServer::processErrorMessage(Exception e){
	//write message to log text file or something.
	//could also write to the client who created the server.
}
