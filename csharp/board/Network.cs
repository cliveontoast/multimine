using System;
using System.Drawing;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;

namespace board
{
	unsafe public class Network
	{
		unsafe public class mmpMSG {
			public MMP mmpHead;
			public int length;
			public uint bytesTransfered;
			public char* data; // data is message head + actual data
		}

//	WSAEVENT* myEvents

		public MMPSocket** myConnections;
		public MMPSocket** newConnections;
		
		public List<MMPSocket*> shuffle;

		public bool isClient;
		public int client_count;
		
		public ListeningSocket* listener;
		
		public GameController* gc;
		public GameControllerClient* gcc;
		public GameControllerServer* gcs;

		public Network(GameController* gc, bool client, char* ip, int port){}

		~Network(){}

	//	reRegisterSockets();

		public void addMMPSocket(Socket s, sockaddr_in sockAddr, int adLen){}

		public void closeSocket(int player){}

		public void processPendingMessage(mmpMSG msg, int player){}

		// if its zero, send to all connections
		public void queueMessage(MMP* head, char* data, short who){}

		public void incomingEvent(short _event, Socket s, uint msg){}
		
		public void incomingError(short error, short _event, Socket wParam, uint NETWORK_MSG){}

		public MMPSocket* checkSocket(Socket s, uint NETWORK_MSG){}

		public void broadcastMessageBarSelfClient(MMP head, void* data){}

		public void broadcastMessage(MMP head, void* data){}

		public void sendMessage(int player, MMP head, void* data){}

		public void sendMessage(MMP head, void* data){}

		public void sendMessage(MMPSocket* mmps, MMP head, void* data){}
		
		public void denyClient(Socket s, sockaddr_in sockAddr, int adLen){}

		public static int messageSizes(MMP head){}

		public void SendAndRemove(MMPSocket* mmps, void* data){}

		public enum denyReason {
			dr_server_full,
			dr_version_mismatch,
			dr_invalid_hash,
			dr_game_in_progress,
		};

		public struct mmpMSG_server_request_client_data {
			int server_hash;
			int maxPlayers;
		};

		public  struct mmpMSG_server_deny_new_client {
			denyReason deny_reason;
			int extra_information;
		}

		public  struct mmpMSG_server_variable_change {
			int variable;
			int value;
		}

		public  struct mmpMSG_client_change_colour {
			COLORREF colour;
		}

		public struct mmpMSG_server_broadcast_client_colour {
			int player;
			COLORREF colour;
		};

		public  struct mmpMSG_server_broadcast_client_leaving {
			int player;
		}
		
		public  struct mmpMSG_server_broadcast_begin_game {
			int seed;
			int height;
			int width;
			int mines;
			int game_type;
		}

		public  struct mmpMSG_client_returns_minefield_hash {
			int hash;
		}

		public  struct mmpMSG_server_hash_reply {
			bool accepted;
		}

		public  struct mmpMSG_client_minefield_click {
			GUI.Mouse_Action ma;
			Point p;
		}

		public  struct mmpMSG_server_broadcast_minefield_click {
			mmpMSG_client_minefield_click click;
			Score.scoreSheet score;
		}

		public  struct mmpMSG_server_broadcast_player_change_score {
			Score.scoreSheet score;
		}

		public struct mmpMSG_server_details {
			fixed char serverTitle[Constants.NAME_MAX];
			fixed char cellMultiplier[Constants.MULTIPLIER_TEXT_LENGTH];
			int port;
			int combo_size;
			int combo_game_type;
			int height;
			int width;
			int mines;
			bool endGame;
			int incorrectFlagPenalty;
			int flaggedCell;
			int previousPlayerFlagPenalty;
			int revealMine;
		}
			public struct mmpMSG_client_reply_client_data {
			COLORREF colour;
			fixed char name[Constants.NAME_MAX];
			int server_hash;
			int version;
		};

		public  struct mmpMSG_client_details {
			COLORREF colour;
			fixed char name[Constants.NAME_MAX];
			short playerNo;
		};

		public  struct mmpMSG_client_change_name {
			fixed char name[Constants.NAME_MAX];
		};

		public  struct mmpMSG_server_broadcast_client_name {
			int player;
			fixed char name[Constants.NAME_MAX];
		};

		public  struct mmpMSG_chat_message {
			int length_of_text;
			int player;
			fixed char text[Constants.CHAT_MAX];
		};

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
