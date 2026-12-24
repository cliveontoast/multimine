#ifndef _HAVE_MULTIMINE_H
#define _HAVE_MULTIMINE_H 1

#define NETWORK_ERROR			29971
#define SERVER_MMPSOCKET_EVENT	29972
#define CLIENT_MMPSOCKET_EVENT	29973
#define SERVER_LISTENING_SOCKET_EVENT	29974
#define SERVER_TEMPSOCK_EVENT	29975
#define SERVER_ACCEPTED_CLIENT_CONNECTION 29976
#define ID_GAME_START_TIMER 29977
#define CREATE_GAME_BEGINNING_DIALOG 29978
#define ID_GAME_SECONDS_SINCE_START 29979
#define LUIGI_MMPSOCKET_EVENT 29980
#define CLIENT_REFUSED_BY_SERVER 29981
#define CLIENT_BOARD_TOO_LARGE 29982

#define DEATHMATCH 0
#define CAPTURE_THE_FLAG 99
#define TOURNAMENT 1
#define THREE_BEE_VEE 2

// who knows where the mines are
#define ZERO_TRUST 0	// only the server
#define FULL_TRUST 1	// every player's game, so that your own clicks show at once

#define BEGINNER 0 
#define INTERMEDIATE 1
#define EXPERT 2
#define HUGE 3

#define DEFAULT_END_GAME_INCORRECT_FLAG_PENALTY 40
#define DEFAULT_FLAGGED_CELL 0
#define DEFAULT_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY 30
#define DEFAULT_REVEAL_MINE 20
#define DEFAULT_MULTIPLIER 1
#define FREE_MINES 5	// mines a player can open for nothing before their first safe cell
#define MULTIPLIER_TEXT_LENGTH 3

#define CHAT_MAX 100
#define CELLS_PER_MESSAGE 32
#define NAME_MAX 32

#define CLIENT_TIMEOUT 5000
#define ONE_SECOND_IN_MILLISECONDS 1000

#define MAX_RETRY_LIMIT_ERROR 1
#define ARRAY_POPULATED 0
#define NO_SECRET_RANDOM_NUMBERS 2

// hopefully this version number doesnt go over.. 5 characters wide.
// the about box proc has this limit on the text

// 28 was the C# port
#define MULTI_MINE_VERSION 29
#define MULTI_MINE_VERSION_MINIMUM_COMPATIBILITY 29

// The first message a server sends has no room for its version, and older games would not
// understand a bigger message. So the version is part of the server's hash:
// 'M', the version, then 16 bits that differ each time a server starts.
#define SERVER_HASH(version, number)	( ('M' << 24) | ((version) << 16) | ((number) & 0xFFFF) )
#define SERVER_HASH_VERSION(hash)		( (((hash) >> 24) & 0xFF) == 'M' ? ((hash) >> 16) & 0xFF : 0 )

#define DEFAULT_PORT 14988
// must be before windows.h
#include <winsock2.h>
#include <windows.h>

#include "resource.h"

#include <stdarg.h>

#include <gdiplus.h>
#pragma comment(lib, "gdiplus") 

using namespace Gdiplus;



#define WIN32_LEAN_AND_MEAN
#include <iostream>

//using namespace std;

	//defined in GUI.h but needed in includes before it

#include <string>
using namespace std;
#include <sstream>
#include <vector>

#include "Exception.h"

class BlockGUI;
class Minefield;

class GameController;


class Player;
class Digits;
class CellGUI;
//

class DigitalDisplayGUI;
class DigitalDisplay;
class GameControllerClient;
class GameControllerServer;
class DBlock;
class DBlockGUI;
class Smilie;
class SmilieGUI;
class Cell;

class MinefieldGUI;
class SLList;
class Topbar;

class Network;
class MMPSocket;
class ListeningSocket;

#define MAX(x,y) ( (x) > (y) ? (x) : (y) )
#define MIN(x,y) ( (x) < (y) ? (x) : (y) )

#include "Score.h"

#include "SLList.h"
#include "Player.h"
#include "GUI.h"


#include "CellGUI.h"

#include "BlockGUI.h"

#include "Digits.h"
#include "DigitalDisplay.h"
#include "DigitalDisplayGUI.h"

#include "DBlock.h"
#include "DBlockGUI.h"


#include "Smilie.h"
#include "SmilieGUI.h"

#include "Topbar.h"

#include "Cell.h"

// must be before Networks section.
#include <Ws2tcpip.h>

#include "Network.h"
#include "MMPSocket.h"
#include "ListeningSocket.h"

#include "GameController.h"
#include "GameControllerClient.h"
#include "GameControllerServer.h"

#include "Minefield.h"
#include "MinefieldGUI.h"






#endif /* _HAVE_MULTIMINE_H */