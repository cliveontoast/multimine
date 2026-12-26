/** Rulebook section 5: the start and the end of a game */
#include "programs.h"
#include "checks.h"

/** Player 1 is a real program and hosts, player 2 is a real program, and player 3 is a bot */
namespace {

struct Three {
	Program *host, *joiner;
	Bot* bot;
	Three(){
		host = startProgram();
		host->gcc->changeMyName("Alice");
		host->host();
		joiner = startProgram();
		joiner->gcc->changeMyName("Bob");
		joiner->join("localhost");
		bot = joinBot("Carol");
	}
	int score(int player){ return host->gcs->players[player].score; }
};

}

TEST("START-1", "Only the host starts, and one player is enough"){
	Program* host = startProgram();
	host->host();
	Program* joiner = startProgram();
	joiner->join("localhost");
	CHECK_EQUAL(string("Ready"), textOf(joiner->chatWindow(), IDB_START_STOP_GAME));
	press(joiner->chatWindow(), IDB_START_STOP_GAME); // does nothing
	settle();
	CHECK(!host->gcs->starting);
	joiner->leave();
	host->begin();
	CHECK(!host->gcs->endGame);
}

TEST("START-2", "The server sends the board, and every player answers with a checksum"){
	Three t;
	t.bot->answersBoard = false;
	t.host->board(12, 8, 9, 55);
	t.host->choose(IDC_COMBO_GAME_TYPE, TOURNAMENT);
	t.host->startGame();
	CHECK_EQUAL(12, t.bot->game.width);
	CHECK_EQUAL(8, t.bot->game.height);
	CHECK_EQUAL(9, t.bot->game.mines);
	CHECK_EQUAL((int)TOURNAMENT, t.bot->game.game_type);
	CHECK_EQUAL((int)ZERO_TRUST, t.bot->game.trust);
	CHECK(t.host->gcs->isPlaying(1));
	CHECK(t.host->gcs->isPlaying(2));
	CHECK(!t.host->gcs->isPlaying(3)); // hasn't answered
}

TEST("START-3", "Players see Get ready, and its Cancel button leaves the server"){
	Three t;
	t.host->startGame();
	CHECK_EQUAL(2, (int)fakeWindows.dialogs.size()); // one on each computer
	CHECK(t.joiner->gcc->hWndGameBeginning != NULL);
	press(t.joiner->gcc->hWndGameBeginning, IDC_CANCEL);
	settle();
	CHECK_EQUAL(1, (int)fakeWindows.dialogs.size());
	CHECK(t.joiner->gcc->net == NULL);
	CHECK(t.host->gcs->players[2].playerNo != 2);
	t.host->countdownIsOver();
	CHECK_EQUAL(0, (int)fakeWindows.dialogs.size());
}

TEST("START-4", "The wait is 5 seconds. Whoever hasn't answered by then is dropped"){
	Three t;
	t.bot->answersBoard = false;
	t.host->startGame();
	FakeTimer* timer = fakeWindows.timer(t.host->hWndServer, ID_GAME_START_TIMER);
	CHECK(timer != NULL && timer->milliseconds == 5000);
	CHECK(t.host->gcs->endGame); // clicks don't count yet
	t.joiner->mouseOnCell(WM_RBUTTONDOWN, 0, 0);
	t.joiner->mouseOnCell(WM_RBUTTONUP, 0, 0);
	settle();
	CHECK_EQUAL('.', t.joiner->cells()[0]);
	t.host->countdownIsOver();
	CHECK(!t.host->gcs->endGame);
	CHECK(!t.bot->connected);
	CHECK(t.joiner->gcc->net != NULL);
	CHECK(fakeWindows.timer(t.host->hWndServer, ID_GAME_START_TIMER) == NULL);
	t.host->stopGame();

	t.host->startGame();
	t.host->stopGame(); // cancels it
	CHECK(!t.host->gcs->starting);
	CHECK(fakeWindows.timer(t.host->hWndServer, ID_GAME_START_TIMER) == NULL);
	CHECK_EQUAL(0, (int)fakeWindows.dialogs.size());
}

TEST("START-5", "At the start: scores of 0, a smile, Game On!, and the game comes to the front"){
	Three t;
	deal(t.host, "*..*..*");
	t.joiner->leftClick(1, 0);
	t.joiner->rightClick(0, 0);
	t.host->stopGame();
	CHECK_EQUAL(6, t.joiner->scoreShown(0));
	CHECK_EQUAL(string(""), textOf(t.joiner->chatWindow(), IDC_STATIC_GAME_ON));
	fakeWindows.foreground = NULL;
	t.host->begin();
	CHECK_EQUAL(0, t.joiner->scoreShown(0));
	CHECK_EQUAL(0, t.host->scoreShown(2));
	CHECK_EQUAL(0, t.joiner->shown(t.joiner->gui->bgui));
	CHECK_EQUAL((int)Smilie::Smile, t.joiner->smiley());
	CHECK_EQUAL(string("Game On!"), textOf(t.joiner->chatWindow(), IDC_STATIC_GAME_ON));
	CHECK(fakeWindows.foreground == t.joiner->hWndMain || fakeWindows.foreground == t.host->hWndMain);
}

TEST("END-1", "The game ends when every safe cell is open. Mines don't need flags"){
	Three t;
	deal(t.host, "*..*");
	t.bot->open(1, 0);
	settle();
	CHECK(!t.host->gcs->endGame);
	t.bot->open(2, 0);
	settle();
	CHECK(t.host->gcs->endGame);
	CHECK(!t.bot->gameOn);
	CHECK(t.joiner->gcc->endGame);
}

TEST("END-2", "A safe cell under a flag still has to be opened"){
	Three t;
	deal(t.host, "*..*");
	t.bot->flag(1, 0);
	settle();
	t.host->leftClick(2, 0);
	CHECK(!t.host->gcs->endGame);
	t.host->leftClick(1, 0);
	CHECK(t.host->gcs->endGame);
	CHECK_EQUAL(5 - 30, t.score(3)); // and not another 40
}

TEST("BUG-32", "When every cell is open or flagged the game ends, and wrong flags are shown and paid for"){
	Three t;
	for(int mode = DEATHMATCH; mode <= THREE_BEE_VEE; mode++){
		deal(t.host, "*..*", mode);
		t.bot->flag(1, 0);
		t.bot->flag(0, 0);
		settle();
		t.host->leftClick(2, 0);
		CHECK(!t.host->gcs->endGame); // the last mine is still closed, without a flag
		int before = t.score(3);
		t.joiner->rightClick(3, 0);
		CHECK(t.host->gcs->endGame);
		CHECK_EQUAL(before - 40, t.score(3));
		CHECK_EQUAL(string("Dd1C"), t.host->cells());
		CHECK_EQUAL(string("Dd1C"), t.joiner->cells());
		CHECK_EQUAL(1, t.joiner->shown(t.joiner->gui->lgui));
		CHECK_EQUAL((int)Smilie::Shades, t.joiner->smiley());
	}

	// in zero trust the joiner's program finds out from the host which flags are wrong
	t.host->choose(IDC_COMBO_GAME_TYPE, DEATHMATCH);
	t.host->choose(IDC_COMBO_TRUST, ZERO_TRUST);
	t.host->board(5, 1, 2, 1);
	t.host->begin();
	string shouldBe;
	for(int x = 0; x < 5; x++){
		CHECK(!t.host->gcs->endGame);
		shouldBe += t.host->gcs->mf->cells(x, 0)->isBomb ? 'C' : 'c';
		t.joiner->rightClick(x, 0);
	}
	CHECK(t.host->gcs->endGame);
	CHECK_EQUAL(shouldBe, t.joiner->cells());
	CHECK_EQUAL(5*5 - 3*40, t.score(2));
}

TEST("END-3", "The order at the end: wrong flags, clicks stop, final scores, the winner"){
	Three t;
	deal(t.host, "*..*..*");
	t.bot->flag(1, 0);
	settle();
	t.bot->messages.clear();
	t.host->stopGame();
	static const int order[] = {Network::mmp_server_broadcast_cells, Network::mmp_server_broadcast_end_game,
		Network::mmp_server_broadcast_player_change_score, Network::mmp_server_broadcast_player_change_score,
		Network::mmp_server_broadcast_player_change_score,
		Network::mmp_server_broadcast_winner, Network::mmp_server_broadcast_winner}; // two players share it
	CHECK(vector<int>(order, order + 7) == t.bot->messages);
}

TEST("END-4", "Stop game takes the wrong flag penalties too"){
	Three t;
	t.host->set(IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, 11);
	deal(t.host, "*..*..*", TOURNAMENT);
	t.host->rightClick(1, 0);
	t.host->rightClick(2, 0);
	t.bot->flag(0, 0); // a right one costs nothing
	settle();
	t.host->stopGame();
	CHECK_EQUAL(-22, t.score(1));
	CHECK_EQUAL(0, t.score(3));
	CHECK_EQUAL(-22, t.host->scoreShown(0));
	CHECK_EQUAL(-22, t.joiner->scoreShown(1));
}

TEST("END-5", "At the end wrong flags are shown and mines are not, and the chat names the winner"){
	Three t;
	deal(t.host, "*..*..*");
	t.bot->flag(1, 0);
	t.bot->flag(3, 0);
	settle();
	t.host->stopGame();
	CHECK_EQUAL(string(".d.D..."), t.host->cells());
	CHECK_EQUAL(string(".d.D..."), t.joiner->cells());
	CHECK(t.joiner->chatHas("System: "));
	CHECK(t.joiner->chatHas("shares first place with 0 points"));
}

TEST("END-6", "There is no time limit"){
	Three t;
	deal(t.host, "*..*..*");
	for(int second = 0; second < 2000; second++)
		t.host->aSecondPasses();
	settle();
	CHECK(!t.host->gcs->endGame);
	CHECK_EQUAL(0, t.score(1));
}

TEST("END-7", "A player who leaves never ends the game"){
	Three t;
	deal(t.host, "*..*");
	t.bot->flag(2, 0);
	settle();
	t.host->leftClick(1, 0);
	t.bot->hangUp();
	settle();
	t.joiner->leave();
	CHECK(!t.host->gcs->endGame);
	t.host->leftClick(2, 0);
	CHECK(t.host->gcs->endGame);
}

TEST("END-8", "Players who left pay no end penalty"){
	Three t;
	deal(t.host, "*..*..*");
	t.bot->flag(1, 0);
	settle();
	t.bot->hangUp();
	settle();
	t.host->stopGame();
	CHECK_EQUAL(5, t.score(3));
}

TEST("NEW-2", "Zero trust: a player's program has no mines in it. Full trust: it has them all"){
	Three t;
	for(int trust = ZERO_TRUST; trust <= FULL_TRUST; trust++){
		t.host->choose(IDC_COMBO_TRUST, trust);
		t.host->board(10, 10, 30, 4321);
		t.host->begin();
		int mines = 0;
		for(int i = 0; i < 100; i++)
			mines += t.joiner->gcc->mf->cells(i % 10, i / 10)->isBomb;
		CHECK_EQUAL(trust == ZERO_TRUST ? 0 : 30, mines);
		CHECK_EQUAL(70, t.joiner->shown(t.joiner->gui->lgui)); // the number of mines is no secret
		for(int x = 0; x < 10; x++){
			t.joiner->leftClick(x, x);
			t.host->rightClick(x, 9 - x);
		}
		CHECK_EQUAL(t.host->cells(), t.joiner->cells());
		CHECK_EQUAL(t.host->cells(), t.bot->cells());
		CHECK(isLocked(t.host->hWndServer, IDC_COMBO_TRUST)); // no changing during a game
		t.host->stopGame();
	}
}

TEST("NEW-3", "The chat names the winner, and everyone who shares first place"){
	Three t;
	deal(t.host, "*..*");
	t.joiner->leftClick(1, 0);
	t.joiner->rightClick(0, 0);
	t.bot->open(2, 0);
	settle();
	CHECK(t.host->chatHas("System: Bob wins with 6 points"));
	CHECK(t.joiner->chatHas("System: Bob wins with 6 points"));

	deal(t.host, "*..*");
	t.joiner->leftClick(1, 0);
	t.bot->open(2, 0);
	settle();
	CHECK(t.host->chatHas("System: Bob shares first place with 1 point"));
	CHECK(t.host->chatHas("System: Carol shares first place with 1 point"));
	CHECK(!t.host->chatHas("Alice shares"));

	// a negative score can win, and someone who left can't
	deal(t.host, "*..*");
	t.host->rightClick(1, 0); // 5, and then -40
	t.joiner->leave();
	t.bot->open(2, 0);
	settle();
	t.bot->hangUp();
	settle();
	t.host->stopGame();
	CHECK(t.host->chatHas("System: Alice wins with -35 points"));
}

TEST("NEW-4", "Wrong flags get their own picture, in the owner's colour, or grey"){
	Three t;
	deal(t.host, "*..*..*");
	t.joiner->rightClick(1, 0);
	t.bot->flag(2, 0);
	t.bot->flag(3, 0);
	settle();
	t.bot->hangUp();
	settle();
	t.host->stopGame();
	COLORREF grey = t.host->gui->cBg->ToCOLORREF();
	CHECK(t.host->cellLooksLike(1, 0, IDB_CELL_FALSE_BOMB, grey, t.host->gcc->players[2].colour->ToCOLORREF()));
	CHECK(t.joiner->cellLooksLike(1, 0, IDB_CELL_FALSE_BOMB, grey, t.joiner->gcc->players[0].colour->ToCOLORREF()));
	CHECK(t.host->cellLooksLike(2, 0, IDB_CELL_FALSE_BOMB, grey, RGB(128, 128, 128)));
	CHECK(t.host->cellLooksLike(3, 0, IDB_CELL_FLAG, grey, RGB(128, 128, 128))); // this one was right
	CHECK(t.host->cellLooksLike(0, 0, 0, grey, 0)); // a mine that nobody found
}

TEST("NEW-6", "Stopping in the 5 seconds, or stopping the server, scores nothing and names nobody"){
	Three t;
	t.host->startGame();
	t.host->stopGame();
	CHECK(!t.host->chatHas("first place") && !t.host->chatHas("wins with"));
	CHECK(t.bot->scores.empty());
	deal(t.host, "*..*..*");
	t.bot->flag(1, 0);
	settle();
	press(t.host->hWndServer, IDB_START_STOP_SERVER);
	settle();
	CHECK_EQUAL(5, t.bot->scores[3]);
	CHECK(t.bot->winners.empty());
}

TEST("NEW-8", "A wrong flag doesn't count as an open cell while another cell is closed"){
	Three t;
	deal(t.host, "*.*");
	t.host->rightClick(1, 0);
	t.host->rightClick(0, 0);
	CHECK(!t.host->gcs->endGame);
	CHECK_EQUAL(1, t.host->shown(t.host->gui->lgui));
	t.host->rightClick(1, 0);
	t.host->leftClick(1, 0);
	CHECK(t.host->gcs->endGame);
	CHECK_EQUAL(5 + 2, t.score(1)); // no 40 to pay
}

TEST("NEW-10", "Everyone who played gets sunglasses, but not after a cancelled start"){
	Three t;
	t.host->startGame();
	Program* late = startProgram();
	late->join("localhost");
	t.host->stopGame();
	CHECK_EQUAL((int)Smilie::Smile, t.host->smiley());

	deal(t.host, "*..*");
	late->leave();
	t.joiner->leftClick(1, 0);
	late->join("localhost"); // sits this one out
	t.joiner->leftClick(2, 0);
	CHECK(t.host->gcs->endGame);
	CHECK_EQUAL((int)Smilie::Shades, t.host->smiley()); // also without winning
	CHECK_EQUAL((int)Smilie::Shades, t.joiner->smiley());
	CHECK_EQUAL((int)Smilie::Smile, late->smiley());
	t.host->begin();
	CHECK_EQUAL((int)Smilie::Smile, t.host->smiley());
	t.host->stopGame();
	CHECK_EQUAL((int)Smilie::Shades, late->smiley());
}
