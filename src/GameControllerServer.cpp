#include "GameControllerServer.h"

GameControllerServer::GameControllerServer(int _maxPlayers):
GameController(_maxPlayers){
	realPlayer = 4;
	currentPlayer = &realPlayer;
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