/** Rulebook section 2: the board */
#include "programs.h"
#include "checks.h"
#include "rules.h"

static int boxNumber(Program* p, int box){
	return atoi(textOf(p->hWndServer, box).c_str());
}

TEST("BOARD-1", "The four sizes that the host can pick, with Beginner first"){
	static const int sizes[4][3] = {{9, 9, 10}, {16, 16, 40}, {30, 16, 99}, {30, 30, 200}};
	Program* host = startProgram();
	host->host();
	CHECK_EQUAL(0, SendDlgItemMessage(host->hWndServer, IDC_COMBO_SIZE, CB_GETCURSEL, 0, 0));
	CHECK_EQUAL(4, SendDlgItemMessage(host->hWndServer, IDC_COMBO_SIZE, CB_GETCOUNT, 0, 0));
	CHECK_EQUAL(9, boxNumber(host, IDC_EDIT_WIDTH));
	for(int i = 3; i >= 0; i--){
		host->choose(IDC_COMBO_SIZE, i);
		CHECK_EQUAL(sizes[i][0], boxNumber(host, IDC_EDIT_WIDTH));
		CHECK_EQUAL(sizes[i][1], boxNumber(host, IDC_EDIT_HEIGHT));
		CHECK_EQUAL(sizes[i][2], boxNumber(host, IDC_EDIT_MINES));
	}
}

TEST("BOARD-2", "The host can type any size of up to 3 digits, and 0 mines"){
	Program* host = startProgram();
	host->host();
	typeText(host->hWndServer, IDC_EDIT_WIDTH, "1234");
	CHECK_EQUAL(string("123"), textOf(host->hWndServer, IDC_EDIT_WIDTH));
	typeText(host->hWndServer, IDC_EDIT_WIDTH, "0");
	host->startGame();
	CHECK(fakeWindows.saw("larger arena"));
	CHECK(!host->gcs->starting);

	typeText(host->hWndServer, IDC_EDIT_WIDTH, "12");
	typeText(host->hWndServer, IDC_EDIT_HEIGHT, "7");
	typeText(host->hWndServer, IDC_EDIT_MINES, "0");
	host->begin();
	CHECK_EQUAL(12, host->gcc->mf->getSizeX());
	CHECK_EQUAL(7, host->gcc->mf->getSizeY());
	host->leftClick(3, 3);
	CHECK(host->gcs->endGame); // it all opens at once
}

TEST("BOARD-3", "Mines are placed with Microsoft's random numbers, and too many cancel the start"){
	static const int mines[10][2] = {{3,0}, {6,1}, {1,3}, {6,3}, {0,4}, {1,4}, {2,4}, {5,5}, {4,6}, {2,7}};
	Program* server = startServerAlone(1);
	Bot* bot = joinBot();
	server->choose(IDC_COMBO_TRUST, FULL_TRUST);
	server->board(9, 9, 10, 12345);
	server->begin();
	int found = 0;
	for(int i = 0; i < 10; i++)
		found += server->gcs->mf->cells(mines[i][0], mines[i][1])->isBomb;
	CHECK_EQUAL(10, found);
	CHECK(bot->inGame);
	server->stopGame();

	server->board(9, 9, 81, 12345);
	server->startGame();
	CHECK(fakeWindows.saw("Please choose a larger arena, or fewer mines"));
	CHECK(!server->gcs->starting);
}

TEST("BOARD-4", "The first click is safe, and the mine stays where it is"){
	Program* server = startServerAlone(1);
	Bot* bot = joinBot();
	deal(server, "*..*.");
	bot->open(0, 0);
	settle();
	CHECK_EQUAL(0, server->gcs->players[1].score);
	CHECK_EQUAL(string("1...."), bot->cells());
	CHECK(bot->seen[0].mine);
	bot->open(1, 0); // the first safe cell
	bot->open(3, 0); // so this mine is not free
	settle();
	CHECK_EQUAL(1 - 20, server->gcs->players[1].score);
}

TEST("BOARD-5", "A number counts the mines in the 8 cells around it"){
	Program* server = startServerAlone(1);
	joinBot();
	deal(server, "*.*/.../..*");
	static const int numbers[3][3] = {{-1, 2, -1}, {1, 3, 2}, {0, 1, -1}};
	for(int y = 0; y < 3; y++){
		for(int x = 0; x < 3; x++){
			if(numbers[y][x] != -1)
				CHECK_EQUAL(numbers[y][x], server->gcs->mf->cells(x, y)->neighbourBombs);
		}
	}
}

TEST("BOARD-6", "Only a full trust game tells the players the seed"){
	Program* server = startServerAlone(1);
	Bot* bot = joinBot();
	CHECK_EQUAL((int)ZERO_TRUST, SendDlgItemMessage(server->hWndServer, IDC_COMBO_TRUST, CB_GETCURSEL, 0, 0));
	server->choose(IDC_COMBO_TRUST, FULL_TRUST);
	server->board(16, 16, 40, 777);
	server->begin();
	CHECK_EQUAL(777, bot->game.seed);
	CHECK_EQUAL((int)FULL_TRUST, bot->game.trust);
	server->stopGame();

	server->choose(IDC_COMBO_TRUST, ZERO_TRUST);
	fakeWindows.tickCount = 777;
	server->begin();
	CHECK_EQUAL(0, bot->game.seed);
	CHECK_EQUAL((int)ZERO_TRUST, bot->game.trust);
	CHECK(bot->inGame);
	int same = 0, mines = 0;
	GameSettings s;
	s.width = s.height = 16, s.mines = 40, s.seed = 777;
	vector<char> board;
	Rules::makeBoard(s, &board);
	for(int i = 0; i < 256; i++){
		bool mine = server->gcs->mf->cells(i % 16, i / 16)->isBomb;
		mines += mine;
		same += mine && board[i];
	}
	CHECK_EQUAL(40, mines);
	CHECK(same < 30); // the time doesn't give the mines away
}

TEST("BOARD-7", "The checksum is different for different boards, and a wrong one is refused"){
	Program* server = startServerAlone(2);
	Bot* good = joinBot("Good");
	Bot* bad = joinBot("Bad");
	bad->answersBoard = false;
	deal(server, "*..*.");
	CHECK(good->hashAccepted);
	Minefield* mf = server->gcs->mf;
	int hash = mf->getHash(true);
	CHECK(hash != mf->getHash(false));
	mf->cells(0, 0)->isBomb = false;
	mf->cells(1, 0)->isBomb = true;
	CHECK(hash != mf->getHash(true));
	server->stopGame();

	Bot* wrong = joinBot("Wrong");
	wrong->answersBoard = false;
	server->startGame();
	Network::mmpMSG_client_returns_minefield_hash m;
	memset(&m, 0, sizeof(m));
	m.hash = 1;
	m.canPlay = true;
	wrong->tell(Network::mmp_client_returns_minefield_hash, &m);
	settle();
	CHECK(!wrong->hashAccepted);
	CHECK(!server->gcs->isPlaying(wrong->number));
}

TEST("BOARD-8", "There is a border of open cells around the field, without mines"){
	Program* server = startServerAlone(1);
	joinBot();
	server->board(5, 3, 15 / 2, 99);
	server->begin();
	Minefield* mf = server->gcs->mf;
	for(int x = -1; x <= 5; x++){
		for(int y = -1; y <= 3; y++){
			if(x == -1 || y == -1 || x == 5 || y == 3)
				CHECK(mf->cells(x, y)->cState == Cell::revealed && !mf->cells(x, y)->isBomb);
		}
	}
}

TEST("BOARD-9", "One more position is drawn after the last mine"){
	Program* server = startServerAlone(1);
	Minefield* mf = server->gcs->mf;
	server->gcs->trust = FULL_TRUST;
	mf->resize(200, 200);
	mf->populate(5, 3); // on a board this large the 3 mines don't meet
	int next = rand();
	srand(5);
	for(int i = 0; i < 2*3 + 2; i++)
		rand();
	CHECK_EQUAL(rand(), next);
}

TEST("BOARD-10", "A huge empty board opens in one click"){
	Program* server = startServerAlone(1);
	Bot* bot = joinBot();
	server->choose(IDC_COMBO_TRUST, FULL_TRUST);
	server->board(400, 400, 0, 1);
	server->begin();
	bot->open(200, 200);
	settle();
	CHECK_EQUAL(string(400*400, '1'), bot->cells());
	CHECK(server->gcs->endGame);
}
