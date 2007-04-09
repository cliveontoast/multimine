using System;
using System.Drawing;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class Network
	{
		public class mmpMSG {
			public MMP mmpHead;
			public int length;
			public uint bytesTransfered;
			public object data; // data is message head + actual data
		}

		public MMPSocket[] myConnections;
		public MMPSocket[] newConnections;
		
		public List<MMPSocket> shuffle;

		public bool isClient;
		public int client_count;
		
		public ListeningSocket listener;
		
		public GameController gc;
		public GameControllerClient gcc;
		public GameControllerServer gcs;

		public Network(GameController gc, bool client, char[] ip, int port){}

		~Network(){}

	//	reRegisterSockets();

		public void addMMPSocket(Socket s, sockaddr_in sockAddr, int adLen){}

		public void closeSocket(int player){}

		public void processPendingMessage(mmpMSG msg, int player){}

		// if its zero, send to all connections
		public void queueMessage(Container<MMP> head, INetworkMessage data, short who) { }

		public void incomingEvent(short _event, Socket s, uint msg){}
		
		public void incomingError(short error, short _event, Socket wParam, uint NETWORK_MSG){}

		public MMPSocket checkSocket(Socket s, uint NETWORK_MSG) { return null; }

		public void broadcastMessageBarSelfClient(MMP head, INetworkMessage data) { }

		public void broadcastMessage(MMP head, INetworkMessage data) { }

		public void sendMessage(int player, MMP head, INetworkMessage data) { }

		public void sendMessage(MMP head, INetworkMessage data) { }

		public void sendMessage(MMPSocket mmps, MMP head, INetworkMessage data) { }
		
		public void denyClient(Socket s, sockaddr_in sockAddr, int adLen){}

		public static int messageSizes(MMP head) { return Int16.MinValue; }

		public void SendAndRemove(MMPSocket mmps, INetworkMessage data) { }

		public enum denyReason {
			dr_server_full,
			dr_version_mismatch,
			dr_invalid_hash,
			dr_game_in_progress,
		};



		public struct mmpMSG_server_request_client_data : INetworkMessage
		{
			public int server_hash;
			public int maxPlayers;
		};

		public struct mmpMSG_server_deny_new_client : INetworkMessage
		{
			public denyReason deny_reason;
			public int extra_information;
		}

		public struct mmpMSG_server_variable_change : INetworkMessage
		{
			public int variable;
			public int value;
		}

		public struct mmpMSG_client_change_colour : INetworkMessage
		{
			public Color colour;
		}

		public struct mmpMSG_server_broadcast_client_colour : INetworkMessage
		{
			public int player;
			public Color colour;
		};

		public struct mmpMSG_server_broadcast_client_leaving : INetworkMessage
		{
			public int player;
		}

		public struct mmpMSG_server_broadcast_begin_game : INetworkMessage
		{
			public int seed;
			public int height;
			public int width;
			public int mines;
			public int game_type;
		}

		public struct mmpMSG_client_returns_minefield_hash : INetworkMessage
		{
			public int hash;
		}

		public struct mmpMSG_server_hash_reply : INetworkMessage
		{
			public bool accepted;
		}

		public struct mmpMSG_client_minefield_click : INetworkMessage
		{
			public GUI.Mouse_Action ma;
			public Point p;
		}

		public struct mmpMSG_server_broadcast_minefield_click : INetworkMessage
		{
			public mmpMSG_client_minefield_click click;
			public Score.scoreSheet score;
		}

		public struct mmpMSG_server_broadcast_player_change_score : INetworkMessage
		{
			public Score.scoreSheet score;
		}

		public enum MMP {
			// multimine protocol _ server/client sends message _ message type
			
			// denys the client into the game
			mmp_server_deny_new_client,
			// server requests client information to add player
			mmp_server_request_client_data,
			
			// client sends player information
			mmp_client_reply_client_data,
			// server response: 
			// server is full
			mmp_server_full,
			// accepts the new client to the game.
			mmp_server_accept_new_client,
			// server broadcasts a new player to the game
			mmp_server_broadcast_new_client,
			// server sends new player all other player details
			mmp_server_send_another_client,


			// client changes their settings
			mmp_client_change_name,
			mmp_client_change_colour,

			// server broadcasts the changes to the player
			mmp_server_broadcast_client_name,
			mmp_server_broadcast_client_colour,


			// client sending click
			mmp_client_minefield_click,
			// server broadcasts client left click on the board
			mmp_server_broadcast_minefield_click,

			
			// server broadcasts the game has started
			mmp_server_broadcast_begin_game,
			
			// server boardcasts the game has finally begun
			mmp_server_broadcast_accepting_clicks,

			// server ends game
			mmp_server_broadcast_end_game,

			// server changes a players score cause it feels like it
			mmp_server_broadcast_player_change_score,

			// client leaves the game
			mmp_client_leave_server,
			// server broadcasts tha player has left
			mmp_server_broadcast_client_leaving,

			// client returns the hash of the minefield it created
			mmp_client_returns_minefield_hash,
			// server accepts or rejects the hash
			mmp_server_hash_reply,
			

			// client send chat to server
			mmp_client_chat_message,
			// server broadcasts received chat
			mmp_server_broadcast_chat_message,

			// sent if the server receives a bad packet. reason follows presumably.
			mmp_server_received_bad_packet,

			// a variable in the pre game settings has been changed
			mmp_server_variable_change,

			mmp_client_request_server_details,

			mmp_server_details,

			/*****************************************************
			this stays at the end at all times
			*****************************************************/
			mmp_counter,
		}
	}
}
