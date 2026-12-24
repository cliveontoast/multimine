using System;
using System.Drawing;
using System.Windows.Forms;

namespace Multimine.Dialog
{
	public partial class ChatControl : UserControl, Multimine.IChat
	{

		public event EventHandler StartServerClick;
		public event EventHandler StartGameClick;
		public event EventHandler MinefieldTypeChange;
		public event EventHandler GameTypeChange;

		public event EventHandler MinefieldHeightChanged;
		public event EventHandler MinefieldMinesChanged;
		public event EventHandler MinefieldWidthChanged;
		
		public event EventHandler ScoreCellMultiplierChanged;
		public event EventHandler ScoreEndGameIncorrectFlagPenaltyChanged;
		public event EventHandler ScoreFlaggedCellChanged;
		public event EventHandler ScorePreviousPlayerFlagPenaltyChanged;
		public event EventHandler ScoreRevealMineChanged;

		public ChatControl()
		{
			InitializeComponent();

			cboGameStyle.SelectedIndexChanged += cboGameStyle_SelectedIndexChanged;
			cboMinefieldSize.SelectedIndexChanged += cboMinefieldSize_SelectedIndexChanged;

			txtMinefieldHeight.TextChanged += txtMinefieldHeight_TextChanged;
			txtMinefieldWidth.TextChanged += txtMinefieldWidth_TextChanged;
			txtNumberOfMines.TextChanged += txtNumberOfMines_TextChanged;
			txtScoreCellMultiplier.TextChanged += txtScoreCellMultiplier_TextChanged;
			txtScoreEndGameIncorrectFlagPenalty.TextChanged += txtScoreEndGameIncorrectFlagPenalty_TextChanged;
			txtScoreFlaggedCell.TextChanged += txtScoreFlaggedCell_TextChanged;
			txtScorePreviousPlayerFlagPenalty.TextChanged += txtScorePreviousPlayerFlagPenalty_TextChanged;
			txtScoreRevealMine.TextChanged += txtScoreRevealMine_TextChanged;
		}

		void txtScoreRevealMine_TextChanged(object sender, EventArgs e)
		{
			FireEvent(ScoreRevealMineChanged, e);
		}

		void txtScorePreviousPlayerFlagPenalty_TextChanged(object sender, EventArgs e)
		{
			FireEvent(ScorePreviousPlayerFlagPenaltyChanged, e);
		}

		void txtScoreFlaggedCell_TextChanged(object sender, EventArgs e)
		{
			FireEvent(ScoreFlaggedCellChanged, e);
		}

		void txtScoreEndGameIncorrectFlagPenalty_TextChanged(object sender, EventArgs e)
		{
			FireEvent(ScoreEndGameIncorrectFlagPenaltyChanged, e);
		}

		void txtScoreCellMultiplier_TextChanged(object sender, EventArgs e)
		{
			FireEvent(ScoreCellMultiplierChanged, e);
		}

		void txtNumberOfMines_TextChanged(object sender, EventArgs e)
		{
			FireEvent(MinefieldMinesChanged, e);
		}

		void txtMinefieldWidth_TextChanged(object sender, EventArgs e)
		{
			FireEvent(MinefieldWidthChanged, e);
		}

		void txtMinefieldHeight_TextChanged(object sender, EventArgs e)
		{
			FireEvent(MinefieldHeightChanged, e);
		}

		private void FireEvent(EventHandler handler, EventArgs args)
		{
			if (handler != null)
				handler(this, args);
		}

		void cboMinefieldSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			FireEvent(MinefieldTypeChange, e);
		}

		void cboGameStyle_SelectedIndexChanged(object sender, EventArgs e)
		{
			FireEvent(GameTypeChange, e);
		}

		public bool ServerNameEnabled
		{
			get { return txtServerName.Enabled; }
			set { txtServerName.Enabled = value; }
		}

		public string ServerName
		{
			get { return txtServerName.Text; }
			set { txtServerName.Text = value.ToString(); }
		}

		public bool ServerStartEnabled
		{
			get { return btnStartServer.Enabled; }
			set { btnStartServer.Enabled = value; }
		}
		
		public bool StartGameEnabled
		{
			get { return btnStartStopGame.Enabled; }
			set { btnStartStopGame.Enabled = value; }
		}

		public string StartGameText
		{
			get { return btnStartStopGame.Text; }
			set { btnStartStopGame.Text = value; }
		}

		public string ServerStartText
		{
			get { return btnStartServer.Text; }
			set { btnStartServer.Text = value; }
		}
		
		public bool ServerPortEnabled
		{
			get { return txtPort.Enabled; }
			set { txtPort.Enabled = value; }
		}

		public int ServerPort
		{
			get { return txtPort.TextLength == 0 ? -1 : Convert.ToInt32(txtPort.Text); }
			set { txtPort.Text = value.ToString(); }
		}


		public bool MaxPlayersEnabled
		{
			get { return txtMaximumPlayers.Enabled; }
			set { txtMaximumPlayers.Enabled = value; }
		}

		public int MaxPlayers
		{
			get { return txtMaximumPlayers.TextLength == 0 ? -1 : Convert.ToInt32(txtMaximumPlayers.Text); }
			set { txtMaximumPlayers.Text = value.ToString(); }
		}

		public bool PresetSizeEnabled
		{
			get { return cboMinefieldSize.Enabled; }
			set { cboMinefieldSize.Enabled = value; }
		}

		public int PresetSize
		{
			get { return cboMinefieldSize.SelectedIndex; }
			set { cboMinefieldSize.SelectedIndex = value; }
		}

		public bool GameTypeEnabled
		{
			get { return cboGameStyle.Enabled; }
			set { cboGameStyle.Enabled = value; }
		}

		public int GameType
		{
			get { return cboGameStyle.SelectedIndex; }
			set { cboGameStyle.SelectedIndex = value; }
		}

		public bool MinefieldHeightEnabled
		{
			get { return txtMinefieldHeight.Enabled; }
			set { txtMinefieldHeight.Enabled = value; }
		}

		public int MinefieldHeight
		{
			get { return txtMinefieldHeight.TextLength == 0 ? -1 : Convert.ToInt32(txtMinefieldHeight.Text); }
			set
			{
				ChangeTextboxValue(txtMinefieldHeight, value, MinefieldHeightChanged);
			}
		}

		private void ChangeTextboxValue(TextBox box, int value, EventHandler fireOnChange)
		{
			int currentValue = -2;
			try
			{
				currentValue = Convert.ToInt32(box.Text);	
			}
			catch (Exception ex)
			{
			}
			if (currentValue != value)
			{
				box.Text = value.ToString();
				FireEvent(fireOnChange, new EventArgs());
			}	
		}
		private void ChangeTextboxValue(TextBox box, decimal value, EventHandler fireOnChange)
		{
			decimal currentValue = -2;
			try
			{
				currentValue = Convert.ToDecimal(box.Text);
			}
			catch (Exception ex)
			{
			}
			if (currentValue != value)
			{
				txtMinefieldHeight.Text = value.ToString();
				FireEvent(fireOnChange, new EventArgs());
			}
		}
		public bool MinefieldWidthEnabled
		{
			get { return txtMinefieldWidth.Enabled; }
			set { txtMinefieldWidth.Enabled = value; }
		}

		public int MinefieldWidth
		{
			get { return txtMinefieldWidth.TextLength == 0 ? -1 : Convert.ToInt32(txtMinefieldWidth.Text); }
			set
			{
				ChangeTextboxValue(txtMinefieldWidth, value, MinefieldWidthChanged);
			}
		}

		public bool MinefieldMinesEnabled
		{
			get { return txtNumberOfMines.Enabled; }
			set { txtNumberOfMines.Enabled = value; }
		}

		public int MinefieldMines
		{
			get { return txtNumberOfMines.TextLength == 0 ? -1 : Convert.ToInt32(txtNumberOfMines.Text); }
			set
			{
				ChangeTextboxValue(txtNumberOfMines, value, MinefieldMinesChanged);
			}
		}

		public bool ScoreCellMultiplierEnabled
		{
			get { return txtScoreCellMultiplier.Enabled; }
			set { txtScoreCellMultiplier.Enabled = value; }
		}

		public decimal ScoreCellMultiplier
		{
			get { return txtScoreCellMultiplier.TextLength == 0 ? -1 : Convert.ToDecimal(txtScoreCellMultiplier.Text); }
			set
			{
				ChangeTextboxValue(txtScoreCellMultiplier, value, MinefieldMinesChanged);
			}
		}

		public int ScoreCellMultiplier_Int
		{
			get { return Convert.ToInt32(ScoreCellMultiplier*10); }
			set { ScoreCellMultiplier = value / 10; }
		}

		public bool ScoreEndGameIncorrectFlagPenaltyEnabled
		{
			get { return txtScoreEndGameIncorrectFlagPenalty.Enabled; }
			set { txtScoreEndGameIncorrectFlagPenalty.Enabled = value; }
		}

		public int ScoreEndGameIncorrectFlagPenalty
		{
			get { return txtScoreEndGameIncorrectFlagPenalty.TextLength == 0 ? -1 : Convert.ToInt32(txtScoreEndGameIncorrectFlagPenalty.Text); }
			set
			{
				ChangeTextboxValue(txtScoreEndGameIncorrectFlagPenalty, value, ScoreEndGameIncorrectFlagPenaltyChanged);
			}
		}

		public bool ScorePreviousPlayerFlagPenaltyEnabled
		{
			get { return txtScorePreviousPlayerFlagPenalty.Enabled; }
			set { txtScorePreviousPlayerFlagPenalty.Enabled = value; }
		}

		public int ScorePreviousPlayerFlagPenalty
		{
			get { return txtScorePreviousPlayerFlagPenalty.TextLength == 0 ? -1 : Convert.ToInt32(txtScorePreviousPlayerFlagPenalty.Text); }
			set
			{
				ChangeTextboxValue(txtScorePreviousPlayerFlagPenalty, value, ScorePreviousPlayerFlagPenaltyChanged);
			}
		}

		public bool ScoreFlaggedCellEnabled
		{
			get { return txtScoreFlaggedCell.Enabled; }
			set { txtScoreFlaggedCell.Enabled = value; }
		}

		public int ScoreFlaggedCell
		{
			get { return txtScoreFlaggedCell.TextLength == 0 ? -1 : Convert.ToInt32(txtScoreFlaggedCell.Text); }
			set
			{
				ChangeTextboxValue(txtScoreFlaggedCell, value, ScoreFlaggedCellChanged);
			}
		}

		public bool ScoreRevealMineEnabled
		{
			get { return txtScoreRevealMine.Enabled; }
			set { txtScoreRevealMine.Enabled = value; }
		}

		public int ScoreRevealMine
		{
			get { return txtScoreRevealMine.TextLength == 0 ? -1 : Convert.ToInt32(txtScoreRevealMine.Text); }
			set
			{
				ChangeTextboxValue(txtScoreRevealMine, value, ScoreRevealMineChanged);
			}
		}

		public string MultiplierOr3BVLabel
		{
			get { return lblMultiplierOr3bv.Text; }
			set { lblMultiplierOr3bv.Text = value; }
		}

		public bool ClientChatTextEnabled
		{
			get { return txtYourChatText.Enabled; }
			set { txtYourChatText.Enabled = value; }
		}

		public string ClientChatText
		{
			get { return txtYourChatText.Text; }
			set { txtYourChatText.Text = value; }
		}

		public string ChatHistoryText
		{
			get { return txtChatHistory.Text; }
			set { txtChatHistory.Text = value; }
		}

		private void btnStartServer_Click(object sender, EventArgs e)
		{
			if (StartServerClick != null)
				StartServerClick(sender, e);
		}

		private void btnStartStopGame_Click(object sender, EventArgs e)
		{
			if (StartGameClick != null)
				StartGameClick(sender, e);
		}

		public void AddPlayer(string name, Color colour)
		{
			lstPlayers.Items.Add(name);
		}

		public void RemovePlayer(string name)
		{
			lstPlayers.Items.Remove(name);
		}

		public void RenamePlayer(string oldName, string newName)
		{
			int position = lstPlayers.Items.IndexOf(oldName);
			lstPlayers.Items.RemoveAt(position);
			lstPlayers.Items.Insert(position, newName);
		}

		public void LoadGameTypes(string[] gameTypes)
		{
			cboGameStyle.Items.AddRange(gameTypes);
		}

		public void LoadMinefieldSizeTypes(string[] minefieldTypes)
		{
			cboMinefieldSize.Items.AddRange(minefieldTypes);
		}
	}
}