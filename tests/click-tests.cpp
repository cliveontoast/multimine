/** Rulebook section 3: clicking */
#include "programs.h"
#include "checks.h"

/** One player with real windows, on this board. All alone, so that nobody else is in the way. */
static Program* onePlayer(const char* layout, int trust = FULL_TRUST){
	Program* p = startProgram();
	p->host();
	deal(p, layout, DEATHMATCH, trust);
	return p;
}

namespace {

/** A server, with bots */
struct Table {
	Program* server;
	Bot *one, *two;
	Table(const char* layout){
		server = startServerAlone(3);
		one = joinBot("One");
		two = joinBot("Two");
		deal(server, layout);
	}
	void check(const char* cells, int score1, int score2, const char* file, int line){
		settle();
		checkEqual(file, line, "one's board", string(cells), one->cells());
		checkEqual(file, line, "two's board", string(cells), two->cells());
		checkEqual(file, line, "one's score", score1, server->gcs->players[1].score);
		checkEqual(file, line, "two's score", score2, server->gcs->players[2].score);
	}
};

}
#define CHECK_TABLE(table, cells, score1, score2) (table).check(cells, score1, score2, __FILE__, __LINE__)

TEST("CLICK-1", "Left opens on release, the cell that is under the pointer then"){
	Program* p = onePlayer("*..*.");
	p->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	settle();
	CHECK_EQUAL(string("....."), p->cells());
	p->mouseOnCell(WM_MOUSEMOVE, 2, 0);
	p->mouseOnCell(WM_LBUTTONUP, 2, 0);
	settle();
	CHECK_EQUAL(string("..1.."), p->cells());
}

TEST("CLICK-2", "Right places and removes a flag on press"){
	Program* p = onePlayer("*..*.");
	p->mouseOnCell(WM_RBUTTONDOWN, 0, 0);
	settle();
	CHECK_EQUAL(string("B...."), p->cells());
	p->mouseOnCell(WM_RBUTTONUP, 0, 0);
	settle();
	CHECK_EQUAL(string("B...."), p->cells());
	p->rightClick(0, 0);
	CHECK_EQUAL(string("....."), p->cells());
}

TEST("CLICK-3", "Middle, or left and right, is a chord. It acts on the first release"){
	Program* p = onePlayer("*..*.");
	p->leftClick(1, 0);
	p->rightClick(0, 0);
	p->middleClick(1, 0);
	CHECK_EQUAL(string("B11.."), p->cells());
	p->stopGame();
	deal(p, "*..*.");
	p->leftClick(1, 0);
	p->rightClick(0, 0);
	p->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	p->mouseOnCell(WM_RBUTTONDOWN, 1, 0);
	settle();
	CHECK_EQUAL(string("B1..."), p->cells());
	p->mouseOnCell(WM_RBUTTONUP, 1, 0);
	settle();
	CHECK_EQUAL(string("B11.."), p->cells());
	p->mouseOnCell(WM_LBUTTONUP, 1, 0);
	settle();
	CHECK_EQUAL(string("B11.."), p->cells());
}

TEST("CLICK-4", "You can't open a cell with your own flag"){
	Table t("*..*.");
	t.one->flag(1, 0);
	t.one->open(1, 0);
	CHECK_TABLE(t, ".B...", 5, 0);
}

TEST("CLICK-5", "You can open a cell with another player's flag"){
	Table t("*..*.");
	t.one->flag(1, 0);
	t.two->open(1, 0);
	CHECK_TABLE(t, ".2...", 5 - 30, 1);
}

TEST("CLICK-6", "Only the owner can remove a flag"){
	Table t("*..*.");
	t.one->flag(0, 0);
	t.two->flag(0, 0);
	CHECK_TABLE(t, "B....", 5, 0);
	t.one->flag(0, 0);
	CHECK_TABLE(t, ".....", 0, 0);
	t.two->flag(0, 0);
	CHECK_TABLE(t, "C....", 0, 5);
}

TEST("CLICK-7", "A chord needs as many flags and open mines as the number says, from anyone"){
	Table t("*.*/.../...");
	t.one->open(1, 0); // a 2
	t.one->chord(1, 0);
	CHECK_TABLE(t, ".1.......", 2, 0);
	t.two->flag(0, 0);
	t.one->chord(1, 0);
	CHECK_TABLE(t, "C1.......", 2, 5);
	t.two->open(0, 1); // no longer free after this, and it is a 1
	t.two->open(2, 0); // an open mine
	CHECK_TABLE(t, "C122.....", 2, 5 + 1 - 20);
	t.one->chord(1, 0); // opens (1,1), a 2, and (2,1), a 1
	CHECK_TABLE(t, "C12211...", 5, -14);
	t.one->chord(2, 0); // not on an open mine
	CHECK_TABLE(t, "C12211...", 5, -14);
}

TEST("CLICK-8", "A chord opens every cell without a flag, and mines if a flag was wrong"){
	Table t("*..*.");
	t.one->open(1, 0);
	t.one->flag(2, 0); // wrong
	t.two->open(4, 0);
	t.one->chord(1, 0);
	CHECK_TABLE(t, "11B.2", 1 + 5 - 20, 1);
	t.two->chord(1, 0); // the flag and the mine are 2 now, which is not 1
	CHECK_TABLE(t, "11B.2", -14, 1);
}

TEST("CLICK-9", "Opening an empty cell spreads, but not over your own flags"){
	Table t("...*..*");
	t.one->open(0, 0);
	CHECK_TABLE(t, "111....", 0, 0); // the 1 is too far away to pay
	t.server->stopGame();
	deal(t.server, "...*..*");
	t.one->flag(1, 0);
	t.one->open(0, 0);
	CHECK_TABLE(t, "1B.....", 5, 0);
}

TEST("CLICK-10", "Opening a mine costs points, and you keep playing"){
	Table t("*..*.");
	t.one->open(1, 0);
	t.one->open(0, 0);
	t.one->open(2, 0);
	CHECK_TABLE(t, "111..", 1 - 20 + 1, 0);
	CHECK(!t.server->gcs->endGame);
}

TEST("CLICK-11", "Two players go for one cell: the first click to arrive gets it"){
	Table t("*..*.");
	t.two->open(1, 0);
	t.one->open(1, 0);
	settle();
	// both clicks were sent before either arrived. each player still sees the same result.
	CHECK_EQUAL(t.one->cells(), t.two->cells());
	CHECK_EQUAL(1, t.server->gcs->players[1].score + t.server->gcs->players[2].score);
	bool twoGotIt = t.one->cells() == ".2...";
	CHECK_EQUAL(twoGotIt ? 1 : 0, t.server->gcs->players[2].score);
	CHECK_EQUAL(1, t.one->answered); // the slower one gets an answer too
	CHECK_EQUAL(1, t.two->answered);
}

TEST("CLICK-12", "Your own click shows at once, and is put right if the server says otherwise"){
	Program* p = onePlayer("*..*.");
	p->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	p->mouseOnCell(WM_LBUTTONUP, 1, 0); // and the network hasn't done anything yet
	CHECK_EQUAL(string(".1..."), p->cells());
	CHECK_EQUAL(0, p->scoreShown(0)); // the score waits for the server
	settle();
	CHECK_EQUAL(string(".1..."), p->cells());
	CHECK_EQUAL(1, p->scoreShown(0));

	Program* q = startProgram();
	q->join("localhost");
	p->stopGame();
	deal(p, "*..*.");

	p->mouseOnCell(WM_RBUTTONDOWN, 1, 0);
	q->mouseOnCell(WM_RBUTTONDOWN, 1, 0);
	CHECK_EQUAL(string(".B..."), p->cells());
	CHECK_EQUAL(string(".C..."), q->cells());
	settle();
	CHECK_EQUAL(p->cells(), q->cells()); // only one of them got it
	CHECK_EQUAL(1, p->shown(p->gui->bgui) + q->shown(q->gui->bgui));
	p->mouseOnCell(WM_RBUTTONUP, 1, 0);
	q->mouseOnCell(WM_RBUTTONUP, 1, 0);
	p->stopGame();

	p->choose(IDC_COMBO_TRUST, ZERO_TRUST);
	p->board(5, 5, 5, 1);
	p->begin();
	p->mouseOnCell(WM_RBUTTONDOWN, 1, 0);
	CHECK_EQUAL('B', p->cells()[1]); // a flag shows at once
	p->mouseOnCell(WM_RBUTTONUP, 1, 0);
	settle();
	p->mouseOnCell(WM_LBUTTONDOWN, 0, 0);
	p->mouseOnCell(WM_LBUTTONUP, 0, 0);
	CHECK_EQUAL('.', p->cells()[0]); // an opened cell doesn't
	settle();
	CHECK_EQUAL('1', p->cells()[0]);
}

TEST("CLICK-13", "Right and then left also places a flag. Left and then right doesn't"){
	Program* p = onePlayer("*..*.");
	p->mouseOnCell(WM_RBUTTONDOWN, 1, 0);
	p->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	p->mouseOnCell(WM_RBUTTONUP, 1, 0);
	p->mouseOnCell(WM_LBUTTONUP, 1, 0);
	settle();
	CHECK_EQUAL(string(".B..."), p->cells());
	p->chord(2, 0);
	CHECK_EQUAL(string(".B..."), p->cells());
}

TEST("CLICK-14", "After a chord with two buttons, releasing left last opens the cell"){
	Program* p = onePlayer("*..*.");
	p->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	p->mouseOnCell(WM_RBUTTONDOWN, 1, 0);
	p->mouseOnCell(WM_RBUTTONUP, 1, 0); // a chord on a closed cell, which does nothing
	settle();
	CHECK_EQUAL(string("....."), p->cells());
	p->mouseOnCell(WM_LBUTTONUP, 1, 0);
	settle();
	CHECK_EQUAL(string(".1..."), p->cells());
}

static string pressedCells(Program* p){
	string text;
	for(int x = 0; x < p->gcc->mf->getSizeX(); x++)
		text += p->gcc->mf->cells(x, 0)->cState == Cell::pressed ? 'p' : '.';
	return text;
}

TEST("CLICK-15", "Holding a button shows cells pressed, and tells nobody"){
	Program* p = onePlayer("*..*....");
	Bot* bot = joinBot();
	size_t heard = bot->messages.size();
	p->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	CHECK_EQUAL(string(".p......"), pressedCells(p));
	p->mouseOnCell(WM_MOUSEMOVE, 4, 0);
	CHECK_EQUAL(string("....p..."), pressedCells(p));
	p->mouseOnCell(WM_RBUTTONDOWN, 4, 0);
	CHECK_EQUAL(string("...ppp.."), pressedCells(p));
	p->mouseOnCell(WM_MOUSEMOVE, 2, 0);
	CHECK_EQUAL(string(".ppp...."), pressedCells(p));
	p->mouseOnCell(WM_LBUTTONUP, 2, 0);
	CHECK_EQUAL(string("........"), pressedCells(p));
	p->mouseOnCell(WM_RBUTTONUP, 2, 0);
	settle();
	CHECK_EQUAL(heard, bot->messages.size());
	CHECK_EQUAL(string("........"), p->cells());
}

TEST("CLICK-16", "Releasing outside the field does nothing, and the game still hears of it"){
	Program* p = onePlayer("*..*.");
	p->mouseOnCell(WM_LBUTTONDOWN, 1, 0);
	CHECK(fakeWindows.capture == p->hWndMain);
	p->mouse(WM_MOUSEMOVE, 2000, -50);
	CHECK_EQUAL(string("....."), pressedCells(p));
	p->mouse(WM_LBUTTONUP, 2000, -50);
	settle();
	CHECK(fakeWindows.capture == NULL);
	CHECK_EQUAL(string("....."), p->cells());
}

TEST("CLICK-17", "A spread goes down each column, and finishes each empty cell before the next"){
	// opening (2,1) pays nothing: (3,0), (3,1) and the rest are all reached by another way first
	Table t("....*/....*/...../*..../.....");
	t.one->open(2, 1);
	settle();
	CHECK_EQUAL(0, t.server->gcs->players[1].score);
	CHECK_EQUAL(string("1111.1111.11111.1111.1111"), t.two->cells());
	t.server->stopGame();
	// here row by row would pay 2, because both 1s beside (1,2) would be reached directly
	deal(t.server, "*../.../...");
	t.one->open(1, 2);
	settle();
	CHECK_EQUAL(1, t.server->gcs->players[1].score);
}

TEST("CLICK-18", "Right clicks only go between flag and no flag"){
	Program* p = onePlayer("*..*.");
	for(int i = 0; i < 3; i++){
		p->rightClick(0, 0);
		CHECK_EQUAL(string("B...."), p->cells());
		p->rightClick(0, 0);
		CHECK_EQUAL(string("....."), p->cells());
	}
}

TEST("NEW-1", "A spread opens other players' flags, which costs them and pays you"){
	Table t("...*..*");
	t.one->flag(1, 0); // an empty cell
	t.one->flag(2, 0); // a 1
	t.two->open(0, 0);
	CHECK_TABLE(t, "222....", 10 - 60, 1);
	t.server->stopGame();

	// nobody pays for the flag of a player who left, but it still opens and still pays
	Bot* three = joinBot("Three");
	deal(t.server, "...*..*");
	three->flag(2, 0);
	settle();
	three->hangUp();
	settle();
	t.two->open(0, 0);
	CHECK_TABLE(t, "222....", 0, 1);
	CHECK_EQUAL(5, t.server->gcs->players[3].score);
	t.server->stopGame();

	// a chord leaves the flags beside it alone
	deal(t.server, "*......");
	t.one->open(1, 0);
	t.two->flag(0, 0);
	CHECK_TABLE(t, "C1.....", 1, 5);
	t.two->flag(4, 0);
	settle();
	t.one->chord(1, 0); // spreads from the empty cell beside it, and that opens the wrong flag
	CHECK_TABLE(t, "C111111", 1, 10 - 30);
}
