#include "multimine.h"
#include "Cell.h"

Cell::Cell():
DBlock(){
	isBomb = false;
	neighbourBombs = 0;
	player = 0;
	cState = untouched;
	pState = untouched;
}

Cell::~Cell(){

}

bool Cell::flag(int* _player, int real_player){
	if(cState == untouched){
		pState = cState;
		cState = flagged;
		player = *_player;
		return true;
	}
	if(cState == flagged && (*_player == player || real_player == player)){
		pState = flagged;
		cState = untouched;
		player = 0;
		return true;
	}
	return false;
}

bool Cell::reveal(int _player, int* _neighbourBombs){
	if(cState == revealed || cState == flagged && _player == 0)
		return false;
	
	pState = cState;
	cState = revealed;
	DBlock::depressed = true;
	player = _player;
	*_neighbourBombs = neighbourBombs;
	return true;
}

bool Cell::depress(){
	if(cState == untouched){
		pState = cState;
		cState = pressed;
		return DBlock::depressed = true;
	}
	return false;
	
}

bool Cell::undepress(){
	if(cState == pressed && pState == untouched){
		cState = pState;
		pState = pressed;
		DBlock::depressed = false;
		return true;
	}
	return false;
}