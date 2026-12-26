#include "rules.h"
#include <stdlib.h>

using namespace std;

Random::Random(unsigned int seed){
	state = seed * 2654435769u + 1;
	if(state == 0)
		state = 1;
	for(int i = 0; i < 10; i++)
		below(2);
}

int Random::below(int limit){
	state ^= state << 13;
	state ^= state >> 17;
	state ^= state << 5;
	return (int)((state >> 1) % (unsigned int)limit);
}

bool Random::chance(int percent){
	return below(100) < percent;
}

// ---- the board ----

// Microsoft's rand(), which the game uses to make boards
static int nextRand(unsigned int* state){
	*state = *state * 214013u + 2531011u;
	return (*state >> 16) & 0x7fff;
}

bool Rules::makeBoard(const GameSettings& s, vector<char>* board){ // BOARD-3
	board->assign(s.width * s.height, 0);
	unsigned int state = s.seed;
	for(int m = 0; m < s.mines; m++){
		int taken = 0;
		while(true){
			int x = nextRand(&state) % s.width;
			int y = nextRand(&state) % s.height;
			char& spot = (*board)[y * s.width + x];
			if(!spot){
				spot = 1;
				break;
			}
			if(++taken == 11)
				return false;
		}
	}
	return true;
}

void Rules::start(const GameSettings& s, const vector<char>& board){
	settings = s;
	width = s.width;
	height = s.height;
	mines = s.mines;
	mine = board;
	over = false;
	int cells = width * height;
	numbers.assign(cells, 0);
	states.assign(cells, closed);
	owners.assign(cells, 0);
	score.assign(s.players + 1, 0); // NET-5
	playing.assign(s.players + 1, 1);
	playing[0] = 0;
	freeMines.assign(s.players + 1, 5); // BOARD-4

	int x, y, dx, dy;
	for(y = 0; y < height; y++){
		for(x = 0; x < width; x++){
			for(dy = -1; dy <= 1; dy++){
				for(dx = -1; dx <= 1; dx++){
					if((dx || dy) && inside(x+dx, y+dy) && isMine(x+dx, y+dy))
						numbers[y*width+x]++; // BOARD-5
				}
			}
		}
	}

	// number the empty areas. cells that touch at a corner are in the same area.
	area.assign(cells, -1);
	areaPaid.clear();
	for(int first = 0; first < cells; first++){
		if(area[first] != -1 || mine[first] || numbers[first] != 0)
			continue;
		int id = (int)areaPaid.size();
		areaPaid.push_back(0);
		area[first] = id;
		vector<int> toDo(1, first);
		while(!toDo.empty()){
			int c = toDo.back();
			toDo.pop_back();
			for(dy = -1; dy <= 1; dy++){
				for(dx = -1; dx <= 1; dx++){
					x = c % width + dx;
					y = c / width + dy;
					if(!inside(x, y))
						continue;
					int n = y*width + x;
					if(area[n] == -1 && !mine[n] && numbers[n] == 0){
						area[n] = id;
						toDo.push_back(n);
					}
				}
			}
		}
	}
}

int Rules::threeBV() const {
	int clicks = (int)areaPaid.size();
	for(int c = 0; c < width*height; c++){
		if(mine[c] || numbers[c] == 0)
			continue;
		bool besideEmpty = false;
		for(int dy = -1; dy <= 1; dy++){
			for(int dx = -1; dx <= 1; dx++){
				int x = c % width + dx, y = c / width + dy;
				if(inside(x, y) && area[y*width+x] != -1)
					besideEmpty = true;
			}
		}
		if(!besideEmpty)
			clicks++;
	}
	return clicks;
}

// ---- playing ----

bool Rules::canChord(int x, int y) const { // CLICK-7
	if(state(x, y) != open || isMine(x, y))
		return false;
	int found = 0;
	for(int dy = -1; dy <= 1; dy++){
		for(int dx = -1; dx <= 1; dx++){
			if(!inside(x+dx, y+dy))
				continue;
			if(state(x+dx, y+dy) == flagged || (state(x+dx, y+dy) == open && isMine(x+dx, y+dy)))
				found++;
		}
	}
	return found == number(x, y);
}

/** @param paid a cell of a spread that is not next to the click pays nothing (SCORE-4) */
void Rules::openCell(int player, int x, int y, bool paid){
	int c = y*width + x;
	if(states[c] == flagged && !mine[c] && owners[c] != 0)
		fines[owners[c]]++;
	states[c] = open;
	owners[c] = player;

	if(mine[c]){
		points -= settings.mode == GameSettings::deathMatch ? 20 : settings.minePenalty;
		return;
	}
	double multiplier = atof(settings.multiplier.c_str());
	switch(settings.mode){
	case GameSettings::deathMatch:
		if(paid)
			points += numbers[c];
		break;
	case GameSettings::tournament:
		if(paid)
			points = (int)(points + numbers[c] * multiplier); // SCORE-5
		break;
	case GameSettings::threeBV: // SCORE-6
		if(numbers[c] == 0){
			if(!areaPaid[area[c]])
				points += (int)multiplier;
			areaPaid[area[c]] = 1;
		}
		else {
			bool besideEmpty = false;
			for(int dy = -1; dy <= 1; dy++){
				for(int dx = -1; dx <= 1; dx++){
					if(inside(x+dx, y+dy) && area[(y+dy)*width + x+dx] != -1)
						besideEmpty = true;
				}
			}
			if(!besideEmpty)
				points += (int)multiplier;
		}
		break;
	}
}

/** Opens what is around a cell: down the left column first, then the middle, then the right (CLICK-17).
*	An empty cell is finished before the next one.
*	@param nextToClick these are the 8 cells beside the click, which can pay
*	@param overFlags a spread opens other players' flags (NEW-1). A chord doesn't (CLICK-8).
*/
void Rules::openAround(int player, int x, int y, bool nextToClick, bool overFlags){
	for(int dx = -1; dx <= 1; dx++){
		for(int dy = -1; dy <= 1; dy++){
			int nx = x+dx, ny = y+dy;
			if(!inside(nx, ny))
				continue;
			bool othersFlag = state(nx, ny) == flagged && owner(nx, ny) != player;
			if(state(nx, ny) == closed || (othersFlag && overFlags)){
				openCell(player, nx, ny, nextToClick || othersFlag);
				if(!isMine(nx, ny) && number(nx, ny) == 0)
					openAround(player, nx, ny, false, true);
			}
		}
	}
}

void Rules::play(const Event& e){
	if(over)
		return;
	if(e.kind == 's'){
		end();
		return;
	}
	if(!playing[e.player])
		return;
	if(e.kind == 'l'){ // NET-6
		playing[e.player] = 0;
		for(int c = 0; c < width*height; c++){
			if(owners[c] == e.player)
				owners[c] = 0;
		}
		return; // END-7: leaving never ends a game
	}
	if(!inside(e.x, e.y))
		return;

	points = 0;
	fines.assign(settings.players + 1, 0);
	int c = e.y*width + e.x;
	if(e.kind == 'f'){
		int flagPoints = settings.mode == GameSettings::deathMatch ? 5 : settings.flagPoints;
		if(states[c] == closed){
			states[c] = flagged;
			owners[c] = e.player;
			points = flagPoints;
		}
		else if(states[c] == flagged && owners[c] == e.player){ // CLICK-6
			states[c] = closed;
			owners[c] = 0;
			points = -flagPoints;
		}
	}
	else {
		vector<int> before = states;
		if(e.kind == 'o'){
			if(states[c] == closed || (states[c] == flagged && owners[c] != e.player)){ // CLICK-4, CLICK-5
				openCell(e.player, e.x, e.y, true);
				if(!mine[c] && numbers[c] == 0)
					openAround(e.player, e.x, e.y, true, true);
			}
		}
		else if(canChord(e.x, e.y)){
			openAround(e.player, e.x, e.y, true, false);
		}
		if(before != states && freeMines[e.player] > 0){ // NEW-7
			if(e.kind == 'o' && mine[c]){
				freeMines[e.player]--;
				points = 0;
			}
			else {
				freeMines[e.player] = 0;
			}
		}
	}

	score[e.player] += points;
	int wrongFlagPenalty = settings.mode == GameSettings::deathMatch ? 30 : settings.wrongFlagPenalty;
	for(size_t p = 1; p < fines.size(); p++)
		score[p] -= fines[p] * wrongFlagPenalty;

	if(cellsLeft() == 0 || allClaimed()) // END-1, END-2
		end();
}

void Rules::end(){
	over = true;
	int endPenalty = settings.mode == GameSettings::deathMatch ? 40 : settings.endPenalty;
	for(int c = 0; c < width*height; c++){
		if(states[c] == flagged && !mine[c]){
			states[c] = wrongFlag; // NEW-4
			if(owners[c] != 0)
				score[owners[c]] -= endPenalty;
		}
	}
}

// ---- looking ----

int Rules::cellsLeft() const { // NEW-9
	int left = 0;
	for(int c = 0; c < width*height; c++){
		if(!mine[c] && states[c] != open)
			left++;
	}
	return left;
}

bool Rules::allClaimed() const { // END-2
	for(int c = 0; c < width*height; c++){
		if(states[c] == closed)
			return false;
	}
	return true;
}

int Rules::flagsOf(int player) const { // UI-2
	int flags = 0;
	for(int c = 0; c < width*height; c++){
		if((states[c] == flagged || states[c] == wrongFlag) && owners[c] == player)
			flags++;
	}
	return flags;
}

vector<int> Rules::winners() const { // NEW-3
	vector<int> best;
	for(size_t p = 1; p < score.size(); p++){
		if(!playing[p])
			continue;
		if(!best.empty() && score[p] > score[best[0]])
			best.clear();
		if(best.empty() || score[p] == score[best[0]])
			best.push_back((int)p);
	}
	return best;
}

char Rules::cellText(int state, int owner){
	switch(state){
	case flagged: return (char)('A' + owner);
	case open: return (char)('0' + owner);
	case wrongFlag: return (char)('a' + owner);
	}
	return '.';
}

string Rules::cellsText() const {
	string text;
	for(int c = 0; c < width*height; c++)
		text += cellText(states[c], owners[c]);
	return text;
}
