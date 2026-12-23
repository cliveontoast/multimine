// Test stub: only what the rule files need. The rule files themselves are unmodified.
#ifndef _HAVE_MULTIMINE_H
#define _HAVE_MULTIMINE_H 1
#define DEATHMATCH 0
#define TOURNAMENT 1
#define THREE_BEE_VEE 2
#define BEGINNER 0
#define INTERMEDIATE 1
#define EXPERT 2
#define MULTIPLIER_TEXT_LENGTH 3
#define CHAT_MAX 100
#define NAME_MAX 32
#define MAX_RETRY_LIMIT_ERROR 1
#define ARRAY_POPULATED 0
#include <math.h>
#include <random>
#include <winsock2.h>
#include <windows.h>
#include <gdiplus.h>
using namespace Gdiplus;
#undef HUGE
#define HUGE 3
#include <iostream>
#include <string>
#include <vector>
#include <deque>
using namespace std;
#undef MAX
#undef MIN
#define MAX(x,y) ( (x) > (y) ? (x) : (y) )
#define MIN(x,y) ( (x) < (y) ? (x) : (y) )
class Minefield; class GameController; class GameControllerClient; class GameControllerServer;
class ListeningSocket; class SLList; class Network; class DigitalDisplayGUI;
class GUI { public: enum Mouse_Action { ma_mouse_move, ma_left_down, ma_left_up, ma_middle_down, ma_middle_up, ma_right_down, ma_right_up };
  DigitalDisplayGUI* bgui; void redrawDigitalDisplayGUI(DigitalDisplayGUI*){} };
#include "Score.h"
#include "SLList.h"
#include "DBlock.h"
#include "Cell.h"
struct MMPSocket { Network* n; };
struct Player { int playerNo, score, flags; DigitalDisplayGUI* ddgui; Player():playerNo(0),score(0),flags(0),ddgui(0){} };
struct DigitalDisplay { int v; DigitalDisplay():v(0){} void setInt(int i){v=i;} void plusplus(){v++;} void minusminus(){v--;} };
#include "Minefield.h"
class GameController { public:
  Player* players; int maxPlayers, gameType; bool endGame; Minefield* mf; DigitalDisplay *ddgt,*ddbc; Network* net; GUI* gui;
  virtual bool isClient(){return false;} void redrawMinefieldCell(Point*){} void revealCells(SLList*){}
  void getGameSizeInformation(int,int*,int*,int*); bool beginNewGame(int,int,int,int,int); void PlayerHasLeft(int); };
#include "Network.h"
class GameControllerServer : public GameController { public:
  void mouseEventMinefield(int,Point*,GUI::Mouse_Action,int); void CARGameOff(){endGame=true;} };
class GameControllerClient : public GameController { public: bool isClient(){return true;}
  void mouseEventMinefield(int,Point*,GUI::Mouse_Action,int); void updatePlayerScore(Score::scoreSheet); };
#endif
