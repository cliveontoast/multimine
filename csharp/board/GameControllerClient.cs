using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
/** Game Controller for a client. Adds extra bits that the Client requires, such as a gui!
*
*/
	public class GameControllerClient : GameController
	{
		private bool _ConnectedToServer;
		public bool ConnectedToServer
		{
			get { return _ConnectedToServer; }
			private set { _ConnectedToServer = value; }
		}

		public static string last_player_file = "Player.nfo";
		public static string recent_servers_file = "Servers.nfo";

		public Smilie s;	/**<	The smilie for the game.	*/

		public GUI gui;	/**<	The GUI of this game controller */
		public int playerNum;	/**<	The client's player number. */

	/** Adds extra information required by client guis
	*	@param dwStyle Sets the GUI's dwStyle to this value.
	*	@param bMenu Sets the GUI's bMenu to this value.
	*	@param dwExStyle Sets the GUI's dwExStyle to this value.
	*	@param maxPlayres sets the clients maxPlayers to this value.
	*/
		public GameControllerClient(IForm form, bool bMenu)
			:
			base()
		{
			s = new Smilie(this);
			gui = new GUI(form, this, bMenu);

			gui.addTimer(ddgt);
			gui.addSmilie(s);
			gui.addBombCounter(ddbc);
			gui.addTopbar();

			gui.addMinefield(mf);
			beginNewGame(30, 30, 150, System.Environment.TickCount, MiningConstants.DEATHMATCH);


			//setMaxPlayers(1);
			setMaxPlayers(0);

			currentPlayer = 0;
			realPlayer = 0;
			playerNum = 0;

			//System.IO.FileInfo file;
			//char[] name = new char[Network.NAME_MAX];
			//char[] colHex = new char[9];
			//Color colour;

			//if ((file = fopen(last_player_file, "r")) == null)
			//{
			//    nameRandomizer(name);
			//    colourRandomizer(&colour);
			//}
			//else
			//{
			//    if (fgets(name, NAME_MAX, file) == null)
			//    {
			//        nameRandomizer(name);
			//        colourRandomizer(&colour);
			//    }
			//    else
			//    {
			//        for (int i = 0; i < NAME_MAX; i++)
			//            if (name[i] == '\n')
			//                break;
			//        name[i] = '\0';
			//        if (name[0] == '\0')
			//            nameRandomizer(name);
			//        if (fgets(colHex, 9, file) == null)
			//        {
			//            colourRandomizer(&colour);
			//        }
			//        else
			//        {
			//            int c = strtol(colHex, null, 0x10);
			//            if (c == 0)
			//                colourRandomizer(&colour);
			//            else
			//                colour = (COLORREF)c;
			//        }
			//    }
			//    fclose(file);
			//}


			addPlayer(Color.Red, "pants", 0);

			endGame = false;

		}

		public void writePlayerSettings(){
		//    System.IO.File file;
		//    if( (file = fopen(last_player_file, "w" )) == null ){
		//        MessageBox(hWnd, "Could not write player settings to the storage device.\n\nThis just your player settings will not be remembered next time you load Multimine.", "Average Error", MB_OK | MB_ICONEXCLAMATION);
		//    }
		//    else {
		//if(fprintf(file, "%s\n%X", players[0].name, players[0].colour.value.ToCOLORREF()) < 0){
		//            MessageBox(hWnd, "Could not write player settings to the file.\n\nThis just your player settings will not be remembered next time you load Multimine.", "Average Error", MB_OK | MB_ICONEXCLAMATION);
		//        }
		//    }
		//    fclose(file);
		}


		public void changeMyColour(Graphics g, Color colour)
		{
			if (colour != players[0].colour)
			{
				if (net != null && endGame || net == null)
				{
					base.changePlayerColour(0, colour);
					writePlayerSettings();
					if (net != null)
					{
						Network.mmpMSG_client_change_colour msg = new Network.mmpMSG_client_change_colour();
						msg.colour = colour;
						net.sendMessage(Network.MMP.mmp_client_change_colour, msg);
					}
					else
					{
						gui.redrawDigitalDisplayGUI(g, players[0].ddgui);
					}
				}
			}
		}

		public void changeMyName(string name){
			if (name == players[0].name)
			{
				base.changePlayerName(0, name);

				if (net != null)
				{
					Network.mmpMSG_client_change_name msg = new Network.mmpMSG_client_change_name();
					msg.name = name;
					net.sendMessage(Network.MMP.mmp_client_change_name, msg);
				}
				writePlayerSettings();
			}
		}

		public new void changePlayerName(int player, string name){
			base.changePlayerName(player, name);
			MyTopForm.RedrawPlayerList();
		}

		public void changePlayerColour(Graphics g, int player, Color colour)
		{
			base.changePlayerColour(player, colour);
			if (player != 0 && players[player].playerNo != players[0].playerNo)
			{
				gui.redrawDigitalDisplayGUI(g, players[player].ddgui);
			}
			else
			{
				gui.redrawDigitalDisplayGUI(g, players[0].ddgui);
			}
			MyTopForm.RedrawPlayerList();
		}

		public void addPlayerToList(int player)
        {
			MyTopForm.AddPlayerToList(players[player]);
		}

		public void deletePlayerFromList(int player)
        {
			MyTopForm.RemovePlayerFromList(players[player]);
		}

		public void changeMaxPlayers(int _maxPlayers)
        {
			Player zero = new Player();
			zero.colour = players[0].colour;
			zero.name = players[0].name;
			
			setMaxPlayers(_maxPlayers);
			addPlayer(zero.colour, zero.name, 0);
		}

		public new void setMaxPlayers(int _maxPlayers){
			gui.tb.deleteAllPlayers();
			base.setMaxPlayers(_maxPlayers);
		}

		public override void initChatDialog()
		{
			MyTopForm.InitialiseChatWindow();
		}

		//public bool connectToServer(Network OtherNetwork)
		//{
		//    net = new Network(this, OtherNetwork, isClient());
		//    return true;
		//}

		public bool connectToServer(string ip, int port){
			if (net == null)
			{
				try
				{
					net = new Network(this, isClient(), ip, port);
					return true;
				}
				catch (System.Net.Sockets.SocketException e)
				{
					net = null;
					System.Windows.Forms.MessageBox.Show("bummer! " + e.Message + Environment.NewLine + e.StackTrace);
					processErrorMessage(e);
				}
			}
			return false;
		}

		public void ServerAcceptedConnection(int _server_hash, int maxPlayers){
			server_hash = _server_hash;

			changeMaxPlayers(maxPlayers);

			Network.mmpMSG_client_reply_client_data msg = new Network.mmpMSG_client_reply_client_data();
			msg.colour = players[0].colour;
			msg.name = players[0].name;
			msg.server_hash = server_hash;
			msg.version = MiningConstants.MULTI_MINE_VERSION;

			net.sendMessage(Network.MMP.mmp_client_reply_client_data, msg);

		}

		public void ServerAcceptedClient(Color colour, string name, int playerNo)
		{
			if (colour != players[0].colour || !Array.Equals(name, players[0].name))
			{
				throw new NotImplementedException("the name and or colour came back wrong.");
				// resend player details
			}
			else
			{
				if (!MyTopForm.IsPartOfServer)
				{
					// wtf is this here for? it's in the C++ version
					requestServerInformation();
				}
				else
					MyTopForm.ServerAcceptedClientConnection();

				players[0].playerNo = playerNo;
				addPlayer(colour, name, playerNo);
				players[0].dd.pinteger = players[playerNo].dd.pinteger;
				
			}
		}

		public void requestServerInformation(){
			if (net == null)
			{
				System.Windows.Forms.MessageBox.Show("GCC says net is null", "sorry", 0);
				return;
			}
			net.sendMessage(Network.MMP.mmp_client_request_server_details, null);

			string introduction = "5 pts for flagging a square\r\n-40 at the end of the game for an incorrect flag\r\n-30 if someone clicks on your flag at it turns out the cell does not contain a mine\r\n-20 for clicking on a mine\r\n+x if you reveal a cell with x neighbouring mines.\r\n0 pts for revealing a nothing square and any squares it reveals.\0";
			MyTopForm.SendIntroduction(introduction);
		}

		public void ServerSendingDetails(string _serverTitle, int port, int combo_size,
										int combo_game_type, int height, int width, int mines, bool _endGame,
										int incorrectFlagPenalty, int flaggedCell, int previousPlayerFlagPenalty, int revealMine, int cellMultiplier)
		{

			MyTopForm.SetServerTitle("Connected to -= " + _serverTitle + " =-");
			MyTopForm.ServerPort = port;
			
			MyTopForm.PresetSize = combo_size;
			MyTopForm.GameType = combo_game_type;

			//// must be after combo change
			MyTopForm.MinefieldHeight = height;
			MyTopForm.MinefieldWidth = width;
			MyTopForm.MinefieldMines = mines;
			MyTopForm.MaxPlayers = maxPlayers;

			MyTopForm.ScorePreviousPlayerFlagPenalty = incorrectFlagPenalty;
			MyTopForm.ScoreFlaggedCell = flaggedCell;
			MyTopForm.ScorePreviousPlayerFlagPenalty = previousPlayerFlagPenalty;
			MyTopForm.ScoreRevealMine = revealMine;
			MyTopForm.ScoreCellMultiplier_Int = cellMultiplier;

			endGame = _endGame;
			if (!endGame)
			{
				MyTopForm.SetGameInProgress();
			}
		}

		~GameControllerClient(){
			gui = null;
			s = null;
		}

		public override void processErrorMessage(Exception e){
			MyTopForm.DisplayMessage("Network Error", e.Message);
		}

		public override void mouseEventMinefield(Graphics g, int player, Container<Point> p, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state)
		{
			if (!endGame && 0 <= p.value.X && p.value.X < mf.getSizeX() && 0 <= p.value.Y && p.value.Y < mf.getSizeY())
			{
				Score.scoreSheet score = new Score.scoreSheet();
				Minefield.mfReturnMessage ret = mf.mouseEvent(g, player, p, mouse_action, button_state, score);

				if (player == 0)
				{
					if (ret != Minefield.mfReturnMessage.mfrm_nothing)
					{
						if (net != null)
						{
							Network.mmpMSG_client_minefield_click msg = new Network.mmpMSG_client_minefield_click();
							msg.ma = mouse_action;
							msg.p.X = p.value.X;
							msg.p.Y = p.value.Y;
							net.sendMessage(Network.MMP.mmp_client_minefield_click, msg);
						}
					}

					if (ret == Minefield.mfReturnMessage.mfrm_flag_point)
					{
						if (mf.cells(p).cState == Cell.STATE.flagged)
						{
							ddbc.pinteger.value++;
						}
						else
						{
							ddbc.pinteger.value--;
						}
						gui.redrawDigitalDisplayGUI(g, gui.bombDisplay);
					}
				}

			}
			else if (mouse_action == GUI.Mouse_Action.ma_mouse_move)
			{
				if (mf.previousCell.value.X != -3 && mf.previousCell.value.Y != -3)
				{
					if ((button_state & PlatformConstants.MouseButtonState.MK_LBUTTON) != PlatformConstants.MouseButtonState.Nothing)
					{
						if (mf.undepress(mf.previousCell))
							redrawMinefieldCell(g, mf.previousCell);
					}

					if ((button_state & PlatformConstants.MouseButtonState.MK_MBUTTON) != PlatformConstants.MouseButtonState.Nothing)
					{
						mf.deUnpressSet(g, mf.previousCell, false);
					}
					mf.previousCell.value.X = -3;
					mf.previousCell.value.Y = -3;
				}
			}
		}

		public delegate void UpdatePlayerScoreDelegate(Graphics g, Score.scoreSheet score);
		public void updatePlayerScore(Score.scoreSheet score)
		{
			MyTopForm.BeginInvokeUpdatePlayerScore(updatePlayerScore, score);
		}

	    public void updatePlayerScore(Graphics g, Score.scoreSheet score){

			int temp_player;
			if (score.current_player == players[0].playerNo)
				temp_player = 0;
			else
				temp_player = score.current_player;
			players[temp_player].score.value = score.cp_score;
			gui.redrawDigitalDisplayGUI(g, players[temp_player].ddgui);

			if (score.previous_player == players[0].playerNo)
				temp_player = 0;
			else
				temp_player = score.previous_player;
			if (players[temp_player].score.value != score.pp_score && score.previous_player != 0)
			{
				players[temp_player].score.value = score.pp_score;
				gui.redrawDigitalDisplayGUI(g, players[temp_player].ddgui);
			}
		}

		public override void mouseEventSmilie(Graphics g, bool mouseInSmilie, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state){
			s.mouseEvent(g, mouseInSmilie, mouse_action, button_state);
		}

		public override void redrawSmilie(Graphics g){
			gui.redrawSmilie(g);
		}

		public override void redrawMinefieldCell(Graphics g, Container<Point> cell){
			gui.redrawMinefieldCell(g, cell.value);
		}

		public override void revealCells(Graphics g, List<Point> cells){
			gui.drawCells(g, cells);
		}

		public bool getEndGame(){
			return this.endGame;
		}

		public int getmaxplayers(){
			return maxPlayers;
		}

		public Player getplayer(int i){
			return players[i];
		}

		public override bool isClient(){
			return true;
		}

		protected override void addNewPlayer(Color colour, string name, int playerNo)
		{
			if (playerNo == 0 || players[playerNo].playerNo != players[0].playerNo)
			{
				gui.tb.addPlayer(players[playerNo]);
			}
			else
			{
				players[playerNo].dd = players[0].dd;
				players[playerNo].ddgui = players[0].ddgui;
			}
			if (playerNo != 0)
			{
				addPlayerToList(playerNo);
			}
			
		}

		protected override IForm myTopForm()
		{
			return gui.topForm;
		}
		//public void variableChange(int variable, int value){
		//    throw new ArgumentException();
			//switch(variable){
			//    case IDC_COMBO_SIZE:
			//        comboSizeChange(value);
			//        // not break
			//    case IDC_COMBO_GAME_TYPE:
			//        SendDlgItemMessage(hWndChat, variable, CB_SETCURSEL, value, 0);
			//    break;
				
			//    case IDC_EDIT_HEIGHT:
			//    case IDC_EDIT_WIDTH:
			//    case IDC_EDIT_MINES:
			//    case IDC_EDIT_PORT:
			//    case IDC_EDIT_MAX_PLAYERS:
			//    case IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY:
			//    case IDC_EDIT_SCORE_FLAGGED_CELL:
			//    case IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY:
			//    case IDC_EDIT_SCORE_REVEAL_MINE:
			//        SetDlgItemInt(hWndChat, variable, value, FALSE);
			//        break;
			//    case IDC_EDIT_SCORE_MULTIPLIER:
			//    case IDC_EDIT_NAME:
			//        SetDlgItemText(hWndChat, variable, (char*)value);
			//        break;
			//}
		//}

		public new void PlayerHasLeft(int player){
			deletePlayerFromList(player);
			gui.tb.delPlayer(players[player]);
			base.PlayerHasLeft(player);
			if (endGame)
				MyTopForm.SetChatForegroundWindow();
		}

		public void leaveServer(){
			net = null;
			changeMaxPlayers(1);
			beginNewGame(mf.getSizeX(), mf.getSizeY(), mf.bombs, System.Environment.TickCount, MiningConstants.DEATHMATCH);


			if (this.ConnectedToServer)
			{
				MyTopForm.LeaveServer();
			}
			if (!endGame)
				CARGameOff();

			//hWndChat = null;
			//hWndClient = null;
		}

		public new bool beginNewGame(int x, int y, int bombs, int seed, int gameType){
			if (base.beginNewGame(x, y, bombs, seed, gameType) == false)
			{
				return false;
				// do bad stuff...?	
			}

			gui.mfgui.mfChange();

			if (net != null)
			{
				Network.mmpMSG_client_returns_minefield_hash msg = new Network.mmpMSG_client_returns_minefield_hash();
				msg.hash = mf.getHash();
				net.sendMessage(Network.MMP.mmp_client_returns_minefield_hash, msg);
			}
			return true;
		}

		public void oneSecondHasPassed(Graphics g){
			base.oneSecondHasPassed();
			gui.redrawDigitalDisplayGUI(g, gui.timerDisplay);
		}

		public void ServerHashTest(bool accepted)
		{
			if (accepted)
			{
				gui.adjusted = false;
				MyTopForm.BeginClient();
			}
			else
			{
				MyTopForm.DisplayMessage("Server Hash Failure", "Hash not accepted, expect to leave soon");
			}
		}

		
		protected override void GameOnOverride()
		{
			MyTopForm.BeginInvokeDrawGraphicsMethod(GameOn);
		}

		public void GameOn(Graphics g)
		{
			gui.mfgui.drawCells(g);
			players[0].score.value = 0;
			gui.redrawDigitalDisplayGUI(g, players[0].ddgui);
			for (int i = 1; i < maxPlayers; i++)
			{
				if (players[i].playerNo == i)
				{
					players[i].score.value = 0;
					if (players[i].ddgui != null)
						gui.redrawDigitalDisplayGUI(g, players[i].ddgui);
				}
			}
			s.state = Smilie.STATE.Smile;
			gui.redrawSmilie(g);

			MyTopForm.GameOnClient();
		}	

		public new void CARGameOff(){
			base.CARGameOff();
			MyTopForm.GameOffClient();
			s.state = Smilie.STATE.Shades;
			gui.redrawSmilie();
		}

		public void sendChatMessage(){
			int msgSize = MyTopForm.ClientChatTextLength;
			if (msgSize > 0)
			{
				Network.mmpMSG_chat_message msg = new Network.mmpMSG_chat_message();
				msg.length_of_text = msgSize + 1;
				msg.player = players[0].playerNo;
				//char[] textArray = new char[NetworkConstants.CHAT_MAX];
				//new string('\0', NetworkConstants.CHAT_MAX).CopyTo(0, textArray,0, NetworkConstants.CHAT_MAX);
				//MyTopForm.ClientChatText.CopyTo(0, textArray, 0, msgSize);
				msg.text = MyTopForm.ClientChatText; // +'\0';
				
				/*		if( (file = fopen("chat-log.txt", "a" )) == null ){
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

				net.sendMessage(Network.MMP.mmp_client_chat_message, msg);
				MyTopForm.ClientChatTextSent();
			}
		}

		public void drawPlayerListBox(){

			//if (bling.value.CtlID == IDC_LIST_PLAYERS)
			//{

			//    HDC hdc;
			//    RECT rc;

			//    int cplayer;

			//    hdc = bling.value.hDC;
			//    rc = bling.value.rcItem;
			//    if (bling.value.itemData == -1) return;

			//    Graphics graphics(hdc);
			//    Graphics graphics = new Graphics();
			//     Use a generic sans serif FontFamily object to create a Font object.
			//    Font genericSansSerifFont(FontFamily.GenericSansSerif(), 8);
			//    Font genericSansSerifFont = new Font(FontFamily.GenericSansSerif, 8);
			//    const StringFormat* pStringFormat = StringFormat.GenericDefault();

			//     Draw text using the new font.
			//        graphics.DrawString(L"This is a generic sans serif font", 33,
			//                       &genericSansSerifFont, PointF(0, 0), &solidbrush);


			//    switch (bling.value.itemAction)
			//    {
			//        case ODA_DRAWENTIRE:
			//            {
			//                rc = bling.value.rcItem;
			//                cplayer = (int)bling.value.itemData;
			//                FillRect(hdc, &rc, hbrBackground);
			//                InflateRect(&rc, -1, -1);
			//                /*

			//                TODO HAVING these two casts to (Gdiplus.REAL) makes the warning message
			//                warning LNK4075: ignoring '/EDITANDCONTINUE' due to '/INCREMENTAL:NO' specificatino

			//                not having it, creates the warning: 
			//                warning C4244: 'argument' : conversion from 'LONG' to 'Gdiplus.REAL', possible loss of data

			//                */
			//                PointF origin = new PointF((Gdiplus.REAL)rc.left, (Gdiplus.REAL)rc.top);
			//                SolidBrush solidbrush = new SolidBrush(*players[cplayer].colour);
			//                char stwing = new char[Constants.NAME_MAX];
			//                for (int i = 0; i < NAME_MAX; i++)
			//                {
			//                    if (players[cplayer].name[i] != 0)
			//                        stwing[i] = players[cplayer].name[i];
			//                    else
			//                    {
			//                        stwing[i] = ' ';

			//                    }
			//                }
			//                graphics.DrawString(stwing, NAME_MAX, &genericSansSerifFont,
			//                                    origin, &solidbrush);
			//                break;


			//            }
			//        case ODA_SELECT:
			//            {
			//                /*	HBRUSH hbrush;
			//                    HBRUSH hbrHighlight = CreateSolidBrush(0xFFFFFF - gui.cBg.GetValue());
			//                    HBRUSH hbrBackground = CreateSolidBrush(gui.cBg.GetValue());
						
			//                    rc = bling.rcItem;
			//                    if (bling.itemState & ODS_SELECTED)
			//                        hbrush = hbrHighlight;
			//                    else 
			//                        hbrush = hbrBackground;
			//                    FrameRect(hdc, &rc, hbrush);
			//                    break;
			//                */
			//            }

			//        case ODA_FOCUS:
			//            break;
			//    }

			//}
			//return;
		}

		public void unableToDisplayMinefield(Graphics g)
		{
			MyTopForm.DisplayMessage("Could not begin game", "The minefield was too large to display on your screen." + System.Environment.NewLine + "Please increase your resolution or protest to the" + System.Environment.NewLine + "server's owners about your small maximum screen size.");
			mf.resize(0, 0);
			gui.mfgui.mfChange();
			gui.adjusted = false;
			gui.paint(g);
		}

		public override void variableChange(GameVariable variable, int value)
		{
			MyTopForm.VariableChange(variable, value);
		}

		public override void comboSizeChange(int selected)
		{
			MyTopForm.PresetSize = selected;
			Container<int> height = new Container<int>(), width = new Container<int>(), bombs = new Container<int>();			
			getGameSizeInformation(selected, height, width, bombs);
			if (MyTopForm.MinefieldHeight != height.value)
				MyTopForm.MinefieldHeight = height.value;
			if (MyTopForm.MinefieldWidth != width.value)
				MyTopForm.MinefieldWidth = width.value;
			if (MyTopForm.MinefieldMines != bombs.value)
				MyTopForm.MinefieldMines = bombs.value;

		}

		public override void populateComboBoxes()
		{
			
		}

		public delegate void ServerBroadcastMinefieldClickDelegate(Graphics g, Network.mmpMSG_server_broadcast_minefield_click msg);
		public void ServerBroadcastMinefieldClick(Network.mmpMSG_server_broadcast_minefield_click msg)
		{
			MyTopForm.BeginInvokeServerBroadcastMinefieldClick(ServerBroadcastMinefieldClick, msg);
		}

		private void ServerBroadcastMinefieldClick(Graphics g, Network.mmpMSG_server_broadcast_minefield_click msg)
		{
			mouseEventMinefield(g, msg.score.current_player, new Container<Point>(msg.click.p), msg.click.ma, 0);
			updatePlayerScore(g, msg.score);
		}
	}
}
