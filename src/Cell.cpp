#include "multimine.h"
#include "Cell.h"

Cell::Cell():
DBlock(){
	clear();
}

void Cell::clear(){
	depressed = false;
	isBomb = false;
	neighbourBombs = 0;
	player = 0;
	cState = untouched;
	pState = untouched;
	scoreAvailable = true;
	confirmedState = untouched;
	confirmedPlayer = 0;
} 

Cell::~Cell(){

}

bool Cell::flag(int _player, bool* flagged_now){
	if(cState == untouched){
		pState = cState;
		cState = flagged;
		*flagged_now = true;
		player = _player;
		return true;
	}
	if(cState == flagged && player == _player){
		pState = cState;
		cState = untouched;
		*flagged_now = false;
		player = 0;
		return true;
	}
	
	return false;
}

bool Cell::reveal(int _player, int* _neighbourBombs, bool revealing_Surroundings, Score::scoreSheet* score){
	if(cState == revealed) 
		return false;

	if(cState == flagged && (_player == player || revealing_Surroundings))
		return false;

	pState = cState;
	cState = revealed;
	DBlock::depressed = true;
	if(pState == flagged && !isBomb)
		score->wrongFlagOwners.push_back(player);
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