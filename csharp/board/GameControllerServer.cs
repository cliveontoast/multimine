using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
	unsafe public class GameControllerServer
	{
		bool* clientHashReplies;

		public GameControllerServer(HWND hWnd, int _maxPlayers, int port)
			: base(hWnd)
		{
			hWndChat = hWnd;
			realPlayer = 0;
			clientHashReplies = null;
			setMaxPlayers(_maxPlayers);
	*currentPlayer = realPlayer;

			server_hash = GetTickCount();
			
			try { 
				net = new Network(this, isClient(), null, port);
			}
			catch (MMPSocket::SocketException e){
				delete net;
				net = null;
				processErrorMessage(e);
				throw Exception(null);
			}
		}

		public void setMaxPlayers(int _maxPlayers){
	delete[] clientHashReplies;
			clientHashReplies = new bool[_maxPlayers];
			base.setMaxPlayers(_maxPlayers);
		}

		~GameControllerServer(){
	delete[] clientHashReplies;
	delete net;
			net = null;
			SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Start Server\0");
			SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			
			SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)TRUE, 0);
			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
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

		public void initChatDialog(HWND hWndChat)
		{
			base.initChatDialog(hWndChat);
			
			EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_SERVER), TRUE);
			SetDlgItemInt(hWndChat, IDC_EDIT_MAX_PLAYERS, 4, FALSE);
			SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SetDlgItemInt(hWndChat, IDC_EDIT_PORT, DEFAULT_PORT, FALSE);
			SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, WM_SETTEXT, 0, (LPARAM)"A nameless server");

		}

		public void variableChange(int variable, int value){
			Network.mmpMSG_server_variable_change msg;
			msg.variable = variable;
			msg.value = value;
	net->broadcastMessageBarSelfClient(Network.mmp_server_variable_change, &msg);
		}

		public bool preloadChecks(HWND hWnd, int* port, int* maxPlayers)
		{
			bool b;
			bool s=true;
	*port = GetDlgItemInt(hWnd,IDC_EDIT_PORT, &b, s);
	*maxPlayers = GetDlgItemInt(hWnd,IDC_EDIT_MAX_PLAYERS, &b, s);
			if(b != TRUE){
				MessageBox(hWnd, "bad input", "Please enter a valid number", MB_OK | MB_ICONEXCLAMATION);
				return false;
			}
	if(*port >= 65536){
				MessageBox(hWnd, "bad input", "Please enter a valid port (0 - 65535)", MB_OK | MB_ICONEXCLAMATION);
				return false;
			}
			return true;
		}

		public void postloadSettings(HWND hWndMain)
		{
			GetDlgItemText(hWnd, IDC_EDIT_NAME, serverTitle, NAME_MAX);
								
			SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)TRUE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)TRUE, 0);
			SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Stop Server\0");
			SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)TRUE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)FALSE, 0);

			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), TRUE);
			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), TRUE);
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
			

			base.comboSizeChange(BEGINNER);
		}
			
		public void comboGameTypeChange(int selectedGameType)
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
				
public void mouseEventMinefield(int player, Point* p,  GUI.Mouse_Action mouse_action, int button_state){
			
	if(!endGame && 0 <= p->X && p->X < mf->getSizeX() && 0 <= p->Y && p->Y < mf->getSizeY()){
				Score.scoreSheet score;
		memset(&score, 0, sizeof(score));
				score.current_player = player;
		Minefield.mfReturnMessage ret = mf->mouseEvent(player, p, mouse_action, button_state, &score);

				players[score.current_player].score += score.cp_score;
				players[score.previous_player].score += score.pp_score;
				score.cp_score = players[score.current_player].score;
				score.pp_score = players[score.previous_player].score;
				
				// handles when players leave during the game.
				if(score.previous_player == -1)
					score.previous_player = 0;

				if(ret != Minefield.mfrm_nothing){
					Network.mmpMSG_server_broadcast_minefield_click msg;
			msg.click.p.X = p->X;
			msg.click.p.Y = p->Y;
					msg.click.ma = mouse_action;
					msg.score = score;
					//send the message to the multi-mine server
			net->broadcastMessage(Network.mmp_server_broadcast_minefield_click, &msg);//send the message to the multi-mine server
				}

				//bool finished = false;
				
		if(mf->isEndOfGame()){
					CARGameOff();
								
					Network.mmpMSG_server_broadcast_player_change_score msg;
			memset(&msg.score, 0, sizeof(score));
					for(int i=0;i<maxPlayers;i++){
				if(net->myConnections[i]->n != NULL){
							msg.score.current_player = i+1;
							msg.score.cp_score = 0;
					mf->getEndScoreForPlayer(&msg.score);
							players[msg.score.current_player].score += msg.score.cp_score;
							msg.score.cp_score = players[msg.score.current_player].score;
					net->broadcastMessage(Network.mmp_server_broadcast_player_change_score, &msg);
						}
					}	
				}
			}


		}

		public void mouseEventSmilie(bool mouseInSmilie, GUI.Mouse_Action mouse_action, int button_state){

		}

		public void redrawSmilie(){

		}

		public void redrawMinefieldCell(Point* cell){

		}

	/*i dont know why the fuck i need this, i should be able to have direct
						access to the end game attribute, because i inherited it!!!
						endGame' : cannot access public member declared in class 'GameController
						*/
		public bool getEndGame(){
			return base.endGame;
		}

		public void processErrorMessage(Exception e){
			MessageBox(hWnd, e.msg , "Server Error", MB_OK | MB_ICONERROR);
			// delete e.msg;
			e.Message = null;
		}

	/** does client side stuff when adding the player
	*	
	*/
		public void addPlayer(COLORREF colour, char* name, short playerNo)
		{
			base.addPlayer(colour, name, playerNo);
			Network.mmpMSG_client_details msg;
			
			memcpy(&msg.name, players[playerNo].name, NAME_MAX);
	msg.colour = players[playerNo].colour->ToCOLORREF();
			msg.playerNo = players[playerNo].playerNo;

	net->broadcastMessage(Network.mmp_server_broadcast_new_client, &msg);

			Network.mmpMSG_client_details msg1;
			for(int i=1;i<=maxPlayers;i++){
				// player exists
				if(players[i].playerNo == i && i != playerNo){
			msg1.colour = players[i].colour->ToCOLORREF();
					memcpy(msg1.name, players[i].name, NAME_MAX);
					msg1.playerNo = players[i].playerNo;
			net->sendMessage(playerNo, Network.mmp_server_send_another_client, &msg1);
				}
			}
		}

		public void sendServerDetails(int playerNo){
			Network.mmpMSG_server_details msg1;
			memcpy(msg1.serverTitle, serverTitle, NAME_MAX);
	msg1.port = ntohs(net->listener->address.sin_port);
			msg1.combo_size = SendDlgItemMessage(hWnd, IDC_COMBO_SIZE, CB_GETCURSEL, 0, 0);
			msg1.combo_game_type = SendDlgItemMessage(hWnd, IDC_COMBO_GAME_TYPE, CB_GETCURSEL, 0, 0);
			msg1.endGame = endGame;
			bool b;
			msg1.height = GetDlgItemInt(hWnd, IDC_EDIT_HEIGHT, &b, FALSE); 
			if(b == false)
				msg1.height = 0;
			msg1.width = GetDlgItemInt(hWnd, IDC_EDIT_WIDTH, &b, FALSE); 
			if(b == false)
				msg1.width = 0;
			msg1.mines = GetDlgItemInt(hWnd, IDC_EDIT_MINES, &b, FALSE); 
			if(b == false)
				msg1.mines = 0;
			
			GetDlgItemText(hWnd, IDC_EDIT_SCORE_MULTIPLIER,msg1.cellMultiplier,MULTIPLIER_TEXT_LENGTH);
			msg1.incorrectFlagPenalty = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, &b, FALSE);
			msg1.previousPlayerFlagPenalty = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, &b, FALSE);
			msg1.revealMine = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_REVEAL_MINE, &b, FALSE);
			msg1.flaggedCell = GetDlgItemInt(hWnd, IDC_EDIT_SCORE_FLAGGED_CELL, &b, FALSE);

	net->sendMessage(playerNo, Network.mmp_server_details, &msg1);
		}

		public void changePlayerName(int player, char[] name){
			base.changePlayerName(player, name);
			
			Network::mmpMSG_server_broadcast_client_name msg;
			msg.player = player;
			memcpy(msg.name, name, NAME_MAX);
			net->broadcastMessage(Network.mmp_server_broadcast_client_name, &msg);
		}

		public void changePlayerColour(int player, COLORREF colour)
		{
			base.changePlayerColour(player, colour);

			Network.mmpMSG_server_broadcast_client_colour msg;
			msg.player = player;
			msg.colour = colour;
			net->broadcastMessage(Network.mmp_server_broadcast_client_colour, &msg);

		}

		public void PlayerHasLeft(int player){
			base.PlayerHasLeft(player);
			
			Network.mmpMSG_server_broadcast_client_leaving msg;
			msg.player = player;
			net->broadcastMessage(Network.mmp_server_broadcast_client_leaving, &msg);
		}

		public void closeServer(){
			if(!endGame)
				CARGameOff();
			EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), FALSE);

			SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Start Server\0");
			SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)TRUE, 0);

			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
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

		public void beginNewGame(){
			Network.mmpMSG_server_broadcast_begin_game msg;

			bool b;
			msg.height = GetDlgItemInt(hWnd, IDC_EDIT_HEIGHT, &b, FALSE); 
			msg.width = GetDlgItemInt(hWnd, IDC_EDIT_WIDTH, &b, FALSE); 
			msg.mines = GetDlgItemInt(hWnd, IDC_EDIT_MINES, &b, FALSE); 
			msg.game_type = SendDlgItemMessage(hWnd, IDC_COMBO_GAME_TYPE, CB_GETCURSEL, 0, 0);
			msg.seed = GetTickCount();

			Score.EndGameIncorrectlyFlaggedCell =					GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY		, &b, FALSE);
			Score.FlaggedCell =										GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_FLAGGED_CELL							, &b, FALSE);
			Score.PreviousPlayerIncorrectlyFlaggedCellDeduction =	GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY	, &b, FALSE);
			Score.RevealedBombCell =								GetDlgItemInt(	hWnd, IDC_EDIT_SCORE_REVEAL_MINE							, &b, FALSE);
			
			char* multiplierText = new char[5];
			try
			{
				int returnValue =									GetDlgItemText(	hWnd, IDC_EDIT_SCORE_MULTIPLIER,	multiplierText, 5);
				Score.PointsForNeighboursMultiplier = atof(multiplierText);
				Score.ThreeBeeVee = (int)Score.PointsForNeighboursMultiplier;
				//delete[] multiplierText;
				multiplierText = null;
			}
			catch (Exception ex)
			{
				if (multiplierText != null)
					//delete[] multiplierText;
					multiplierText = null;
				MessageBox(null, ex.msg, "Multiplier error: Please fix up the multiplier number", MB_OK);
				return;
			}
			
			bool begin = GameController.beginNewGame(msg.width, msg.height, msg.mines, msg.seed, msg.game_type);
			
			if(!begin){
				MessageBox(null, "Please choose a larger arena, or fewer mines", "Game creation error", MB_OK);
			}
			else {

				EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
				EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
				SendDlgItemMessage(hWndChat, IDB_START_STOP_GAME, WM_SETTEXT, 0, (LPARAM)"Stop game");
				SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)TRUE, 0);
				SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)TRUE, 0);
				SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)TRUE, 0);
				
				SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
				SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)TRUE, 0);
				SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
				SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)TRUE, 0);
				SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)TRUE, 0);
				

				memset(clientHashReplies, 0, sizeof(bool)*maxPlayers);
				net->broadcastMessage(Network.mmp_server_broadcast_begin_game, msg);
				
				int ret = SetTimer(hWndChat, ID_GAME_START_TIMER, CLIENT_TIMEOUT, null);
				if(ret == 0){
					MessageBox(hWndChat, "Could not SetTimer()!", "Error", MB_OK | MB_ICONEXCLAMATION);
				}
			}
		}

		public void oneSecondHasPassed(){
			base.oneSecondHasPassed();
			switch(gameType){
				case DEATHMATCH:
					break;
			}
		}

		public void GameOn(){
			KillTimer(hWndChat, ID_GAME_START_TIMER);

			for(int i=0;i<maxPlayers;i++){
				if(!clientHashReplies[i]){
			if(net->myConnections[i]->n != NULL){
				net->myConnections[i]->Destruct();
				net->myConnections[i]->OnClose();
						PlayerHasLeft(i+1);
					}
				}
			}
			base.GameOn();
			net->broadcastMessage(Network.mmp_server_broadcast_accepting_clicks, null);
		}

		public void CARGameOff(){
			base.CARGameOff();
			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), TRUE);
			EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), TRUE);
			
			SendDlgItemMessage(hWndChat, IDB_START_STOP_GAME, WM_SETTEXT, 0, (LPARAM)"Start game");
			SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)FALSE, 0);

			SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)FALSE, 0);
			SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)FALSE, 0);
			

			net->broadcastMessage(Network.mmp_server_broadcast_end_game, null);

		}

		public void checkClientHash(int player, int hash){
			Network.mmpMSG_server_hash_reply msg;

	if(hash == mf->getHash()){
				clientHashReplies[player-1] = true;
				msg.accepted = true;
			}
			else {
				msg.accepted = false;
			}

	int h = mf->getHash();
			
			net->sendMessage(player, Network.mmp_server_hash_reply, &msg);

		}

		public void incommingChatMessage(int player, Network.mmpMSG_chat_message* msg){
	msg->player	= player;
	net->broadcastMessage(Network.mmp_server_broadcast_chat_message, msg);
		}

	}
}
