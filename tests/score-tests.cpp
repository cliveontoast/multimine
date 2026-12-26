/** Rulebook section 4: scoring */
#include "programs.h"
#include "checks.h"

namespace {

struct Table {
	Program* server;
	Bot *one, *two;
	Table(){
		server = startServerAlone(2);
		one = joinBot("One");
		two = joinBot("Two");
	}
	int score(int player){
		settle();
		CHECK_EQUAL(server->gcs->players[player].score, one->scores[player]);
		return server->gcs->players[player].score;
	}
	/** What a click earns, in a game of its own */
	int earns(const char* layout, int gameType, int x, int y){
		deal(server, layout, gameType);
		one->open(x, y);
		int points = score(1);
		if(!server->gcs->endGame)
			server->stopGame();
		return points;
	}
};

}

TEST("SCORE-1", "A flag pays the same whether it is right or wrong"){
	Table t;
	deal(t.server, "*..*.");
	t.one->flag(0, 0);
	CHECK_EQUAL(5, t.score(1));
	t.one->flag(1, 0);
	CHECK_EQUAL(10, t.score(1));
	t.one->flag(1, 0);
	CHECK_EQUAL(5, t.score(1));
	t.server->stopGame();

	t.server->set(IDC_EDIT_SCORE_FLAGGED_CELL, 7);
	deal(t.server, "*..*.", TOURNAMENT);
	t.one->flag(1, 0);
	CHECK_EQUAL(7, t.score(1));
	t.one->flag(1, 0);
	CHECK_EQUAL(0, t.score(1));
}

TEST("SCORE-2", "Whoever opens a wrong flag gets the number under it, and the owner pays"){
	Table t;
	for(int gameType = 0; gameType < 3; gameType++){
		t.server->set(IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, 12);
		deal(t.server, "*.*", gameType);
		t.one->flag(1, 0);
		t.two->open(1, 0);
		CHECK_EQUAL(gameType == DEATHMATCH ? 5 - 30 : -12, t.score(1));
		CHECK_EQUAL(gameType == THREE_BEE_VEE ? 1 : 2, t.score(2));
		CHECK(t.server->gcs->endGame);
	}
}

TEST("SCORE-3", "A chord pays for every cell and charges for every mine"){
	Table t;
	t.server->set(IDC_EDIT_SCORE_REVEAL_MINE, 9);
	deal(t.server, "*.../..*.", TOURNAMENT);
	t.one->open(1, 0); // a 2
	t.one->flag(0, 1); // both flags are wrong
	t.one->flag(1, 1);
	t.one->chord(1, 0); // opens the two mines and a 1
	CHECK_EQUAL(2 + 1 - 2*9, t.score(1));
}

TEST("SCORE-4", "In a spread only the 8 cells beside the click pay, if the spread didn't get there first"){
	Table t;
	CHECK_EQUAL(2, t.earns("*...*", DEATHMATCH, 2, 0)); // both 1s are beside it
	CHECK_EQUAL(1, t.earns("*....*", DEATHMATCH, 2, 0)); // the other 1 is not
	CHECK_EQUAL(0, t.earns("....*/....*/...../*..../.....", DEATHMATCH, 2, 1));
}

TEST("SCORE-5", "Tournament cuts towards zero, on the running total of the click"){
	static const char* layouts[] = {"*../.../...", "**./.../...", "***/.../...", "***/*../...",
		"***/*.*/...", "***/*.*/*..", "***/*.*/**.", "***/*.*/***"};
	static const int with15[] = {1, 3, 4, 6, 7, 9, 10, 12}, with05[] = {0, 1, 1, 2, 2, 3, 3, 4};
	Table t;
	for(int n = 0; n < 8; n++){
		t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "1.5");
		CHECK_EQUAL(with15[n], t.earns(layouts[n], TOURNAMENT, 1, 1));
		t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "0.5");
		CHECK_EQUAL(with05[n], t.earns(layouts[n], TOURNAMENT, 1, 1));
	}
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "1.5");
	CHECK_EQUAL(2, t.earns("*...*", TOURNAMENT, 2, 0)); // 1.5 is cut to 1, then 2.5 to 2
	deal(t.server, "*.../..*.", TOURNAMENT);
	t.one->open(1, 0); // 3
	t.one->flag(0, 1);
	t.one->flag(1, 1);
	t.one->chord(1, 0); // a mine, a 1 and a mine: -20, then -18.5 is cut to -18, then -38
	CHECK_EQUAL(3 - 38, t.score(1));
}

TEST("SCORE-6", "3BV pays once for each empty area, and for each number beside none"){
	Table t;
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "2");
	deal(t.server, "...*..*", THREE_BEE_VEE);
	t.one->open(2, 0); // a number beside an empty cell
	CHECK_EQUAL(0, t.score(1));
	t.one->open(4, 0);
	CHECK_EQUAL(2, t.score(1));
	t.two->open(1, 0);
	CHECK_EQUAL(2, t.score(2));
	t.one->open(5, 0);
	CHECK_EQUAL(4, t.score(1));
	CHECK(t.server->gcs->endGame);
}

TEST("SCORE-7", "In 3BV the multiplier is cut to a whole number"){
	Table t;
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "1.5");
	CHECK_EQUAL(1, t.earns("*..*.", THREE_BEE_VEE, 1, 0));
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "0.5");
	CHECK_EQUAL(0, t.earns("*..*.", THREE_BEE_VEE, 1, 0));
}

TEST("SCORE-8", "Strange text in the boxes"){
	Table t;
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "-1");
	CHECK_EQUAL(-2, t.earns("*.*", TOURNAMENT, 1, 0));
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "abc");
	CHECK_EQUAL(0, t.earns("*.*", TOURNAMENT, 1, 0));
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "");
	CHECK_EQUAL(0, t.earns("*.*", TOURNAMENT, 1, 0));
	t.server->set(IDC_EDIT_SCORE_REVEAL_MINE, "");
	deal(t.server, "*..*.", TOURNAMENT);
	t.one->open(1, 0);
	t.one->open(0, 0);
	CHECK_EQUAL(0, t.score(1));
}

TEST("SCORE-9", "The settings are read when the host presses Start game"){
	Table t;
	t.server->set(IDC_EDIT_SCORE_FLAGGED_CELL, 3);
	deal(t.server, "*..*.", TOURNAMENT);
	t.server->set(IDC_EDIT_SCORE_FLAGGED_CELL, 50);
	t.one->flag(0, 0);
	CHECK_EQUAL(3, t.score(1));
}

TEST("SCORE-10", "Death match ignores the boxes"){
	Table t;
	t.server->set(IDC_EDIT_SCORE_FLAGGED_CELL, 77);
	t.server->set(IDC_EDIT_SCORE_REVEAL_MINE, 77);
	t.server->set(IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, 77);
	t.server->set(IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, 77);
	t.server->set(IDC_EDIT_SCORE_MULTIPLIER, "7");
	deal(t.server, "*..*..*", DEATHMATCH);
	t.one->open(1, 0);
	CHECK_EQUAL(1, t.score(1));
	t.one->open(0, 0);
	CHECK_EQUAL(1 - 20, t.score(1));
	t.one->flag(2, 0);
	CHECK_EQUAL(1 - 20 + 5, t.score(1));
	t.two->open(2, 0);
	CHECK_EQUAL(1 - 20 + 5 - 30, t.score(1));
	t.two->flag(4, 0);
	settle();
	t.server->stopGame();
	CHECK_EQUAL(1 + 5 - 40, t.score(2));
}

TEST("SCORE-11", "Only 3BV games pay for an empty area"){
	Table t;
	CHECK_EQUAL(0, t.earns(".....*", DEATHMATCH, 0, 0));
	CHECK_EQUAL(0, t.earns(".....*", TOURNAMENT, 0, 0));
	CHECK_EQUAL(1, t.earns(".....*", THREE_BEE_VEE, 0, 0));
}

TEST("NEW-5", "Opening the whole board in 3BV pays exactly its 3BV, in any order"){
	Table t;
	for(int backwards = 0; backwards < 2; backwards++){
		// two empty areas, and the 1 between the mines
		deal(t.server, "....*.*...", THREE_BEE_VEE);
		for(int i = 0; i < 10; i++){
			int x = backwards ? 9 - i : i;
			if(!t.server->gcs->mf->cells(x, 0)->isBomb)
				t.one->open(x, 0);
			settle();
		}
		CHECK(t.server->gcs->endGame);
		CHECK_EQUAL(3, t.score(1));
	}
}

TEST("NEW-7", "Up to 5 mines are free, until the first safe cell"){
	Table t;
	deal(t.server, "**.******"); // 8 mines in 9 cells
	t.one->flag(0, 0); // a flag doesn't use it up
	static const int mines[] = {1, 3, 4, 5, 6};
	for(int i = 0; i < 5; i++){
		t.one->open(mines[i], 0);
		CHECK_EQUAL(5, t.score(1));
	}
	CHECK(t.one->chatHas("Free mines left until you open a safe cell: 4"));
	CHECK(t.one->chatHas("The next one will."));
	CHECK(!t.two->chatHas("mine")); // only the player who clicked is told
	t.one->open(7, 0);
	CHECK_EQUAL(5 - 20, t.score(1));
	t.two->open(8, 0); // the other player still has all of theirs
	CHECK_EQUAL(0, t.score(2));
	t.server->stopGame();

	deal(t.server, "*..*.");
	t.two->open(1, 0);
	t.two->flag(2, 0);
	settle();
	t.one->chord(1, 0); // a chord is never a first guess, so its mine costs
	CHECK_EQUAL(-20, t.score(1));
	t.one->open(3, 0);
	CHECK_EQUAL(-40, t.score(1));
}
