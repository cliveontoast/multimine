using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Multimine
{
	public partial class ChatControl : UserControl, Multimine.IChat
	{

		public event EventHandler StartServerClick;
		public event EventHandler StartGameClick;
		public event EventHandler MinefieldTypeChange;
		public event EventHandler GameTypeChange;

		public ChatControl()
		{
			InitializeComponent();

			cboGameStyle.SelectedIndexChanged += new EventHandler(cboGameStyle_SelectedIndexChanged);
			cboMinefieldSize.SelectedIndexChanged += new EventHandler(cboMinefieldSize_SelectedIndexChanged);
		}

		void cboMinefieldSize_SelectedIndexChanged(object sender, EventArgs e)
		{
			MinefieldTypeChange(sender, e);
		}

		void cboGameStyle_SelectedIndexChanged(object sender, EventArgs e)
		{
			GameTypeChange(sender, e);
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
			set { txtMinefieldHeight.Text = value.ToString(); }
		}

		public bool MinefieldWidthEnabled
		{
			get { return txtMinefieldWidth.Enabled; }
			set { txtMinefieldWidth.Enabled = value; }
		}

		public int MinefieldWidth
		{
			get { return txtMinefieldWidth.TextLength == 0 ? -1 : Convert.ToInt32(txtMinefieldWidth.Text); }
			set { txtMinefieldWidth.Text = value.ToString(); }
		}

		public bool MinefieldMinesEnabled
		{
			get { return txtNumberOfMines.Enabled; }
			set { txtNumberOfMines.Enabled = value; }
		}

		public int MinefieldMines
		{
			get { return txtNumberOfMines.TextLength == 0 ? -1 : Convert.ToInt32(txtNumberOfMines.Text); }
			set { txtNumberOfMines.Text = value.ToString(); }
		}

		public bool ScoreCellMultiplierEnabled
		{
			get { return txtMultiplierMines.Enabled; }
			set { txtMultiplierMines.Enabled = value; }
		}

		public double ScoreCellMultiplier
		{
			get { return txtMultiplierMines.TextLength == 0 ? -1 : Convert.ToDouble(txtMultiplierMines.Text); }
			set { txtMultiplierMines.Text = value.ToString(); }
		}

		public bool ScoreEndGameIncorrectFlagPenaltyEnabled
		{
			get { return txtIncorrectlyFlaggedCellAtEndOfGame.Enabled; }
			set { txtIncorrectlyFlaggedCellAtEndOfGame.Enabled = value; }
		}

		public int ScoreEndGameIncorrectFlagPenalty
		{
			get { return txtIncorrectlyFlaggedCellAtEndOfGame.TextLength == 0 ? -1 : Convert.ToInt32(txtIncorrectlyFlaggedCellAtEndOfGame.Text); }
			set { txtIncorrectlyFlaggedCellAtEndOfGame.Text = value.ToString(); }
		}

		public bool ScorePreviousPlayerFlagPenaltyEnabled
		{
			get { return txtIncorrectlyFlaggedPenalty.Enabled; }
			set { txtIncorrectlyFlaggedPenalty.Enabled = value; }
		}

		public int ScorePreviousPlayerFlagPenalty
		{
			get { return txtIncorrectlyFlaggedPenalty.TextLength == 0 ? -1 : Convert.ToInt32(txtIncorrectlyFlaggedPenalty.Text); }
			set { txtIncorrectlyFlaggedPenalty.Text = value.ToString(); }
		}

		public bool ScoreFlaggedCellEnabled
		{
			get { return txtFlaggedCell.Enabled; }
			set { txtFlaggedCell.Enabled = value; }
		}

		public int ScoreFlaggedCell
		{
			get { return txtFlaggedCell.TextLength == 0 ? -1 : Convert.ToInt32(txtFlaggedCell.Text); }
			set { txtFlaggedCell.Text = value.ToString(); }
		}

		public bool ScoreRevealMineEnabled
		{
			get { return txtRevealedMinePenalty.Enabled; }
			set { txtRevealedMinePenalty.Enabled = value; }
		}

		public int ScoreRevealMine
		{
			get { return txtRevealedMinePenalty.TextLength == 0 ? -1 : Convert.ToInt32(txtRevealedMinePenalty.Text); }
			set { txtRevealedMinePenalty.Text = value.ToString(); }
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
			StartServerClick(sender, e);
		}

		private void btnStartStopGame_Click(object sender, EventArgs e)
		{
			StartGameClick(sender, e);
		}

        public void AddPlayer(string name, System.Drawing.Color colour)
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
