#include "multimine.h"
#include <random>
#include <fstream>
#include "gc.inc"
#include "gcs.inc"
#include "gcc.inc"
#include <sstream>
#include <deque>

// Plays random games through the ORIGINAL v27 rule code and writes one JSON object per line.
// Usage: rules.exe <first game> <number of games> <output file>
struct Up{int who,a,x,y;}; struct Down{int kind,a,x,y;Score::scoreSheet s;};   // kind 0 click, 1 score, 2 end, 3 left
static deque<Up> up; static vector<deque<Down>> down; static int sender; static ostringstream sent; static bool firstSent;
Network::Network(GameController* g,bool c,char*,int){gc=g;isClient=c;}
Network::~Network(){}
void Network::sendMessage(MMP h,void*d){auto m=(mmpMSG_client_minefield_click*)d;Up u={sender,(int)m->ma,m->p.X,m->p.Y};up.push_back(u);}
static void note(string s){if(!firstSent)sent<<",";firstSent=false;sent<<s;}
static void toAll(Network*n,Down x){for(int i=0;i<(int)down.size();i++)if(n->myConnections[i]->n)down[i].push_back(x);}
void Network::broadcastMessage(MMP h,void*d){Down x;memset(&x,0,sizeof x);ostringstream o;
 if(h==mmp_server_broadcast_minefield_click){auto m=(mmpMSG_server_broadcast_minefield_click*)d;x.kind=0;x.a=m->click.ma;x.x=m->click.p.X;x.y=m->click.p.Y;x.s=m->score;o<<"[\"click\","<<x.a<<","<<x.x<<","<<x.y<<","<<x.s.current_player<<","<<x.s.cp_score<<","<<x.s.previous_player<<","<<x.s.pp_score<<"]";}
 else if(h==mmp_server_broadcast_end_game){x.kind=2;o<<"[\"end\"]";}
 else{x.kind=1;x.s=((mmpMSG_server_broadcast_player_change_score*)d)->score;o<<"[\"score\","<<x.s.current_player<<","<<x.s.cp_score<<"]";}
 note(o.str());toAll(this,x);}
void GameControllerServer::CARGameOff(){endGame=true;net->broadcastMessage(Network::mmp_server_broadcast_end_game,NULL);}
void base(GameController*g,int n){g->maxPlayers=n;g->players=new Player[n+2]+1;g->gameType=0;g->endGame=true;g->ddgt=new DigitalDisplay;g->ddbc=new DigitalDisplay;g->gui=new GUI;g->mf=new Minefield(1,1,g);}
string cells(GameController*g){string s;static const char*L="cpfo";for(int y=0;y<g->mf->getSizeY();y++)for(int x=0;x<g->mf->getSizeX();x++)s+=L[g->mf->cells(x,y)->cState];return s;}
string owners(GameController*g){ostringstream o;o<<"[";for(int y=0;y<g->mf->getSizeY();y++)for(int x=0;x<g->mf->getSizeX();x++){if(x+y)o<<",";o<<(int)g->mf->cells(x,y)->player;}o<<"]";return o.str();}
string totals(GameController*g){ostringstream o;o<<"[";for(int i=0;i<=g->maxPlayers;i++){if(i)o<<",";o<<g->players[i].score;}o<<"]";return o.str();}
int main(int argc,char**argv){SetErrorMode(SEM_FAILCRITICALERRORS|SEM_NOGPFAULTERRORBOX);
 int w=atoi(argv[1]),h=atoi(argv[2]),mines=atoi(argv[3]),mode=atoi(argv[4]);
 Score::FlaggedCell=0;Score::RevealedBombCell=20;Score::PreviousPlayerIncorrectlyFlaggedCellDeduction=30;Score::EndGameIncorrectlyFlaggedCell=40;Score::PointsForNeighboursMultiplier=1;Score::ThreeBeeVee=1;
 GameControllerServer s;base(&s,1);s.net=new Network(&s,false,0,0);s.net->myConnections=new MMPSocket*[1];s.net->myConnections[0]=new MMPSocket;s.net->myConnections[0]->n=s.net;down.assign(1,deque<Down>());
 if(!s.beginNewGame(w,h,mines,1,mode)){cout<<"no board";_exit(2);}s.endGame=false;
 Point p(0,0);for(int y=0;y<h&&s.mf->cells(p.X,p.Y)->neighbourBombs;y++)p.Y=y;
 s.mouseEventMinefield(1,&p,GUI::ma_left_up,0);int open=0;for(int y=0;y<h;y++)for(int x=0;x<w;x++)open+=s.mf->cells(x,y)->cState==Cell::revealed;
 cout<<open;cout.flush();_exit(0);}
