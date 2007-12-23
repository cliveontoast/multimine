using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace Multimine
{
	public class GameControllerServer : GameController
	{
		bool[] clientHashReplies;
		int gameCountDown;

		private IForm _form;
		public IForm TopForm
		{
			get { return _form; }
			private set { _form = value; }
		}

		public override bool isClient() { return false; }

		protected override IForm myTopForm()
		{
			return TopForm;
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
			catch (SocketException e)
			{
				net = null;
				processErrorMessage(e);
				throw new Exception("couldn't create a network object", e);
			}
		}

		public new void setMaxPlayers(int _maxPlayers){
			clientHashReplies = new bool[_maxPlayers];
			base.setMaxPlayers(_maxPlayers);
		}

		~GameControllerServer(){
			closeServer();
		}

		public override void initChatDialog()
		{
			TopForm.ServerInitialiseChatDialog();
		}

		public override void variableChange(GameVariable variable, int value){
			Network.mmpMSG_server_variable_change msg = new Network.mmpMSG_server_variable_change();
			msg.variable = variable;
			msg.value = value;
			net.broadcastMessageBarSelfClient(Network.MMP.mmp_server_variable_change, msg);
		}

		public static bool preloadChecks(int port, int maxPlayers, ref string errorMessage)
		{
			if (port < 0 || port > 65535)
			{
				errorMessage = "Please enter a valid port (0 - 65535)";
				return false;
			}
			if (maxPlayers < 1 || maxPlayers > 8)
			{
				errorMessage = "Please enter a max player number inbetween 0 and 9";
				return false;
			}
			return true;
		}

		public void postloadSettings()
		{
			TopForm.PostLoadSettings();
			

			comboSizeChange(MiningConstants.BEGINNER);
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
			variableChange(GameVariable.GameType, selectedGameType);

			TopForm.ApplyComboGameTypeChange(disableScoringTextboxes);
		}

		public override void mouseEventMinefield(Graphics g, int player, Container<Point> p, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state)
		{
			if (g != null)
				throw new Exception("Server doesn't need a graphics object, don't pass one, pass null instead");

			if (!endGame && 0 <= p.value.X && p.value.X < mf.getSizeX() && 0 <= p.value.Y && p.value.Y < mf.getSizeY())
			{
				Score.scoreSheet score = new Score.scoreSheet();
				score.current_player = player;
				Minefield.mfReturnMessage ret = mf.mouseEvent(g, player, p, mouse_action, button_state, score);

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
						if (net.myConnections[i].net != null)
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

		public override void mouseEventSmilie(Graphics g, bool inSmilie, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state)
		{
			
		}

		public override void redrawSmilie(Graphics g){

		}

		public override void redrawMinefieldCell(Graphics g, Container<Point> cell){

		}

	/*i dont know why the fuck i need this, i should be able to have direct
						access to the end game attribute, because i inherited it!!!
						endGame' : cannot access public member declared in class 'GameController
						*/
		public bool getEndGame(){
			//return base.endGame;
			throw new NotImplementedException();
		}

		public override void processErrorMessage(Exception e){
			TopForm.DisplayMessage("Server Error", e.Message);
		}

	/** does client side stuff when adding the player
	*	
	*/
		protected override void addNewPlayer(Color colour, string name, int playerNo)
		{
			Network.mmpMSG_client_details msg = new Network.mmpMSG_client_details();

			msg.name = players[playerNo].name;
			msg.colour = players[playerNo].colour;
			msg.playerNo = players[playerNo].playerNo;

			net.broadcastMessage(Network.MMP.mmp_server_broadcast_new_client, msg);

			Network.mmpMSG_client_details msg1 = new Network.mmpMSG_client_details();
			for (int i = 1; i <= maxPlayers; i++)
			{
				// player exists
				if (players[i].playerNo == i && i != playerNo)
				{
					msg1.colour = players[i].colour;
					msg1.name = players[i].name;
					msg1.playerNo = players[i].playerNo;
					net.sendMessage(playerNo, Network.MMP.mmp_server_send_another_client, msg1);
				}
			}
		}

		public void sendServerDetails(int playerNo){
			Network.mmpMSG_server_details msg1 = new Network.mmpMSG_server_details();
			// todo fix me
			msg1.serverTitle = serverTitle;
			msg1.port = net.listener.listeningPort;
			msg1.combo_size = TopForm.PresetSize;
			msg1.combo_game_type = TopForm.GameType;
			msg1.endGame = endGame;
			msg1.height = TopForm.MinefieldHeight;
			msg1.width = TopForm.MinefieldWidth;
			msg1.mines = TopForm.MinefieldMines;
			msg1.cellMultiplier = TopForm.ScoreCellMultiplier_Int;

			msg1.incorrectFlagPenalty = TopForm.ScoreEndGameIncorrectFlagPenalty;
			msg1.previousPlayerFlagPenalty = TopForm.ScorePreviousPlayerFlagPenalty;
			msg1.revealMine = TopForm.ScoreRevealMine;
			msg1.flaggedCell = TopForm.ScoreFlaggedCell;

			net.sendMessage(playerNo, Network.MMP.mmp_server_details, msg1);
		}

		public new void changePlayerName(int player, string name){
			base.changePlayerName(player, name);

			Network.mmpMSG_server_broadcast_client_name msg = new Network.mmpMSG_server_broadcast_client_name();
			msg.player = player;
			msg.name = name;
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
			
			clientHashReplies = null;
			if (net != null)
			{
				net.DestroyNetwork();
				net = null;
				TopForm.CloseServer();
			}
		}

		public void beginNewGame(){
			Network.mmpMSG_server_broadcast_begin_game msg = new Network.mmpMSG_server_broadcast_begin_game();

			msg.height = TopForm.MinefieldHeight;
			msg.width = TopForm.MinefieldWidth;
			msg.mines = TopForm.MinefieldMines;
			msg.game_type = TopForm.GameType;
			msg.seed = System.Environment.TickCount;

			Score.EndGameIncorrectlyFlaggedCell = TopForm.ScoreEndGameIncorrectFlagPenalty;
			Score.FlaggedCell = TopForm.ScoreFlaggedCell;
			Score.PreviousPlayerIncorrectlyFlaggedCellDeduction = TopForm.ScorePreviousPlayerFlagPenalty;
			Score.RevealedBombCell = TopForm.ScoreRevealMine;

			Score.PointsForNeighboursMultiplier =(int)Score.PointsForNeighboursMultiplier;
			Score.ThreeBeeVee = TopForm.ScoreCellMultiplier_Int;
			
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
				gameCountDown = 5;

				this.gameTimer.Start();
				this.gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(beginNewGame_TimerElapsed);
			}
		}

		void beginNewGame_TimerElapsed(object sender, System.Timers.ElapsedEventArgs e)
		{
			gameCountDown--;
			if (gameCountDown <= 0)
			{
				this.gameTimer.Elapsed -= new System.Timers.ElapsedEventHandler(beginNewGame_TimerElapsed);
				GameOn();
			}
		}

		protected override void GameOnOverride()
		{
			for (int i = 0; i < maxPlayers; i++)
			{
				if (!clientHashReplies[i])
				{
					if (net.myConnections[i].net != null)
					{
						net.myConnections[i].Destruct();
						PlayerHasLeft(i + 1);
					}
				}
			}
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

		public void incommingChatMessage(int player, Network.mmpMSG_chat_message msg)
		{
			msg.player = player;
			net.broadcastMessage(Network.MMP.mmp_server_broadcast_chat_message, msg);
		}

		public override void populateComboBoxes(){}

		public override void comboSizeChange(int selected)
		{
			variableChange(GameVariable.MinefieldSize, selected);
			
			Container<int> height = new Container<int>(), width = new Container<int>(), bombs = new Container<int>();
			getGameSizeInformation(selected, height, width, bombs);
			TopForm.MinefieldHeight = height.value;
			TopForm.MinefieldWidth = width.value;
			TopForm.MinefieldMines = bombs.value;
		}

		public override void revealCells(Graphics g, List<Point> cells)
		{
			
		}
	}
}
