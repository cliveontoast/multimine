#include "GameControllerClient.h"

char* GameControllerClient::recent_servers_file = "Servers.nfo";
char* GameControllerClient::last_player_file = "Player.nfo";



GameControllerClient::GameControllerClient(HWND _hWnd, BOOL bMenu, DWORD dwStyle, DWORD dwExStyle):
GameController(_hWnd){

	hWnd = _hWnd;
	hWndClient = NULL;
	hWndGameBeginning = NULL;
	gameBeginning = false;
	playing = false;
	lastSerial = 0;
	catchingUp = false;

	s = new Smilie(this);
	gui = new GUI(hWnd, this, bMenu, dwStyle, dwExStyle);

	gui->addTimer(ddgt);
	gui->addSmilie(s);
	gui->addBombCounter(ddbc);
	ddcl = new DigitalDisplay(3, 0);
	gui->addCellsLeft(ddcl);
	gui->addTopbar();

	gui->addMinefield(mf);
	setMaxPlayers(1);
	startPracticeBoard();
	
	*currentPlayer = 0;
	realPlayer = 0;
	playerNum = 0;

	FILE* file;
	char name[NAME_MAX+1]; // one more, for the end of the line in the file
	char colHex[9];
	memset(name, 0, sizeof(name));
	COLORREF colour;

	if( (file = fopen(last_player_file, "r" )) == NULL ){
		nameRandomizer(name);
		colourRandomizer(&colour);
	}
	else {
		if(fgets(name, sizeof(name), file) == NULL){
			nameRandomizer(name);
			colourRandomizer(&colour);
		}
		else {
			int i;
			for(i=0;i<NAME_MAX;i++)
				if(name[i] == '\n')
					break;
			name[i] = '\0';
			if(name[0] == '\0')
				nameRandomizer(name);
			if(fgets(colHex, 9, file) == NULL){
				colourRandomizer(&colour);
			}
			else {
				int c = strtol(colHex, NULL, 0x10);
				if(c == 0)
					colourRandomizer(&colour);
				else
					colour = (COLORREF)c;
			}
		}
		fclose(file);
	}
	

	addPlayer(colour, name, 0);

}

void GameControllerClient::writePlayerSettings(){
	FILE* file;
	if( (file = fopen(last_player_file, "w" )) == NULL ){
		MessageBox(hWnd, "Could not write player settings to the storage device.\n\nThis just your player settings will not be remembered next time you load Multimine.", "Average Error", MB_OK | MB_ICONEXCLAMATION);
	}
	else {
		if(fprintf(file, "%s\n%X", players[0].name, players[0].colour->ToCOLORREF()) < 0){
			MessageBox(hWnd, "Could not write player settings to the file.\n\nThis just your player settings will not be remembered next time you load Multimine.", "Average Error", MB_OK | MB_ICONEXCLAMATION);
		}
	}
	fclose(file);
}


void GameControllerClient::changeMyColour(COLORREF colour){
	if(colour != players[0].colour->ToCOLORREF()){
		if(net != NULL && endGame || net == NULL){
			GameController::changePlayerColour(0, colour);
			writePlayerSettings();
			if(net != NULL){
				Network::mmpMSG_client_change_colour msg;
				msg.colour = colour;
				net->sendMessage(Network::mmp_client_change_colour, &msg);
			}
			else{
				gui->redrawDigitalDisplayGUI(players[0].ddgui);	
			}
		}
	}
}

void GameControllerClient::changeMyName(char* name){
	if(strcmp(name, players[0].name) != 0){
		GameController::changePlayerName(0, name);
		
		if(net != NULL){
			Network::mmpMSG_client_change_name msg;
			memcpy(msg.name, name, NAME_MAX);
			net->sendMessage(Network::mmp_client_change_name, &msg);
		}
		writePlayerSettings();
	}
}

void GameControllerClient::changePlayerName(int player, char* name){
	//deletePlayerFromList(player);
	GameController::changePlayerName(player, name);
	//addPlayerToList(player);
	InvalidateRect(GetDlgItem(hWndChat, IDC_LIST_PLAYERS), NULL, TRUE);
}

void GameControllerClient::changePlayerColour(int player, COLORREF colour){
	GameController::changePlayerColour(player, colour);
	if(player != 0 && players[player].playerNo != players[0].playerNo){
		gui->redrawDigitalDisplayGUI(players[player].ddgui);
	}
	else {
		gui->redrawDigitalDisplayGUI(players[0].ddgui);
	}
	
	InvalidateRect(GetDlgItem(hWndChat, IDC_LIST_PLAYERS), NULL, FALSE);

}

void GameControllerClient::addPlayerToList(int player){
	SendDlgItemMessage(hWndChat, IDC_LIST_PLAYERS, LB_ADDSTRING , 0, (LPARAM)player);
}

void GameControllerClient::deletePlayerFromList(int player){
	// the list holds player numbers and draws the names itself, so it can't be searched by name
	int count = SendDlgItemMessage(hWndChat, IDC_LIST_PLAYERS, LB_GETCOUNT, 0, 0);
	for(int i=0;i<count;i++){
		if(SendDlgItemMessage(hWndChat, IDC_LIST_PLAYERS, LB_GETITEMDATA, i, 0) == player){
			SendDlgItemMessage(hWndChat, IDC_LIST_PLAYERS, LB_DELETESTRING, i, 0);
			break;
		}
	}
}

void GameControllerClient::changeMaxPlayers(int _maxPlayers){

	Player temp;
	temp.colour->SetFromCOLORREF(players[0].colour->ToCOLORREF());
	memcpy(temp.name, players[0].name, NAME_MAX);
	
	setMaxPlayers(_maxPlayers);
	addPlayer(temp.colour->ToCOLORREF(), temp.name, 0);

}

void GameControllerClient::setMaxPlayers(int _maxPlayers){
	gui->tb->deleteAllPlayers();
	GameController::setMaxPlayers(_maxPlayers);
}

/*
GameControllerClient::setMaxPlayers(int _maxPlayers){
	for(int i=0;i<maxPlayers+1;i++){
		gui->tb->delPlayer(&players[i]);
	}
	GameController::setMaxPlayers(_maxPlayers);
	//gui->tb->addPlayer(&players[i]);
}
*/

void GameControllerClient::initChatDialog(HWND _hWndChat){
	hWndChat = _hWndChat;
	GameController::initChatDialog(hWndChat);
	
	SendDlgItemMessage(hWndChat, IDB_START_STOP_GAME, WM_SETTEXT, 0, (LPARAM)"Ready\0");
	EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), TRUE);
	
	SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)FALSE, 0);
	
	SendDlgItemMessage(hWndChat, IDC_COMBO_SIZE, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_COMBO_GAME_TYPE, EM_SETREADONLY, (WPARAM)TRUE, 0);
}

bool GameControllerClient::connectToServer(char* ip, int port){
	if(net == NULL){
		try {
			net = new Network(this, isClient(), ip, port);
			return true;
		}
		catch (MMPSocket::SocketException e){
			delete net;
			net = NULL;
			processErrorMessage(e);
		}
	}
	return false;
}

void GameControllerClient::ServerAcceptedConnection(int _server_hash, int maxPlayers){
	server_hash = _server_hash;

	if(SERVER_HASH_VERSION(server_hash) < MULTI_MINE_VERSION_MINIMUM_COMPATIBILITY){
		// older servers let any newer game in, but would not understand it
		refusedByServer("Server uses different version", "The server uses an older version of multimine. Please ask for a newer server.");
		return;
	}

	changeMaxPlayers(maxPlayers);

	Network::mmpMSG_client_reply_client_data msg;
	msg.colour = players[0].colour->ToCOLORREF();
	memcpy(msg.name, players[0].name, NAME_MAX);
	msg.server_hash = server_hash;
	msg.version = MULTI_MINE_VERSION;
	
	net->sendMessage(Network::mmp_client_reply_client_data, &msg);

}

void GameControllerClient::ServerAcceptedClient(COLORREF colour, char* name, int playerNo){
	if(colour != players[0].colour->ToCOLORREF() || strcmp(name, players[0].name) != 0){
		// resend player details
	}
	else {
		if(hWndClient == NULL)
			requestServerInformation();
		else
			SendNotifyMessage (hWndClient, SERVER_ACCEPTED_CLIENT_CONNECTION, NULL, NULL);

		players[0].playerNo = playerNo;
	//	players[0].dd->pinteger = &(players[playerNo].score);
		addPlayer(colour, name, playerNo);

	}
	
}

void GameControllerClient::requestServerInformation(){
	if (net == NULL)
	{
		MessageBox(NULL,"GCC says net is NULL","sorry",0);
		return;
	}
	net->sendMessage(Network::mmp_client_request_server_details, NULL);

	char* serverMessage = new char[500];
	strcpy(serverMessage, "5 pts for flagging a square\r\n-40 for an incorrect flag at the end of the game\r\n-30 if someone clicks on your flag at it turns out the cell does not contain a mine\r\n-20 for clicking on a mine\r\n+x if you reveal a cell with x neighbouring mines.\r\n0 pts for revealing a nothing square and any squares it reveals.\r\nThe number after the time is how many safe squares are left to open.\r\nThe game ends when every safe square is open, or when every square is open or flagged, even if a flag is wrong.\0");
	int i = SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT_HISTORY, EM_REPLACESEL, FALSE, (LPARAM)serverMessage);
}

void GameControllerClient::ServerSendingDetails(char* _serverTitle, int port, int combo_size,
								int combo_game_type, int combo_trust, int height, int width, int mines, bool _endGame,
								int incorrectFlagPenalty, int flaggedCell, int previousPlayerFlagPenalty, int revealMine, char* cellMultiplier){
		
	memcpy(serverTitle, _serverTitle, NAME_MAX);
	char svrtxt[NAME_MAX+20];
	strcpy(svrtxt, "Connected to -= ");
	strcat(svrtxt, serverTitle);
	strcat(svrtxt, " =-");
	SetWindowText(hWndChat, svrtxt);
	variableChange(IDC_EDIT_NAME, (int)serverTitle);
	variableChange(IDC_EDIT_PORT, port);
	
	variableChange(IDC_COMBO_SIZE, combo_size);
	variableChange(IDC_COMBO_GAME_TYPE, combo_game_type);
	variableChange(IDC_COMBO_TRUST, combo_trust);

	// must be after combo change
	variableChange(IDC_EDIT_HEIGHT, height);
	variableChange(IDC_EDIT_WIDTH, width);
	variableChange(IDC_EDIT_MINES, mines);
	variableChange(IDC_EDIT_MAX_PLAYERS, maxPlayers);

	variableChange(IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, incorrectFlagPenalty);
	variableChange(IDC_EDIT_SCORE_FLAGGED_CELL, flaggedCell);
	variableChange(IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, previousPlayerFlagPenalty);
	variableChange(IDC_EDIT_SCORE_REVEAL_MINE, revealMine);
	variableChange(IDC_EDIT_SCORE_MULTIPLIER, (int)cellMultiplier);
	

	if(!_endGame){
		char* wait = "A game is being played. You will be in the next one.";
		incommingChatMessage(0, wait);
		SendDlgItemMessage(hWndChat, IDC_STATIC_GAME_ON, WM_SETTEXT, 0, (LPARAM)"Game On!");
	}
		
	
}

GameControllerClient::~GameControllerClient(){
	delete gui;
	delete s;
	delete ddcl;
}

void GameControllerClient::processErrorMessage(Exception e){
	MessageBox(NULL, e.msg , "Network Error", MB_OK | MB_ICONERROR);
	delete e.msg;//
}

void GameControllerClient::mouseEventMinefield(int player, Point* p,  GUI::Mouse_Action mouse_action, int button_state){
	if(practice && mouse_action == GUI::ma_right_down)
		return; // the practice board has no flags

	if((practice || !endGame) && 0 <= p->X && p->X < mf->getSizeX() && 0 <= p->Y && p->Y < mf->getSizeY()){
		int ret = tryClick(p, mouse_action, button_state);

		if(player == 0){
			if(ret != Minefield::mfrm_nothing){
				if(net != NULL && !practice){
					Network::mmpMSG_client_minefield_click msg;
					msg.ma = mouse_action;
					msg.p.X = p->X;
					msg.p.Y = p->Y;
					msg.serial = ++lastSerial;
					UnansweredClick click = {msg.serial, mouse_action, *p};
					unanswered.push_back(click);
					net->sendMessage(Network::mmp_client_minefield_click, &msg);
				}
			}
		
			if(ret == Minefield::mfrm_flag_point)
				countFlags();
			else if(ret != Minefield::mfrm_nothing)
				showCellsLeft();
		}
	}
	else if(mouse_action == GUI::ma_mouse_move){
		if(mf->previousCell->X != -3 && mf->previousCell->Y != -3){
			if(button_state & MK_LBUTTON){
				if(mf->undepress(mf->previousCell))
					redrawMinefieldCell(mf->previousCell);
			}

			if(button_state & MK_MBUTTON){
				mf->deUnpressSet(mf->previousCell, false);			
			}
			mf->previousCell->X = -3;
			mf->previousCell->Y = -3;
		}
	}
}

int GameControllerClient::tryClick(Point* p, GUI::Mouse_Action mouse_action, int button_state){
	if(trust == ZERO_TRUST && !practice && (mouse_action == GUI::ma_left_up || mouse_action == GUI::ma_middle_up))
		return mf->askToReveal(p, mouse_action);

	Score::scoreSheet score; // only the server's scores count
	return mf->mouseEvent(0, p, mouse_action, button_state, &score);
}

void GameControllerClient::confirmCells(Network::mmpMSG_server_broadcast_cells* msg){
	if(!playing)
		return;
	for(int i=0;i<msg->count && i<CELLS_PER_MESSAGE;i++){
		Network::cellUpdate* u = &msg->cells[i];
		if(u->x < 0 || u->x >= mf->getSizeX() || u->y < 0 || u->y >= mf->getSizeY())
			continue;
		Cell* c = mf->cells(u->x, u->y);
		c->confirmedState = (Cell::STATE)u->state;
		// this player is always number 0 on their own screen
		c->confirmedPlayer = u->player == players[0].playerNo ? 0 : u->player;
		if(c->confirmedState == Cell::revealed){
			c->isBomb = u->isBomb;
			c->neighbourBombs = u->neighbourBombs;
		}
	}
}

void GameControllerClient::clickAnswered(int player, int serial){
	if(!playing)
		return;
	if(player == players[0].playerNo){
		while(!unanswered.empty() && unanswered.front().serial <= serial)
			unanswered.erase(unanswered.begin());
	}
	catchUpWithServer();
}

void GameControllerClient::catchUpWithServer(){
	vector<Cell> before(mf->field, mf->field + (mf->getSizeX()+2)*(mf->getSizeY()+2));
	int x, y;

	for(x=0;x<mf->getSizeX();x++){
		for(y=0;y<mf->getSizeY();y++){
			Cell* c = mf->cells(x, y);
			if(c->cState == Cell::pressed && c->confirmedState == Cell::untouched)
				continue; // the mouse button is being held on it
			c->pState = Cell::untouched;
			c->cState = c->confirmedState;
			c->player = c->confirmedPlayer;
			c->depressed = c->cState == Cell::revealed;
		}
	}

	catchingUp = true;
	Point mouse = *mf->previousCell;
	for(unsigned int i=0;i<unanswered.size();i++){
		Point p = unanswered[i].p;
		tryClick(&p, unanswered[i].mouse_action, 0);
	}
	*mf->previousCell = mouse;
	catchingUp = false;

	vector<Point> changed;
	for(x=0;x<mf->getSizeX();x++){
		for(y=0;y<mf->getSizeY();y++){
			Cell* c = mf->cells(x, y);
			Cell* b = &before[c - mf->field];
			if(c->cState != b->cState || c->player != b->player || c->isBomb != b->isBomb || c->neighbourBombs != b->neighbourBombs)
				changed.push_back(Point(x, y));
		}
	}
	if(!changed.empty())
		gui->repaintCells(&changed);
	countFlags();
	showCellsLeft();
}

int GameControllerClient::countCellsLeft(){
	int left = mf->getSizeX() * mf->getSizeY() - mines;
	for(int x=0;x<mf->getSizeX();x++){
		for(int y=0;y<mf->getSizeY();y++){
			if(mf->cells(x, y)->cState == Cell::revealed && !mf->cells(x, y)->isBomb)
				left--;
		}
	}
	return MIN(left, 999); // the display has 3 digits
}

void GameControllerClient::showCellsLeft(){
	int left = countCellsLeft();
	if(left != ddcl->getInt()){
		ddcl->setInt(left);
		gui->redrawDigitalDisplayGUI(gui->lgui);
	}
}

void GameControllerClient::countFlags(){
	int flags = 0;
	for(int x=0;x<mf->getSizeX();x++){
		for(int y=0;y<mf->getSizeY();y++){
			if((mf->cells(x, y)->cState == Cell::flagged || mf->cells(x, y)->cState == Cell::wrongFlag) && mf->cells(x, y)->player == 0)
				flags++;
		}
	}
	if(flags != ddbc->getInt()){
		ddbc->setInt(flags);
		gui->redrawDigitalDisplayGUI(gui->bgui);
	}
}

void GameControllerClient::updatePlayerScore(int player, int score){
	if(player == players[0].playerNo)
		player = 0;
	players[player].score = score;
	if(players[player].ddgui != NULL)
		gui->redrawDigitalDisplayGUI(players[player].ddgui);
}

void GameControllerClient::announceWinner(int player, int winners){
	if(player < 1 || player > maxPlayers)
		return;
	bool me = player == players[0].playerNo;
	int score = players[me ? 0 : player].score;

	stringstream ss;
	ss << players[player].name << (winners == 1 ? " wins with " : " shares first place with ") << score;
	ss << (score == 1 ? " point" : " points");
	string text = ss.str();
	incommingChatMessage(0, (char*)text.c_str());
}

void GameControllerClient::mouseEventSmilie(bool mouseInSmilie, GUI::Mouse_Action mouse_action, int button_state){
	s->mouseEvent(mouseInSmilie, mouse_action, button_state);
}

void GameControllerClient::redrawSmilie(){
	gui->redrawSmilie();
}

void GameControllerClient::redrawMinefieldCell(Point *cell){
	if(!catchingUp)
		gui->redrawMinefieldCell(cell);
}

void GameControllerClient::revealCells(SLList* cells){
	if(!catchingUp)
		gui->drawCells(cells);
}

bool GameControllerClient::getEndGame(){
	return GameController::endGame;
}

int GameControllerClient::getmaxplayers(){
	return maxPlayers;
}

Player* GameControllerClient::getplayer(int i){
	return &(players[i]);
}

bool GameControllerClient::isClient(){
	return true;
}

void GameControllerClient::addPlayer(COLORREF colour, char* name, short playerNo){
	GameController::addPlayer(colour, name, playerNo);
	if(playerNo == 0 || players[playerNo].playerNo != players[0].playerNo){
		gui->tb->addPlayer(&players[playerNo]);
	}		
	if(playerNo != 0){
		addPlayerToList(playerNo);
	}
	
}

void GameControllerClient::variableChange(int variable, int value){
	switch(variable){
		case IDC_COMBO_SIZE:
			comboSizeChange(value);
			// not break
		case IDC_COMBO_GAME_TYPE:
		case IDC_COMBO_TRUST:
			SendDlgItemMessage(hWndChat, variable, CB_SETCURSEL, value, 0);
		break;
		
		case IDC_EDIT_HEIGHT:
		case IDC_EDIT_WIDTH:
		case IDC_EDIT_MINES:
		case IDC_EDIT_PORT:
		case IDC_EDIT_MAX_PLAYERS:
		case IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY:
		case IDC_EDIT_SCORE_FLAGGED_CELL:
		case IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY:
		case IDC_EDIT_SCORE_REVEAL_MINE:
			SetDlgItemInt(hWndChat, variable, value, FALSE);
			break;
		case IDC_EDIT_SCORE_MULTIPLIER:
		case IDC_EDIT_NAME:
			SetDlgItemText(hWndChat, variable, (char*)value);
			break;
	}
}

void GameControllerClient::PlayerHasLeft(int player){
	deletePlayerFromList(player);
	gui->tb->delPlayer(&players[player]);
	GameController::PlayerHasLeft(player);
	if(endGame)
		SetForegroundWindow(hWndChat);
}

void GameControllerClient::refusedByServer(const char* title, const char* reason){
	refusalTitle = title;
	refusalReason = reason;
	net->myConnections[0]->OnClose();
	PostMessage(hWnd, CLIENT_REFUSED_BY_SERVER, 0, 0);
}

void GameControllerClient::showRefusal(){
	if(net != NULL)
		leaveServer(); // so that the Join button works again
	MessageBox(hWnd, refusalReason.c_str(), refusalTitle.c_str(), MB_OK | MB_ICONINFORMATION);
}

void GameControllerClient::leaveServer(){
	closeGameBeginningDialog();
	delete net;
	net = NULL;
	changeMaxPlayers(1);


	if(hWndChat != NULL){
		SendDlgItemMessage(hWndChat, IDC_LIST_PLAYERS, LB_RESETCONTENT, 0, 0); 
		incommingChatMessage(0, "Left server");
	}
	if(!endGame)
		CARGameOff();

	hWndChat = NULL;
	startPracticeBoard();
}


void GameControllerClient::startPracticeBoard(){
	trust = FULL_TRUST; // nobody else is playing on it
	mines = 20;
	GameController::beginNewGame(10, 10, mines, GetTickCount(), DEATHMATCH);
	ddcl->setInt(countCellsLeft());
	practice = true;
	playing = false;
	s->state = Smilie::Smile;
	gui->mfgui->mfChange();
	gui->adjusted = false;
	InvalidateRect(hWnd, NULL, FALSE);
}

bool GameControllerClient::beginNewGame(int x, int y, int bombs, int seed, int gameType){
	if(GameController::beginNewGame(x, y, bombs, seed, gameType) == false){
		return false;
		// do bad stuff...?	
	}
	practice = false;
	unanswered.clear();
	ddcl->setInt(countCellsLeft());

	gui->mfgui->mfChange();
	
	if(net != NULL){
		playing = gui->fitsScreen();
		Network::mmpMSG_client_returns_minefield_hash msg;
		msg.hash = mf->getHash(true);
		msg.canPlay = playing;
		net->sendMessage(Network::mmp_client_returns_minefield_hash, &msg);
		if(!playing)
			PostMessage(hWnd, CLIENT_BOARD_TOO_LARGE, 0, 0);
	}
	return true;
}

void GameControllerClient::oneSecondHasPassed(){
	GameController::oneSecondHasPassed();
	gui->redrawDigitalDisplayGUI(gui->tgui);
}

void GameControllerClient::ServerHashTest(bool accepted){
	if(accepted){
		gui->adjusted = false;
		if(gui->paint() == 0){//passed the painting test
			gameBeginning = true;
			PostMessage(hWnd, CREATE_GAME_BEGINNING_DIALOG, 0, 0);
		}
	}
	else {
		MessageBox(NULL, "Hash not accepted, expect to leave soon", "boob tube", MB_OK | MB_ICONERROR);
	}
}

void GameControllerClient::GameOn(){
	SendDlgItemMessage(hWndChat, IDC_STATIC_GAME_ON, WM_SETTEXT, 0, (LPARAM)"Game On!");
	if(!playing) // joined after the board was sent out
		return;

	GameController::GameOn();
	gui->mfgui->drawCells();
	players[0].score = 0;
	gui->redrawDigitalDisplayGUI(players[0].ddgui);
	for(int i=1;i<=maxPlayers;i++){
		if(players[i].playerNo == i){
			players[i].score = 0;
			if(players[i].ddgui != NULL)
				gui->redrawDigitalDisplayGUI(players[i].ddgui);
		}
	}
	s->state = Smilie::Smile;
	gui->redrawSmilie();
	closeGameBeginningDialog();
	SetForegroundWindow(hWnd);
}	

void GameControllerClient::closeGameBeginningDialog(){
	gameBeginning = false;
	if(hWndGameBeginning != NULL)
		EndDialog(hWndGameBeginning, 0);
	hWndGameBeginning = NULL;
}

void GameControllerClient::CARGameOff(){
	bool started = !endGame; // false if it was stopped before it began
	GameController::CARGameOff();
	closeGameBeginningDialog();
	SendDlgItemMessage(hWndChat, IDC_STATIC_GAME_ON, WM_SETTEXT, 0, (LPARAM)"");
	if(!playing)
		return;
	unanswered.clear(); // the server did not get to these before the end
	catchUpWithServer();
	playing = false;
	s->state = started ? Smilie::Shades : Smilie::Smile;
	s->depressed = false; // it ignores the mouse while the shades are on
	gui->redrawSmilie();
}

void GameControllerClient::sendChatMessage(){
	int msgSize = SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_LINELENGTH, 0, 0);
	if(msgSize > 0){
		Network::mmpMSG_chat_message msg;
		msg.length_of_text = msgSize+1;
		msg.player = players[0].playerNo;
		msg.text[0] = 'a';
		strcpy(msg.text, "Your computer cannot get the text from the message box. Sorry you cannot chat");
/*		FILE* file;
		if( (file = fopen("chat-log.txt", "a" )) == NULL ){
			MessageBox(hWnd, "The server could not be written to its storage location. Do not worry too much, it just means more typing for you.", "Mini Error", MB_OK | MB_ICONEXCLAMATION);
		}
		else {
			fprintf(file, "length %d\tplayer %d\nmessage*pre* '%s'\n", msg.length_of_text, msg.player, msg.text); 
		
			for(int i=0;i<CHAT_MAX;i++){
				fputc(msg.text[i], file);
			}
			fputc('\n', file);
			fclose(file);	
		}
		
*/
		int ret = SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_GETLINE, 0, (LPARAM)msg.text);
		int i = msgSize;
		while (i < CHAT_MAX)
		{
			msg.text[i] = '\0';
			i++;
		}
		
/*		if( (file = fopen("chat-log.txt", "a" )) == NULL ){
			MessageBox(hWnd, "The server could not be written to its storage location. Do not worry too much, it just means more typing for you.", "Mini Error", MB_OK | MB_ICONEXCLAMATION);
		}
		else {
			fprintf(file, "return of text get: %d\nmessage*post* '%s'\n\n", ret, msg.text); 

			for(int i=0;i<CHAT_MAX;i++){
				fputc(msg.text[i], file);
			}
			fputc('\n', file);
			fclose(file);	
		}
*/		

		net->sendMessage(Network::mmp_client_chat_message, &msg);
		SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, WM_SETTEXT, 0, (LPARAM)"");
	}
}

void GameControllerClient::drawPlayerListBox(DRAWITEMSTRUCT* bling){
	
	if(bling->CtlID == IDC_LIST_PLAYERS){

		HDC hdc;
		RECT rc;
		
		int cplayer;

		hdc = bling->hDC;
		rc = bling->rcItem;
		if (bling->itemData == -1) return ;

		Graphics graphics(hdc);

		// Use a generic sans serif FontFamily object to create a Font object.
		Font genericSansSerifFont(FontFamily::GenericSansSerif(), 8);
		const StringFormat* pStringFormat = StringFormat::GenericDefault();

		// Draw text using the new font.
		//	graphics.DrawString(L"This is a generic sans serif font", 33,
		//				   &genericSansSerifFont, PointF(0, 0), &solidbrush);


		switch (bling->itemAction)
		{
			case ODA_DRAWENTIRE:
			{
				rc = bling->rcItem;
				cplayer = (int) bling->itemData;
				//FillRect(hdc, &rc, hbrBackground);
				//InflateRect(&rc, -1, -1);
				/*

				TODO HAVING these two casts to (Gdiplus::REAL) makes the warning message
				warning LNK4075: ignoring '/EDITANDCONTINUE' due to '/INCREMENTAL:NO' specificatino

				not having it, creates the warning: 
				warning C4244: 'argument' : conversion from 'LONG' to 'Gdiplus::REAL', possible loss of data

				*/
				PointF origin((Gdiplus::REAL)rc.left, (Gdiplus::REAL)rc.top);
				SolidBrush solidbrush(*players[cplayer].colour);
				WCHAR stwing[NAME_MAX];
				for(int i=0;i<NAME_MAX;i++){
					if(players[cplayer].name[i] != 0)
						stwing[i] = players[cplayer].name[i];
					else {
						stwing[i] = L' ';
						
					}
				}
				graphics.DrawString(stwing, NAME_MAX, &genericSansSerifFont,
									origin, &solidbrush); 
				break;
					
			
			}
			case ODA_SELECT:
			{
			/*	HBRUSH hbrush;
				HBRUSH hbrHighlight = CreateSolidBrush(0xFFFFFF - gui->cBg->GetValue());
				HBRUSH hbrBackground = CreateSolidBrush(gui->cBg->GetValue());
				
				rc = bling->rcItem;
				if (bling->itemState & ODS_SELECTED)
					hbrush = hbrHighlight;
				else 
					hbrush = hbrBackground;
				FrameRect(hdc, &rc, hbrush);
				break;
			*/
			}

			case ODA_FOCUS:
				break;
		}
	
	}
	return ;
}

void GameControllerClient::unableToDisplayMinefield(){
	MessageBox(hWndChat, "The minefield was too large to display on your screen.\nPlease increase your resolution or protest to the\nserver's owners about your small maximum screen size.", "Could not begin game", MB_OK | MB_ICONEXCLAMATION);
	startPracticeBoard();
}