using System;
using System.Drawing;
using System.Windows.Forms;
using Multimine;
using Multimine.Dialog;

namespace multimine
{
	

	public partial class Form1 : Form, IForm
    {
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		#region Drawer

		private sealed class Drawer
		{
			public static readonly Drawer Instance = new Drawer();

			private readonly GraphicsCollection drawers;

			Drawer()
			{
				drawers = new GraphicsCollection();
			}

			public Graphics GetGraphics(IForm form)
			{
				lock (drawers)
				{
					if (drawers.ContainsKey(form, "Get Graphics"))
					{
						//bool hi = true;
						throw new Exception(
							"Someone has checked out the graphics object for the form already. They may have forgotten to released it");
					}

					Graphics g;
					if (form.InvokeRequired)
					{
						throw new ArgumentException("Use a BeginInvoke on IForm instead you fool");
						//lock (drawers)
						//{
						//    InvokeGetGraphics invokeGetGraphics = new InvokeGetGraphics(GetGraphics);
						//    if (invokeGetGraphics == null)
						//        throw new Exception("couldn't get invoke graphics object");
						//    object invokedG = form.Invoke(invokeGetGraphics, form);
						//    if (invokedG == null)
						//        throw new Exception("Invoked graphics didn't get the graphics");
						//    g = (Graphics)invokedG;
						//}	
					}
					else
					{
						log.Info("Getting graphics from hwnd");
						g = Graphics.FromHwnd(form.Handle);
					}

					return SetGraphicsPrivate(form, g, "from hwnd");
				}
			}

			public void ReleaseGraphics(IForm form)
			{
				lock (drawers)
				{
					if (!drawers.ContainsKey(form, "Release Graphics"))
						throw new Exception("This form cannot be found in the list of drawers... Bummer");

					drawers.Remove(form, true, "releasing");
				}
			}

			public Graphics SetGraphics(IForm form, Graphics g, string fromWhere)
			{
			//	return SetGraphicsPrivate(form, g, fromWhere);
				return g;
			}
			internal void UnSetGraphics(IForm form, Graphics g)
			{
				//lock (drawers)
				//{
				//    if (!drawers.ContainsKey(form, "Unset Graphics"))
				//        throw new Exception("This form cannot be found in the list of drawers... Bummer");
					
				//    if (!drawers[form].Equals(g))
				//        throw new Exception("This form is trying to unset the graphics " + g.GetHashCode() + " but the recorded graphics is " + drawers[form].GetHashCode());
				//    drawers.Remove(form, false, "unsetting");
				//}
			}
			private Graphics SetGraphicsPrivate(IForm form, Graphics g, string message)
			{
				lock (drawers)
				{
					if (drawers.ContainsKey(form, message))
					{
						throw new Exception("Somehow the drawers already have a Graphics, and Set is being called twice :/");
					}
					drawers.Add(form, g, message);
					return g;
				}
			}
		}

#endregion
		
		const BufferedGraphics NO_MANAGED_BACK_BUFFER = null;

        BufferedGraphicsContext GraphicManager;
        BufferedGraphics ManagedBackBuffer;

		GameControllerClient gcc;
		GameControllerServer gcs;
		ChatForm chatForm;
		ClientWaitingForm waitingForm;

		PlatformConstants.MouseButtonState mouseState = new PlatformConstants.MouseButtonState();

		Timer t = new Timer();

		private IChat ChatControl
		{
			get { return chatForm.ChatControl; }
		}

        public Form1()
        {
			log.Debug("Initialising Form", null);
            InitializeComponent();

            // Double Buffering
            Application.ApplicationExit += MemoryCleanup;
            SetStyle(ControlStyles.OptimizedDoubleBuffer, true);

            GraphicManager = BufferedGraphicsManager.Current;
            GraphicManager.MaximumBuffer = new Size(Width + 1, Height + 1);
            ManagedBackBuffer = GraphicManager.Allocate(CreateGraphics(), ClientRectangle);

            Resize += Form1_Resize;

            ///////

       		gcc = new GameControllerClient(this, true);

			Paint += Form1_Paint;
			SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			t.Enabled = true;
			t.Interval = 1000;

			System.Threading.Thread.Sleep(300);
			Server_DisplayChatWindow();
			//Server_StartServer();

			MouseDown += Form1_MouseDown;
			MouseUp += Form1_MouseUp;
			MouseMove += Form1_MouseMove;



        }

        // double buffering
        void Form1_Resize(object sender, EventArgs e)
        {
			if (ClientRectangle.Width < 1 || ClientRectangle.Height < 1)
				return; 
			
			if (ManagedBackBuffer != NO_MANAGED_BACK_BUFFER)
                ManagedBackBuffer.Dispose();
        	GraphicManager.MaximumBuffer =
        		new Size(Width + 1, Height + 1);
        	ManagedBackBuffer =
        		GraphicManager.Allocate(CreateGraphics(),
        		                        ClientRectangle);
        	Refresh();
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
					Capture = false;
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
					Capture = false;
				}
			}
			else if (e.Button == MouseButtons.Right)
			{
				//if no other buttons are down
				if (PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON)))
				{
					Capture = false;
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
					Capture = true;

				if ((mouseState & PlatformConstants.MouseButtonState.MK_RBUTTON) == PlatformConstants.MouseButtonState.MK_RBUTTON)
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_LBUTTON));
				else
					gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_left_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_LBUTTON));
			}
			else if (e.Button == MouseButtons.Middle)
			{
				//IF NO OTHER mouse buttons are down
				if(PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON)) ){
					Capture = true;
				}
				//no matter what, send a left mouse down.
				gcc.gui.mouseEvent(new Point(e.X, e.Y), GUI.Mouse_Action.ma_middle_down, mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON | PlatformConstants.MouseButtonState.MK_RBUTTON));
		
			}
			else if (e.Button == MouseButtons.Right)
			{
				//if no other buttons are down
				if (PlatformConstants.MouseButtonState.Nothing == (mouseState & (PlatformConstants.MouseButtonState.MK_LBUTTON | PlatformConstants.MouseButtonState.MK_MBUTTON)))
				{
					Capture = true;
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

		private void Form1_Paint(object sender, PaintEventArgs pe)
		{
			// Declares the Graphics object and sets it to the Graphics object
			// supplied in the PaintEventArgs.
			Graphics g = null;
			try
			{
				log.Info("PAINTING GET" + ManagedBackBuffer.Graphics.GetHashCode());
                g = Drawer.Instance.SetGraphics(this, ManagedBackBuffer.Graphics, "PAINT");
	
				gcc.gui.paint(g);
                ManagedBackBuffer.Render(pe.Graphics);
			}
			finally
			{
				if (g != null)
				{
					log.Info("PAINTING UN-GET " + ManagedBackBuffer.Graphics.GetHashCode());
					Drawer.Instance.UnSetGraphics(this, ManagedBackBuffer.Graphics);
				}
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
			if (InvokeRequired)
			{
				return (Message)Invoke(new InvokeMessageBuilder(MessageBuilder), msg, wParam, lParam);
			}
			else
			{
				return Message.Create(Handle, msg, new IntPtr(wParam), new IntPtr(lParam));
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
			if (InvokeRequired)
				return (bool)Invoke(new InvokeReflectMessage(ReflectMessage), msg);
			else
				return ReflectMessage(Handle, ref msg);
		}

		void IForm.SetForegroundWindow()
		{
		
		}

		public void SetChatForegroundWindow()
		{
		
		}

		public Rectangle GetClientRectangle()
		{
			//return this.ClientRectangle.;
			return new Rectangle(ClientRectangle.Location, ClientRectangle.Size);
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
            if (InvokeRequired)
                Invoke(new InvokePlayerList(AddPlayerToList), player);
            else
                ChatControl.AddPlayer(player.name, player.colour);
        }

		public void RemovePlayerFromList(Player player)
        {
            if (InvokeRequired)
                Invoke(new InvokePlayerList(RemovePlayerFromList), player);
            else
                ChatControl.RemovePlayer(player.name);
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
			Text = "Multimine " + name;
		}
		public void LeaveServer() { }


		public void ServerInitialiseChatDialog()
		{
			ChatControl.StartGameEnabled = true;
			ChatControl.MaxPlayers = MiningConstants.DEFAULT_PLAYERS;
			ChatControl.MaxPlayersEnabled = true;
			ChatControl.ServerNameEnabled = true;
			ChatControl.ServerPort = MiningConstants.DEFAULT_PORT;
			ChatControl.ServerPortEnabled = true;
			ChatControl.ServerName = "Anonymous Multiminers";
		}

		public void PostLoadSettings()
		{
			chatForm.Name = gcs.serverTitle;

			ChatControl.ServerNameEnabled = false;
			ChatControl.MaxPlayersEnabled = false;
			ChatControl.ServerStartText = "Stop Server";
			ChatControl.ServerPortEnabled = false;
			ChatControl.ClientChatTextEnabled = true;

			ChatControl.PresetSizeEnabled = true;
			ChatControl.GameTypeEnabled = true;
			ChatControl.StartGameEnabled = true;
			ChatControl.MinefieldMinesEnabled = true;
			ChatControl.MinefieldHeightEnabled = true;
			ChatControl.MinefieldWidthEnabled = true;

			ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = true;
			ChatControl.ScoreFlaggedCellEnabled = true;
			ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = true;
			ChatControl.ScoreRevealMineEnabled = true;
			ChatControl.ScoreCellMultiplierEnabled = true;

			ChatControl.ScoreEndGameIncorrectFlagPenalty = MiningConstants.DEFAULT_END_GAME_INCORRECT_FLAG_PENALTY;
			ChatControl.ScoreFlaggedCell = MiningConstants.DEFAULT_FLAGGED_CELL;
			ChatControl.ScorePreviousPlayerFlagPenalty = MiningConstants.DEFAULT_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY;
			ChatControl.ScoreRevealMine = MiningConstants.DEFAULT_REVEAL_MINE;
			ChatControl.ScoreCellMultiplier = MiningConstants.DEFAULT_MULTIPLIER;

			SetMenuItems(false);
		}

		public void SetMenuItems(bool enabled)
		{
			joinServerToolStripMenuItem.Enabled = enabled;
			createServerToolStripMenuItem.Enabled = enabled;
		}

		public void ApplyComboGameTypeChange(bool disableScoringTextboxes)
		{
			ChatControl.ScoreCellMultiplierEnabled = !disableScoringTextboxes;
			ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = !disableScoringTextboxes;
			ChatControl.ScoreFlaggedCellEnabled = !disableScoringTextboxes;
			ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = !disableScoringTextboxes;
			ChatControl.ScoreRevealMineEnabled = !disableScoringTextboxes;
		}

		public void CloseServer()
		{
			ChatControl.StartGameEnabled = false;

			ChatControl.ServerNameEnabled = true;
			ChatControl.MaxPlayersEnabled = true;
			ChatControl.ServerStartText = "Start Server";
			ChatControl.ServerPortEnabled = true;
			ChatControl.ClientChatTextEnabled = false;
			
			ChatControl.GameTypeEnabled = false;
			ChatControl.PresetSizeEnabled = false;
			ChatControl.StartGameEnabled = false;
			ChatControl.MinefieldMinesEnabled = false;
			ChatControl.MinefieldHeightEnabled = false;
			ChatControl.MinefieldWidthEnabled = false;

			ChatControl.ScoreCellMultiplierEnabled = false;
			ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = false;
			ChatControl.ScoreFlaggedCellEnabled = false;
			ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = false;
			ChatControl.ScoreRevealMineEnabled = false;
		}

		public void BeginServer()
		{
			ChatControl.GameTypeEnabled = false;
			ChatControl.PresetSizeEnabled = false;
			ChatControl.StartGameText = "Stop Game";
			ChatControl.MinefieldMinesEnabled = false;
			ChatControl.MinefieldHeightEnabled = false;
			ChatControl.MinefieldWidthEnabled = false;

			ChatControl.ScoreCellMultiplierEnabled = false;
			ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = false;
			ChatControl.ScoreFlaggedCellEnabled = false;
			ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = false;
			ChatControl.ScoreRevealMineEnabled = false;
		}

		public void ServerGameOff()
		{
			ChatControl.PresetSizeEnabled = true;
			ChatControl.GameTypeEnabled = true;

			ChatControl.StartGameText = "Start Game";
			ChatControl.MinefieldMinesEnabled = true;
			ChatControl.MinefieldHeightEnabled = true;
			ChatControl.MinefieldWidthEnabled = true;

			ChatControl.ScoreCellMultiplierEnabled = true;
			ChatControl.ScoreEndGameIncorrectFlagPenaltyEnabled = true;
			ChatControl.ScoreFlaggedCellEnabled = true;
			ChatControl.ScorePreviousPlayerFlagPenaltyEnabled = true;
			ChatControl.ScoreRevealMineEnabled = true;
		
		}

		public void BeginClient()
		{
			waitingForm = new ClientWaitingForm();
			waitingForm.Show();
			Enabled = false;
		}

		public void GameOnClient()
		{
			waitingForm.Close();
			ChatControl.StartGameText = "Game On!";
			Enabled = true;
		}

		private delegate void InvokeGameOffClient();
		public void GameOffClient()
		{
			if (InvokeRequired)
				Invoke(new InvokeGameOffClient(GameOffClient));
			else
				ChatControl.StartGameText = "Game Off";
		}

		public void ClientChatTextSent()
		{
			ChatControl.ClientChatText = "";
		}

		public int ClientChatTextLength
		{
			get 
			{ 
				return ChatControl.ClientChatText.Length;
			}
		}

        private delegate void InvokeSendIntroduction(string introduction);
		public void SendIntroduction(string introduction)
		{
            if (InvokeRequired)
                Invoke(new InvokeSendIntroduction(SendIntroduction), introduction);
            else
			    ChatControl.ChatHistoryText += introduction;
		}

		private delegate void InvokeVariableChange(GameVariable variable, int newValue);
		public void VariableChange(GameVariable variable, int newValue)
		{
			if (InvokeRequired)
				Invoke(new InvokeVariableChange(VariableChange), variable, newValue);
			else
			{
				switch (variable)
				{
					case GameVariable.GameType:
						ChatControl.GameType = newValue;
						break;
					case GameVariable.MinefieldHeight:
						ChatControl.MinefieldHeight = newValue;
						break;
					case GameVariable.MinefieldMines:
						ChatControl.MinefieldMines = newValue;
						break;
					case GameVariable.MinefieldSize:
						ChatControl.PresetSize = newValue;
						break;
					case GameVariable.MinefieldWidth:
						ChatControl.MinefieldWidth = newValue;
						break;
					case GameVariable.ScoreCellMultiplier:
						ChatControl.ScoreCellMultiplier = newValue;
						break;
					case GameVariable.ScoreEndGameIncorrectFlagPenalty:
						ChatControl.ScoreEndGameIncorrectFlagPenalty = newValue;
						break;
					case GameVariable.ScoreFlaggedCell:
						ChatControl.ScoreFlaggedCell = newValue;
						break;
					case GameVariable.ScorePreviousPlayerFlagPenalty:
						ChatControl.ScorePreviousPlayerFlagPenalty = newValue;
						break;
					case GameVariable.ScoreRevealMine:
						ChatControl.ScoreRevealMine = newValue;
						break;

					default:
						throw new Exception(string.Format("There was a variable {0} has not been catered for", variable));
				}
			}
		}

		public void AppendChatMessage(string message)
		{
			ChatControl.ClientChatText += message;
		}

		public void DisplayMessage(string title, string message)
		{
			MessageBox.Show(title, message);
		}
				
		public int ServerPort
		{
			get { return ChatControl.ServerPort; }
			set { ChatControl.ServerPort = value; }
		}

		public int MaxPlayers
		{
			get { return ChatControl.MaxPlayers; }
			set { ChatControl.MaxPlayers = value; }
		}
		
		public int PresetSize
		{
			get { return ChatControl.PresetSize; }
			set { ChatControl.PresetSize = value; }
		}
		
		public int GameType
		{
			get { return ChatControl.GameType; }
			set { ChatControl.GameType = value; }
		}

		public int MinefieldHeight
		{
			get { return ChatControl.MinefieldHeight; }
			set { ChatControl.MinefieldHeight = value; }
		}

		public int MinefieldWidth
		{
			get { return ChatControl.MinefieldWidth; }
			set { ChatControl.MinefieldWidth = value; }
		}

		public int MinefieldMines
		{
			get { return ChatControl.MinefieldMines; }
			set { ChatControl.MinefieldMines = value; }
		}

		public int ScoreCellMultiplier_Int
		{
			get { return ChatControl.ScoreCellMultiplier_Int; }
			set { ChatControl.ScoreCellMultiplier_Int = value; }
		}

		public int ScoreEndGameIncorrectFlagPenalty
		{
			get { return ChatControl.ScoreEndGameIncorrectFlagPenalty; }
			set { ChatControl.ScoreEndGameIncorrectFlagPenalty = value; }
		}

		public int ScorePreviousPlayerFlagPenalty
		{
			get { return ChatControl.ScorePreviousPlayerFlagPenalty; }
			set { ChatControl.ScorePreviousPlayerFlagPenalty = value; }
		}

		public int ScoreFlaggedCell
		{
			get { return ChatControl.ScoreFlaggedCell; }
			set { ChatControl.ScoreFlaggedCell = value; }
		}

		public int ScoreRevealMine
		{
			get { return ChatControl.ScoreRevealMine; }
			set { ChatControl.ScoreRevealMine = value; }
		}

		public string MultiplierOr3BVLabel
		{
			get { return ChatControl.MultiplierOr3BVLabel; }
			set { ChatControl.MultiplierOr3BVLabel = value; }
		}

		public bool IsPartOfServer
		{
			get { return (gcs != null); }
			//set { ChatControl.IsPartOfServer = value; }
		}

		public string ClientChatText
		{
			get { return ChatControl.ClientChatText; }
			set { ChatControl.ClientChatText = value; }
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
					MessageBox.Show(string.Format("Couldn't figure out how to convert {0} to an integer between 0 and 65536. {1}", split[1], e.Message));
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
			ChatControl.MaxPlayersEnabled = true;
			ChatControl.ServerPortEnabled = true;
			ChatControl.ServerNameEnabled = true;
			ChatControl.ServerStartEnabled = true;

			ChatControl.ServerPort = MiningConstants.DEFAULT_PORT;
			ChatControl.ServerName = MiningConstants.SERVER_DEFAULT_NAME;
			ChatControl.MaxPlayers = MiningConstants.SERVER_DEFAULT_MAX_PLAYERS;

			ChatControl.StartServerClick += ChatControl_StartServerClick;
			ChatControl.StartGameClick += ChatControl_StartGameClick;
			
			LoadComboBoxes();
			
			chatForm.Show();
		}

		private void LoadComboBoxes()
		{
			ChatControl.LoadGameTypes(GameController.gameTypes);
			ChatControl.LoadMinefieldSizeTypes(GameController.minefieldSize);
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
			gcs.comboSizeChange(ChatControl.PresetSize);
		}

		public void Server_GameTypeChange()
		{
			gcs.comboGameTypeChange(ChatControl.GameType);
		}

		public void Server_StartServer()
		{
			string error = string.Empty;
			if (!GameControllerServer.preloadChecks(ChatControl.ServerPort, ChatControl.MaxPlayers, ref error))
			{
				MessageBox.Show("Server Config Error", error);
				return;
			}

			gcs = new GameControllerServer(this, ChatControl.MaxPlayers, ChatControl.ServerPort);

			if (!gcc.connectToServer("localhost", gcs.net.ListeningPort))
			{
				MessageBox.Show("local client couldn't connect to local server");
				return;
			}

			ChatControl.GameTypeChange += ChatControl_GameTypeChange;
			ChatControl.MinefieldTypeChange += ChatControl_MinefieldTypeChange;
			ChatControl.MinefieldHeightChanged += ChatControl_MinefieldHeightChanged;
			ChatControl.MinefieldMinesChanged += ChatControl_MinefieldMinesChanged;
			ChatControl.MinefieldWidthChanged += ChatControl_MinefieldWidthChanged;

			ChatControl.ScoreCellMultiplierChanged += ChatControl_ScoreCellMultiplierChanged;
			ChatControl.ScoreEndGameIncorrectFlagPenaltyChanged += ChatControl_ScoreEndGameIncorrectFlagPenaltyChanged;
			ChatControl.ScoreFlaggedCellChanged += ChatControl_ScoreFlaggedCellChanged;
			ChatControl.ScorePreviousPlayerFlagPenaltyChanged += ChatControl_ScorePreviousPlayerFlagPenaltyChanged;
			ChatControl.ScoreRevealMineChanged += ChatControl_ScoreRevealMineChanged;
			
			gcs.postloadSettings();
		}

		void ChatControl_ScoreRevealMineChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.ScoreRevealMine, ChatControl.ScoreRevealMine);
		}

		void ChatControl_ScorePreviousPlayerFlagPenaltyChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.ScorePreviousPlayerFlagPenalty, ChatControl.ScorePreviousPlayerFlagPenalty);
		}

		void ChatControl_ScoreFlaggedCellChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.ScoreFlaggedCell, ChatControl.ScoreFlaggedCell);
		}

		void ChatControl_ScoreEndGameIncorrectFlagPenaltyChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.ScoreEndGameIncorrectFlagPenalty, ChatControl.ScoreEndGameIncorrectFlagPenalty);
		}

		void ChatControl_ScoreCellMultiplierChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.ScoreCellMultiplier, Convert.ToInt32(ChatControl.ScoreCellMultiplier*10));
		}

		void ChatControl_MinefieldWidthChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.MinefieldWidth, ChatControl.MinefieldWidth);
		}

		void ChatControl_MinefieldMinesChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.MinefieldMines, ChatControl.MinefieldMines);
		}

		void ChatControl_MinefieldHeightChanged(object sender, EventArgs e)
		{
			gcs.variableChange(GameVariable.MinefieldHeight, ChatControl.MinefieldHeight);
		}

		public void Server_StopServer()
		{
			gcs.closeServer();
			ChatControl.GameTypeChange -= ChatControl_GameTypeChange;
			ChatControl.MinefieldTypeChange -= ChatControl_MinefieldTypeChange;
			ChatControl.MinefieldHeightChanged -= ChatControl_MinefieldHeightChanged;
			ChatControl.MinefieldMinesChanged -= ChatControl_MinefieldMinesChanged;
			ChatControl.MinefieldWidthChanged -= ChatControl_MinefieldWidthChanged;

			ChatControl.ScoreCellMultiplierChanged -= ChatControl_ScoreCellMultiplierChanged;
			ChatControl.ScoreEndGameIncorrectFlagPenaltyChanged -= ChatControl_ScoreEndGameIncorrectFlagPenaltyChanged;
			ChatControl.ScoreFlaggedCellChanged -= ChatControl_ScoreFlaggedCellChanged;
			ChatControl.ScorePreviousPlayerFlagPenaltyChanged -= ChatControl_ScorePreviousPlayerFlagPenaltyChanged;
			ChatControl.ScoreRevealMineChanged -= ChatControl_ScoreRevealMineChanged;
			
			SetMenuItems(true);
			gcs = null;
		}

		public void Server_StartGame()
		{
			gcs.beginNewGame();
		}

        private void pressAllCellsToolStripMenuItem_Click(object sender, EventArgs e)
        {
        	try
            {
				log.Info("TOOL STRIP MENU GET");
            	Graphics g = Drawer.Instance.GetGraphics(this);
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
				log.Info("draw graphics method RELEASE");
                Drawer.Instance.ReleaseGraphics(this);
            }
        }

		void IForm.BeginInvokeNetworkMessage(Delegate method, Network.mmpMSG poppedMessage)
		{
			BeginInvoke(method, new object[] { poppedMessage });
		}

		void IForm.BeginInvokeLeaveServer(Delegate method)
		{
			BeginInvoke(method);
		}


		private delegate void BeginInvokeDrawGraphicsMethodDelegate(InvokeGetGraphics method);
		public void BeginInvokeDrawGraphicsMethod(InvokeGetGraphics method)
		{
			if (InvokeRequired)
				BeginInvoke(new BeginInvokeDrawGraphicsMethodDelegate(BeginInvokeDrawGraphicsMethod), method);
			else
			{
				try
				{
					log.Info("draw graphics method GET");
					method(Drawer.Instance.GetGraphics(this));
				}
				finally
				{
					log.Info("draw graphics method RELEASE");
					Drawer.Instance.ReleaseGraphics(this);
				}
			}
		}

		private delegate void ServerBroadcastMinefieldClickBeginInvokeDelegate(GameControllerClient.ServerBroadcastMinefieldClickDelegate method, Network.mmpMSG_server_broadcast_minefield_click msg);
		public void BeginInvokeServerBroadcastMinefieldClick(GameControllerClient.ServerBroadcastMinefieldClickDelegate method, Network.mmpMSG_server_broadcast_minefield_click msg)
		{
			if (InvokeRequired)
				BeginInvoke(new ServerBroadcastMinefieldClickBeginInvokeDelegate(BeginInvokeServerBroadcastMinefieldClick), method, msg);
			else
			{
				try
				{
					log.Info("Broadcast minefield click RELEASE");
					method(Drawer.Instance.GetGraphics(this), msg);
				}
				finally
				{
					log.Info("Broadcast minefield click RELEASE");
					Drawer.Instance.ReleaseGraphics(this);
				}
			}
		}

		private delegate void BeginInvokeUpdatePlayerScoreDelegate(GameControllerClient.UpdatePlayerScoreDelegate score, Score.scoreSheet sheet);
		public void BeginInvokeUpdatePlayerScore(GameControllerClient.UpdatePlayerScoreDelegate method, Score.scoreSheet sheet)
		{
			if (InvokeRequired)
				BeginInvoke(new BeginInvokeUpdatePlayerScoreDelegate(BeginInvokeUpdatePlayerScore), method, sheet);
			else
			{
				try
				{
					log.Info("Invoke Mouse Event GET");
					method(Drawer.Instance.GetGraphics(this), sheet);
				}
				finally
				{
					log.Info("Invoke Mouse Event RELEASE");
					Drawer.Instance.ReleaseGraphics(this);
				}
			}
		}

		private delegate void BeginInvokeMouseEventDelegate(GUI.mouseEventDelegate eventDelegate, Point p, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state, Container<Point> q);
		public void BeginInvokeMouseEvent(GUI.mouseEventDelegate method, Point p, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state, Container<Point> q)
		{
			if (InvokeRequired)
				BeginInvoke(new BeginInvokeMouseEventDelegate(BeginInvokeMouseEvent), method, p, gcc, mouse_action, button_state, q);
			else
			{
				try
				{
					log.Info("Invoke Mouse Event GET");
					method(p, Drawer.Instance.GetGraphics(this), mouse_action, button_state, q);
				}
				finally
				{
					Drawer.Instance.ReleaseGraphics(this);
					log.Info("Invoke Mouse Event RELEASE");
				}
			}
		}

		private void playerSettingsToolStripMenuItem_Click(object sender, EventArgs e)
		{
			frmPlayerSettings ps = new frmPlayerSettings();
			if (ps.ShowDialog() == System.Windows.Forms.DialogResult.OK)
			{
				gcc.changeMyName(ps.PlayerName);
				ChangeMyColour(ps.PlayerColour);
			}
		}

		private delegate void BeginChangeMyColourDelegate(Color c);
		private void ChangeMyColour(Color c)
		{
			if (InvokeRequired)
				BeginInvoke(new BeginChangeMyColourDelegate(ChangeMyColour), c);
			else
			{
				try
				{
					log.Info("Change My Colour GET");
					gcc.changeMyColour(Drawer.Instance.GetGraphics(this), c);
				}
				finally
				{
					Drawer.Instance.ReleaseGraphics(this);
					log.Info("Change My Colour RELEASE");
				}
			}
		}
    }
}