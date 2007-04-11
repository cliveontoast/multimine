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
		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		GameControllerClient gcc;
		GameControllerServer gcs;
		ChatForm chatForm;

		Timer t = new Timer();

        public Form1()
        {
			//_logDebug("Initialising Form");
            InitializeComponent();

			gcc = new GameControllerClient(this, true);

			this.Paint += new PaintEventHandler(Form1_Paint);
			this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			t.Enabled = true;
			t.Interval = 1000;

			System.Threading.Thread.Sleep(300);
			Server_DisplayChatWindow();
			//Server_StartServer();
        }

		//void t_Tick(object sender, EventArgs e)
		//{
		//    gcc.gui.paint(Graphics.FromHwnd(this.Handle));
		//}

		private void Form1_Paint(object sender, System.Windows.Forms.PaintEventArgs pe)
		{
			// Declares the Graphics object and sets it to the Graphics object
			// supplied in the PaintEventArgs.
			Graphics g = pe.Graphics;
			
			gcc.gui.paint(g);
			g.Dispose();
		}

		private delegate Message InvokeMessageBuilder(int msg, int wParam, int lParam);


		#region "IForm"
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

		//private delegate void InvokeNetworkProcessPendingMessage(Network net, Network.mmpMSG head, int player);
		//public void NetworkProcessPendingMessage(Network net, Network.mmpMSG head, int player)
		//{
		//    if (this.InvokeRequired)
		//        this.Invoke(new InvokeNetworkProcessPendingMessage(NetworkProcessPendingMessage), net, head, player);
		//    else
		//        net.processPendingMessage(head, player);
		//}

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
		public void AddPlayerToList(Player player) { }
		public void RemovePlayerFromList(Player player) { }
		public void InitialiseChatWindow() { }
		public void ServerAcceptedClientConnection() { }
		public void SendIntroduction() { }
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

		public void EndServer()
		{
			//Chat
			//SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Start Server\0");
			//SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
			//EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), FALSE);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)TRUE, 0);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)TRUE, 0);
				
		}

		public void ServerInitialiseChatDialog()
		{
			//EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_SERVER), TRUE);
			//SetDlgItemInt(hWndChat, IDC_EDIT_MAX_PLAYERS, 4, FALSE);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SetDlgItemInt(hWndChat, IDC_EDIT_PORT, DEFAULT_PORT, FALSE);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, WM_SETTEXT, 0, (LPARAM)"A nameless server");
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
		}

		public void ApplyComboGameTypeChange(bool disableScoringTextboxes)
		{
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)disableScoringTextboxes, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)disableScoringTextboxes, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)disableScoringTextboxes, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)disableScoringTextboxes, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)disableScoringTextboxes, 0);
		}

		public void CloseServer()
		{
			//EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), FALSE);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Start Server\0");
			//SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)TRUE, 0);

			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
			//EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), FALSE);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)TRUE, 0);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)TRUE, 0);

		}

		public void BeginServer()
		{
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), FALSE);
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), FALSE);
			//SendDlgItemMessage(hWndChat, IDB_START_STOP_GAME, WM_SETTEXT, 0, (LPARAM)"Stop game");
			//SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)TRUE, 0);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)TRUE, 0);
		}

		public void ServerGameOff()
		{
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), TRUE);
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), TRUE);

			//SendDlgItemMessage(hWndChat, IDB_START_STOP_GAME, WM_SETTEXT, 0, (LPARAM)"Start game");
			//SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)FALSE, 0);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)FALSE, 0);

		}

		public void BeginClient()
		{
			//PostMessage(hWnd, CREATE_GAME_BEGINNING_DIALOG, 0, 0);
			// then 5 seconds later, enable the minefield!
		}

		public void GameOnClient()
		{
			//EndDialog(hWndGameBeginning, 0);
			//SendDlgItemMessage(hWndChat, IDC_STATIC_GAME_ON, WM_SETTEXT, 0, (LPARAM)"Game On!");
			// set minefield form at front 
		}

		public void GameOffClient()
		{
			// SendDlgItemMessage(hWndChat, IDC_STATIC_GAME_ON, WM_SETTEXT, 0, (LPARAM)"");
		}

		public void ClientChatTextSent()
		{
			// SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, WM_SETTEXT, 0, (LPARAM)"");
		}

		public int ClientChatTextLength
		{
			get 
			{ 
				// throw new NotImplementedException(); 
				return -1;
			}
		}

		public void SendIntroduction(string introduction)
		{

		}

		public void VariableChange(int tabIndex, int newValue)
		{
			System.Diagnostics.Debugger.Break();
			// change "this" to the control that contains the controls
			foreach (Control control in this.Controls)
			{
				if (control.TabIndex == tabIndex)
				{
					if (control.GetType() == typeof(TextBox))
						control.Text = newValue.ToString();
					else if (control.GetType() == typeof(ComboBox))
						((ComboBox)control).SelectedIndex = newValue;
					else
						throw new Exception("Not handled control type " + control.GetType().FullName);
				}
			}
		}

		public void AppendChatMessage(string message)
		{
		}

		public void DisplayMessage(string title, string message)
		{
			MessageBox.Show(title, message);
		}

		private delegate Graphics InvokeGetGraphics();
		public Graphics GetGraphics()
		{
			if (this.InvokeRequired)
				return (Graphics)this.Invoke(new InvokeGetGraphics(GetGraphics));
			else
				return Graphics.FromHwnd(this.Handle);
		}

		public int ServerPort
		{
			get { return -1; }
			set { }
		}


		public int MaxPlayers
		{
			get { return -1; }
			set { }
		}


		public int PresetSize
		{
			get { return -1; }
			set { }
		}


		public int GameType
		{
			get { return -1; }
			set { }
		}

		public int MinefieldHeight
		{
			get { return -1; }
			set { }
		}

		public int MinefieldWidth
		{
			get { return -1; }
			set { }
		}

		public int MinefieldMines
		{
			get { return -1; }
			set { }
		}

		public double ScoreCellMultiplier
		{
			get { return -1; }
			set { }
		}

		public int ScoreEndGameIncorrectFlagPenalty
		{
			get { return -1; }
			set { }
		}

		public int ScorePreviousPlayerFlagPenalty
		{
			get { return -1; }
			set { }
		}

		public int ScoreFlaggedCell
		{
			get { return -1; }
			set { }
		}

		public int ScoreRevealMine
		{
			get { return -1; }
			set { }
		}

		public string MultiplierOr3BVLabel
		{
			get { return ""; }
			set { }
		}

		public bool IsPartOfServer
		{
			get { return true; }
		}

		public string ClientChatText
		{
			get { return ""; }
			set { }
		}

		#endregion

		private void joinServerToolStripMenuItem_Click(object sender, EventArgs e)
		{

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
			chatForm.Show();
		}

		private void ChatControl_StartServerClick(object sender, EventArgs e)
		{
			Server_StartServer();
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
    }
}