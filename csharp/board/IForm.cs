using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;

namespace Multimine
{
	public delegate void InvokeGetGraphics(Graphics g);

	public interface IForm
	{
		bool PostMessage(int msgID, int wParam, int lParam);
		bool PostMessage(int msgID, WPARAM wParam, LPARAM lParam);
		void SetForegroundWindow();
		void SetChatForegroundWindow();
		Rectangle GetClientRectangle();
		void RedrawPlayerList();
		void AddPlayerToList(Player player);
		void RemovePlayerFromList(Player player);
        //void RenamePlayer(Player player);
		void InitialiseChatWindow();
		void ServerAcceptedClientConnection();
		void SendIntroduction(string introduction);
		void SetGameInProgress();
		void SetServerTitle(string name);
		void LeaveServer();
		int ServerPort { get; set; }
		int MaxPlayers { get; set; }
		int PresetSize { get; set; }
		int GameType { get; set; }
		int MinefieldHeight { get; set; }
		int MinefieldWidth { get; set; }
		int MinefieldMines { get; set; }
		int ScoreEndGameIncorrectFlagPenalty { get; set; }
		int ScorePreviousPlayerFlagPenalty { get; set; }
		int ScoreFlaggedCell { get; set; }
		int ScoreRevealMine { get; set; }
		void ServerInitialiseChatDialog();
		void PostLoadSettings();
		string MultiplierOr3BVLabel { get; set; }
		void ApplyComboGameTypeChange(bool disableScoringTextboxes);
		void DisplayMessage(string title, string message);
		void CloseServer();
		void BeginServer();
		void ServerGameOff();
		bool IsPartOfServer { get; }
		void BeginClient();
		void GameOnClient();
		void GameOffClient();
		string ClientChatText { get; }
		void ClientChatTextSent();
		int ClientChatTextLength { get; }
		void VariableChange(GameVariable variable, int value);
		void AppendChatMessage(string textToAppend);
		//void NetworkProcessPendingMessage(Network net, Network.mmpMSG head, int player);
		int MenuHeight { get; }
		object Invoke(Delegate method, params object[] arguments);
		IntPtr Handle { get; }
		bool InvokeRequired { get; }

		int ScoreCellMultiplier_Int { get; set; }

		void BeginInvokeNetworkMessage(Delegate method, Network.mmpMSG poppedMessage);
		void BeginInvokeLeaveServer(Delegate method);
		void BeginInvokeDrawGraphicsMethod(InvokeGetGraphics method);
		void BeginInvokeServerBroadcastMinefieldClick(GameControllerClient.ServerBroadcastMinefieldClickDelegate method, Network.mmpMSG_server_broadcast_minefield_click msg);
		void BeginInvokeUpdatePlayerScore(GameControllerClient.UpdatePlayerScoreDelegate score, Score.scoreSheet sheet);
		void BeginInvokeMouseEvent(GUI.mouseEventDelegate eventDelegate, Point p, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state, Container<Point> q);
	}
}
