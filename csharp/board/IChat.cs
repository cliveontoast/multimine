using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public interface IChat
	{

		event EventHandler StartServerClick;
		event EventHandler StartGameClick;
		event EventHandler MinefieldTypeChange;
		event EventHandler GameTypeChange;
		event EventHandler MinefieldHeightChanged;
		event EventHandler MinefieldMinesChanged;
		event EventHandler MinefieldWidthChanged;
		event EventHandler ScoreCellMultiplierChanged;
		event EventHandler ScoreEndGameIncorrectFlagPenaltyChanged;
		event EventHandler ScoreFlaggedCellChanged;
		event EventHandler ScorePreviousPlayerFlagPenaltyChanged;
		event EventHandler ScoreRevealMineChanged;


		string ClientChatText { get; set; }
        void AddPlayer(string name, System.Drawing.Color colour);
        void RemovePlayer(string name);
        void RenamePlayer(string oldName, string newName);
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
		string MultiplierOr3BVLabel { get; set; }
		int PresetSize { get; set; }
		bool PresetSizeEnabled { get; set; }
		decimal ScoreCellMultiplier { get; set; }
		int ScoreCellMultiplier_Int { get; set; }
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

		string ServerStartText { get; set; }
		string StartGameText { get; set; }
		bool StartGameEnabled { get; set; }
		string ChatHistoryText { get; set; }
		void LoadGameTypes(string[] gameTypes);
		void LoadMinefieldSizeTypes(string[] minefieldTypes);
	}
}
