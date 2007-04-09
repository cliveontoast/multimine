using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class GameControllerServer : GameController
	{
		bool[] clientHashReplies;
		private IForm _form;
		private IForm TopForm
		{
			get { return _form; }
			set { _form = value; }
		}

		public GameControllerServer(IForm form, int _maxPlayers, int port)
			: base()
		{
			this.TopForm = form;
			realPlayer = 0;
			clientHashReplies = null;
			setMaxPlayers(_maxPlayers);
			currentPlayer = realPlayer;

			server_hash = System.Environment.TickCount;

			try
			{
				net = new Network(this, isClient(), null, port);
			}
			catch (Multimine.MMPSocket.SocketException e)
			{
				net = null;
				processErrorMessage(e);
				throw new Exception(null);
			}
		}

		public new void setMaxPlayers(int _maxPlayers){
			clientHashReplies = new bool[_maxPlayers];
			base.setMaxPlayers(_maxPlayers);
		}

		~GameControllerServer(){
			clientHashReplies = null;
			net = null;
			TopForm.EndServer();
		}

		public new void initChatDialog()
		{
			base.initChatDialog();
			TopForm.ServerInitialiseChatDialog();
		}

		public new void variableChange(int variable, int value){
			Network.mmpMSG_server_variable_change msg = new Network.mmpMSG_server_variable_change();
			msg.variable = variable;
			msg.value = value;
			net.broadcastMessageBarSelfClient(Network.MMP.mmp_server_variable_change, msg);
		}

		public bool preloadChecks(Container<int> port, Container<int> maxPlayers)
		{
			try
			{
				port.value = TopForm.ServerPort;
				maxPlayers.value = TopForm.MaxPlayers;
			}
			catch (Exception e)
			{
				TopForm.DisplayMessage("bad input", e.Message + Environment.NewLine + e.StackTrace);
				return false;
			}
			if (port.value >= 65536)
			{
				TopForm.DisplayMessage("bad input", "Please enter a valid port (0 - 65535)");
				return false;
			}
			return true;
		}

		public void postloadSettings()
		{
			TopForm.PostLoadSettings();
			

			base.comboSizeChange(MiningConstants.BEGINNER);
		}
			
		public void comboGameTypeChange(int selectedGameType)
		{
			bool disableScoringTextboxes = isClient();
			switch (selectedGameType)
			{
				case MiningConstants.DEATHMATCH:
					{
						disableScoringTextboxes = true;
						break;
					}
				case MiningConstants.TOURNAMENT:
					{
						TopForm.MultiplierOr3BVLabel = "Multiplier For Neighbouring Mines";
						break;
					}
				case MiningConstants.THREE_BEE_VEE:
					{
						TopForm.MultiplierOr3BVLabel = "Score for each 3BV";
						break;
					}
			}

			TopForm.ApplyComboGameTypeChange(disableScoringTextboxes);
		}

		public void mouseEventMinefield(int player, Container<Point> p, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state)
		{

			if (!endGame && 0 <= p.value.X && p.value.X < mf.getSizeX() && 0 <= p.value.Y && p.value.Y < mf.getSizeY())
			{
				Score.scoreSheet score = new Score.scoreSheet();
				score.current_player = player;
				Minefield.mfReturnMessage ret = mf.mouseEvent(player, p, mouse_action, button_state, score);

				players[score.current_player].score.value += score.cp_score;
				players[score.previous_player].score.value += score.pp_score;
				score.cp_score = players[score.current_player].score.value;
				score.pp_score = players[score.previous_player].score.value;

				// handles when players leave during the game.
				if (score.previous_player == -1)
					score.previous_player = 0;

				if (ret != Minefield.mfReturnMessage.mfrm_nothing)
				{
					Network.mmpMSG_server_broadcast_minefield_click msg = new Network.mmpMSG_server_broadcast_minefield_click();
					msg.click.p.X = p.value.X;
					msg.click.p.Y = p.value.Y;
					msg.click.ma = mouse_action;
					msg.score = score;
					//send the message to the multi-mine server
					net.broadcastMessage(Network.MMP.mmp_server_broadcast_minefield_click, msg);//send the message to the multi-mine server
				}

				//bool finished = false;

				if (mf.isEndOfGame())
				{
					CARGameOff();

					Network.mmpMSG_server_broadcast_player_change_score msg = new Network.mmpMSG_server_broadcast_player_change_score();
					for (int i = 0; i < maxPlayers; i++)
					{
						if (net.myConnections[i].n != null)
						{
							msg.score.current_player = i + 1;
							msg.score.cp_score = 0;
							mf.getEndScoreForPlayer(msg.score);
							players[msg.score.current_player].score.value += msg.score.cp_score;
							msg.score.cp_score = players[msg.score.current_player].score.value;
							net.broadcastMessage(Network.MMP.mmp_server_broadcast_player_change_score, msg);
						}
					}
				}
			}
		}

		public new void mouseEventSmilie(bool mouseInSmilie, GUI.Mouse_Action mouse_action, int button_state){

		}

		public new void redrawSmilie(){

		}

		public new void redrawMinefieldCell(Container<Point> cell){

		}

	/*i dont know why the fuck i need this, i should be able to have direct
						access to the end game attribute, because i inherited it!!!
						endGame' : cannot access public member declared in class 'GameController
						*/
		public bool getEndGame(){
			//return base.endGame;
			throw new NotImplementedException();
		}

		public new void processErrorMessage(Exception e){
			TopForm.DisplayMessage("Server Error", e.Message);
		}

	/** does client side stuff when adding the player
	*	
	*/
		unsafe public void addPlayer(Color colour, char[] name, short playerNo)
		{
			base.addPlayer(colour, name, playerNo);
			NetworkStructures.mmpMSG_client_details msg = new NetworkStructures.mmpMSG_client_details();

			NetworkStructures.CopyFixedChar(players[playerNo].name, msg.name);
			msg.colour = players[playerNo].colour;
			msg.playerNo = players[playerNo].playerNo;

			net.broadcastMessage(Network.MMP.mmp_server_broadcast_new_client, msg);

			NetworkStructures.mmpMSG_client_details msg1 = new NetworkStructures.mmpMSG_client_details();
			for (int i = 1; i <= maxPlayers; i++)
			{
				// player exists
				if (players[i].playerNo == i && i != playerNo)
				{
					msg1.colour = players[i].colour;
					NetworkStructures.CopyFixedChar(players[i].name, msg1.name);
					msg1.playerNo = players[i].playerNo;
					net.sendMessage(playerNo, Network.MMP.mmp_server_send_another_client, msg1);
				}
			}
		}

		unsafe public void sendServerDetails(int playerNo){
			NetworkStructures.mmpMSG_server_details msg1 = new NetworkStructures.mmpMSG_server_details();
			NetworkStructures.CopyFixedChar(serverTitle, msg1.serverTitle);
			msg1.port = net.listener.address.sin_port;
			msg1.combo_size = TopForm.PresetSize;
			msg1.combo_game_type = TopForm.GameType;
			msg1.endGame = endGame;
			msg1.height = TopForm.MinefieldHeight;
			msg1.width = TopForm.MinefieldWidth;
			msg1.mines = TopForm.MinefieldMines;
			msg1.cellMultiplier = TopForm.ScoreCellMultiplier;

			msg1.incorrectFlagPenalty = TopForm.ScoreEndGameIncorrectFlagPenalty;
			msg1.previousPlayerFlagPenalty = TopForm.ScorePreviousPlayerFlagPenalty;
			msg1.revealMine = TopForm.ScoreRevealMine;
			msg1.flaggedCell = TopForm.ScoreFlaggedCell;

			net.sendMessage(playerNo, Network.MMP.mmp_server_details, msg1);
		}

		unsafe public new void changePlayerName(int player, char[] name){
			base.changePlayerName(player, name);

			NetworkStructures.mmpMSG_server_broadcast_client_name msg = new NetworkStructures.mmpMSG_server_broadcast_client_name();
			msg.player = player;
			NetworkStructures.CopyFixedChar(name, msg.name);
			net.broadcastMessage(Network.MMP.mmp_server_broadcast_client_name, msg);
		}

		public new void changePlayerColour(int player, Color colour)
		{
			base.changePlayerColour(player, colour);

			Network.mmpMSG_server_broadcast_client_colour msg = new Network.mmpMSG_server_broadcast_client_colour();
			msg.player = player;
			msg.colour = colour;
			net.broadcastMessage(Network.MMP.mmp_server_broadcast_client_colour, msg);

		}

		public new void PlayerHasLeft(int player){
			base.PlayerHasLeft(player);

			Network.mmpMSG_server_broadcast_client_leaving msg = new Network.mmpMSG_server_broadcast_client_leaving();
			msg.player = player;
			net.broadcastMessage(Network.MMP.mmp_server_broadcast_client_leaving, msg);
		}

		public void closeServer(){
			if (!endGame)
				CARGameOff();
			TopForm.CloseServer();	
		}

		public new void beginNewGame(){
			Network.mmpMSG_server_broadcast_begin_game msg = new Network.mmpMSG_server_broadcast_begin_game();

			bool b;
			msg.height = TopForm.MinefieldHeight;
			msg.width = TopForm.MinefieldWidth;
			msg.mines = TopForm.MinefieldMines;
			msg.game_type = TopForm.GameType;
			msg.seed = System.Environment.TickCount;

			Score.EndGameIncorrectlyFlaggedCell = TopForm.ScoreEndGameIncorrectFlagPenalty;
			Score.FlaggedCell = TopForm.ScoreFlaggedCell;
			Score.PreviousPlayerIncorrectlyFlaggedCellDeduction = TopForm.ScorePreviousPlayerFlagPenalty;
			Score.RevealedBombCell = TopForm.ScoreRevealMine;

			Score.PointsForNeighboursMultiplier = TopForm.ScoreCellMultiplier;
			Score.ThreeBeeVee = (int)Score.PointsForNeighboursMultiplier;
			
			bool begin = base.beginNewGame(msg.width, msg.height, msg.mines, msg.seed, msg.game_type);

			if (!begin)
			{
				TopForm.DisplayMessage("Game creation error", "Please choose a larger arena, or fewer mines");
			}
			else
			{

				TopForm.BeginServer();

				clientHashReplies = new bool[maxPlayers];
				net.broadcastMessage(Network.MMP.mmp_server_broadcast_begin_game, msg);

				this.gameTimer.Start();
			}
		}

		public new void GameOn(){
			gameTimer.Stop();

			for (int i = 0; i < maxPlayers; i++)
			{
				if (!clientHashReplies[i])
				{
					if (net.myConnections[i].n != null)
					{
						net.myConnections[i].Destruct();
						net.myConnections[i].OnClose();
						PlayerHasLeft(i + 1);
					}
				}
			}
			base.GameOn();
			net.broadcastMessage(Network.MMP.mmp_server_broadcast_accepting_clicks, null);
		}

		public new void CARGameOff(){
			base.CARGameOff();

			TopForm.ServerGameOff();
			net.broadcastMessage(Network.MMP.mmp_server_broadcast_end_game, null);

		}

		public void checkClientHash(int player, int hash){
			Network.mmpMSG_server_hash_reply msg = new Network.mmpMSG_server_hash_reply();

			if (hash == mf.getHash())
			{
				clientHashReplies[player - 1] = true;
				msg.accepted = true;
			}
			else
			{
				msg.accepted = false;
			}

			int h = mf.getHash();

			net.sendMessage(player, Network.MMP.mmp_server_hash_reply, msg);

		}

		public void incommingChatMessage(int player, NetworkStructures.mmpMSG_chat_message msg)
		{
			msg.player = player;
			net.broadcastMessage(Network.MMP.mmp_server_broadcast_chat_message, msg);
		}

	}
}
