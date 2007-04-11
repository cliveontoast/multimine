using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public interface IChat
	{
		double ClientChatText { get; set; }
		bool ClientChatTextEnabled { get; set; }
		int GameType { get; set; }
		bool GameTypeEnabled { get; set; }
		int MaxPlayers { get; set; }
		bool MaxPlayersEnabled { get; set; }
		int MinefieldHeight { get; set; }
		bool MinefieldHeightEnabled { get; set; }
		int MinefieldMines { get; set; }
		bool MinefieldMinesEnabled { get; set; }
		int MinefieldWidth { get; set; }
		bool MinefieldWidthEnabled { get; set; }
		double MultiplierOr3BVLabel { get; set; }
		bool MultiplierOr3BVLabelEnabled { get; set; }
		int PresetSize { get; set; }
		bool PresetSizeEnabled { get; set; }
		int ScoreCellMultiplier { get; set; }
		bool ScoreCellMultiplierEnabled { get; set; }
		int ScoreEndGameIncorrectFlagPenalty { get; set; }
		bool ScoreEndGameIncorrectFlagPenaltyEnabled { get; set; }
		int ScoreFlaggedCell { get; set; }
		bool ScoreFlaggedCellEnabled { get; set; }
		int ScorePreviousPlayerFlagPenalty { get; set; }
		bool ScorePreviousPlayerFlagPenaltyEnabled { get; set; }
		int ScoreRevealMine { get; set; }
		bool ScoreRevealMineEnabled { get; set; }
		string ServerName { get; set; }
		bool ServerNameEnabled { get; set; }
		int ServerPort { get; set; }
		bool ServerPortEnabled { get; set; }
		bool ServerStartEnabled { get; set; }
		event EventHandler StartServerClick;
		string ServerStartText { get; set; }
		string StartGameText { get; set; }
		bool StartGameEnabled { get; set; }
	}
}
