#ifndef _HAVE_MULTIMINE_H
#define _HAVE_MULTIMINE_H 1

#define NETWORK_ERROR			20001
#define SERVER_MMPSOCKET_EVENT	20002
#define CLIENT_MMPSOCKET_EVENT	20003
#define SERVER_LISTENING_SOCKET_EVENT	20004
#define SERVER_TEMPSOCK_EVENT	20005

// must be before windows.h
#include <winsock2.h>
#include <windows.h>

#include "resource.h"

#include <stdarg.h>

#include <gdiplus.h>
#pragma comment(lib, "gdiplus") 

using namespace Gdiplus;



#define WIN32_LEAN_AND_MEAN
#include <iostream.h>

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

#include "GameController.h"
#include "GameControllerClient.h"
#include "GameControllerServer.h"

#include "Minefield.h"
#include "MinefieldGUI.h"

// must be before Networks section.
#include <Ws2tcpip.h>
#include "Network.h"
#include "MMPSocket.h"
#include "ListeningSocket.h"



#endif /* _HAVE_MULTIMINE_H */