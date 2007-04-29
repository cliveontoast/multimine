using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Multimine;
using Multimine.Dialog;

namespace multimine
{
	public partial class Form1 : Form, Multimine.IForm
    {
        const BufferedGraphics NO_MANAGED_BACK_BUFFER = null;

        BufferedGraphicsContext GraphicManager;
        BufferedGraphics ManagedBackBuffer;

		GameControllerClient gcc;
		GameControllerServer gcs;
		ChatForm chatForm;
		ClientWaitingForm waitingForm;

		PlatformConstants.MouseButtonState mouseState = new PlatformConstants.MouseButtonState();

		Timer t = new Timer();

        public Form1()
        {
			Logger.Instance.Log(this, Logger.LogLevel.Debug, "Initialising Form", null);
            InitializeComponent();

            // Double Buffering
            Application.ApplicationExit += new EventHandler(MemoryCleanup);
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            GraphicManager = BufferedGraphicsManager.Current;
            GraphicManager.MaximumBuffer = new Size(this.Width + 1, this.Height + 1);
            ManagedBackBuffer = GraphicManager.Allocate(this.CreateGraphics(), ClientRectangle);

            this.Resize += new EventHandler(Form1_Resize);

            ///////

       		gcc = new GameControllerClient(this, true);

			this.Paint += new PaintEventHandler(Form1_Paint);
			this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			t.Enabled = true;
			t.Interval = 1000;

			System.Threading.Thread.Sleep(300);
			Server_DisplayChatWindow();
			//Server_StartServer();

			this.MouseDown += new MouseEventHandler(Form1_MouseDown);
			this.MouseUp += new MouseEventHandler(Form1_MouseUp);
			this.MouseMove += new MouseEventHandler(Form1_MouseMove);



        }

        // double buffering
        void Form1_Resize(object sender, EventArgs e)
        {
            if (ManagedBackBuffer != NO_MANAGED_BACK_BUFFER)
                ManagedBackBuffer.Dispose();

            GraphicManager.MaximumBuffer =
                  new Size(this.Width + 1, this.Height + 1);

            ManagedBackBuffer =
                GraphicManager.Allocate(this.CreateGraphics(),
                                                ClientRectangle);

            this.Refresh();
        }


        private void MemoryCleanup(object sender, EventArgs e)
        {
            // clean up the memory
            if (ManagedBackBuffer != NO_MANAGED_BACK_BUFFER)
                ManagedBackBuffer.Dispose();
        }

		void Form1_MouseMove(object sender, MouseEventArgs e)
		{
			if(mouseState == PlatformConstants.MouseButtonState.MK_LBUTTON)
			{
				gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_mouse_move, /*wParam & (*/PlatformConstants.MouseButtonState.MK_LBUTTON /*| MK_MBUTTON)*/);
			}
			if ((mouseState & PlatformConstants.MouseButtonState.MK_MBUTTON) == PlatformConstants.MouseButtonState.MK_MBUTTON || mouseState == (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON))
			{
				gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_mouse_move, /*wParam & (MK_LBUTTON |*/ PlatformConstants.MouseButtonState.MK_MBUTTON/*)*/);
			}
		}

		private void UpdateMouseState(bool mouseUp, MouseButtons button)
		{
			if (mouseUp)
			{
				if (button == MouseButtons.Left)
					mouseState -= PlatformConstants.MouseButtonState.MK_LBUTTON;
				else if (button == MouseButtons.Middle)
					mouseState -= PlatformConstants.MouseButtonState.MK_MBUTTON;
				else if (button == MouseButtons.Right)
					mouseState -= PlatformConstants.MouseButtonState.MK_RBUTTON;
			}
			else
			{
			if (button == MouseButtons.Left)
				mouseState = mouseState | PlatformConstants.MouseButtonState.MK_LBUTTON;
			else if (button == MouseButtons.Middle)
				mouseState = mouseState | PlatformConstants.MouseButtonState.MK_MBUTTON;
			else if (button == MouseButtons.Right)
				mouseState = mouseState | PlatformConstants.MouseButtonState.MK_RBUTTON;

			}
		
		}

		void Form1_MouseUp(object sender, MouseEventArgs e)
		{
			UpdateMouseState(true, e.Button);

			if (e.Button == MouseButtons.Left)
			{
				//if other other mouse buttons are not down
				if( PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON)) ){
					this.Capture = false;
				}
				// if the right button is already down send middle up
				if ((mouseState & PlatformConstants.MouseButtonState.MK_RBUTTON) == PlatformConstants.MouseButtonState.MK_RBUTTON)
				{
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_up, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
					/*
					int a = wParam;
					a = MK_LBUTTON;
					a = MK_RBUTTON;
					*/
				}
				else { // otherwise send a left mouse up
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_left_up, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
				}
			}
			else if (e.Button == MouseButtons.Middle)
			{
				//no matter what, send a middle mouse up
				gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_up, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
				//if no other buttons are down
				if (PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON)))
				{
					this.Capture = false;
				}
			}
			else if (e.Button == MouseButtons.Right)
			{
				//if no other buttons are down
				if (PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON)))
				{
					this.Capture = false;
				}
				//if left button is already down, send middle up
				if ((mouseState & PlatformConstants.MouseButtonState.MK_LBUTTON) == PlatformConstants.MouseButtonState.MK_LBUTTON)
				{
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_up, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
				}
				else{ //otherwise send a right mouse up
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_right_up, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
				}
			}
		}

		void Form1_MouseDown(object sender, MouseEventArgs e)
		{
			UpdateMouseState(false, e.Button);
			if (e.Button == MouseButtons.Left)
			{
				//if no other mouse buttons are down
				if (mouseState == PlatformConstants.MouseButtonState.MK_LBUTTON)
					this.Capture = true;

				if ((mouseState & PlatformConstants.MouseButtonState.MK_RBUTTON) == PlatformConstants.MouseButtonState.MK_RBUTTON)
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_LBUTTON));
				else
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_left_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_LBUTTON));
			}
			else if (e.Button == MouseButtons.Middle)
			{
				//IF NO OTHER mouse buttons are down
				if(PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON)) ){
					this.Capture = true;
				}
				//no matter what, send a left mouse down.
				gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
		
			}
			else if (e.Button == MouseButtons.Right)
			{
				//if no other buttons are down
				if (PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON)))
				{
					this.Capture = true;
				}
				//if left is already down, send middle down.
				if ((mouseState & PlatformConstants.MouseButtonState.MK_LBUTTON) == PlatformConstants.MouseButtonState.MK_LBUTTON)
				{
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
				}
				else{ //otherwise send a right mouse down
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_right_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
				}
			}
		}

		//void t_Tick(object sender, EventArgs e)
		//{
		//    gcc.gui.paint(Graphics.FromHwnd(this.Handle));
		//}

		private void Form1_Paint(object sender, System.Windows.Forms.PaintEventArgs pe)
		{
			// Declares the Graphics object and sets it to the Graphics object
			// supplied in the PaintEventArgs.
			Graphics g = null;
			try
			{
                g = Drawer.Instance.SetGraphics(this, ManagedBackBuffer.Graphics);
	
				gcc.gui.paint(g);
                ManagedBackBuffer.Render(pe.Graphics);
			}
			finally
			{
				if (g != null) Drawer.Instance.UnSetGraphics(this, ManagedBackBuffer.Graphics);
			}
		}

		private delegate Message InvokeMessageBuilder(int msg, int wParam, int lParam);


		#region "IForm"

		public int MenuHeight
		{
			get { return menuStrip1.Height; }
		}

		private Message MessageBuilder(int msg, int wParam, int lParam)
		{
			if (this.InvokeRequired)
			{
				return (Message)this.Invoke(new InvokeMessageBuilder(MessageBuilder), msg, wParam, lParam);
			}
			else
			{
				return Message.Create(this.Handle, msg, new IntPtr(wParam), new IntPtr(lParam));
			}
		}

		public bool PostMessage(int msgID, WPARAM wParam, LPARAM lParam)
		{
			return PostMessage(msgID, wParam.wParam, lParam.lParam);
		}
		public bool PostMessage(int msgID, int wParam, int lParam)
		{
			Message msg = MessageBuilder(msgID, wParam, lParam);
			return ReflectMessage(ref msg);
		}

		private delegate bool InvokeReflectMessage(ref Message msg);
		public bool ReflectMessage(ref Message msg)
		{
			if (this.InvokeRequired)
				return (bool)this.Invoke(new InvokeReflectMessage(ReflectMessage), msg);
			else
				return Form.ReflectMessage(this.Handle, ref msg);
		}

		public void SetForegroundWindow()
		{
			this.SetForegroundWindow();
		}

		public void SetChatForegroundWindow()
		{

		}

		public Rectangle GetClientRectangle()
		{
			//return this.ClientRectangle.;
			return new Rectangle(this.ClientRectangle.Location, this.ClientRectangle.Size);
		}

		//protected override void OnPaintBackground(PaintEventArgs e)
		//{
		//    base.OnPaintBackground(e);
		//    Form1_Paint(this, e);
		//}

		
		public void RedrawPlayerList() { }

        public delegate void InvokePlayerList(Player player);
        public void AddPlayerToList(Player player) 
        {
            if (this.InvokeRequired)
                this.Invoke(new InvokePlayerList(AddPlayerToList), player);
            else
                chatForm.ChatControl.AddPlayer(player.name, player.colour);
        }

		public void RemovePlayerFromList(Player player)
        {
            if (this.InvokeRequired)
                this.Invoke(new InvokePlayerList(RemovePlayerFromList), player);
            else
                chatForm.ChatControl.RemovePlayer(player.name);
        }
        
        public void InitialiseChatWindow() { }
		public void ServerAcceptedClientConnection() { }
		public void SetGameInProgress()
		{
			MessageBox.Show("Wait a bit.. maybe the game will end.", "Game in progress", MessageBoxButtons.OK);
			//SendDlgItemMessage(hWndChat, IDC_STATIC_GAME_ON, WM_SETTEXT, 0, (LPARAM)"Game On!");
		}
		public void SetServerTitle(string name)
		{
			this.Text = "Multimine " + name;
		}
		public void LeaveServer() { }


		public void ServerInitialiseChatDialog()
		{
			chatForm.ChatControl.StartGameEnabled = true;
			chatForm.ChatControl.MaxPlayers = MiningConstants.DEFAULT_PLAYERS;
			chatForm.ChatControl.MaxPlayersEnabled = true;
			chatForm.ChatControl.ServerNameEnabled = true;
			chatForm.ChatControl.ServerPort = MiningConstants.DEFAULT_PORT;
			chatForm.ChatControl.ServerPortEnabled = true;
			chatForm.ChatControl.ServerName = "Anonymous Multiminers";
		}

		public void PostLoadSettings()
		{
			chatForm.Name = gcs.serverTitle;

			chatForm.ChatControl.ServerNameEnabled = false;
			chatForm.ChatControl.MaxPlayersEnabled = false;
			chatForm.ChatControl.ServerStartText = "Stop Server";
			chatForm.ChatControl.ServerPortEnabled = false;
			chatForm.ChatControl.ClientChatTextEnabled = true;

			chatForm.ChatControl.PresetSizeEnabled = true;
			chatForm.ChatControl.GameTypeEnabled = true;
			chatForm.ChatControl.StartGameEnabled = true;
			chatForm.ChatControl.MinefieldMinesEnabled = true;
			chatForm.ChatControl.MinefieldHeightEnabled = true;
			chatForm.ChatControl.MinefieldWidthEnabled = true;

			chatForm.ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = true;
			chatForm.ChatControl.ScoreFlaggedCellEnabled = true;
			chatForm.ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = true;
			chatForm.ChatControl.ScoreRevealMineEnabled = true;
			chatForm.ChatControl.ScoreCellMultiplierEnabled = true;

			chatForm.ChatControl.ScoreEndGameIncorrectFlagPenalty = MiningConstants.DEFAULT_END_GAME_INCORRECT_FLAG_PENALTY;
			chatForm.ChatControl.ScoreFlaggedCell = MiningConstants.DEFAULT_FLAGGED_CELL;
			chatForm.ChatControl.ScorePreviousPlayerFlagPenalty = MiningConstants.DEFAULT_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY;
			chatForm.ChatControl.ScoreRevealMine = MiningConstants.DEFAULT_REVEAL_MINE;
			chatForm.ChatControl.ScoreCellMultiplier = MiningConstants.DEFAULT_MULTIPLIER;

			SetMenuItems(false);
		}

		public void SetMenuItems(bool enabled)
		{
			joinServerToolStripMenuItem.Enabled = enabled;
			createServerToolStripMenuItem.Enabled = enabled;
		}

		public void ApplyComboGameTypeChange(bool disableScoringTextboxes)
		{
			chatForm.ChatControl.ScoreCellMultiplierEnabled = !disableScoringTextboxes;
			chatForm.ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = !disableScoringTextboxes;
			chatForm.ChatControl.ScoreFlaggedCellEnabled = !disableScoringTextboxes;
			chatForm.ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = !disableScoringTextboxes;
			chatForm.ChatControl.ScoreRevealMineEnabled = !disableScoringTextboxes;
		}

		public void CloseServer()
		{
			chatForm.ChatControl.StartGameEnabled = false;

			chatForm.ChatControl.ServerNameEnabled = true;
			chatForm.ChatControl.MaxPlayersEnabled = true;
			chatForm.ChatControl.ServerStartText = "Start Server";
			chatForm.ChatControl.ServerPortEnabled = true;
			chatForm.ChatControl.ClientChatTextEnabled = false;
			
			chatForm.ChatControl.GameTypeEnabled = false;
			chatForm.ChatControl.PresetSizeEnabled = false;
			chatForm.ChatControl.StartGameEnabled = false;
			chatForm.ChatControl.MinefieldMinesEnabled = false;
			chatForm.ChatControl.MinefieldHeightEnabled = false;
			chatForm.ChatControl.MinefieldWidthEnabled = false;

			chatForm.ChatControl.ScoreCellMultiplierEnabled = false;
			chatForm.ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = false;
			chatForm.ChatControl.ScoreFlaggedCellEnabled = false;
			chatForm.ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = false;
			chatForm.ChatControl.ScoreRevealMineEnabled = false;
		}

		public void BeginServer()
		{
			chatForm.ChatControl.GameTypeEnabled = false;
			chatForm.ChatControl.PresetSizeEnabled = false;
			chatForm.ChatControl.StartGameText = "Stop Game";
			chatForm.ChatControl.MinefieldMinesEnabled = false;
			chatForm.ChatControl.MinefieldHeightEnabled = false;
			chatForm.ChatControl.MinefieldWidthEnabled = false;

			chatForm.ChatControl.ScoreCellMultiplierEnabled = false;
			chatForm.ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = false;
			chatForm.ChatControl.ScoreFlaggedCellEnabled = false;
			chatForm.ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = false;
			chatForm.ChatControl.ScoreRevealMineEnabled = false;
		}

		public void ServerGameOff()
		{
			chatForm.ChatControl.PresetSizeEnabled = true;
			chatForm.ChatControl.GameTypeEnabled = true;

			chatForm.ChatControl.StartGameText = "Start Game";
			chatForm.ChatControl.MinefieldMinesEnabled = true;
			chatForm.ChatControl.MinefieldHeightEnabled = true;
			chatForm.ChatControl.MinefieldWidthEnabled = true;

			chatForm.ChatControl.ScoreCellMultiplierEnabled = true;
			chatForm.ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = true;
			chatForm.ChatControl.ScoreFlaggedCellEnabled = true;
			chatForm.ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = true;
			chatForm.ChatControl.ScoreRevealMineEnabled = true;
		
		}

		public void BeginClient()
		{
			waitingForm = new ClientWaitingForm();
			waitingForm.Show();
			this.Enabled = false;
		}

		public void GameOnClient()
		{
			waitingForm.Close();
			chatForm.ChatControl.StartGameText = "Game On!";
			this.Enabled = true;
		}

		private delegate void InvokeGameOffClient();
		public void GameOffClient()
		{
			if (this.InvokeRequired)
				this.Invoke(new InvokeGameOffClient(GameOffClient));
			else
				chatForm.ChatControl.StartGameText = "Game Off";
		}

		public void ClientChatTextSent()
		{
			chatForm.ChatControl.ClientChatText = "";
		}

		public int ClientChatTextLength
		{
			get 
			{ 
				return chatForm.ChatControl.ClientChatText.Length;
			}
		}

        private delegate void InvokeSendIntroduction(string introduction);
		public void SendIntroduction(string introduction)
		{
            if (this.InvokeRequired)
                this.Invoke(new InvokeSendIntroduction(SendIntroduction), introduction);
            else
			    chatForm.ChatControl.ChatHistoryText += introduction;
		}

		private delegate void InvokeVariableChange(GameVariable variable, int newValue);
		public void VariableChange(GameVariable variable, int newValue)
		{
			if (this.InvokeRequired)
				this.Invoke(new InvokeVariableChange(VariableChange), variable, newValue);
			else
			{
				switch (variable)
				{
					case GameVariable.GameType:
						chatForm.ChatControl.GameType = newValue;
						break;
					case GameVariable.MinefieldHeight:
						chatForm.ChatControl.MinefieldHeight = newValue;
						break;
					case GameVariable.MinefieldMines:
						chatForm.ChatControl.MinefieldMines = newValue;
						break;
					case GameVariable.MinefieldSize:
						chatForm.ChatControl.PresetSize = newValue;
						break;
					case GameVariable.MinefieldWidth:
						chatForm.ChatControl.MinefieldWidth = newValue;
						break;
					case GameVariable.ScoreCellMultiplier:
						chatForm.ChatControl.ScoreCellMultiplier = newValue;
						break;
					case GameVariable.ScoreEndGameIncorrectFlagPenalty:
						chatForm.ChatControl.ScoreEndGameIncorrectFlagPenalty = newValue;
						break;
					case GameVariable.ScoreFlaggedCell:
						chatForm.ChatControl.ScoreFlaggedCell = newValue;
						break;
					case GameVariable.ScorePreviousPlayerFlagPenalty:
						chatForm.ChatControl.ScorePreviousPlayerFlagPenalty = newValue;
						break;
					case GameVariable.ScoreRevealMine:
						chatForm.ChatControl.ScoreRevealMine = newValue;
						break;

					default:
						throw new Exception("There was a variable " + variable.ToString() + " has not been catered for");
				}
			}
		}

		public void AppendChatMessage(string message)
		{
			chatForm.ChatControl.ClientChatText += message;
		}

		public void DisplayMessage(string title, string message)
		{
			MessageBox.Show(title, message);
		}
				
		public int ServerPort
		{
			get { return chatForm.ChatControl.ServerPort; }
			set { chatForm.ChatControl.ServerPort = value; }
		}

		public int MaxPlayers
		{
			get { return chatForm.ChatControl.MaxPlayers; }
			set { chatForm.ChatControl.MaxPlayers = value; }
		}
		
		public int PresetSize
		{
			get { return chatForm.ChatControl.PresetSize; }
			set { chatForm.ChatControl.PresetSize = value; }
		}
		
		public int GameType
		{
			get { return chatForm.ChatControl.GameType; }
			set { chatForm.ChatControl.GameType = value; }
		}

		public int MinefieldHeight
		{
			get { return chatForm.ChatControl.MinefieldHeight; }
			set { chatForm.ChatControl.MinefieldHeight = value; }
		}

		public int MinefieldWidth
		{
			get { return chatForm.ChatControl.MinefieldWidth; }
			set { chatForm.ChatControl.MinefieldWidth = value; }
		}

		public int MinefieldMines
		{
			get { return chatForm.ChatControl.MinefieldMines; }
			set { chatForm.ChatControl.MinefieldMines = value; }
		}

		public double ScoreCellMultiplier
		{
			get { return chatForm.ChatControl.ScoreCellMultiplier; }
			set { chatForm.ChatControl.ScoreCellMultiplier = value; }
		}

		public int ScoreEndGameIncorrectFlagPenalty
		{
			get { return chatForm.ChatControl.ScoreEndGameIncorrectFlagPenalty; }
			set { chatForm.ChatControl.ScoreEndGameIncorrectFlagPenalty = value; }
		}

		public int ScorePreviousPlayerFlagPenalty
		{
			get { return chatForm.ChatControl.ScorePreviousPlayerFlagPenalty; }
			set { chatForm.ChatControl.ScorePreviousPlayerFlagPenalty = value; }
		}

		public int ScoreFlaggedCell
		{
			get { return chatForm.ChatControl.ScoreFlaggedCell; }
			set { chatForm.ChatControl.ScoreFlaggedCell = value; }
		}

		public int ScoreRevealMine
		{
			get { return chatForm.ChatControl.ScoreRevealMine; }
			set { chatForm.ChatControl.ScoreRevealMine = value; }
		}

		public string MultiplierOr3BVLabel
		{
			get { return chatForm.ChatControl.MultiplierOr3BVLabel; }
			set { chatForm.ChatControl.MultiplierOr3BVLabel = value; }
		}

		public bool IsPartOfServer
		{
			get { return (gcs != null); }
			//set { chatForm.ChatControl.IsPartOfServer = value; }
		}

		public string ClientChatText
		{
			get { return chatForm.ChatControl.ClientChatText; }
			set { chatForm.ChatControl.ClientChatText = value; }
		}

		#endregion

		private void joinServerToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Client_DisplayJoinServer();
		}

		private void Client_DisplayJoinServer()
		{
			JoinServerForm waiting = new JoinServerForm();
			if (waiting.ShowDialog() != DialogResult.OK)
				return;

			string[] split = waiting.ServerText.Split(new char[]{':'}, 2);
			int port = MiningConstants.DEFAULT_PORT;
			if (split.Length == 2)
			{
				try
				{
					port = Convert.ToInt32(split[1]);
				}
				catch (Exception e)
				{
					MessageBox.Show("Couldn't figure out how to convert " + split[1] + " to an integer between 0 and 65536. " + e.Message);
					return; 
				}
			}
			if (gcc.connectToServer(split[0], port))
			{
				MessageBox.Show("Congratulations, the client connected sucessfully");
			}

		}

		private void createServerToolStripMenuItem_Click(object sender, EventArgs e)
		{
			Server_DisplayChatWindow();
		}

		public void Server_DisplayChatWindow()
		{
			chatForm = new ChatForm();
			chatForm.ChatControl.MaxPlayersEnabled = true;
			chatForm.ChatControl.ServerPortEnabled = true;
			chatForm.ChatControl.ServerNameEnabled = true;
			chatForm.ChatControl.ServerStartEnabled = true;

			chatForm.ChatControl.ServerPort = MiningConstants.DEFAULT_PORT;
			chatForm.ChatControl.ServerName = MiningConstants.SERVER_DEFAULT_NAME;
			chatForm.ChatControl.MaxPlayers = MiningConstants.SERVER_DEFAULT_MAX_PLAYERS;

			chatForm.ChatControl.StartServerClick += new EventHandler(ChatControl_StartServerClick);
			chatForm.ChatControl.StartGameClick += new EventHandler(ChatControl_StartGameClick);
			
			LoadComboBoxes();
			
			chatForm.Show();
		}

		private void LoadComboBoxes()
		{
			if (gcs != null)
			{
				chatForm.ChatControl.GameTypeChange += new EventHandler(ChatControl_GameTypeChange);
				chatForm.ChatControl.MinefieldTypeChange += new EventHandler(ChatControl_MinefieldTypeChange);
			}
			chatForm.ChatControl.LoadGameTypes(GameController.gameTypes);
			chatForm.ChatControl.LoadMinefieldSizeTypes(GameController.minefieldSize);
		}

		void ChatControl_MinefieldTypeChange(object sender, EventArgs e)
		{
			Server_MinefieldTypeChange();
		}

		void ChatControl_GameTypeChange(object sender, EventArgs e)
		{
			Server_GameTypeChange();
		}

		void ChatControl_StartGameClick(object sender, EventArgs e)
		{
			Server_StartGame();
		}

		private void ChatControl_StartServerClick(object sender, EventArgs e)
		{
			if (gcs == null)
				Server_StartServer();
			else
				Server_StopServer();
		}

		public void Server_MinefieldTypeChange()
		{
			gcs.comboSizeChange(chatForm.ChatControl.PresetSize);
		}

		public void Server_GameTypeChange()
		{
			gcs.comboGameTypeChange(chatForm.ChatControl.GameType);
		}

		public void Server_StartServer()
		{
			string error = string.Empty;
			if (!GameControllerServer.preloadChecks(chatForm.ChatControl.ServerPort, chatForm.ChatControl.MaxPlayers, ref error))
			{
				MessageBox.Show("Server Config Error", error);
				return;
			}

			gcs = new GameControllerServer(this, chatForm.ChatControl.MaxPlayers, chatForm.ChatControl.ServerPort);

			if (!gcc.connectToServer("localhost", gcs.net.ListeningPort))
			{
				MessageBox.Show("local client couldn't connect to local server");
				return;
			}

			gcs.postloadSettings();
		}

		public void Server_StopServer()
		{
			gcs.closeServer();

			SetMenuItems(true);
			gcs = null;
		}

		public void Server_StartGame()
		{
			gcs.beginNewGame();
		}

        private void pressAllCellsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Graphics g;
            try
            {
                g = Drawer.Instance.GetGraphics(this);
                for (int i = 0; i < this.gcc.mf.getSizeX(); i++)
                {
                    for (int j = 0; j < this.gcc.mf.getSizeY(); j++)
                    {
                        this.gcc.mouseEventMinefield(g, 0, new Container<Point>(new Point(i, j)), GUI.Mouse_Action.ma_left_up, PlatformConstants.MouseButtonState.Nothing);
                    }
                }
            }
            finally
            {
                Drawer.Instance.ReleaseGraphics(this);
            }
        }
    }
}