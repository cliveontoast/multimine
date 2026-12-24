#include "GameControllerServer.h"

GameControllerServer::GameControllerServer(HWND hWnd, int _maxPlayers, int port):
GameController(hWnd){
	hWndChat = hWnd;
	realPlayer = 0;
	playerStates = NULL;
	starting = false;
	setMaxPlayers(_maxPlayers);
	*currentPlayer = realPlayer;

	server_hash = SERVER_HASH(MULTI_MINE_VERSION, GetTickCount());
	
	try { 
		net = new Network(this, isClient(), NULL, port);
	}
	catch (MMPSocket::SocketException e){
		delete net;
		net = NULL;
		processErrorMessage(e);
		throw Exception(NULL);
	}
}

void GameControllerServer::setMaxPlayers(int _maxPlayers){
	delete[] playerStates;
	playerStates = new PlayerState[_maxPlayers];
	for(int i=0;i<_maxPlayers;i++)
		playerStates[i] = ps_waiting;
	GameController::setMaxPlayers(_maxPlayers);
}

GameControllerServer::~GameControllerServer(){
	delete[] playerStates;
	delete net;
	net = NULL;
	SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Start Server\0");
	SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
	
	SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)TRUE, 0);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_TRUST), FALSE);
	EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), FALSE);
	
	SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)TRUE, 0);

	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)TRUE, 0);
		
}

GameControllerServer::initChatDialog(HWND hWndChat){
	GameController::initChatDialog(hWndChat);
	
	EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_SERVER), TRUE);
	SetDlgItemInt(hWndChat, IDC_EDIT_MAX_PLAYERS, 4, FALSE);
	SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SetDlgItemInt(hWndChat, IDC_EDIT_PORT, DEFAULT_PORT, FALSE);
	SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, WM_SETTEXT, 0, (LPARAM)"A nameless server");

}

void GameControllerServer::variableChange(int variable, int value){
	Network::mmpMSG_server_variable_change msg;
	msg.variable = variable;
	msg.value = value;
	msg.text[0] = '\0';
	net->broadcastMessageBarSelfClient(Network::mmp_server_variable_change, &msg);
}

void GameControllerServer::multiplierChange(){
	Network::mmpMSG_server_variable_change msg;
	msg.variable = IDC_EDIT_SCORE_MULTIPLIER;
	msg.value = 0;
	GetDlgItemText(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, msg.text, MULTIPLIER_TEXT_LENGTH+1);
	net->broadcastMessageBarSelfClient(Network::mmp_server_variable_change, &msg);
}

bool GameControllerServer::preloadChecks(HWND hWnd, int* port, int* maxPlayers){
	BOOL b;
	BOOL s=TRUE;
	*port = GetDlgItemInt(hWnd,IDC_EDIT_PORT, &b, s);
	*maxPlayers = GetDlgItemInt(hWnd,IDC_EDIT_MAX_PLAYERS, &b, s);
	if(b != TRUE){
		MessageBox(hWnd, "bad input", "Please enter a valid number", MB_OK | MB_ICONEXCLAMATION);
		return false;
	}
	if(*maxPlayers < 1){
		MessageBox(hWnd, "Please allow at least 1 player", "bad input", MB_OK | MB_ICONEXCLAMATION);
		return false;
	}
	if(*port >= 65536){
		MessageBox(hWnd, "bad input", "Please enter a valid port (0 - 65535)", MB_OK | MB_ICONEXCLAMATION);
		return false;
	}
	return true;
}

void GameControllerServer::postloadSettings(HWND hWndMain){
	GetDlgItemText(hWnd, IDC_EDIT_NAME, serverTitle, NAME_MAX);
						
	SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Stop Server\0");
	SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)FALSE, 0);

	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), TRUE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), TRUE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_TRUST), TRUE);
	EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), TRUE);
	SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)FALSE, 0);

	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)FALSE, 0);
		
	SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, DEFAULT_END_GAME_INCORRECT_FLAG_PENALTY, (WPARAM)FALSE);
	SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, DEFAULT_FLAGGED_CELL, (WPARAM)FALSE);
	SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, DEFAULT_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, (WPARAM)FALSE);
	SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, DEFAULT_REVEAL_MINE, (WPARAM)FALSE);
	SetDlgItemText(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, "1");
	

	GameController::comboSizeChange(BEGINNER);
}
	
void GameControllerServer::comboGameTypeChange(int selectedGameType)
{
	bool disableScoringTextboxes = isClient();
	switch(selectedGameType)
	{
		case DEATHMATCH:
		{
			disableScoringTextboxes = true;
			break;
		}
		case TOURNAMENT:
		{
			SetDlgItemText(hWndChat, IDC_LABEL_MULTIPLIER_OR_3B, "Multiplier For Neighbouring Mines");
			break;
		}
		case THREE_BEE_VEE:
		{
			SetDlgItemText(hWndChat, IDC_LABEL_MULTIPLIER_OR_3B, "Score for each 3BV");
			break;
		}
	}

	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)disableScoringTextboxes , 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)disableScoringTextboxes , 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)disableScoringTextboxes , 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)disableScoringTextboxes , 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)disableScoringTextboxes , 0);

}
		
void GameControllerServer::playerClicked(int player, Network::mmpMSG_client_minefield_click* click){
	if(endGame || !isPlaying(player))
		return;

	// opening, flagging and chording are all a player can ask for. anything else, like holding
	// a button down, only changes that player's own screen.
	bool allowed = click->ma == GUI::ma_left_up || click->ma == GUI::ma_right_down || click->ma == GUI::ma_middle_up;
	Point p = click->p;

	Score::scoreSheet score(player);
	changedCells.clear();
	if(allowed && 0 <= p.X && p.X < mf->getSizeX() && 0 <= p.Y && p.Y < mf->getSizeY())
		mf->mouseEvent(player, &p, click->ma, 0, &score);

	checkFirstClick(player, click, &score);
	sendChangedCells();

	// every click gets an answer, even if it did nothing. the player may have thought that it did.
	Network::mmpMSG_server_broadcast_minefield_click msg;
	msg.player = player;
	msg.serial = click->serial;
	if(changedCells.empty())
		net->sendMessage(player, Network::mmp_server_broadcast_minefield_click, &msg);
	else
		sendToPlaying(Network::mmp_server_broadcast_minefield_click, &msg);

	if(score.cp_score != 0)
		changeScore(player, score.cp_score);
	for(unsigned int f=0;f<score.wrongFlagOwners.size();f++){
		if(score.wrongFlagOwners[f] > 0) // otherwise the owner has left the game
			changeScore(score.wrongFlagOwners[f], Score::getWrongFlagPenalty(gameType));
	}

	if(mf->isEndOfGame())
		finishGame();
}

void GameControllerServer::checkFirstClick(int player, Network::mmpMSG_client_minefield_click* click, Score::scoreSheet* score){
	if(freeMines[player] == 0 || changedCells.empty() || click->ma == GUI::ma_right_down)
		return;

	Point p = click->p;
	if(click->ma != GUI::ma_left_up || !mf->cells(&p)->isBomb){
		freeMines[player] = 0; // opened something safe, or chorded, which is never a first guess
		return;
	}

	score->cp_score = 0; // all that a click on a mine does to the score is the penalty
	freeMines[player]--;

	Network::mmpMSG_chat_message msg;
	memset(&msg, 0, sizeof(msg));
	string text = "That mine cost you nothing. ";
	if(freeMines[player] == 0)
		text += "The next one will.";
	else {
		stringstream ss;
		ss << "Free mines left until you open a safe cell: " << freeMines[player];
		text += ss.str();
	}
	strcpy(msg.text, text.c_str());
	msg.length_of_text = text.length()+1;
	msg.player = 0; // from the system
	net->sendMessage(player, Network::mmp_server_broadcast_chat_message, &msg);
}

void GameControllerServer::finishGame(){
	if(starting){ // stopped before it began, so there is nothing to score
		CARGameOff();
		return;
	}
	changedCells.clear();
	mf->markWrongFlags();
	sendChangedCells();

	CARGameOff();

	for(int i=1;i<=maxPlayers;i++){
		if(isPlaying(i)){
			Score::scoreSheet endScore(i);
			mf->getEndScoreForPlayer(&endScore);
			changeScore(i, endScore.cp_score);
		}
	}
	announceWinner();
}

void GameControllerServer::announceWinner(){
	vector<int> winners; // everyone with the highest score
	for(int i=1;i<=maxPlayers;i++){
		if(!isPlaying(i))
			continue;
		if(!winners.empty() && players[i].score > players[winners[0]].score)
			winners.clear();
		if(winners.empty() || players[i].score == players[winners[0]].score)
			winners.push_back(i);
	}

	Network::mmpMSG_server_broadcast_winner msg;
	msg.winners = winners.size();
	for(unsigned int w=0;w<winners.size();w++){
		msg.player = winners[w];
		net->broadcastMessage(Network::mmp_server_broadcast_winner, &msg);
	}
}

void GameControllerServer::changeScore(int player, int points){
	players[player].score += points;

	Network::mmpMSG_server_broadcast_player_change_score msg;
	msg.player = player;
	msg.score = players[player].score;
	net->broadcastMessage(Network::mmp_server_broadcast_player_change_score, &msg);
}

void GameControllerServer::sendToPlaying(Network::MMP head, void* data){
	for(int i=1;i<=maxPlayers;i++){
		if(isPlaying(i))
			net->sendMessage(i, head, data);
	}
}

void GameControllerServer::sendChangedCells(){
	Network::mmpMSG_server_broadcast_cells msg;
	memset(&msg, 0, sizeof(msg));

	for(unsigned int i=0;i<changedCells.size();i++){
		Cell* c = mf->cells(&changedCells[i]);
		Network::cellUpdate* u = &msg.cells[msg.count];
		u->x = changedCells[i].X;
		u->y = changedCells[i].Y;
		u->state = c->cState;
		u->player = c->player;
		// a flagged cell must not give away what is under it
		u->isBomb = c->cState == Cell::revealed && c->isBomb;
		u->neighbourBombs = c->cState == Cell::revealed ? c->neighbourBombs : 0;
		msg.count++;

		if(msg.count == CELLS_PER_MESSAGE || i+1 == changedCells.size()){
			sendToPlaying(Network::mmp_server_broadcast_cells, &msg);
			memset(&msg, 0, sizeof(msg));
		}
	}
}

void GameControllerServer::mouseEventSmilie(bool mouseInSmilie, GUI::Mouse_Action mouse_action, int button_state){

}

void GameControllerServer::redrawSmilie(){

}

// the server has no screen. instead of drawing a cell, it remembers to tell the players about it

void GameControllerServer::redrawMinefieldCell(Point *cell){
	changedCells.push_back(*cell);
}

void GameControllerServer::revealCells(SLList* cells){
	for(List* c = cells->Head->Next; c != NULL; c = c->Next)
		changedCells.push_back(*(Point*)c->Data);
}

bool GameControllerServer::getEndGame(){
	return GameController::endGame;
}

void GameControllerServer::processErrorMessage(Exception e){
	MessageBox(hWnd, e.msg , "Server Error", MB_OK | MB_ICONERROR);
	delete e.msg;
}

void GameControllerServer::addPlayer(COLORREF colour, char* name, short playerNo){
	playerStates[playerNo-1] = ps_waiting;
	GameController::addPlayer(colour, name, playerNo);
	Network::mmpMSG_client_details msg;
	
	memcpy(&msg.name, players[playerNo].name, NAME_MAX);
	msg.colour = players[playerNo].colour->ToCOLORREF();
	msg.playerNo = players[playerNo].playerNo;

	net->broadcastMessage(Network::mmp_server_broadcast_new_client, &msg);

	Network::mmpMSG_client_details msg1;
	for(int i=1;i<=maxPlayers;i++){
		// player exists
		if(players[i].playerNo == i && i != playerNo){
			msg1.colour = players[i].colour->ToCOLORREF();
			memcpy(msg1.name, players[i].name, NAME_MAX);
			msg1.playerNo = players[i].playerNo;
			net->sendMessage(playerNo, Network::mmp_server_send_another_client, &msg1);
		}
	}
}

void GameControllerServer::sendServerDetails(int playerNo){
	Network::mmpMSG_server_details msg1;
	memcpy(msg1.serverTitle, serverTitle, NAME_MAX);
	msg1.port = ntohs(net->listener->address.sin_port);
	msg1.combo_size = SendDlgItemMessage(hWnd, IDC_COMBO_SIZE, CB_GETCURSEL, 0, 0);
	msg1.combo_game_type = SendDlgItemMessage(hWnd, IDC_COMBO_GAME_TYPE, CB_GETCURSEL, 0, 0);
	msg1.combo_trust = SendDlgItemMessage(hWnd, IDC_COMBO_TRUST, CB_GETCURSEL, 0, 0);
	msg1.endGame = endGame;
	BOOL b;
	msg1.height = GetDlgItemInt(hWnd, IDC_EDIT_HEIGHT, &b, FALSE); 
	if(b == FALSE)
		msg1.height = 0;
	msg1.width = GetDlgItemInt(hWnd, IDC_EDIT_WIDTH, &b, FALSE); 
	if(b == FALSE)
		msg1.width = 0;
	msg1.mines = GetDlgItemInt(hWnd, IDC_EDIT_MINES, &b, FALSE); 
	if(b == FALSE)
		msg1.mines = 0;
	
	GetDlgItemText(hWnd, IDC_EDIT_SCORE_MULTIPLIER,msg1.cellMultiplier,MULTIPLIER_TEXT_LENGTH+1);
	msg1.incorrectFlagPenalty = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, &b, FALSE);
	msg1.previousPlayerFlagPenalty = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, &b, FALSE);
	msg1.revealMine = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_REVEAL_MINE, &b, FALSE);
	msg1.flaggedCell = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_FLAGGED_CELL, &b, FALSE);

	net->sendMessage(playerNo, Network::mmp_server_details, &msg1);
}

void GameControllerServer::changePlayerName(int player, char* name){
	GameController::changePlayerName(player, name);
	
	Network::mmpMSG_server_broadcast_client_name msg;
	msg.player = player;
	memcpy(msg.name, name, NAME_MAX);
	net->broadcastMessage(Network::mmp_server_broadcast_client_name, &msg);
}

void GameControllerServer::changePlayerColour(int player, COLORREF colour){
	GameController::changePlayerColour(player, colour);

	Network::mmpMSG_server_broadcast_client_colour msg;
	msg.player = player;
	msg.colour = colour;
	net->broadcastMessage(Network::mmp_server_broadcast_client_colour, &msg);

}

void GameControllerServer::PlayerHasLeft(int player){
	playerStates[player-1] = ps_waiting;
	GameController::PlayerHasLeft(player);
	
	Network::mmpMSG_server_broadcast_client_leaving msg;
	msg.player = player;
	net->broadcastMessage(Network::mmp_server_broadcast_client_leaving, &msg);
}

void GameControllerServer::closeServer(){
	if(!endGame || starting)
		CARGameOff();
	EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), FALSE);

	SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Start Server\0");
	SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)TRUE, 0);

	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_TRUST), FALSE);
	EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), FALSE);
	SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)TRUE, 0);

	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)TRUE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)TRUE, 0);
		

}

void GameControllerServer::beginNewGame(){
	Network::mmpMSG_server_broadcast_begin_game msg;

	BOOL b;
	msg.height = GetDlgItemInt(hWnd, IDC_EDIT_HEIGHT, &b, FALSE); 
	msg.width = GetDlgItemInt(hWnd, IDC_EDIT_WIDTH, &b, FALSE); 
	msg.mines = GetDlgItemInt(hWnd, IDC_EDIT_MINES, &b, FALSE); 
	msg.game_type = SendDlgItemMessage(hWnd, IDC_COMBO_GAME_TYPE, CB_GETCURSEL, 0, 0);
	msg.seed = GetTickCount();
	trust = SendDlgItemMessage(hWnd, IDC_COMBO_TRUST, CB_GETCURSEL, 0, 0);
	msg.trust = trust;

	Score::EndGameIncorrectlyFlaggedCell =					GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY		, &b, FALSE);
	Score::FlaggedCell =									GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_FLAGGED_CELL							, &b, FALSE);
	Score::PreviousPlayerIncorrectlyFlaggedCellDeduction =	GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY	, &b, FALSE);
	Score::RevealedBombCell =								GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_REVEAL_MINE							, &b, FALSE);
	
	char* multiplierText = new char[5];
	try
	{
		int returnValue =									GetDlgItemText(	hWnd, IDC_EDIT_SCORE_MULTIPLIER,	multiplierText, 5);
		Score::PointsForNeighboursMultiplier = atof(multiplierText);
		Score::ThreeBeeVee = (int)Score::PointsForNeighboursMultiplier;
		delete[] multiplierText;
	}
	catch (Exception ex)
	{
		if (multiplierText != NULL)
			delete[] multiplierText;
		MessageBox(NULL, ex.msg, "Multiplier error: Please fix up the multiplier number", MB_OK);
		return;
	}
	
	bool begin = GameController::beginNewGame(msg.width, msg.height, msg.mines, msg.seed, msg.game_type);
	if(trust == ZERO_TRUST)
		msg.seed = 0; // the players could find the mines with it
	
	if(!begin){
		MessageBox(NULL, "Please choose a larger arena, or fewer mines", "Game creation error", MB_OK);
	}
	else {

		EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
		EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
		EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_TRUST), FALSE);
		SendDlgItemMessage(hWndChat, IDB_START_STOP_GAME, WM_SETTEXT, 0, (LPARAM)"Stop game");
		SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)TRUE, 0);
		SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)TRUE, 0);
		SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)TRUE, 0);
		
		SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
		SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)TRUE, 0);
		SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
		SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)TRUE, 0);
		SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)TRUE, 0);
		

		for(int i=0;i<maxPlayers;i++)
			playerStates[i] = net->myConnections[i]->n != NULL ? ps_asked : ps_waiting;
		freeMines.assign(maxPlayers+1, FREE_MINES);
		net->broadcastMessage(Network::mmp_server_broadcast_begin_game, &msg);
		
		starting = true;
		int ret = SetTimer(hWndChat, ID_GAME_START_TIMER, CLIENT_TIMEOUT, NULL);
		if(ret == 0){
			MessageBox(hWndChat, "Could not SetTimer()!", "Error", MB_OK | MB_ICONEXCLAMATION);
		}
	}
}

void GameControllerServer::oneSecondHasPassed(){
	GameController::oneSecondHasPassed();
	switch(gameType){
		case DEATHMATCH:
			break;
	}
}

void GameControllerServer::GameOn(){
	KillTimer(hWndChat, ID_GAME_START_TIMER);
	starting = false;

	for(int i=0;i<maxPlayers;i++){
		if(playerStates[i] == ps_asked){
			if(net->myConnections[i]->n != NULL){
				net->myConnections[i]->Destruct();
				net->myConnections[i]->OnClose();
				PlayerHasLeft(i+1);
			}
		}
	}
	GameController::GameOn();
	net->broadcastMessage(Network::mmp_server_broadcast_accepting_clicks, NULL);
}

void GameControllerServer::CARGameOff(){
	if(starting){ // stopped before it began
		KillTimer(hWndChat, ID_GAME_START_TIMER);
		starting = false;
	}
	GameController::CARGameOff();
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), TRUE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), TRUE);
	EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_TRUST), TRUE);
	
	SendDlgItemMessage(hWndChat, IDB_START_STOP_GAME, WM_SETTEXT, 0, (LPARAM)"Start game");
	SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)FALSE, 0);

	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)FALSE, 0);
	SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)FALSE, 0);
	

	net->broadcastMessage(Network::mmp_server_broadcast_end_game, NULL);

}

bool GameControllerServer::isPlaying(int player){
	return playerStates[player-1] == ps_playing;
}

void GameControllerServer::checkClientHash(int player, int hash, bool canPlay){
	if(playerStates[player-1] != ps_asked)
		return;

	if(!canPlay){
		playerStates[player-1] = ps_waiting;
		return;
	}

	Network::mmpMSG_server_hash_reply msg;

	// in a zero trust game the players have the right size of board, but no mines
	if(hash == mf->getHash(trust == FULL_TRUST)){
		playerStates[player-1] = ps_playing;
		msg.accepted = true;
	}
	else {
		msg.accepted = false;
	}

	net->sendMessage(player, Network::mmp_server_hash_reply, &msg);

}

void GameControllerServer::incommingChatMessage(int player, Network::mmpMSG_chat_message* msg){
	msg->player	= player;
	net->broadcastMessage(Network::mmp_server_broadcast_chat_message, msg);
}
