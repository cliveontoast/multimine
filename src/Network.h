#ifndef _HAVE_NETWORK_H
#define _HAVE_NETWORK_H 1

class Network {
public: 

	enum MMP;

	typedef struct mmpMSG {
		MMP mmpHead;
		int length;
		int bytesTransfered;
		char* data; // data is message head + actual data
	}mmpMSG;

	typedef struct mmpMSG_client_request_data {
		COLORREF colour;
		char name[NAME_MAX];
	};

	MMPSocket* myConnections;
	MMPSocket* newConnections;
	bool isClient;
	int client_count;
	ListeningSocket* listener;
		
	GameController* gc;

	Network(GameController* gc, bool client, char* ip, char* port);

	~Network();

	addMMPSocket(SOCKET s, sockaddr_in sockAddr, int adLen);

	closeSocket(int player);

	processPendingMessage(mmpMSG, int player);

	// if its zero, send to all connections
	queueMessage(MMP* head, char* data, short who);

	incomingEvent(short event, SOCKET s, UINT msg);
	
	incomingError(short error, short event, SOCKET wParam, UINT NETWORK_MSG);

	MMPSocket* checkSocket(SOCKET s, UINT NETWORK_MSG);

	static int messageSizes(MMP head);

	enum MMP {
		// multimine protocol _ server/client sends message _ message type
		
		// denys the client into the game
		mmp_server_deny_new_client,
		// server requests client information to add player
		mmp_server_request_client_data,
		
		// client sends player information
		mmp_client_reply_client_data,
		// server response: 
		// accepts the new client to the game.
		mmp_server_accept_new_client,
		// server broadcasts a new player to the game
		mmp_server_broadcast_new_client,


		// client changes their settings
		mmp_client_change_player_properties,
		// server accepts changes.
		mmp_server_deny_change_player_properties,
		// server denies changes.
		mmp_server_accept_change_player_properties,
		// server broadcasts the changes to the player
		mmp_server_broadcast_change_play_properties,


		// client left clicks on the board
		mmp_client_left_click,
		// server broadcasts client left click on the board
		mmp_server_broadcast_client_left_click,


		// client right clicks on the board
		mmp_client_right_click,
		// server boardcasts client right click on the board
		mmp_server_broadcast_client_right_click,


		// client reveals surrounding squares
		mmp_client_reveal_click,
		// server broadcasts the reveal surrounding squares
		mmp_server_broadcast_client_reveal_click,

		
		// client owner starts the game.
		mmp_client_start_game,
		// server broadcasts the game has started
		mmp_server_broadcast_start_game,


		// server ends game
		mmp_server_end_game,

		
		// client owner asks to end prematurely
		mmp_client_end_game_early,
		
		
		// client leaves the game
		mmp_client_leave_server,
		// server broadcasts tha player has left
		mmp_server_client_leaving,

		// server broadcasts the random seed to create minefield
		mmp_server_broadcasts_minefield_seed,
		// client returns the hash of the minefield it created
		mmp_client_returns_minefield_hash,
		// server accepts the hash
		mmp_server_accepts_returned_minefield_hash,
		// server rejects the hash
		mmp_server_rejects_returned_minefield_hash,
		// server resends the hash
		mmp_server_resend_minefield_seed,
		// client verifys the hash
		mmp_client_verify_minefield_seed,
		

		// client send chat to server
		mmp_client_send_chat_text,
		// server broadcasts received chat
		mmp_server_broadcasts_chat_text,

		// sent if the server receives a bad packet. reason follows presumably.
		mmp_server_received_bad_packet,


		/*****************************************************
		this stays at the end at all times
		*****************************************************/
		mmp_counter,
	};
		

};

#endif /* _HAVE_NETWORK_H */