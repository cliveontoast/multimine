#include "multimine.h"
#include "Player.h"

Player::Player(){
	tl = new Point(0,0);
	colour = new Color();
	dd = NULL;
	ddgui = NULL;
}

Player::~Player(){
	delete tl;
	delete colour;
	if(dd != NULL)
		delete dd;
	if(ddgui != NULL)
		delete ddgui;
}
