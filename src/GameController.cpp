#include "multimine.h"
#include "GameController.h"

GameController::GameController(HWND _hWnd, int _maxPlayers){

	hWnd = _hWnd;
	ddgt = new DigitalDisplay(3, 41);
	ddgt->setInt(MK_MBUTTON);
	
	ddbc = new DigitalDisplay(3, 55);
	

	Point* bling = new Point(16,16) ;
	mf = new Minefield(bling, this);
	mf->populate(GetTickCount(),40);
	delete bling;
	endGame = false;

	currentPlayer = new int;

	int p=0;

	maxPlayers = _maxPlayers;
	players = new Player[maxPlayers+1];
	

	/*
	for(int i=0;i<mf->getSizeX();i++)
		for(int j=0;j<mf->getSizeY();j++)
			mf->reveal(&Point(i,j),&p);
	*/
}

GameController::~GameController(){
	delete ddgt;
	delete currentPlayer;
	delete mf;
	delete net;
}

void GameController::mouseEventMinefield(Point* cell, GUI::Mouse_Action mouse_action, int button_state){}
void GameController::mouseEventSmilie(bool inSmilie, GUI::Mouse_Action mouse_action, int button_state){}
void GameController::redrawSmilie(){}
void GameController::redrawMinefieldCell(Point *cell){}
void GameController::revealCells(SLList* cells){}
bool GameController::isClient(){return false;}

void GameController::addPlayer(ARGB colour, char* name, short playerNo, short flags, short score){
	players[playerNo].colour->SetValue(colour);
	strcpy(players[playerNo].name, name);
	players[playerNo].playerNo = playerNo;
	players[playerNo].flags = flags;
	players[playerNo].score = score;
}

void GameController::processErrorMessage(Exception e){}

/*void GameController::delPlayer(short playerNo){
	delete players[playerNo].colour;
}*/