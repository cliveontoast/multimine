using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public interface INetworkMessage { }

	unsafe public class NetworkStructures
	{
		public static void CopyFixedChar(char[] source, char* destination)
		{
			for (int i = 0; i < source.Length; i++)
			{
				destination[i] = source[i];
			}
			
		}

		public struct mmpMSG_server_details : INetworkMessage
		{
			public fixed char serverTitle[NetworkConstants.NAME_MAX];
			public double cellMultiplier;
			public int port;
			public int combo_size;
			public int combo_game_type;
			public int height;
			public int width;
			public int mines;
			public bool endGame;
			public int incorrectFlagPenalty;
			public int flaggedCell;
			public int previousPlayerFlagPenalty;
			public int revealMine;
		}
		public struct mmpMSG_client_reply_client_data : INetworkMessage
		{
			public Color colour;
			public fixed char name[NetworkConstants.NAME_MAX];
			public int server_hash;
			public int version;
		}
		public struct mmpMSG_client_details : INetworkMessage
		{
			public Color colour;
			public fixed char name[NetworkConstants.NAME_MAX];
			public int playerNo;
		}
		public struct mmpMSG_client_change_name : INetworkMessage
		{
			public fixed char name[NetworkConstants.NAME_MAX];
		}
		public struct mmpMSG_server_broadcast_client_name : INetworkMessage
		{
			public int player;
			public fixed char name[NetworkConstants.NAME_MAX];
		}
		public struct mmpMSG_chat_message : INetworkMessage
		{
			public int length_of_text;
			public int player;
			public fixed char text[NetworkConstants.CHAT_MAX];
		}
	}
}
