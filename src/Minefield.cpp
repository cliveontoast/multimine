#include "multimine.h"
#include "Minefield.h"

#define MAX_RETRY_LIMIT_ERROR 1
#define ARRAY_POPULATED 0

SLList* revealedCells;
bool revealingCells = false;

Minefield::Minefield(Point* _size, GameController* _gc){
	size = new Point(_size->X, _size->Y);

	field = new Cell[(size->X+2)*(size->Y+2)];

	bombs = 0;
	gc = _gc;

	previousCell = new Point(-3,-3);	/**< The previous cell the mouse was over */

}

Minefield::~Minefield(){
	delete [] field;
	delete size;
}

bool Minefield::resize(Point* _size){
	delete [] field;
	size->X = _size->X;
	size->Y = _size->Y;
	field = new Cell[(size->X+2)*(size->Y+2)];
	return true;
}

void Minefield::randomizeBomb(Point* b){
	b->X = rand() % (size->X-1) + 1;
	b->Y = rand() % (size->Y-1) + 1;
}

int Minefield::populate(int _srand, int _bombs){
	bombs = _bombs;
	randSeed = _srand;
	srand(randSeed);

	Point bomb_position = Point(); //this is the point to place the next bomb
	int max_retries = 10; //a counter for the maximum retries before failure

	randomizeBomb(&bomb_position);

	int bombs_created = 0;
	int attempts;
	while (bombs_created < bombs){

		attempts = 0;

		while (true){
			if (attempts > max_retries){
				return MAX_RETRY_LIMIT_ERROR;
			}
			if (cells(&bomb_position)->isBomb){
				attempts++;
				randomizeBomb(&bomb_position);
			}
			else{
				cells(&bomb_position)->isBomb = true;

				for(int i=-1;i<2;i++)
					for(int j=-1;j<2;j++){ //this does ++ the actual bomb position, but who cares
						cells(bomb_position.X+i,bomb_position.Y+j)->neighbourBombs++;
					}
				bombs_created++;
				randomizeBomb(&bomb_position);
				break;
			}


		}
	}
	hash=0;
	for(int i=1;i<=size->X;i++){
		for(int j=1;j<=size->Y;j++){
			if(cells(i,j)->isBomb)
				hash += i*j;
		}
	}

	return ARRAY_POPULATED;
}

bool Minefield::depress(Point* cell){
	return cells(cell)->depress();
}

bool Minefield::undepress(Point* cell){
	return cells(cell)->undepress();
}

bool Minefield::reveal(Point* cell, int* player){
	int n;
	bool r = cells(cell)->reveal(*player, &n);
	if(n == 0){
		revealSurroundings(cell, player);
	}
	return r;
}

bool Minefield::flag(Point* cell, int* player, int real_player){
	return cells(cell)->flag(player, real_player);
}

void Minefield::getSize(Point* _size){
	_size->X = size->X;
	_size->Y = size->Y;
}

int Minefield::getSizeX(){
	return size->X;
}

int Minefield::getSizeY(){
	return size->Y;
}

Cell* Minefield::cells(Point* position){
	return cells(position->X, position->Y);
}

Cell* Minefield::cells(unsigned int i, unsigned int j){
	Cell* r = field;
	return &r[(i+1)*(size->Y+2)+(j+1)];
}

Minefield::mfReturnMessage Minefield::mouseEvent(Point* p, GUI::Mouse_Action mouse_action, int button_state){
	//do stuff, redraw necessary (through redrawMinefieldCell(Point* cell);
	mfReturnMessage r = mfrm_nothing;
	//cout << "polly wally crappy " << p << " " << mouse_action << endl;
	switch(mouse_action){
		case GUI::ma_left_down:{
			if(depress(p)){
				gc->redrawMinefieldCell(p);
			}
			break;
		}
		case GUI::ma_left_up:{
			if(reveal(p, gc->currentPlayer)){
				gc->redrawMinefieldCell(p);
				r = mfrm_reveal_point;
			}
			break;
		}
		case GUI::ma_middle_down:{
			deUnpressSet(p, true);
			break;
		}
		case GUI::ma_middle_up:{
			int flag_count=0, x=p->X, y=p->Y;
			if(cells(p)->cState == Cell::revealed && !cells(p)->isBomb){
				for(int i=x-1;i<=x+1;i++){
					p->X = i;
					for(int j=y-1;j<=y+1;j++){
						p->Y = j;
						if(cells(i,j)->cState == Cell::flagged)
							flag_count++;
					}
				}
				p->X=x;
				p->Y=y;
				if(flag_count == cells(p)->neighbourBombs){
					revealSurroundings(p, gc->currentPlayer);
					r = mfrm_reveal_surroundings_of_point;
				}
				else{
					deUnpressSet(p, false);
				}
			}
			else{
				deUnpressSet(p, false);
			}
			break;
		 }
		case GUI::ma_right_down:{
			if(flag(p, gc->currentPlayer, gc->realPlayer)){
				gc->redrawMinefieldCell(p);
				r = mfrm_flag_point;
			}
			break;
		}
		case GUI::ma_right_up:{

		}
		case GUI::ma_mouse_move:{
			if(!p->Equals(*previousCell)){

				if(button_state & MK_LBUTTON){
					if(undepress(previousCell))
						gc->redrawMinefieldCell(previousCell);
					if(depress(p))
						gc->redrawMinefieldCell(p);

				}

				if(button_state & MK_MBUTTON){
					deUnpressSet(previousCell, false);
					deUnpressSet(p, true);
				}
			}
			break;
		}
	}
	previousCell->X = p->X;
	previousCell->Y = p->Y;
	return r;
}

void Minefield::deUnpressSet(Point* p, bool dep){
	int left, right, top, bottom, px, py;
	px = p->X;
	py = p->Y;

	left = MAX(p->X-1,0);
	right = MIN(p->X+1,size->X-1);
	top = MAX(p->Y-1,0);
	bottom = MIN(p->Y+1,size->Y-1);

	for(int i=left;i<=right;i++){
		p->X = i;
		for(int j=top;j<=bottom;j++){
			p->Y = j;
			if(dep){
				if(depress(p)){
					gc->redrawMinefieldCell(p);
				}
			}
			else{
				if(undepress(p)){
					gc->redrawMinefieldCell(p);
				}
			}
		}
	}
	p->X = px;
	p->Y = py;
}

void Minefield::revealSurroundings(Point* cell, int* player){
	int x=cell->X;
	int y=cell->Y;
	bool firstRevealer = false;
	if(!revealingCells){
		revealedCells = new SLList();
		revealingCells = true;
		firstRevealer = true;
	}
	long siblingze = sizeof(Point*);
	for(int i=MAX(0,x-1);i<=MIN(size->X-1,x+1);i++){
		cell->X = i;
		for(int j=MAX(0,y-1);j<=MIN(size->Y-1,y+1);j++){
			cell->Y = j;
			if(reveal(cell, player)){
				Point* temp = new Point(cell->X, cell->Y);
				revealedCells->AddANode();
				revealedCells->Tail->Data = (long)temp;
			}
		}
	}
	if(firstRevealer){
		gc->revealCells(revealedCells);
		revealingCells = false;
		
		List* temp = revealedCells->Head;
		revealedCells->CurrentPtr = revealedCells->Head;
		
		while(revealedCells->CurrentPtr != NULL){
			revealedCells->CurrentPtr = revealedCells->CurrentPtr->Next;
			delete (Point*)temp->Data;
			temp=revealedCells->CurrentPtr;
		}
		delete revealedCells;
	}
	cell->X = x;
	cell->Y = y;
}