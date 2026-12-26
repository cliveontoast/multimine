/** Rulebook section 7: the practice board and the display */
#include "programs.h"
#include "checks.h"
#include "rules.h"

static string readFile(const char* name){
	string text;
	FILE* file = fopen(name, "r");
	if(file == NULL)
		return "no file";
	int c;
	while((c = fgetc(file)) != EOF)
		text += (char)c;
	fclose(file);
	return text;
}

static void writeFile(const char* name, const char* text){
	FILE* file = fopen(name, "w");
	fputs(text, file);
	fclose(file);
}

static int mainWindowCommand(Program* p, int command){
	switchTo(p);
	SendMessage(p->hWndMain, WM_COMMAND, command, 0);
	settle();
	return (int)fakeWindows.dialogs.size();
}

TEST("UI-1", "A practice board of 10x10 with 20 mines, without score, timer or end"){
	Program* p = startProgram();
	Minefield* mf = p->gcc->mf;
	CHECK_EQUAL(10, mf->getSizeX());
	CHECK_EQUAL(10, mf->getSizeY());
	int mines = 0, i;
	for(i = 0; i < 100; i++)
		mines += mf->cells(i % 10, i / 10)->isBomb;
	CHECK_EQUAL(20, mines);
	for(i = 0; i < 100; i++)
		p->leftClick(i % 10, i / 10);
	CHECK_EQUAL(string(100, '0'), p->cells());
	CHECK_EQUAL(0, p->scoreShown(0));
	CHECK_EQUAL(0, p->shown(p->gui->tgui));
	CHECK_EQUAL(0, p->shown(p->gui->bgui));
	CHECK_EQUAL((int)Smilie::Smile, p->smiley());
	CHECK(fakeWindows.timers.empty());

	p->host();
	p->begin();
	CHECK(!p->gcc->practice);
	p->leave();
	CHECK(p->gcc->practice); // it comes back
	CHECK_EQUAL(string(100, '.'), p->cells());
	p->leftClick(5, 5); // BUG-15
	CHECK(p->cells() != string(100, '.'));
}

TEST("UI-2", "The flag counter goes up with your own flags"){
	Program* host = startProgram();
	host->host();
	Bot* bot = joinBot();
	deal(host, "*..*..*");
	host->rightClick(0, 0);
	host->rightClick(1, 0);
	bot->flag(3, 0);
	settle();
	CHECK_EQUAL(2, host->shown(host->gui->bgui));
	bot->open(1, 0); // BUG-25: the bot opens one of them
	settle();
	CHECK_EQUAL(1, host->shown(host->gui->bgui));
	host->rightClick(0, 0);
	CHECK_EQUAL(0, host->shown(host->gui->bgui));
}

TEST("UI-3", "The timer counts seconds from the start of play"){
	Program* host = startProgram();
	host->host();
	host->startGame();
	host->aSecondPasses(); // not yet
	host->countdownIsOver();
	CHECK_EQUAL(0, host->shown(host->gui->tgui));
	CHECK_EQUAL(1000u, fakeWindows.timer(host->hWndMain, ID_GAME_SECONDS_SINCE_START)->milliseconds);
	for(int i = 0; i < 12; i++)
		host->aSecondPasses();
	CHECK_EQUAL(12, host->shown(host->gui->tgui));
	host->stopGame();
	host->aSecondPasses();
	CHECK_EQUAL(12, host->shown(host->gui->tgui));
	host->begin(); // BUG-7
	CHECK_EQUAL(0, host->shown(host->gui->tgui));
}

TEST("UI-4", "Scores have 4 digits and the counters 3. Higher digits are cut off"){
	Program* host = startProgram();
	host->host();
	deal(host, "*..*..*");
	static const int scores[][2] = {{0, 0}, {-7, -7}, {1234, 1234}, {54321, 4321}, {-999, -999}, {-1234, -234}};
	for(int i = 0; i < 6; i++){
		host->gcc->updatePlayerScore(1, scores[i][0]);
		CHECK_EQUAL(scores[i][1], host->scoreShown(0));
	}
	host->gcc->ddgt->setInt(1998);
	host->aSecondPasses();
	CHECK_EQUAL(999, host->shown(host->gui->tgui));
}

TEST("UI-5", "Open cells have a tint of the player's colour, and flags have the colour itself"){
	Program* host = startProgram();
	host->gcc->changeMyColour(RGB(255, 0, 0));
	host->host();
	Program* joiner = startProgram();
	joiner->gcc->changeMyColour(RGB(0, 0, 255));
	joiner->join("localhost");
	deal(host, "*..*..*");
	host->leftClick(1, 0);
	joiner->leftClick(2, 0);
	host->rightClick(3, 0);
	joiner->rightClick(4, 0);
	joiner->leftClick(6, 0);
	COLORREF grey = host->gui->cBg->ToCOLORREF();
	int r = GetRValue(grey), g = GetGValue(grey), b = GetBValue(grey);
	COLORREF reddish = RGB(r + (255-r)/6, g - g/6, b - b/6), bluish = RGB(r - r/6, g - g/6, b + (255-b)/6);
	Program* both[2] = {host, joiner};
	for(int i = 0; i < 2; i++){
		CHECK(both[i]->cellLooksLike(1, 0, IDB_CELL_ONE, reddish, 0));
		CHECK(both[i]->cellLooksLike(2, 0, IDB_CELL_ONE, bluish, 0));
		CHECK(both[i]->cellLooksLike(3, 0, IDB_CELL_FLAG, grey, RGB(255, 0, 0)));
		CHECK(both[i]->cellLooksLike(4, 0, IDB_CELL_FLAG, grey, RGB(0, 0, 255)));
		CHECK(both[i]->cellLooksLike(5, 0, 0, grey, 0));
		CHECK(both[i]->cellLooksLike(6, 0, IDB_CELL_BOMB, bluish, 0));
	}
}

TEST("UI-6", "If the board doesn't fit the screen, you sit that game out and stay on the server"){
	Program* host = startProgram();
	host->host();
	Program* joiner = startProgram();
	joiner->join("localhost");
	Bot* bot = joinBot();
	host->board(20, 20, 40, 1);
	host->startGame();
	host->stopGame();
	fakeWindows.workArea.bottom = 300; // nobody has room now
	host->begin();
	CHECK(fakeWindows.saw("The minefield was too large to display on your screen"));
	CHECK(joiner->gcc->practice);
	CHECK(joiner->gcc->net != NULL);
	CHECK(!host->gcs->isPlaying(1) && !host->gcs->isPlaying(2) && host->gcs->isPlaying(3));
	CHECK(bot->inGame);
	host->stopGame();
	fakeWindows.workArea.bottom = 1000;
	host->begin();
	CHECK(host->gcs->isPlaying(2));
}

TEST("UI-7", "The smiley only reacts to the mouse, and never restarts a game"){
	Program* host = startProgram();
	host->host();
	deal(host, "*..*..*");
	host->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	CHECK_EQUAL((int)Smilie::Scared, host->smiley());
	host->mouseOnCell(WM_LBUTTONUP, 1, 0);
	CHECK_EQUAL((int)Smilie::Smile, host->smiley());
	settle();
	host->leftClick(0, 0); // a mine
	CHECK_EQUAL((int)Smilie::Smile, host->smiley());
	Point smiley = *host->gui->sgui->topLeft + Point(5, 5);
	host->mouse(WM_LBUTTONDOWN, smiley.X, smiley.Y);
	CHECK(host->gcc->s->depressed);
	host->mouse(WM_LBUTTONUP, smiley.X, smiley.Y);
	settle();
	CHECK(!host->gcc->s->depressed);
	CHECK_EQUAL(string("11....."), host->cells());
	CHECK(!host->gcs->endGame);
}

TEST("UI-8", "Player.nfo keeps your name and colour, and Servers.nfo the recent places"){
	Program* host = startProgram();
	CHECK_EQUAL(string("Player "), string(host->gcc->players[0].name).substr(0, 7));
	host->host();
	Program* p = startProgram();
	p->gcc->changeMyName("Dora");
	p->gcc->changeMyColour(RGB(1, 2, 255));
	CHECK_EQUAL(string("Dora\nFF0201"), readFile("Player.nfo"));
	p->join("first");
	p->leave();
	p->join("second");
	CHECK_EQUAL(string("second\nfirst"), readFile("Servers.nfo").substr(0, 12));
	Program* again = startProgram();
	CHECK_EQUAL(string("Dora"), string(again->gcc->players[0].name));
	CHECK_EQUAL(RGB(1, 2, 255), again->gcc->players[0].colour->ToCOLORREF());
	writeFile("Player.nfo", ""); // nothing in it
	CHECK_EQUAL(string("Player "), string(startProgram()->gcc->players[0].name).substr(0, 7));
}

TEST("UI-9", "Typing l u i g i opens the vote, and each answer opens a web page"){
	static const int answers[] = {IDC_YES_LUIGI_CREATED_MULTIMINE, IDC_NO_OUTRAGOUS_CLAIMS};
	static const char* pages[] = {"vote=yes", "vote=no"};
	for(int i = 0; i < 2; i++){
		Program* p = startProgram();
		p->key('l'), p->key('u'), p->key('i'), p->key('g');
		CHECK(fakeWindows.dialog(IDD_LUIGI) == NULL);
		p->key('i');
		FakeDialog* vote = fakeWindows.dialog(IDD_LUIGI);
		CHECK(vote != NULL);
		if(vote == NULL)
			return;
		press(vote->hWnd, answers[i]);
		settle();
		CHECK(fakeWindows.dialog(IDD_LUIGI) == NULL);
		CHECK_EQUAL(i + 1, (int)fakeWindows.webPages.size());
		CHECK(fakeWindows.webPages[i].find(pages[i]) != string::npos);
	}
}

TEST("UI-10", "Other keys in between don't spoil it, and i opens it again"){
	Program* p = startProgram();
	const char* keys = "lxuxxigqi";
	for(int i = 0; keys[i]; i++)
		p->key(keys[i]);
	CHECK_EQUAL(1, (int)fakeWindows.dialogs.size());
	p->key('i');
	CHECK_EQUAL(2, (int)fakeWindows.dialogs.size());
}

TEST("UI-11", "The top row: your score, smiley, flags, timer, cells left. Others are below"){
	Program* host = startProgram();
	host->host();
	Program* joiner = startProgram();
	joiner->join("localhost");
	for(int size = 0; size < 3; size++){
		host->choose(IDC_COMBO_SIZE, size);
		host->begin();
		GUI* gui = joiner->gui;
		Point* score = joiner->gcc->players[0].tl;
		CHECK(score->X + 4*13 < gui->sgui->topLeft->X);
		CHECK(gui->sgui->topLeft->X + 24 < gui->bgui->topLeft->X);
		CHECK(gui->bgui->topLeft->X + 3*13 < gui->tgui->topLeft->X);
		CHECK(gui->tgui->topLeft->X + 3*13 < gui->lgui->topLeft->X);
		CHECK(gui->lgui->topLeft->X + 3*13 < gui->pTopbar->X + gui->tb->size->X);
		CHECK_EQUAL(score->Y, gui->lgui->topLeft->Y);
		CHECK(joiner->gcc->players[1].tl->Y > score->Y + 23);
		CHECK_EQUAL(max(241, joiner->gcc->mf->getSizeX()*16 + 6), gui->tb->size->X);
		host->stopGame();
	}
}

TEST("UI-12", "48 colours, and never black"){
	Program* p = startProgram();
	p->gcc->changeMyColour(RGB(9, 8, 7));
	mainWindowCommand(p, IDM_CLIENT_PLAYERSETTINGS);
	HWND dialog = fakeWindows.dialog(IDD_PLAYERSETTINGS)->hWnd;
	CHECK_EQUAL(48, SendDlgItemMessage(dialog, IDC_COLOUR, CB_GETCOUNT, 0, 0));
	CHECK_EQUAL((LRESULT)RGB(9, 8, 7), SendDlgItemMessage(dialog, IDC_COLOUR, CB_GETITEMDATA, 0, 0));
	for(int i = 0; i < 48; i++)
		CHECK(SendDlgItemMessage(dialog, IDC_COLOUR, CB_GETITEMDATA, i, 0) != RGB(0, 0, 0));
	press(dialog, IDCANCEL);
	writeFile("Player.nfo", "Dora\n0");
	CHECK(startProgram()->gcc->players[0].colour->ToCOLORREF() != RGB(0, 0, 0));
}

TEST("BUG-33", "A name of the longest length keeps its colour"){
	string longest(NAME_MAX-1, 'x');
	writeFile("Player.nfo", (longest + "\nFF8000").c_str());
	Player* me = &startProgram()->gcc->players[0];
	CHECK_EQUAL(longest, string(me->name));
	CHECK(me->colour->ToCOLORREF() == 0xFF8000);
}

TEST("UI-13", "The chat starts with the Death match scores"){
	Program* host = startProgram();
	host->host();
	CHECK(host->chatHas("5 pts for flagging a square"));
	CHECK(host->chatHas("-40 for an incorrect flag at the end of the game"));
	CHECK(host->chatHas("The game ends when every safe square is open, or when every square is open or flagged, even if a flag is wrong."));
}

TEST("UI-14", "On your own screen you are number 0"){
	Program* host = startProgram();
	host->host();
	Program* joiner = startProgram();
	joiner->join("localhost");
	deal(host, "*..*..*");
	joiner->rightClick(0, 0);
	CHECK_EQUAL(0, (int)joiner->gcc->mf->cells(0, 0)->player);
	CHECK_EQUAL(2, (int)host->gcc->mf->cells(0, 0)->player);
	CHECK_EQUAL(2, joiner->number());
	CHECK_EQUAL(5, joiner->scoreShown(0));
	CHECK_EQUAL(5, host->scoreShown(2));
}

TEST("UI", "The menu opens About, which has the version, and the others"){
	Program* p = startProgram();
	CHECK_EQUAL(1, mainWindowCommand(p, IDM_HELP_ABOUT));
	HWND about = fakeWindows.dialog(IDD_ABOUT_DIALOG)->hWnd;
	CHECK_EQUAL(string("Version 29"), textOf(about, IDC_STATIC_VERSION));
	string build = textOf(about, IDC_STATIC_BUILD); // "(Build 0000: Service Pack -0 7f77559)"
	CHECK_EQUAL(string("(Build 0000: Service Pack -0 "), build.substr(0, 29));
	CHECK_EQUAL(37, (int)build.size() - (build.find('+') != string::npos)); // a + for changed files
	const char* commit = getenv("GITHUB_SHA"); // GitHub says which commit it is testing
	if(commit != NULL)
		CHECK_EQUAL("(Build 0000: Service Pack -0 " + string(commit).substr(0, 7) + ")", build);
	press(about, IDOK);
	CHECK_EQUAL(1, mainWindowCommand(p, IDM_HELP_CONTACT));
	CHECK(fakeWindows.dialog(IDD_CONTACT) != NULL);
}

TEST("NEW-12", "Right click flags the practice board, and a chord uses the flags"){
	Program* p = startProgram();
	Minefield* mf = p->gcc->mf;
	string before = p->cells();
	p->rightClick(3, 4);
	CHECK_EQUAL('A', p->cells()[43]);
	CHECK(p->cellLooksLike(3, 4, IDB_CELL_FLAG, p->gui->cBg->ToCOLORREF(), p->gcc->players[0].colour->ToCOLORREF()));
	CHECK_EQUAL(1, p->shown(p->gui->bgui));
	p->leftClick(3, 4); // your own flag keeps it closed
	CHECK_EQUAL('A', p->cells()[43]);
	p->rightClick(3, 4);
	CHECK_EQUAL(before, p->cells());
	CHECK_EQUAL(0, p->shown(p->gui->bgui)); // BUG-8: it went below 0

	// flag every mine, open one number beside a mine, and chord on it
	int mines = 0, chordX = -1, chordY = -1;
	for(int i = 0; i < 100; i++){
		int x = i % 10, y = i / 10;
		if(mf->cells(x, y)->isBomb){
			p->rightClick(x, y);
			mines++;
		}
		else if(mf->cells(x, y)->neighbourBombs > 0)
			chordX = x, chordY = y;
	}
	CHECK_EQUAL(mines, p->shown(p->gui->bgui));
	p->leftClick(chordX, chordY);
	p->middleClick(chordX, chordY);
	for(int dx = -1; dx <= 1; dx++){
		for(int dy = -1; dy <= 1; dy++){
			int x = chordX + dx, y = chordY + dy;
			if(x >= 0 && y >= 0 && x < 10 && y < 10)
				CHECK_EQUAL(mf->cells(x, y)->isBomb ? 'A' : '0', p->cells()[y*10 + x]);
		}
	}

	p->host();
	p->begin();
	CHECK_EQUAL(0, p->shown(p->gui->bgui)); // the flags stay behind
	p->leave();
	CHECK_EQUAL(string(100, '.'), p->cells());
	CHECK_EQUAL(0, p->shown(p->gui->bgui));
}

TEST("NEW-9", "The cells left: every safe cell that is not open, also under a flag"){
	Program* host = startProgram();
	host->host();
	Program* joiner = startProgram();
	CHECK_EQUAL(80, joiner->shown(joiner->gui->lgui)); // the practice board
	joiner->join("localhost");
	for(int trust = ZERO_TRUST; trust <= FULL_TRUST; trust++){
		host->choose(IDC_COMBO_TRUST, trust);
		host->board(40, 40, 10, 5);
		host->begin();
		CHECK_EQUAL(999, joiner->shown(joiner->gui->lgui)); // 1590
		host->stopGame();
	}
	deal(host, "*..*.*");
	CHECK_EQUAL(3, joiner->shown(joiner->gui->lgui));
	joiner->rightClick(1, 0);
	joiner->leftClick(0, 0); // a mine doesn't count
	CHECK_EQUAL(3, joiner->shown(joiner->gui->lgui));
	joiner->leftClick(2, 0);
	CHECK_EQUAL(2, joiner->shown(joiner->gui->lgui));
	CHECK_EQUAL(2, host->shown(host->gui->lgui));
	host->stopGame();
	CHECK_EQUAL(2, host->shown(host->gui->lgui)); // it keeps what was left
	host->begin();
	host->leftClick(1, 0);
	host->leftClick(2, 0);
	host->leftClick(4, 0);
	CHECK_EQUAL(0, joiner->shown(joiner->gui->lgui));
	CHECK(host->gcs->endGame);
}

TEST("NEW-11", "The words under the numbers are there, and fit beside each other and in the bar"){
	Program* p = startProgram();
	DigitalDisplayGUI* above[] = {p->gui->bgui, p->gui->tgui, p->gui->lgui};
	int top = above[0]->topLeft->Y + 26;
	int barRight = p->gui->pTopbar->X + p->gui->tb->size->X - 2; // where its border starts
	// the columns with something black in them
	vector<bool> ink(barRight, false);
	int x, last = 0;
	for(x = above[0]->topLeft->X - 10; x < barRight; x++){
		for(int y = top; y < top + 12; y++){
			COLORREF c = p->pixel(x, y);
			if(GetRValue(c) + GetGValue(c) + GetBValue(c) < 100)
				ink[x] = true;
		}
		if(ink[x])
			last = x;
	}
	for(int i = 0; i < 3; i++){
		int left = above[i]->topLeft->X, columns = 0;
		for(x = left; x < left + 41; x++)
			columns += ink[x];
		CHECK(columns > 12);
	}
	CHECK(last < barRight - 1);
	// between two words is a wider gap than between two letters
	int words = 1, gap = 0;
	bool started = false;
	for(x = 0; x < barRight; x++){
		if(ink[x]){
			if(started && gap >= 4)
				words++;
			started = true;
			gap = 0;
		}
		else
			gap++;
	}
	CHECK_EQUAL(3, words);
}

TEST("BUG-11", "A click just left of the field, or just above it, does nothing"){
	Program* host = startProgram();
	host->host();
	deal(host, "*..*..*");
	int left = host->gui->mf_tl->X + 3, top = host->gui->mf_tl->Y + 3;
	host->mouse(WM_LBUTTONDOWN, left - 1, top + 5);
	host->mouse(WM_LBUTTONUP, left - 1, top + 5);
	host->mouse(WM_LBUTTONDOWN, left + 20, top - 1);
	host->mouse(WM_LBUTTONUP, left + 20, top - 1);
	settle();
	CHECK_EQUAL(string("......."), host->cells());
	host->mouse(WM_LBUTTONDOWN, left, top);
	host->mouse(WM_LBUTTONUP, left, top);
	settle();
	CHECK_EQUAL(string("1......"), host->cells());
}
