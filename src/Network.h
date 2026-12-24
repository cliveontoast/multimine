#ifndef _HAVE_NETWORK_H
#define _HAVE_NETWORK_H 1

class Network {
public: 

	enum MMP;

	class mmpMSG {
	public:
		MMP mmpHead;
		int length;
		UINT bytesTransfered;
		char* data; // data is message head + actual data
	};

//	WSAEVENT* myEvents

	MMPSocket** myConnections;
	MMPSocket** newConnections;
	
	vector<MMPSocket*> shuffle;

	bool isClient;
	
	ListeningSocket* listener;
	
	GameController* gc;
	GameControllerClient* gcc;
	GameControllerServer* gcs;

	Network(GameController* gc, bool client, char* ip, int port);

	~Network();

//	reRegisterSockets();

	void addMMPSocket(SOCKET s, sockaddr_in sockAddr, int adLen);

	void closeSocket(int player);

	/** The server drops one connection after an error on it, and keeps the others
	*/
	void dropConnection(SOCKET s, UINT NETWORK_MSG);

	void processPendingMessage(mmpMSG, int player);

	// if its zero, send to all connections
	void queueMessage(MMP* head, char* data, short who);

	void incomingEvent(short event, SOCKET s, UINT msg);
	
	void incomingError(short error, short event, SOCKET wParam, UINT NETWORK_MSG);

	MMPSocket* checkSocket(SOCKET s, UINT NETWORK_MSG);

	void broadcastMessageBarSelfClient(MMP head, void* data);

	void broadcastMessage(MMP head, void* data);

	void sendMessage(int player, MMP head, void* data);

	void sendMessage(MMP head, void* data);

	void sendMessage(MMPSocket* mmps, MMP head, void* data);
	
	void denyClient(SOCKET s, sockaddr_in sockAddr, int adLen);

	static int messageSizes(MMP head);

	void SendAndRemove(MMPSocket* mmps, void* data);

	enum denyReason {
		dr_server_full,
		dr_version_mismatch,
		dr_invalid_hash,
		dr_game_in_progress,
	};

	typedef struct mmpMSG_server_request_client_data {
		int server_hash;
		int maxPlayers;
	};

	typedef struct mmpMSG_server_details {
		char serverTitle[NAME_MAX];
		char cellMultiplier[MULTIPLIER_TEXT_LENGTH+1];
		int port;
		int combo_size;
		int combo_game_type;
		int combo_trust;
		int height;
		int width;
		int mines;
		bool endGame;
		int incorrectFlagPenalty;
		int flaggedCell;
		int previousPlayerFlagPenalty;
		int revealMine;
	};

	typedef struct mmpMSG_client_reply_client_data {
		COLORREF colour;
		char name[NAME_MAX];
		int server_hash;
		int version;
	};

	typedef struct mmpMSG_server_deny_new_client {
		denyReason deny_reason;
		int extra_information;
	};

	typedef struct mmpMSG_client_details {
		COLORREF colour;
		char name[NAME_MAX];
		short playerNo;
	};

	typedef struct mmpMSG_server_variable_change {
		int variable;
		int value;
		char text[MULTIPLIER_TEXT_LENGTH+1];	// the multiplier is text, because it can be 1.5
	};

	typedef struct mmpMSG_client_change_name {
		char name[NAME_MAX];
	};

	typedef struct mmpMSG_client_change_colour {
		COLORREF colour;
	};

	typedef struct mmpMSG_server_broadcast_client_name {
		int player;
		char name[NAME_MAX];
	};

	typedef struct mmpMSG_server_broadcast_client_colour {
		int player;
		COLORREF colour;
	};

	typedef struct mmpMSG_server_broadcast_client_leaving {
		int player;
	};
	
	typedef struct mmpMSG_server_broadcast_begin_game {
		int seed;
		int height;
		int width;
		int mines;
		int game_type;
		int trust;
	};

	typedef struct mmpMSG_client_returns_minefield_hash {
		int hash;
		bool canPlay;	// false if the board does not fit on the player's screen
	};

	typedef struct mmpMSG_server_hash_reply {
		bool accepted;
	};

	typedef struct mmpMSG_client_minefield_click {
		GUI::Mouse_Action ma;
		Point p;
		int serial;	// counts up, so that the player knows which click has been answered
	};

	typedef struct mmpMSG_server_broadcast_minefield_click {
		int player;
		int serial;	// the same number as in the click
	};

	// one cell that a click has changed
	struct cellUpdate {
		short x;
		short y;
		char state;	// Cell::STATE
		char player;
		char neighbourBombs;	// only filled in for a revealed cell
		bool isBomb;	// only filled in for a revealed cell
	};

	typedef struct mmpMSG_server_broadcast_cells {
		int count;
		cellUpdate cells[CELLS_PER_MESSAGE];
	};

	typedef struct mmpMSG_server_broadcast_player_change_score {
		int player;
		int score;	// the player's new total
	};

	typedef struct mmpMSG_chat_message {
		int length_of_text;
		int player;
		char text[CHAT_MAX];
	};

	typedef struct mmpMSG_server_broadcast_winner {
		int player;
		int winners;	// more than 1 if players share the highest score. each of them gets a message
	};

	enum MMP {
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
		// server has dealt with a click. the cells it changed have been sent already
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

		// the cells that a click has changed, in as many messages as it takes
		mmp_server_broadcast_cells,

		// sent once the final scores are
		mmp_server_broadcast_winner,

		/*****************************************************
		this stays at the end at all times
		*****************************************************/
		mmp_counter,
	};
		

};

#endif /* _HAVE_NETWORK_H */