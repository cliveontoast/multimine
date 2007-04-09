using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Text;
using System.Windows.Forms;

namespace Multimine
{
	public partial class ChatWindow : UserControl
	{
		public ChatWindow()
		{
			InitializeComponent();
		}

		public int ServerPort
		{
			get { return Convert.ToInt32(txtPort.Text); }
			set { txtPort.Text = value.ToString(); }
		}

		public int MaxPlayers
		{
			get { return Convert.ToInt32(txtMaximumPlayers.Text); }
			set { txtMaximumPlayers.Text = value.ToString(); }
		}

		public int PresetSize
		{
			get { return cboMinefieldSize.SelectedIndex; }
			set { cboMinefieldSize.SelectedIndex = value; }
		}

		public int GameType
		{
			get { return cboGameStyle.SelectedIndex; }
			set { cboGameStyle.SelectedIndex = value; }
		}

		public int MinefieldHeight
		{
			get { return Convert.ToInt32(txtMinefieldHeight.Text); }
			set { txtMinefieldHeight.Text = value.ToString(); }
		}

		public int MinefieldWidth
		{
			get { return Convert.ToInt32(txtMinefieldWidth.Text); }
			set { txtMinefieldWidth.Text = value.ToString(); }
		}

		public int MinefieldMines
		{
			get { return Convert.ToInt32(txtNumberOfMines.Text); }
			set { txtNumberOfMines.Text = value.ToString(); }
		}

		public int ScoreCellMultiplier
		{
			get { return Convert.ToInt32(txtMultiplierMines.Text); }
			set { txtMultiplierMines.Text = value.ToString(); }
		}

		public int ScoreEndGameIncorrectFlagPenalty
		{
			get { return Convert.ToInt32(txtIncorrectlyFlaggedCellAtEndOfGame.Text); }
			set { txtIncorrectlyFlaggedCellAtEndOfGame.Text = value.ToString(); }
		}

		public int ScorePreviousPlayerFlagPenalty
		{
			get { return Convert.ToInt32(txtIncorrectlyFlaggedPenalty.Text); }
			set { txtIncorrectlyFlaggedPenalty.Text = value.ToString(); }
		}

		public int ScoreFlaggedCell
		{
			get { return Convert.ToInt32(txtFlaggedCell.Text); }
			set { txtFlaggedCell.Text = value.ToString(); }
		}

		public int ScoreRevealMine
		{
			get { return Convert.ToInt32(txtRevealedMinePenalty.Text); }
			set { txtRevealedMinePenalty.Text = value.ToString(); }
		}

		public double MultiplierOr3BVLabel
		{
			get { return Convert.ToDouble(txtMultiplierMines.Text); }
			set { txtMultiplierMines.Text = value.ToString(); }
		}

		public double ClientChatText
		{
			get { return Convert.ToDouble(txtYourChatText.Text); }
			set { txtYourChatText.Text = value.ToString(); }
		}


	
	}
}
