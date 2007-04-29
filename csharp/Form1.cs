using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using Multimine;

namespace multimine
{
	public partial class Form1 : Form, Multimine.IForm
    {

		GameControllerClient gcc;

		Timer t = new Timer();

        public Form1()
        {
            InitializeComponent();

			gcc = new GameControllerClient(this, true);

			this.Paint += new PaintEventHandler(Form1_Paint);
			this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
			t.Enabled = true;
			t.Interval = 1000;

			//t.Tick += new EventHandler(t_Tick);
			//t.Start();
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
		}

		private Message MessageBuilder(int msg, int wParam, int lParam)
		{
			return Message.Create(this.Handle, msg, new IntPtr(wParam), new IntPtr(lParam));
		}

		public bool PostMessage(int msgID, WPARAM wParam, LPARAM lParam)
		{
			return PostMessage(msgID, wParam.wParam, lParam.lParam);
		}
		public bool PostMessage(int msgID, int wParam, int lParam)
		{
			Message msg = MessageBuilder(msgID, wParam, lParam);
			return ReflectMessage(this.Handle, ref msg);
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
			//TopForm.MaxPlayersUIReadOnly = true;
			//TopForm
			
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
			//GetDlgItemText(hWnd, IDC_EDIT_NAME, serverTitle, NAME_MAX);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_NAME, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDB_START_STOP_SERVER, WM_SETTEXT, 0, (LPARAM)"Stop Server\0");
			//SendDlgItemMessage(hWndChat, IDC_EDIT_PORT, EM_SETREADONLY, (WPARAM)TRUE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT, EM_SETREADONLY, (WPARAM)FALSE, 0);

			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_SIZE), TRUE);
			//EnableWindow(GetDlgItem(hWndChat, IDC_COMBO_GAME_TYPE), TRUE);
			//EnableWindow(GetDlgItem(hWndChat, IDB_START_STOP_GAME), TRUE);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_MINES, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_HEIGHT, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_WIDTH, EM_SETREADONLY, (WPARAM)FALSE, 0);

			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETREADONLY, (WPARAM)FALSE, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETREADONLY, (WPARAM)FALSE, 0);

			//SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, DEFAULT_END_GAME_INCORRECT_FLAG_PENALTY, (WPARAM)FALSE);
			//SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, DEFAULT_FLAGGED_CELL, (WPARAM)FALSE);
			//SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, DEFAULT_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, (WPARAM)FALSE);
			//SetDlgItemInt(hWndChat, IDC_EDIT_SCORE_REVEAL_MINE, DEFAULT_REVEAL_MINE, (WPARAM)FALSE);
			//SetDlgItemText(hWndChat, IDC_EDIT_SCORE_MULTIPLIER, "1");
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

		public void DisplayMessage(string title, string message)
		{
			MessageBox.Show(title, message);
		}

		public Graphics GetGraphics()
		{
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
    }
}