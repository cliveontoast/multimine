#ifndef _HAVE_MULTIMINE_H
#define _HAVE_MULTIMINE_H 1



#include <windows.h>
#include "resource.h"

#include <gdiplus.h>
#pragma comment(lib, "gdiplus") 
using namespace Gdiplus;


#define WIN32_LEAN_AND_MEAN
#include <iostream.h>



	//defined in GUI.h but needed in includes before it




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
//class GameControllerServer;
class DBlock;
class DBlockGUI;
class Smilie;
class SmilieGUI;
class Cell;

class MinefieldGUI;
class SLList;
class Topbar;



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
//#include "GameControllerServer.h"
#include "Minefield.h"
#include "MinefieldGUI.h"



#endif /* _HAVE_MULTIMINE_H */