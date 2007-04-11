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
		public ChatControl()
		{
			InitializeComponent();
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

		public int ScoreCellMultiplier
		{
			get { return txtMultiplierMines.TextLength == 0 ? -1 : Convert.ToInt32(txtMultiplierMines.Text); }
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

		public bool MultiplierOr3BVLabelEnabled
		{
			get { return txtMultiplierMines.Enabled; }
			set { txtMultiplierMines.Enabled = value; }
		}

		public double MultiplierOr3BVLabel
		{
			get { return txtMultiplierMines.TextLength == 0 ? -1 : Convert.ToDouble(txtMultiplierMines.Text); }
			set { txtMultiplierMines.Text = value.ToString(); }
		}

		public bool ClientChatTextEnabled
		{
			get { return txtYourChatText.Enabled; }
			set { txtYourChatText.Enabled = value; }
		}

		public double ClientChatText
		{
			get { return txtYourChatText.TextLength == 0 ? -1 : Convert.ToDouble(txtYourChatText.Text); }
			set { txtYourChatText.Text = value.ToString(); }
		}

		private void btnStartServer_Click(object sender, EventArgs e)
		{
			StartServerClick(sender, e);
		}

		public event EventHandler StartServerClick;
	}
}
