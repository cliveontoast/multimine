#include "GameControllerClient.h"

GameControllerClient::GameControllerClient(HWND _hWnd, BOOL bMenu, DWORD dwStyle, DWORD dwExStyle, int _maxPlayers):
GameController(_maxPlayers){

	s = new Smilie(this);
	hWnd = _hWnd;	//im not to sure if this is actually necessary
	gui = new GUI(hWnd, this, bMenu, dwStyle, dwExStyle);

	gui->addTimer(ddgt);
	gui->addMinefield(mf);
	gui->addSmilie(s);
	gui->addBombCounter(ddbc);
	gui->addTopbar();



	
	*currentPlayer = 0;
	realPlayer = 2;

	playerNum = 2;

	

	
	for(int i=0;i<(maxPlayers+1);i++){
		players[i].colour->SetFromCOLORREF(RGB(200-i*10,50+i*10,i*15));
		players[i].flags = 3+i;
		strcpy(players[i].name, "Clive");
		players[i].playerNo = 1+i;
		players[i].score = 5+i;
		gui->tb->addPlayer(&players[i]);
	}

	gui->adjustClientArea();

	gui->tb->setDisplayCoordinates();

/*	players[players[0].playerNo].colour. = RGB(255,255,0);
	players[players[0].playerNo].flags = 3;
	players[players[0].playerNo].name = "Clive";
	players[players[0].playerNo].playerNo = 1;
	players[players[0].playerNo].score = 5;
*/	

}

GameControllerClient::~GameControllerClient(){
	delete gui;
	delete s;
}

void GameControllerClient::mouseEventMinefield(Point* p,  GUI::Mouse_Action mouse_action, int button_state){
	if(0 <= p->X && p->X < mf->getSizeX() && 0 <= p->Y && p->Y < mf->getSizeY()){
		if(mf->mouseEvent(p, mouse_action, button_state)){
			//send the message to the multi-mine server
		}
	}
}

void GameControllerClient::mouseEventSmilie(bool mouseInSmilie, GUI::Mouse_Action mouse_action, int button_state){
	s->mouseEvent(mouseInSmilie, mouse_action, button_state);
}

void GameControllerClient::redrawSmilie(){
	gui->redrawSmilie();
}

void GameControllerClient::redrawMinefieldCell(Point *cell){
	gui->redrawMinefieldCell(cell);
}

void GameControllerClient::revealCells(SLList* cells){
	gui->drawCells(cells);
}

bool GameControllerClient::getEndGame(){
	return GameController::endGame;
}

int GameControllerClient::getmaxplayers(){
	return maxPlayers;
}

Player* GameControllerClient::getplayer(int i){
	return &(players[i]);
}

/*
void GameControllerClient::addPlayer(ARGB colour, char* name, short playerNo, short flags, short score){
	GameController::addPlayer(colour, name, playerNo, flags, score);
	gui->tb->addPlayer(&player[playerNo]);
}
*/