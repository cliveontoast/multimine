using System;
using System.Drawing;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	/** The GameControllermmm is a class that holds all the objects required to play Multi-mine.
	*	Built apon the GameController are it's two children, the GameControllerClient and
	*	the GameControllerServer. The both have all the same methods but have different guts
	*	within them. While the Client will draw it's information to the screen when the minefield
	*	gets updated. The Server sends its "screen" to all the clients, via its IO class. They still
	*	however are very similar but do slightly different things.
	*
	*/
	public class GameController
	{
		protected System.Timers.Timer gameTimer;

		public int gameType;	/**< What type of game is being played */

		public static int gameTypes_count = 3;	/**< How many game types there are */
		public static string[] gameTypes	/**< Array of strings for each game type */
								= {	"Death match"
									,"Tournament" 
									,"3BV"
									/*,"Capture the flag"
									*/};


		public static int minefieldSize_count = 4; /**< How many types of minefields there are */
		public static string[] minefieldSize	/**< Array of the string names for each minefield type */
												= {	"Beginner",
													"Intermediate",
													"Expert",
													"Super Duper"};
		public char[] serverTitle = new char[NetworkConstants.NAME_MAX];	/**< Title of the server. Joined for a client, created for a server. */

		public List<Player> players;	/**< The list of players. */

		public DigitalDisplay ddgt;	/**<	The digital Display Game Timer.
								*
		*************************
		*
		*	Both the client and sever require a Digital display timer, this is used to record
		*	the time since the beginning of the game.
		*
		*/

		public DigitalDisplay ddbc;	/**<	The digital display bomb counter. */

		public int server_hash; /**< The server hash for the server created or joined */

		public Minefield mf;	/**<	The minefield for the game
						*
		*****************
		*
		*	Both the client and server require a minefield class. This holds the information
		*	that is really the brains of the game. The most messages a GameController receives
		*	inevitably gets sent to the mf and the server.
		*
		*	Perhaps the client could wait on the answer of it's minefield class.. and if that's true
		*	then (and only then) send a message to the server. this minimises the number of messages
		*	passed between the two, and that's a good tihng.
		*
		*/
		public bool endGame;	/**<	Has the game ended yet?
						*
		*****************
		*
		*	If it has, things like no more clicks accepted, and timer stops, etc happen.
		*
		*/

		public int currentPlayer; /**< The current player, set to 0 for client, realPlayer for server
							*
		*********************
		*
		*	This is used by the minefield's flag method. the game controller server and client
		*	differ in the number that this is set to... for reason of how the Cell class has been
		*	created. It could have been created another way which would mean this may not be necessary
		*	but that isnt important right now.
		*
		*/
		public int realPlayer; /**< The number of the player
						*
		*****************
		*
		*	This is the same for both the client and server. the server should set its currentPlayer
		*	to the real player when it receives messages... Like the server changes the current/real player
		*	willy nilly depending on the messages it receives. For each message, it will set the player
		*	to some value.. and then the minefield will read this number if it's required
		*
		*/

		public int maxPlayers;	/**< The maximum number of players for this game. */

		public Network net;	/**< The network for this game controller. */ 

		/** Creates a new game Controller object.
		*
		*	This creates a Digital Display, a new minefield, populates it...
		*	this may change later on during the project as the controller gets messages from
		*	dialog boxes to create objects and crap.. you never know.
		*	it also sets the endGame to false.
		*	@param maxPlayers the maximum number of players.
		*/
		protected GameController()
		{
			gameTimer = new System.Timers.Timer(1000);
			gameTimer.Elapsed += new System.Timers.ElapsedEventHandler(gameTimer_Elapsed);
			
			ddgt = new DigitalDisplay(3, new Container<int>(0));
			ddbc = new DigitalDisplay(3, new Container<int>(0));

			gameType = 0;
			endGame = true;
			mf = null;
			maxPlayers = 0;
			players = null;
			net = null;
			server_hash = 0;

			currentPlayer = 1;
			mf = new Minefield(1, 1, this);
			players = new List<Player>();
		}

		void gameTimer_Elapsed(object sender, System.Timers.ElapsedEventArgs e)
		{
			oneSecondHasPassed();
		}

		public void networkEvent(LPARAM lParam, System.Net.Sockets.Socket sock, uint msg)
		{
			try
			{
				if (net != null)
				{
					//if (Network.WSAGETSELECTERROR(lParam) != 0)
					//{
					//    net.incomingError(Network.WSAGETSELECTERROR(lParam), Network.WSAGETSELECTEVENT(lParam), sock, msg);
					//}
					//else
					//{
					//    net.incomingEvent(Network.WSAGETSELECTEVENT(lParam), sock, msg);
					//}
				}
			}
			catch (MMPSocket.SocketException e)
			{
				net = null;
				processErrorMessage(e);
			}
		}

		public void initChatDialog()
		{
			throw new NotImplementedException();
			// TODO init chat dialog
			//populateComboBoxes(ahWndChat);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_PORT, EM_SETLIMITTEXT, (WPARAM)5, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_CHAT, EM_SETLIMITTEXT, (WPARAM)CHAT_MAX - 1, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_MAX_PLAYERS, EM_SETLIMITTEXT, (WPARAM)2, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_WIDTH, EM_SETLIMITTEXT, (WPARAM)3, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_HEIGHT, EM_SETLIMITTEXT, (WPARAM)3, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_MINES, EM_SETLIMITTEXT, (WPARAM)3, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_NAME, EM_SETLIMITTEXT, (WPARAM)NAME_MAX - 1, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_SCORE_END_GAME_INCORRECT_FLAG_PENALTY, EM_SETLIMITTEXT, (WPARAM)3, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_SCORE_FLAGGED_CELL, EM_SETLIMITTEXT, (WPARAM)3, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_SCORE_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY, EM_SETLIMITTEXT, (WPARAM)3, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_SCORE_REVEAL_MINE, EM_SETLIMITTEXT, (WPARAM)3, 0);
			//SendDlgItemMessage(ahWndChat, IDC_EDIT_SCORE_MULTIPLIER, EM_SETLIMITTEXT, (WPARAM)MULTIPLIER_TEXT_LENGTH, 0);


			//SendMessage(ahWndChat, WM_SETICON, ICON_SMALL,
			//    (LPARAM)LoadImage(GetModuleHandle(null), MAKEINTRESOURCE(IDI_MINESWEEPER), IMAGE_ICON, 16, 16, 0));
			//SendMessage(ahWndChat, WM_SETICON, ICON_BIG,
			//    (LPARAM)LoadIcon(GetModuleHandle(null), MAKEINTRESOURCE(IDI_MINESWEEPER)));

		}

		public void populateComboBoxes()
		{
			throw new NotImplementedException();
			// TODO populate combo boxes
			//int i;
			//for (i = 0; i < minefieldSize_count; i++)
			//{
			//    int j, k;
			//    j = SendDlgItemMessage(ahWndChat, IDC_COMBO_SIZE, CB_ADDSTRING, 0, (LPARAM)minefieldSize[i]);
			//    k = GetLastError();
			//}

			//for (i = 0; i < gameTypes_count; i++)
			//{
			//    SendDlgItemMessage(ahWndChat, IDC_COMBO_GAME_TYPE, CB_ADDSTRING, 0, (LPARAM)gameTypes[i]);
			//}
			//SendDlgItemMessage(ahWndChat, IDC_COMBO_SIZE, CB_SETCURSEL, 0, 0);
			//SendDlgItemMessage(ahWndChat, IDC_COMBO_GAME_TYPE, CB_SETCURSEL, 0, 0);
		}

		public void comboSizeChange(int selected)
		{
			throw new NotImplementedException();
			//int height, width, bombs;

			///** Gets the minefield size and number of mines for a specific game type.
			//*	@param gameSize the game type being requested for
			//*	@param height The height of the minefield
			//*	@param width The width of the minefield
			//*	@param bombs The number of mines
			//*/
			//getGameSizeInformation(selected, &height, &width, &bombs);
			//SetDlgItemInt(hWndChat, IDC_EDIT_HEIGHT, height, FALSE);
			//SetDlgItemInt(hWndChat, IDC_EDIT_WIDTH, width, FALSE);
			//SetDlgItemInt(hWndChat, IDC_EDIT_MINES, bombs, FALSE);

		}

		public void getGameSizeInformation(int gameSize, Container<int> height, Container<int> width, Container<int> bombs)
		{
			switch (gameSize)
			{
				case MiningConstants.BEGINNER:
					height.value = 9;
					width.value = 9;
					bombs.value = 10;
					break;
				case MiningConstants.INTERMEDIATE:
					height.value = 16;
					width.value = 16;
					bombs.value = 40;
					break;
				case MiningConstants.EXPERT:
					height.value = 16;
					width.value = 30;
					bombs.value = 99;
					break;
				case MiningConstants.HUGE:
					height.value = 30;
					width.value = 30;
					bombs.value = 200;
					break;
			}
		}


		/** Creates a new minefield according to the set of inputs. Erases all player scores
		*	for the new game.
		*	@param x The width of the new minefield
		*	@param y The height of the new minefield
		*	@param bombs The number of mines in the new minefield
		*	@param seed The seed for the new minefield
		*	@param gameType The game type of the game being created.
		*/
		public bool beginNewGame(int x, int y, int bombs, int seed, int _gameType)
		{
			if (x < 1 || y < 1)
				return false;

			mf.resize(x, y);
			if (mf.populate(seed, bombs) != MiningConstants.ARRAY_POPULATED)
			{
				return false;
			}
			for (int i = 0; i < maxPlayers; i++)
			{
				players[i].score.value = 0;
				players[i].flags = 0;
			}
			currentPlayer = 0;

			gameType = _gameType;

			switch (gameType)
			{
				case MiningConstants.DEATHMATCH:
					ddgt.pinteger.value = 0;
					ddbc.pinteger.value = 0;

					break;
			}
			return true;
		}

		public void oneSecondHasPassed()
		{
			ddgt.pinteger.value += 1;
		}

		/**	Sets the players, this wipes all the players and shouldnt run unless the game 
		*	controller was just started.
		*	@param mayPlayers the maximum number of players in this game controller
		*/
		public void setMaxPlayers(int _maxPlayers){
			maxPlayers = _maxPlayers;
			players.Clear();
			for (int i = 0; i < maxPlayers + 1; i++)
			{
				players.Add(new Player());
			}
			//players[0] = new Player();
			players[0].playerNo = 0;
		}

		/** Erases all used memory. Well that was the plan.
		*/
		~GameController()
		{
			//CARGameOff();
			//delete ddgt;
			//delete currentPlayer;
			//delete mf;
			//delete net;
			//net = NULL;
			//delete[] players;
		}

		/** This method get's called when from the input (either from the GUI, or the IOclass) has
		*	been received, and now needs to do stuff!
		*	The game controller at the server only deals with minefield events and changing
		*	game controller variables. The Client cares about a lot more, such as creating a GUI,
		*	smilies.
		*	@param cell The cell in the minefield that has been affected by a mouse event.
		*	@param mouse_action The action that has happened this can be
		*
		*/
		public virtual void mouseEventMinefield(int player, Container<Point> cell, GUI.Mouse_Action mouse_action, int button_state) { }
		
		/** Should this only be in the game controller client?
		*/
		public virtual void mouseEventSmilie(bool inSmilie, GUI.Mouse_Action mouse_action, int button_state) { }
		/** Should this only be in the game controller client?
		*/
		public virtual void redrawSmilie() { }
		/** Redraw for the client
		*/
		public virtual void redrawMinefieldCell(Container<Point> cell) { }
		/** Reveals all these cells in this list
		*	game client needs to draw them, game server does nothing.
		*	quite a pointless exercise, perhaps i should create two minefield types.
		*	or just have a bool set to server/client.. and the minefield does checks on that.
		*/
		public virtual void revealCells(List<Point> cells) { }
		/** Called to find out if a game controller is a client or server.
		*	@return true if it's client, false otherwise.
		*/
		public virtual bool isClient()
		{
			return false;
		}
		public virtual void variableChange(int variable, int value) { }

		public void addPlayer(Color colour, char[] name, int playerNo)
		{
			players[playerNo].colour = colour;
			players[playerNo].name = name;
			players[playerNo].playerNo = playerNo;
			players[playerNo].flags = 0;
			players[playerNo].score = new Container<int>(0);

			 //tell players about it.
		}

		public void PlayerHasLeft(int player)
		{
			if (!endGame)
			{
				mf.removePlayer(player);
			}
			players[player].playerNo = -1;
		}

		public void changePlayerName(int player, char[] name)
		{
			players[player].name = name;
		}

		public void changePlayerColour(int player, Color colour)
		{
			players[player].colour = colour;
		}

		/** Defines how a game controller processes error messages
		*/
		public virtual void processErrorMessage(Exception e) { }

		/** Sets the balls in motion to create a new game.
		*/
		public void GameOn()
		{
			endGame = false;
			gameTimer.Start();
		}
		/** Taken from Wayne's World :) Sets the balls in motien for the ending of a game.
		*/

		public void CARGameOff()
		{
			endGame = true;
			gameTimer.Stop();
		}

		public int getGameType()
		{
			//return SendDlgItemMessage(hWndChat, IDC_COMBO_GAME_TYPE, CB_GETCURSEL, 0, 0);
			throw new NotImplementedException();
		}

		public void nameRandomizer(char[] name)
		{
			string s = "Player " + System.Environment.TickCount;
			for (int i = 0; i < s.Length && i < name.Length; i++)
			{
				name[i] = s[i];
			}
			for (int i = s.Length; i < name.Length; i++)
			{
				name[s.Length] = '\0';
			}	
		}

		public Color colourRandomizer()
		{
			Guid g = Guid.NewGuid();
			return Color.FromArgb(g.ToByteArray()[10], g.ToByteArray()[10], g.ToByteArray()[11]);
		}

		public void incommingChatMessage(int player, int length, char[] text)
		{
			//char* full_text = new char[NAME_MAX + length + 2];

			//strcpy(full_text, "\r\n");
			//if (player != 0)
			//    strcat(full_text, players[player].name);
			//else
			//{
			//    strcat(full_text, "System");
			//}

			//strcat(full_text, ": ");
			//strcat(full_text, text);

			////AppendText(SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT_HISTORY, EM_GETHANDLE, 0,0), 
			//int textLen = 0;
			//textLen = SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT_HISTORY, WM_GETTEXTLENGTH, 0, 0);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT_HISTORY, EM_SETSEL, textLen, textLen);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT_HISTORY, EM_REPLACESEL, FALSE, (LPARAM)full_text);
			//SendDlgItemMessage(hWndChat, IDC_EDIT_CHAT_HISTORY, EM_SCROLL, SB_LINEDOWN, 0);
			//delete[] full_text;

		}
	}
}
