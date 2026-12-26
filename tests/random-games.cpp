#include "random-games.h"
#include "programs.h"
#include "checks.h"
#include "rules.h"

string savedGamesFile;
int randomGames = 6000;
unsigned int randomSeed = 1;

/** One line of games.txt. README.md says what each word means. */
struct SavedGame {
	int id;
	GameSettings settings;
	vector<char> board;
	vector<Event> events;
	vector<int> scores;	// player 1 is at 0
	string cells;
	vector<int> winners;
};

// ---- making games up ----

static GameSettings makeSettings(Random& random, bool forTheScreen){
	GameSettings s;
	s.mode = random.below(3);
	int size = random.below(100);
	if(forTheScreen){
		s.width = 4 + random.below(9);
		s.height = 4 + random.below(9);
		s.mines = random.below(s.width * s.height / 4);
	}
	else if(size == 0){
		s.width = 30, s.height = 16, s.mines = 99;
	}
	else if(size == 1){
		s.width = s.height = 16, s.mines = 40;
	}
	else if(size < 5){
		s.width = s.height = 9, s.mines = 10;
	}
	else {
		s.width = 1 + random.below(9);
		s.height = 1 + random.below(9);
		s.mines = s.width * s.height * random.below(random.chance(10) ? 65 : 30) / 100;
	}
	s.flagPoints = 0;
	s.minePenalty = 20;
	s.wrongFlagPenalty = 30;
	s.endPenalty = 40;
	s.multiplier = "1";
	if(random.chance(50)){
		static const char* multipliers[] = {"1", "2", "1.5", "0.5", "3", "1.9", "10", "0", "-1", "999"};
		s.flagPoints = random.below(10);
		s.minePenalty = random.below(100);
		s.wrongFlagPenalty = random.below(100);
		s.endPenalty = random.below(1000);
		s.multiplier = multipliers[random.below(10)];
	}
	s.players = 1 + random.below(4);
	s.seed = ((unsigned int)random.below(32768) << 16) + (unsigned int)random.below(65536);
	return s;
}

enum Wanted { anything, closedSafe, closedMine, closedCell, flaggedCell, readyForChord, openNumber };

/** Looks for a cell of some kind, starting at a random place */
static bool findCell(Random& random, const Rules& rules, Wanted wanted, int player, int* foundX, int* foundY){
	int cells = rules.width * rules.height;
	int first = random.below(cells);
	for(int i = 0; i < cells; i++){
		int c = (first + i) % cells;
		int x = c % rules.width, y = c / rules.width;
		int state = rules.state(x, y);
		bool canOpen = state == Rules::closed || (state == Rules::flagged && rules.owner(x, y) != player);
		bool found = false;
		switch(wanted){
		case anything: found = true; break;
		case closedSafe: found = canOpen && !rules.isMine(x, y); break;
		case closedMine: found = canOpen && rules.isMine(x, y); break;
		case closedCell: found = state == Rules::closed; break;
		case flaggedCell: found = state == Rules::flagged; break;
		case readyForChord: found = rules.canChord(x, y) && rules.number(x, y) > 0; break;
		case openNumber: found = state == Rules::open && !rules.isMine(x, y); break;
		}
		if(found){
			*foundX = x;
			*foundY = y;
			return true;
		}
	}
	return false;
}

/** What somebody does next. Mostly sensible, so that games get finished, but with every kind of
*	mistake too.
*	@param left how many more events there may be before the host stops the game
*/
static Event nextEvent(Random& random, const Rules& rules, int left){
	Event e = {0, 's', 0, 0};
	vector<int> here;
	for(size_t p = 1; p < rules.playing.size(); p++){
		if(rules.playing[p])
			here.push_back((int)p);
	}
	if(left <= 0 || here.empty())
		return e;
	e.player = here[random.below((int)here.size())];
	int what = random.below(200);
	if(what == 0){
		e.kind = 'l';
		return e;
	}
	Wanted wanted;
	if(what < 110)
		e.kind = 'o', wanted = closedSafe;
	else if(what < 130)
		e.kind = 'f', wanted = closedMine;
	else if(what < 142)
		e.kind = 'f', wanted = closedCell;
	else if(what < 152)
		e.kind = 'f', wanted = flaggedCell;
	else if(what < 180)
		e.kind = 'c', wanted = readyForChord;
	else if(what < 184)
		e.kind = 'c', wanted = openNumber;
	else if(what < 193)
		e.kind = 'o', wanted = closedMine;
	else
		e.kind = "ofc"[random.below(3)], wanted = anything;
	if(!findCell(random, rules, wanted, e.player, &e.x, &e.y)){
		// a safe cell under this player's own flag may be all that is left
		e.kind = random.chance(50) ? 'f' : 'o';
		findCell(random, rules, anything, e.player, &e.x, &e.y);
	}
	return e;
}

/** How long a game may take. Every fourth is stopped early. */
static int patience(Random& random, const GameSettings& s){
	int cells = s.width * s.height;
	return random.chance(25) ? 1 + random.below(cells) : cells * 6 + 10;
}

static SavedGame makeGame(Random& random, int id){
	SavedGame g;
	g.id = id;
	do
		g.settings = makeSettings(random, false);
	while(!Rules::makeBoard(g.settings, &g.board));
	Rules rules;
	rules.start(g.settings, g.board);
	int left = patience(random, g.settings);
	while(!rules.over){
		Event e = nextEvent(random, rules, left--);
		rules.play(e);
		g.events.push_back(e);
	}
	g.scores.assign(rules.score.begin() + 1, rules.score.end());
	g.cells = rules.cellsText();
	g.winners = rules.winners();
	return g;
}

// ---- games.txt ----

static const char digits36[] = "0123456789abcdefghijklmnopqrstuvwxyz";

static string numbersText(const vector<int>& numbers){
	if(numbers.empty())
		return "-";
	stringstream text;
	for(size_t i = 0; i < numbers.size(); i++)
		text << (i ? "," : "") << numbers[i];
	return text.str();
}

static string gameText(const SavedGame& g){
	stringstream line;
	const GameSettings& s = g.settings;
	line << g.id << ' ' << s.mode << ' ' << s.width << ' ' << s.height << ' ' << s.mines << ' ' << s.seed << ' '
		<< s.flagPoints << ' ' << s.minePenalty << ' ' << s.wrongFlagPenalty << ' ' << s.endPenalty << ' '
		<< s.multiplier << ' ' << s.players << ' ';
	for(size_t c = 0; c < g.board.size(); c++)
		line << (g.board[c] ? '*' : '.');
	line << ' ';
	for(size_t e = 0; e < g.events.size(); e++)
		line << g.events[e].player << g.events[e].kind << digits36[g.events[e].x] << digits36[g.events[e].y];
	line << ' ' << numbersText(g.scores) << ' ' << g.cells << ' ' << numbersText(g.winners);
	return line.str();
}

static vector<int> readNumbers(const string& text){
	vector<int> numbers;
	if(text == "-")
		return numbers;
	stringstream all(text);
	string one;
	while(getline(all, one, ','))
		numbers.push_back(atoi(one.c_str()));
	return numbers;
}

static bool readGame(const string& text, SavedGame* g){
	stringstream line(text);
	GameSettings& s = g->settings;
	string board, events, scores, winners;
	line >> g->id >> s.mode >> s.width >> s.height >> s.mines >> s.seed
		>> s.flagPoints >> s.minePenalty >> s.wrongFlagPenalty >> s.endPenalty
		>> s.multiplier >> s.players >> board >> events >> scores >> g->cells >> winners;
	if(line.fail() || (int)board.size() != s.width * s.height || events.size() % 4 != 0)
		return false;
	g->board.clear();
	for(size_t c = 0; c < board.size(); c++)
		g->board.push_back(board[c] == '*');
	g->events.clear();
	for(size_t e = 0; e < events.size(); e += 4){
		Event one = {events[e] - '0', events[e+1], (int)(strchr(digits36, events[e+2]) - digits36), (int)(strchr(digits36, events[e+3]) - digits36)};
		g->events.push_back(one);
	}
	g->scores = readNumbers(scores);
	g->winners = readNumbers(winners);
	return true;
}

bool writeGames(const char* name, int games, unsigned int seed){
	FILE* file = fopen(name, "wb");
	if(file == NULL)
		return false;
	Random random(seed);
	for(int id = 1; id <= games; id++)
		fprintf(file, "%s\n", gameText(makeGame(random, id)).c_str());
	return fclose(file) == 0;
}

// ---- playing with bots ----

static void setSettings(Program* p, const GameSettings& s){
	p->board(s.width, s.height, s.mines, s.seed);
	p->set(IDC_EDIT_SCORE_FLAGGED_CELL, s.flagPoints);
	p->set(IDC_EDIT_SCORE_REVEAL_MINE, s.minePenalty);
	p->set(IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, s.wrongFlagPenalty);
	p->set(IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, s.endPenalty);
	p->set(IDC_EDIT_SCORE_MULTIPLIER, s.multiplier.c_str());
	SendDlgItemMessage(p->hWndServer, IDC_COMBO_GAME_TYPE, CB_SETCURSEL, s.mode, 0);
}

/** The server's own board, as text */
static string serverCells(Program* p){
	string text;
	Minefield* mf = p->gcs->mf;
	for(int y = 0; y < mf->getSizeY(); y++){
		for(int x = 0; x < mf->getSizeX(); x++){
			Cell* c = mf->cells(x, y);
			int state = c->cState == Cell::flagged ? Rules::flagged : c->cState == Cell::revealed ? Rules::open
				: c->cState == Cell::wrongFlag ? Rules::wrongFlag : Rules::closed;
			text += Rules::cellText(state, c->player < 0 ? 0 : c->player);
		}
	}
	return text;
}

static vector<char> serverBoard(Program* p){
	vector<char> board;
	Minefield* mf = p->gcs->mf;
	for(int y = 0; y < mf->getSizeY(); y++){
		for(int x = 0; x < mf->getSizeX(); x++)
			board.push_back(mf->cells(x, y)->isBomb);
	}
	return board;
}

/** Presses buttons on the server without looking for new windows, which is much faster */
static void serverCommand(Program* p, UINT message, WPARAM wParam){
	switchTo(p);
	SendMessage(p->hWndServer, message, wParam, 0);
	settleNetwork();
}

/** The right number of players, as player 1 to n */
static void seatPlayers(vector<Bot*>& players, int wanted){
	while((int)players.size() > wanted){
		delete players.back();
		players.pop_back();
	}
	settleNetwork();
	for(int p = 0; p < wanted; p++){
		if(p == (int)players.size())
			players.push_back(NULL);
		else if(players[p]->s == INVALID_SOCKET){
			delete players[p];
			players[p] = NULL;
		}
		if(players[p] == NULL)
			players[p] = joinBot();
		CHECK_EQUAL(p + 1, players[p]->number); // NET-3: the lowest free number
	}
}

/** Plays one game on the real server.
*	@param saved if not NULL, play these events, and check that the game ends as the file says.
*	Otherwise make events up.
*/
static void playWithBots(Program* server, vector<Bot*>& players, SavedGame* saved, Random& random, int id){
	int failuresBefore = failuresInThisTest();
	SavedGame g;
	if(saved != NULL)
		g = *saved;
	else {
		do
			g.settings = makeSettings(random, false);
		while(!Rules::makeBoard(g.settings, &g.board));
		g.id = id;
	}
	seatPlayers(players, g.settings.players);
	int trust = saved != NULL || random.chance(50) ? FULL_TRUST : ZERO_TRUST;
	SendDlgItemMessage(server->hWndServer, IDC_COMBO_TRUST, CB_SETCURSEL, trust, 0);
	setSettings(server, g.settings);
	serverCommand(server, WM_COMMAND, IDB_START_STOP_GAME);
	if(!server->gcs->starting){
		// BOARD-3: only a zero trust board can still be too full, because it has other mines
		CHECK(trust == ZERO_TRUST && fakeWindows.saw("fewer mines"));
		fakeWindows.messageBoxes.clear();
		return;
	}
	serverCommand(server, WM_TIMER, ID_GAME_START_TIMER);
	if(trust == ZERO_TRUST)
		g.board = serverBoard(server); // the mines were not made from the seed
	else
		CHECK(g.board == serverBoard(server));

	Rules rules;
	rules.start(g.settings, g.board);
	int left = saved != NULL ? 0 : patience(random, g.settings);
	size_t n;
	for(n = 0; !rules.over; n++){
		if(saved == NULL)
			g.events.push_back(nextEvent(random, rules, left--));
		else if(n == g.events.size())
			break;
		const Event& e = g.events[n];
		rules.play(e);
		Bot* b = e.player > 0 ? players[e.player-1] : NULL;
		switch(e.kind){
		case 'o': b->open(e.x, e.y); break;
		case 'f': b->flag(e.x, e.y); break;
		case 'c': b->chord(e.x, e.y); break;
		case 'l': b->hangUp(); break;
		case 's': serverCommand(server, WM_COMMAND, IDB_START_STOP_GAME); break;
		}
		settleNetwork();

		string cells = rules.cellsText();
		CHECK_EQUAL(cells, serverCells(server));
		CHECK_EQUAL(rules.over, server->gcs->endGame);
		for(int p = 1; p <= g.settings.players; p++){
			CHECK_EQUAL(rules.score[p], server->gcs->players[p].score);
			Bot* seer = players[p-1];
			if(seer->s == INVALID_SOCKET)
				continue; // has left
			CHECK_EQUAL(cells, seer->cells());
			CHECK_EQUAL(seer->serial, seer->answered);
			CHECK_EQUAL(rules.over, !seer->gameOn);
			for(int other = 1; other <= g.settings.players; other++)
				CHECK_EQUAL(rules.score[other], seer->scores[other]);
			for(size_t c = 0; c < g.board.size(); c++){
				const Bot::SeenCell& seen = seer->seen[c];
				if(seen.state == Rules::open)
					CHECK(seen.mine == (g.board[c] != 0) && (seen.mine || seen.number == rules.number((int)c % rules.width, (int)c / rules.width)));
			}
			if(rules.over)
				CHECK(rules.winners() == seer->winners);
		}
		if(failuresInThisTest() > failuresBefore)
			break;
	}
	if(saved != NULL){
		CHECK_EQUAL(g.events.size(), n);
		CHECK(rules.over);
		for(size_t p = 0; p < g.scores.size(); p++)
			CHECK_EQUAL(g.scores[p], server->gcs->players[p+1].score);
		CHECK_EQUAL(g.settings.players, (int)g.scores.size());
		CHECK_EQUAL(g.cells, serverCells(server));
		CHECK_EQUAL(numbersText(g.winners), numbersText(rules.winners()));
	}
	if(failuresInThisTest() > failuresBefore){
		stringstream where;
		where << "  This was in game " << g.id << ", at event " << n + 1 << (trust == ZERO_TRUST ? " (zero trust)" : "") << ": ";
		printf("%s%s\n", where.str().c_str(), gameText(g).c_str());
	}
	if(!server->gcs->endGame)
		serverCommand(server, WM_COMMAND, IDB_START_STOP_GAME);
}

void playSavedGames(){
	FILE* file = fopen(savedGamesFile.c_str(), "r");
	CHECK(file != NULL); // games.txt should be in the tests folder
	if(file == NULL)
		return;
	static char line[20000];
	vector<Bot*> players;
	Program* server = startServerAlone(4);
	Random random(1);
	int games = 0;
	long points = 0;
	while(fgets(line, sizeof(line), file) != NULL){
		SavedGame g;
		bool good = readGame(line, &g);
		CHECK(good);
		if(!good || failuresInThisTest() > 10)
			break;
		playWithBots(server, players, &g, random, g.id);
		games++;
		for(size_t p = 0; p < g.scores.size(); p++)
			points += g.scores[p];
	}
	fclose(file);
	CHECK(games > 0);
	printf("        %d games, %ld points in all\n", games, points);
}

void playRandomGames(){
	printf("        starting number %u\n", randomSeed);
	vector<Bot*> players;
	Program* server = startServerAlone(4);
	Random random(randomSeed);
	for(int g = 1; g <= randomGames && failuresInThisTest() <= 10; g++)
		playWithBots(server, players, NULL, random, g);
	printf("        %d games\n", randomGames);
}

// ---- playing on the screen ----

/** Does an event with the mouse */
static void doOnScreen(Program* p, const Event& e, bool useMiddleButton){
	switch(e.kind){
	case 'o':
		p->mouseOnCell(WM_LBUTTONDOWN, e.x, e.y);
		p->mouseOnCell(WM_LBUTTONUP, e.x, e.y);
		break;
	case 'f':
		p->mouseOnCell(WM_RBUTTONDOWN, e.x, e.y);
		p->mouseOnCell(WM_RBUTTONUP, e.x, e.y);
		break;
	case 'c':
		p->mouseOnCell(useMiddleButton ? WM_MBUTTONDOWN : WM_LBUTTONDOWN, e.x, e.y);
		if(!useMiddleButton){
			p->mouseOnCell(WM_RBUTTONDOWN, e.x, e.y);
			p->mouseOnCell(WM_LBUTTONUP, e.x, e.y);
		}
		p->mouseOnCell(useMiddleButton ? WM_MBUTTONUP : WM_RBUTTONUP, e.x, e.y);
		break;
	}
}

static int flagsIn(const string& cells, int player){
	int flags = 0;
	for(size_t c = 0; c < cells.size(); c++){
		if(cells[c] == 'A' + player || cells[c] == 'a' + player)
			flags++;
	}
	return flags;
}

static int kept(int number, int limit){ // UI-4: higher digits are cut off
	return number < 0 ? -(-number % (limit / 10)) : number % limit;
}

/** Compares a player's screen with the server */
static void checkScreen(Program* p, Program* host, int cellsLeft){
	string cells = serverCells(host);
	CHECK_EQUAL(cells, p->cells());
	int me = p->number();
	CHECK_EQUAL(flagsIn(cells, me), p->shown(p->gui->bgui));
	CHECK_EQUAL(cellsLeft, p->shown(p->gui->lgui));
	CHECK_EQUAL(kept(host->gcs->players[me].score, 10000), p->scoreShown(0));
	for(int other = 1; other <= host->gcs->maxPlayers; other++){
		if(other != me && host->gcs->players[other].playerNo == other)
			CHECK_EQUAL(kept(host->gcs->players[other].score, 10000), p->scoreShown(other));
	}
}

/** Real programs and the mouse. In every other game the players don't wait for each other, and the
*	messages take a different time each, so that clicks cross on the way.
*/
void playRandomGamesOnScreen(){
	int games = randomGames / 100 + 1;
	Random random(randomSeed + 1);
	vector<Program*> players;
	players.push_back(startProgram());
	Program* host = players[0];
	host->host();
	for(int p = 1; p < 3; p++){
		players.push_back(startProgram());
		players[p]->join("localhost");
	}
	for(int id = 1; id <= games && failuresInThisTest() <= 10; id++){
		int failuresBefore = failuresInThisTest();
		GameSettings s;
		vector<char> board;
		do
			s = makeSettings(random, true);
		while(!Rules::makeBoard(s, &board));
		s.players = (int)players.size();
		int trust = random.below(2);
		bool wait = id % 2 == 1;
		host->choose(IDC_COMBO_TRUST, trust);
		setSettings(host, s);
		host->startGame();
		if(!host->gcs->starting)
			continue; // no room for the mines
		host->countdownIsOver();
		fakeNetwork.anyOrder = !wait;
		fakeNetwork.orderSeed = (unsigned int)random.below(1000000);

		board = serverBoard(host);
		Rules rules;
		rules.start(s, board);
		int left = patience(random, s);
		while(!host->gcs->endGame){
			Event e;
			do
				e = nextEvent(random, rules, left--);
			while(e.kind == 'l');
			if(!wait && e.kind == 'o' && random.chance(30)) // everyone wants the same cell
				doOnScreen(players[random.below(s.players)], e, false);
			if(e.kind == 's')
				host->stopGame();
			else
				doOnScreen(players[e.player-1], e, random.chance(50));
			if(wait){
				rules.play(e);
				settle();
				CHECK_EQUAL(rules.cellsText(), serverCells(host));
				for(int p = 1; p <= s.players; p++)
					CHECK_EQUAL(rules.score[p], host->gcs->players[p].score);
			}
			else {
				rules.play(e); // only to make up the next click. the server decides in the end
				for(int some = random.below(20); some > 0; some--)
					fakeNetwork.deliverOne();
				switchTo(currentProgram);
				if(rules.over && !host->gcs->endGame){
					settle();
					if(!host->gcs->endGame)
						host->stopGame();
				}
			}
			if(wait && random.chance(10)){
				for(size_t p = 0; p < players.size(); p++)
					checkScreen(players[p], host, rules.cellsLeft());
			}
			if(failuresInThisTest() > failuresBefore)
				break;
		}
		settle();
		fakeNetwork.anyOrder = false;
		int cellsLeft = 0;
		string cells = serverCells(host);
		for(size_t c = 0; c < cells.size(); c++){
			if(!board[c] && !('0' <= cells[c] && cells[c] <= '9'))
				cellsLeft++;
		}
		for(size_t p = 0; p < players.size(); p++){
			checkScreen(players[p], host, cellsLeft);
			CHECK_EQUAL((int)Smilie::Shades, players[p]->smiley()); // NEW-10
		}
		if(failuresInThisTest() > failuresBefore){
			printf("  This was in game %d on the screen, %s, %s\n", id, trust == ZERO_TRUST ? "zero trust" : "full trust",
				wait ? "one click at a time" : "with clicks crossing");
			if(!host->gcs->endGame)
				host->stopGame();
		}
	}
	printf("        %d games\n", games);
}
