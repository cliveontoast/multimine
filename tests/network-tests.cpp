/** Rulebook section 6: hosting, joining and leaving */
#include "programs.h"
#include "checks.h"

static Program* newHost(){
	Program* host = startProgram();
	host->host();
	return host;
}

static Program* newJoiner(const char* place = "localhost"){
	Program* joiner = startProgram();
	joiner->join(place);
	return joiner;
}

static int listed(Program* p){
	return (int)SendDlgItemMessage(p->chatWindow(), IDC_LIST_PLAYERS, LB_GETCOUNT, 0, 0);
}

TEST("NET-1", "The host plays too, and is player 1"){
	Program* host = newHost();
	CHECK_EQUAL(1, host->number());
	CHECK_EQUAL(2, newJoiner()->number());
	CHECK_EQUAL(2, listed(host));
}

TEST("NET-2", "The defaults: 4 players, port 14988, and a name"){
	Program* host = startProgram();
	host->openServerWindow();
	CHECK_EQUAL(string("4"), textOf(host->hWndServer, IDC_EDIT_MAX_PLAYERS));
	CHECK_EQUAL(string("14988"), textOf(host->hWndServer, IDC_EDIT_PORT));
	CHECK_EQUAL(string("A nameless server"), textOf(host->hWndServer, IDC_EDIT_NAME));
	typeText(host->hWndServer, IDC_EDIT_MAX_PLAYERS, "123");
	CHECK_EQUAL(string("12"), textOf(host->hWndServer, IDC_EDIT_MAX_PLAYERS));
	typeText(host->hWndServer, IDC_EDIT_NAME, "Clive's");
	typeText(host->hWndServer, IDC_EDIT_PORT, "2003");
	host->startServer();
	Program* joiner = newJoiner("localhost:2003");
	CHECK_EQUAL(2, joiner->number());
	char title[100];
	GetWindowText(joiner->hWndClientChat, title, 100);
	CHECK_EQUAL(string("Connected to -= Clive's =-"), string(title));
}

TEST("NET-3", "Versions must match, and joiners get the lowest free number"){
	Program* host = newHost();
	Bot old("Old");
	old.dial();
	settle();
	old.introduce(28);
	settle();
	CHECK(old.denied && !old.connected);
	CHECK_EQUAL((int)Network::dr_version_mismatch, old.denyReason);
	CHECK_EQUAL(MULTI_MINE_VERSION, old.denyInformation);
	Bot strange("Strange");
	strange.dial();
	settle();
	strange.introduce(MULTI_MINE_VERSION, 1);
	settle();
	CHECK_EQUAL((int)Network::dr_invalid_hash, strange.denyReason);

	Bot* two = joinBot("Two");
	Bot* three = joinBot("Three");
	CHECK_EQUAL(3, three->number);
	two->hangUp();
	settle();
	CHECK_EQUAL(2, joinBot("Again")->number);

	host->gcs->server_hash = SERVER_HASH(28, 1); // now it is an old server
	Program* joiner = newJoiner();
	CHECK(fakeWindows.saw("The server uses an older version"));
	CHECK(joiner->gcc->net == NULL);
}

TEST("NET-5", "Scores go back to 0 at the start of each game"){
	Program* server = startServerAlone(2);
	Bot* one = joinBot();
	Bot* two = joinBot();
	deal(server, "*..*..*");
	one->flag(0, 0);
	two->flag(3, 0);
	settle();
	server->stopGame();
	CHECK_EQUAL(5, server->gcs->players[1].score);
	CHECK_EQUAL(5, server->gcs->players[2].score);
	server->begin();
	CHECK_EQUAL(0, server->gcs->players[1].score);
	CHECK_EQUAL(0, server->gcs->players[2].score); // the last player too
}

TEST("NET-6", "The flags and cells of a player who left belong to nobody"){
	Program* host = newHost();
	Bot* bot = joinBot();
	deal(host, "*..*..*");
	COLORREF grey = host->gui->cBg->ToCOLORREF();
	bot->open(1, 0);
	bot->flag(2, 0);
	bot->flag(3, 0);
	settle();
	CHECK(!host->cellLooksLike(1, 0, IDB_CELL_ONE, grey, 0)); // it has the bot's tint
	bot->hangUp();
	settle();
	CHECK_EQUAL(string(".0AA..."), host->cells());
	host->rightClick(2, 0);
	CHECK_EQUAL(string(".0AA..."), host->cells());
	host->leftClick(2, 0);
	CHECK_EQUAL(string(".01A..."), host->cells());
	CHECK_EQUAL(10 + 1, host->gcs->players[2].score); // nothing more to pay
}

TEST("NET-7", "If the host leaves, the game is over for everyone"){
	Program* host = newHost();
	Program* joiner = newJoiner();
	Bot* bot = joinBot();
	deal(host, "*..*..*");
	fakeWindows.messageBoxes.clear();
	host->leave();
	CHECK_EQUAL(2, (int)fakeWindows.messageBoxes.size()); // the joiner, and the host's own player
	CHECK(fakeWindows.saw("Server closed"));
	CHECK(joiner->gcc->net == NULL && joiner->gcc->practice);
	CHECK(host->gcc->net == NULL && host->gcc->practice);
	CHECK(!bot->connected);

	host->host(); // and the port is free again
	CHECK(host->gcs != NULL);
	Program* other = newJoiner();
	fakeWindows.messageBoxes.clear();
	host->crash();
	CHECK(fakeWindows.saw("Server closed"));
	CHECK(other->gcc->practice);
}

static void changePlayer(Program* p, const char* name, int colour){
	switchTo(p);
	SendMessage(p->hWndMain, WM_COMMAND, IDM_CLIENT_PLAYERSETTINGS, 0);
	FakeDialog* d = fakeWindows.dialog(IDD_PLAYERSETTINGS);
	CHECK(d != NULL);
	HWND dialog = d->hWnd;
	if(name != NULL)
		typeText(dialog, IDC_NAME, name);
	if(colour >= 0)
		SendDlgItemMessage(dialog, IDC_COLOUR, CB_SETCURSEL, colour, 0);
	press(dialog, IDOK);
	if(IsWindow(dialog)) // it doesn't like the name
		press(dialog, IDCANCEL);
	settle();
}

TEST("NET-8", "Names can always change, colours not during a network game, and a name can't be empty"){
	Program* host = newHost();
	Program* joiner = newJoiner();
	Bot* bot = joinBot();
	changePlayer(joiner, "Dora", 4); // red
	CHECK_EQUAL(string("Dora"), bot->names[2]);
	CHECK_EQUAL(string("Dora"), string(host->gcc->players[2].name));
	CHECK_EQUAL(RGB(255, 0, 0), bot->colours[2]);
	CHECK_EQUAL(RGB(255, 0, 0), host->gcc->players[2].colour->ToCOLORREF());
	host->begin();
	changePlayer(joiner, "Emma", 26); // blue
	CHECK_EQUAL(string("Emma"), bot->names[2]);
	CHECK_EQUAL(RGB(255, 0, 0), bot->colours[2]);
	CHECK_EQUAL(RGB(255, 0, 0), joiner->gcc->players[0].colour->ToCOLORREF());
	changePlayer(joiner, "", -1);
	CHECK(fakeWindows.saw("Your chosen name... is so small!"));
	CHECK_EQUAL(string("Emma"), string(joiner->gcc->players[0].name));
	changePlayer(host, "Emma", -1); // two players may share a name
	CHECK_EQUAL(string("Emma"), bot->names[1]);
}

TEST("NET-9", "The settings lock during a game, and the scoring boxes lock for Death match"){
	static const int boxes[] = {IDC_COMBO_SIZE, IDC_COMBO_GAME_TYPE, IDC_COMBO_TRUST, IDC_EDIT_WIDTH, IDC_EDIT_HEIGHT, IDC_EDIT_MINES,
		IDC_EDIT_SCORE_FLAGGED_CELL, IDC_EDIT_SCORE_REVEAL_MINE, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY,
		IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, IDC_EDIT_SCORE_MULTIPLIER};
	Program* host = newHost();
	Program* joiner = newJoiner();
	int i;
	for(i = 0; i < 11; i++)
		CHECK(!isLocked(host->hWndServer, boxes[i]));
	for(i = 0; i < 11; i++)
		CHECK(isLocked(joiner->hWndClientChat, boxes[i]));
	host->choose(IDC_COMBO_GAME_TYPE, TOURNAMENT);
	CHECK(!isLocked(host->hWndServer, IDC_EDIT_SCORE_FLAGGED_CELL));
	host->choose(IDC_COMBO_GAME_TYPE, DEATHMATCH);
	for(i = 6; i < 11; i++)
		CHECK(isLocked(host->hWndServer, boxes[i]));
	host->startGame();
	for(i = 0; i < 11; i++)
		CHECK(isLocked(host->hWndServer, boxes[i]));
	host->countdownIsOver();
	host->stopGame();
	for(i = 0; i < 11; i++)
		CHECK(!isLocked(host->hWndServer, boxes[i]));
}

TEST("NET-10", "Chat goes to everyone, up to 99 characters, and the server says who it is from"){
	Program* host = newHost();
	Program* joiner = newJoiner();
	Bot* bot = joinBot("Carol");
	joiner->gcc->changeMyName("Bob");
	settle();
	joiner->say("hello there");
	CHECK(host->chatHas("Bob: hello there"));
	CHECK(joiner->chatHas("Bob: hello there"));
	CHECK(bot->chatHas("hello there"));
	CHECK_EQUAL(2, bot->chatFrom.back());
	CHECK_EQUAL(string(""), textOf(joiner->hWndClientChat, IDC_EDIT_CHAT));
	host->say(string(150, 'x').c_str());
	CHECK_EQUAL(string(99, 'x'), bot->chat.back());
	bot->say("me too");
	settle();
	CHECK(host->chatHas("Carol: me too"));
}

TEST("NET-11", "A place is a name, or a name and a port"){
	Program* host = startProgram();
	host->openServerWindow();
	typeText(host->hWndServer, IDC_EDIT_PORT, "15000");
	host->startServer();
	CHECK_EQUAL(2, newJoiner("localhost:15000")->number());

	fakeWindows.messageBoxes.clear();
	Program* wrong = newJoiner("localhost"); // port 14988
	CHECK(fakeWindows.saw("on port 14988"));
	CHECK(wrong->gcc->net == NULL);

	fakeWindows.messageBoxes.clear();
	Program* lost = newJoiner("nowhere");
	CHECK(fakeWindows.saw("The host address 'nowhere' could not be found"));
	press(lost->hWndClient, ID_JOIN); // the button still works
}

static string joinList(Program* p){
	p->openJoinWindow();
	string places;
	int count = (int)SendDlgItemMessage(p->hWndClient, IDC_COMBO_SERVER_LOCATION, CB_GETCOUNT, 0, 0);
	for(int i = 0; i < count; i++){
		char place[CHAT_MAX+1];
		SendDlgItemMessage(p->hWndClient, IDC_COMBO_SERVER_LOCATION, CB_GETLBTEXT, i, (LPARAM)place);
		places += string(place) + " ";
	}
	SendMessage(p->hWndClient, WM_CLOSE, 0, 0);
	settle();
	return places;
}

TEST("NET-12", "The join list has the recent places"){
	Program* host = newHost();
	Program* joiner = newJoiner("somewhere");
	CHECK_EQUAL(2, joiner->number());
	joiner->leave();
	string places = joinList(joiner);
	CHECK(places.find("somewhere") != string::npos);
	CHECK(places.find("toast.hopto.org") != string::npos);
	CHECK(host->gcs != NULL);
}

TEST("NET-13", "Everyone gets the leftover test message before connecting"){
	newHost();
	CHECK_EQUAL(1, (int)fakeWindows.messageBoxes.size());
	CHECK(fakeWindows.saw("This client successfully connected to server (above)"));
	newJoiner("nobody-is-there:99"); // and also when it isn't true
	CHECK_EQUAL(string("nobody-is-there"), fakeWindows.messageBoxes[1].title);
}

TEST("NET-14", "The host's changes show live to the others"){
	Program* host = newHost();
	Program* joiner = newJoiner();
	HWND window = joiner->hWndClientChat;
	host->choose(IDC_COMBO_SIZE, EXPERT);
	settle();
	CHECK_EQUAL(string("30"), textOf(window, IDC_EDIT_WIDTH));
	CHECK_EQUAL(string("99"), textOf(window, IDC_EDIT_MINES));
	typeText(host->hWndServer, IDC_EDIT_MINES, "77");
	typeText(host->hWndServer, IDC_EDIT_SCORE_MULTIPLIER, "1.5");
	typeText(host->hWndServer, IDC_EDIT_SCORE_FLAGGED_CELL, "3");
	host->choose(IDC_COMBO_GAME_TYPE, THREE_BEE_VEE);
	host->choose(IDC_COMBO_TRUST, FULL_TRUST);
	settle();
	CHECK_EQUAL(string("77"), textOf(window, IDC_EDIT_MINES));
	CHECK_EQUAL(string("1.5"), textOf(window, IDC_EDIT_SCORE_MULTIPLIER));
	CHECK_EQUAL(string("3"), textOf(window, IDC_EDIT_SCORE_FLAGGED_CELL));
	CHECK_EQUAL((int)THREE_BEE_VEE, SendDlgItemMessage(window, IDC_COMBO_GAME_TYPE, CB_GETCURSEL, 0, 0));
	CHECK_EQUAL((int)FULL_TRUST, SendDlgItemMessage(window, IDC_COMBO_TRUST, CB_GETCURSEL, 0, 0));
	CHECK_EQUAL(string("Score for each 3BV"), textOf(host->hWndServer, IDC_LABEL_MULTIPLIER_OR_3B));
	CHECK_EQUAL(string("Multiplier For Neighbouring Mines"), textOf(window, IDC_LABEL_MULTIPLIER_OR_3B));

	Program* later = newJoiner(); // and someone who joins now sees them too
	CHECK_EQUAL(string("77"), textOf(later->hWndClientChat, IDC_EDIT_MINES));
	CHECK_EQUAL(string("1.5"), textOf(later->hWndClientChat, IDC_EDIT_SCORE_MULTIPLIER));
}

TEST("NET-15", "A player who comes back starts at 0"){
	Program* host = newHost();
	Bot* bot = joinBot();
	deal(host, "*..*..*");
	bot->flag(0, 0);
	settle();
	bot->hangUp();
	settle();
	CHECK_EQUAL(5, host->gcs->players[2].score);
	CHECK_EQUAL(2, joinBot()->number);
	CHECK_EQUAL(0, host->gcs->players[2].score);
	CHECK_EQUAL(0, host->scoreShown(2));
}

TEST("NET-16", "A broken connection removes the player when Windows reports it"){
	Program* host = newHost();
	Bot* bot = joinBot();
	CHECK_EQUAL(2, listed(host));
	fakeNetwork.breakConnection(host->gcs->net->myConnections[1]->sock, WSAECONNRESET);
	settle();
	CHECK_EQUAL(1, listed(host));
	CHECK(!bot->connected);
	CHECK(host->gcc->net != NULL); // and nobody else
}

TEST("NET-17", "Messages go out in the order of the player numbers"){
	Program* server = startServerAlone(3);
	Bot* bots[3];
	int i;
	for(i = 0; i < 3; i++)
		bots[i] = joinBot();
	deal(server, "*..*");
	fakeNetwork.record = true;
	bots[2]->open(1, 0);
	fakeNetwork.senders.clear();
	settle();
	CHECK_EQUAL(9, (int)fakeNetwork.senders.size()); // the cell, the answer and the score, to each
	for(i = 0; i < 9; i++)
		CHECK(fakeNetwork.senders[i] == server->gcs->net->myConnections[i % 3]->sock);
}

TEST("NET-18", "Ports up to 65535, and at least 1 player"){
	Program* host = startProgram();
	host->openServerWindow();
	typeText(host->hWndServer, IDC_EDIT_PORT, "65536");
	host->startServer();
	CHECK(host->gcs == NULL);
	typeText(host->hWndServer, IDC_EDIT_PORT, "65535");
	typeText(host->hWndServer, IDC_EDIT_MAX_PLAYERS, "0");
	host->startServer();
	CHECK(host->gcs == NULL);
	CHECK(fakeWindows.saw("Please allow at least 1 player"));
	typeText(host->hWndServer, IDC_EDIT_MAX_PLAYERS, "");
	host->startServer();
	CHECK(host->gcs == NULL);
	typeText(host->hWndServer, IDC_EDIT_MAX_PLAYERS, "1");
	host->startServer();
	CHECK(host->gcs != NULL);
	CHECK_EQUAL(1, host->number());

	Program* same = startProgram(); // a port can only be used once
	same->openServerWindow();
	typeText(same->hWndServer, IDC_EDIT_PORT, "65535");
	same->startServer();
	CHECK(same->gcs == NULL);
	CHECK(fakeWindows.saw("Failed to bind the socket to port"));
}

TEST("NET-19", "A full server says so, and you can try again"){
	Program* host = startProgram();
	host->openServerWindow();
	typeText(host->hWndServer, IDC_EDIT_MAX_PLAYERS, "2");
	host->startServer();
	Bot* bot = joinBot();
	Program* joiner = newJoiner();
	CHECK(fakeWindows.saw("The server now has 2 players and is full"));
	CHECK(joiner->gcc->net == NULL);
	bot->hangUp();
	settle();
	press(joiner->hWndClient, ID_JOIN);
	settle();
	CHECK_EQUAL(2, joiner->number());
}

TEST("NET-20", "Joining during a game means waiting for the next one"){
	Program* host = newHost();
	deal(host, "*..*..*");
	Program* late = newJoiner();
	CHECK(late->chatHas("A game is being played. You will be in the next one."));
	Bot* bot = joinBot();
	bot->open(1, 0);
	settle();
	CHECK_EQUAL(string("......."), host->cells());
	CHECK_EQUAL(0, host->gcs->players[3].score);
	host->leftClick(1, 0);
	CHECK(late->gcc->practice);
	host->stopGame();
	host->begin();
	CHECK_EQUAL(string("......."), late->cells());
	late->leftClick(1, 0);
	CHECK_EQUAL(string(".2....."), host->cells());
}

TEST("BUG-9", "The server only accepts open, flag and chord, inside the field"){
	Program* server = startServerAlone(1);
	Bot* bot = joinBot();
	deal(server, "*..*");
	bot->click(1, 0, GUI::ma_left_down);
	bot->click(1, 0, GUI::ma_middle_down);
	bot->click(1, 0, GUI::ma_mouse_move);
	bot->click(1, 0, 99);
	bot->open(-1, 0);
	bot->open(4, 0);
	bot->open(0, 1);
	bot->flag(1, 100000);
	settle();
	CHECK_EQUAL(string("...."), bot->cells());
	CHECK_EQUAL((int)Cell::untouched, server->gcs->mf->cells(1, 0)->cState);
	CHECK_EQUAL(8, bot->answered);
	CHECK(bot->connected);
}

TEST("BUG-16", "Connections that were refused don't use up places"){
	Program* host = newHost();
	for(int i = 0; i < 10; i++){
		Bot b("Refused");
		b.dial();
		settle();
		b.introduce(28);
		settle();
		CHECK(b.denied);
	}
	CHECK_EQUAL(2, joinBot()->number);
	CHECK_EQUAL(2, listed(host));
}

TEST("BUG-17", "A bad message only drops the connection that sent it"){
	Program* host = newHost();
	Bot* good = joinBot();
	Bot* bad = joinBot();
	int nonsense = 12345;
	bad->tellRaw(&nonsense, 4);
	settle();
	CHECK(!bad->connected);
	CHECK(good->connected);
	CHECK_EQUAL(2, listed(host));
	Bot stranger("Stranger"); // the same before joining
	stranger.dial();
	settle();
	stranger.tellRaw(&nonsense, 4);
	settle();
	CHECK(!stranger.connected);
	good->say("still here");
	settle();
	CHECK(host->chatHas("still here"));
}

TEST("BUG-18", "The host can stop the server during the 5 seconds"){
	Program* host = newHost();
	Program* joiner = newJoiner();
	host->startGame();
	press(host->hWndServer, IDB_START_STOP_SERVER);
	settle();
	CHECK(host->gcs == NULL);
	host->countdownIsOver(); // the timer had gone off already
	CHECK(joiner->gcc->practice);
	CHECK_EQUAL(0, (int)fakeWindows.dialogs.size());
	host->startServer();
	CHECK(host->gcs != NULL);
}

TEST("BUG-22", "The right name goes off the list when a player leaves"){
	Program* host = newHost();
	joinBot("Same");
	Bot* three = joinBot("Same");
	joinBot("Same");
	three->hangUp();
	settle();
	CHECK_EQUAL(3, listed(host));
	for(int i = 0; i < 3; i++)
		CHECK(SendDlgItemMessage(host->hWndServer, IDC_LIST_PLAYERS, LB_GETITEMDATA, i, 0) != 3);
}

TEST("BUG-28", "Names and messages without an end don't do any harm"){
	Program* host = newHost();
	Bot* bot = joinBot("Carol");
	Network::mmpMSG_client_change_name name;
	memset(&name, 'n', sizeof(name));
	bot->tell(Network::mmp_client_change_name, &name);
	Network::mmpMSG_chat_message chat;
	memset(&chat, 'c', sizeof(chat));
	bot->tell(Network::mmp_client_chat_message, &chat);
	settle();
	CHECK_EQUAL(string(NAME_MAX-1, 'n'), string(host->gcc->players[2].name));
	CHECK(host->chatHas((string(NAME_MAX-1, 'n') + ": " + string(CHAT_MAX-1, 'c')).c_str()));
}

TEST("BUG-29", "A slow connection, where messages arrive in small pieces"){
	Program* host = newHost();
	Program* joiner = newJoiner();
	fakeNetwork.mostPerSend = 7;
	fakeNetwork.roomPerSocket = 50;
	fakeNetwork.anyOrder = true;
	host->choose(IDC_COMBO_TRUST, FULL_TRUST);
	host->board(16, 16, 20, 3);
	host->begin();
	for(int i = 0; i < 40; i++){
		joiner->mouseOnCell(WM_LBUTTONDOWN, i % 16, i / 3);
		joiner->mouseOnCell(WM_LBUTTONUP, i % 16, i / 3);
		host->mouseOnCell(WM_LBUTTONDOWN, i % 16, 15 - i / 3);
		host->mouseOnCell(WM_LBUTTONUP, i % 16, 15 - i / 3);
	}
	settle();
	CHECK(joiner->gcc->net != NULL);
	CHECK_EQUAL(host->cells(), joiner->cells());
	CHECK_EQUAL(host->scoreShown(0), joiner->scoreShown(1));
}

TEST("BUG-31", "Only the typed address counts, not what was in memory after it"){
	newHost();
	for(int i = 0; i < 5; i++){
		Program* joiner = newJoiner("a-place-that-is-somewhat-longer:1");
		CHECK(joiner->gcc->net == NULL);
		SetDlgItemText(joiner->hWndClient, IDC_COMBO_SERVER_LOCATION, "localhost");
		press(joiner->hWndClient, ID_JOIN);
		settle();
		CHECK_EQUAL(2, joiner->number());
		joiner->leave();
	}
}
