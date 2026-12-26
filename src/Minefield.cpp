#include "multimine.h"
#include "Minefield.h"



Minefield::Minefield(Point* size, GameController* gc){
	Minefield(size->X, size->Y, gc);
}

Minefield::Minefield(int x, int y, GameController* _gc){
	field = NULL;
	size = new Point(0, 0);
	resize(x, y);
	bombs = 0;
	gc = _gc;

	previousCell = new Point(-3,-3);	/**< The previous cell the mouse was over */
}

Minefield::~Minefield(){
	delete [] field;
	delete size;
}

bool Minefield::resize(Point* size){
	resize(size->X, size->Y);
	return true;
}

bool Minefield::resize(int x, int y){
	if(size->X == x && size->Y == y){
		for(int i=0;i<(x+2)*(y+2);i++){
			field[i].clear();
		}  
	}
	else {
		delete [] field;
		size->X = x;
		size->Y = y;
		field = new Cell[(size->X+2)*(size->Y+2)];
	}

	Score::scoreSheet score;
	int tmp;

	for(int i=-1;i<size->X+1;i++){
		cells(i, -1)->reveal(0, &tmp, false, &score);
		cells(i, size->Y)->reveal(0, &tmp, false, &score);
	}
	for(int j=-1;j<size->Y+1;j++){
		cells(-1, j)->reveal(0, &tmp, false, &score);
		cells(size->X, j)->reveal(0, &tmp, false, &score);
	}

	return true;
}

void Minefield::randomizeBomb(Point* b){
	if(gc->trust == ZERO_TRUST){
		b->X = secretRandom() % (size->X);
		b->Y = secretRandom() % (size->Y);
		return;
	}
	b->X = rand() % (size->X);
	b->Y = rand() % (size->Y);
}

unsigned int Minefield::secretRandom(){
	static HCRYPTPROV provider = NULL;
	if(provider == NULL && !CryptAcquireContext(&provider, NULL, NULL, PROV_RSA_FULL, CRYPT_VERIFYCONTEXT))
		provider = NULL;

	unsigned int number = 0;
	if(provider == NULL || !CryptGenRandom(provider, sizeof(number), (BYTE*)&number))
		secretRandomFailed = true;
	return number;
}

int Minefield::populate(int _srand, int _bombs){
	bombs = _bombs;
	randSeed = _srand;
	srand(randSeed);
	secretRandomFailed = false;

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
	if(secretRandomFailed)
		return NO_SECRET_RANDOM_NUMBERS;

	return ARRAY_POPULATED;
}

bool Minefield::depress(Point* cell){
	return cells(cell)->depress();
}

bool Minefield::undepress(Point* cell){
	return cells(cell)->undepress();
}

bool Minefield::reveal(Point* cell, int player, Score::scoreSheet* score){
	int n=-1;
	bool r = cells(cell)->reveal(player, &n, false, score);
	// score before spreading, so that 3BV pays for this area before any of its numbers do
	if(r){
		Score::getPointsFromRevealing(this, gc->gameType, cell, false, false, score);
	}
	if(n == 0){
		revealSurroundings(cell, player, false, score);
	}
	return r;
}

bool Minefield::isNextToEmptyCell(Point* p)
{
	for(int x=MAX(0,p->X-1);x<=MIN(size->X-1,p->X+1);x++)
	{
		for(int y=MAX(0,p->Y-1);y<=MIN(size->Y-1,p->Y+1);y++)
		{
			if (cells(x,y)->neighbourBombs == 0)
				return true;
		}
	}
	return false;
}

void Minefield::setScoreToUnavailableToNeighbours(int x, int y)
{
	// a list of the empty cells still to do. calling this function again for each of them
	// would run out of stack on a large empty area.
	vector<Point> toDo;
	cells(x, y)->scoreAvailable = false;
	toDo.push_back(Point(x, y));

	while(!toDo.empty())
	{
		Point p = toDo.back();
		toDo.pop_back();
		for(int i=MAX(0,p.X-1);i<=MIN(size->X-1,p.X+1);i++)
		{
			for(int j=MAX(0,p.Y-1);j<=MIN(size->Y-1,p.Y+1);j++)
			{
				if (cells(i,j)->neighbourBombs == 0 && cells(i, j)->scoreAvailable)
				{
					toDo.push_back(Point(i, j));
				}
				cells(i, j)->scoreAvailable = false;
			}
		}
	}
}



bool Minefield::flag(Point* cell, int player, Score::scoreSheet* score){
	bool flagged ;
	bool ret = cells(cell)->flag(player, &flagged);
	if(ret)
		Score::getPointsFromFlaging(this, gc->gameType, cell, flagged, score);
	return ret;
}

bool Minefield::isEndOfGame(){
	bool safeCellsOpen = true;
	bool allClaimed = true; // every cell is open or has a flag, right or wrong
	for(int i=0;i<(size->X+2)*(size->Y+2);i++){
		if(field[i].cState == Cell::revealed)
			continue;
		if(!field[i].isBomb)
			safeCellsOpen = false;
		if(field[i].cState != Cell::flagged)
			allClaimed = false;
	}
	return safeCellsOpen || allClaimed;
}

void Minefield::markWrongFlags(){
	for(int x=0;x<size->X;x++){
		for(int y=0;y<size->Y;y++){
			if(cells(x, y)->cState == Cell::flagged && !cells(x, y)->isBomb){
				cells(x, y)->cState = Cell::wrongFlag;
				gc->redrawMinefieldCell(&Point(x, y));
			}
		}
	}
}

void Minefield::getEndScoreForPlayer(Score::scoreSheet* score){
	for(int i=0;i<(size->X+2)*(size->Y+2);i++){
		if(field[i].cState == Cell::wrongFlag && field[i].player == score->current_player){
			Score::getPointsFromBadFlagging(gc->gameType, score);
		}
	}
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

int Minefield::getRandSeed(){
	return randSeed;
}

Cell* Minefield::cells(Point* position){
	return cells(position->X, position->Y);
}

Cell* Minefield::cells(int i, int j){
	Cell* r = field;
	return &r[(i+1)*(size->Y+2)+(j+1)];
}

void Minefield::removePlayer(int player){
//	if(this != NULL){
		for(int i=0;i<(size->X+2)*(size->Y+2);i++){
			if(field[i].player == player)
				field[i].player = -1;
			if(field[i].confirmedPlayer == player)
				field[i].confirmedPlayer = -1;
		}
//	}
}

Minefield::mfReturnMessage Minefield::mouseEvent(int player, Point* p, GUI::Mouse_Action mouse_action, int button_state, Score::scoreSheet* score){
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
			if(reveal(p, player, score)){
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
			if(canRevealSurroundings(p)){
				revealSurroundings(p, player, true, score);
				r = mfrm_reveal_surroundings_of_point;
			}
			else{
				deUnpressSet(p, false);
			}
			break;
		 }
		case GUI::ma_right_down:{
			if(flag(p, player, score)){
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

bool Minefield::canRevealSurroundings(Point* p){
	if(cells(p)->cState != Cell::revealed || cells(p)->isBomb)
		return false;

	int found = 0;
	for(int i=p->X-1;i<=p->X+1;i++){
		for(int j=p->Y-1;j<=p->Y+1;j++){
			if(cells(i,j)->cState == Cell::flagged ||
				cells(i,j)->cState == Cell::revealed && cells(i,j)->isBomb)
				found++;
		}
	}
	return found == cells(p)->neighbourBombs;
}

Minefield::mfReturnMessage Minefield::askToReveal(Point* p, GUI::Mouse_Action mouse_action){
	mfReturnMessage r = mfrm_nothing;
	if(mouse_action == GUI::ma_left_up){
		if(undepress(p))
			gc->redrawMinefieldCell(p);
		bool myFlag = cells(p)->cState == Cell::flagged && cells(p)->player == 0;
		if(cells(p)->cState != Cell::revealed && !myFlag)
			r = mfrm_reveal_point;
	}
	else {
		deUnpressSet(p, false);
		if(canRevealSurroundings(p))
			r = mfrm_reveal_surroundings_of_point;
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

void Minefield::revealSurroundings(Point* cell, int player, bool chord, Score::scoreSheet* score){
	SLList revealedCells;	// what has to be drawn
	vector<Spreading> spreading;	// the empty cells being worked on, the latest one at the back

	Spreading first = {*cell, 0};
	spreading.push_back(first);

	while(!spreading.empty()){
		Spreading* s = &spreading.back();

		if(s->neighbour == 9){ // all its neighbours are done
			spreading.pop_back();
			continue;
		}

		// down the left column, then the middle one, then the right one
		Point next(s->cell.X-1 + s->neighbour/3, s->cell.Y-1 + s->neighbour%3);
		s->neighbour++;
		if(next.X < 0 || next.Y < 0 || next.X >= size->X || next.Y >= size->Y)
			continue;

		int n=-1;
		bool nextToFirst = spreading.size() == 1;
		bool flagged = cells(&next)->cState == Cell::flagged;
		if(cells(&next)->reveal(player, &n, chord && nextToFirst, score)){
			revealedCells.AddANode();
			revealedCells.Tail->Data = (long)new Point(next);

			// only the neighbours of the first cell can score, and flagged cells
			Score::getPointsFromRevealing(this, gc->gameType, &next, !flagged, nextToFirst, score);

			if(n == 0){
				Spreading more = {next, 0};
				spreading.push_back(more);
			}
		}
	}

	gc->revealCells(&revealedCells);

	for(List* temp = revealedCells.Head->Next; temp != NULL; temp = temp->Next)
		delete (Point*)temp->Data;
}

int Minefield::getHash(bool withMines){
	// every cell changes the hash, and its position matters (this is the FNV-1a hash)
	unsigned int h = 2166136261u;
	h = (h ^ size->X) * 16777619u;
	h = (h ^ size->Y) * 16777619u;
	for(int i=0;i<size->X;i++){
		for(int j=0;j<size->Y;j++){
			h = (h ^ (withMines && cells(i,j)->isBomb ? 1 : 0)) * 16777619u;
		}
	}
	return (int)h;
}
