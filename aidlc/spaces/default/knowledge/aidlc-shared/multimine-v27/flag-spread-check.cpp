// Plays test games through the ORIGINAL version 27 rule code.
// build.bat copies Cell, Score, Minefield, SLList, DBlock and Network.h from src unchanged,
// and cuts the server and client click handlers out of the controllers (the .inc files).
// Boards are drawn as text: * is a mine. L = left release, M = chord, F = right press.
#include "multimine.h"
#include <set>
#include <random>
#include "gc.inc"
#include "gcs.inc"
#include "gcc.inc"
struct Click{int who;GUI::Mouse_Action a;Point p;};
struct Down{int kind;Click c;Score::scoreSheet s;};
static deque<Click> up; static vector<deque<Down>> down; static int sendingClient;
Network::Network(GameController* g,bool c,char*,int){gc=g;isClient=c;}
Network::~Network(){}
void Network::sendMessage(MMP h,void*d){auto m=(mmpMSG_client_minefield_click*)d;Click c={sendingClient,m->ma,m->p};up.push_back(c);}
void Network::broadcastMessage(MMP h,void*d){Down x;memset(&x.s,0,sizeof x.s);
 if(h==mmp_server_broadcast_minefield_click){auto m=(mmpMSG_server_broadcast_minefield_click*)d;x.kind=0;x.c.a=m->click.ma;x.c.p=m->click.p;x.s=m->score;}
 else{x.kind=1;x.s=((mmpMSG_server_broadcast_player_change_score*)d)->score;}
 for(int i=0;i<(int)down.size();i++) if(myConnections[i]->n) down[i].push_back(x);}
void base(GameController*g,int n){g->maxPlayers=n;g->players=new Player[n+1+1]+1;g->gameType=0;g->endGame=false;g->ddgt=new DigitalDisplay;g->ddbc=new DigitalDisplay;g->gui=new GUI;g->mf=new Minefield(1,1,g);}
struct W{GameControllerServer s;vector<GameControllerClient*> c;int w,h;
 W(int n,int conn,vector<string> b,int type){up.clear();down.assign(conn,deque<Down>());base(&s,n);s.net=new Network(&s,false,0,0);
  s.net->myConnections=new MMPSocket*[n];for(int i=0;i<n;i++){s.net->myConnections[i]=new MMPSocket;s.net->myConnections[i]->n=i<conn?s.net:0;}
  for(int i=1;i<=conn;i++)s.players[i].playerNo=i;
  for(int i=0;i<conn;i++){auto g=new GameControllerClient;base(g,n);g->net=new Network(g,true,0,0);g->players[0].playerNo=i+1;c.push_back(g);}
  h=(int)b.size();w=(int)b[0].size();all(b,type);}
 void set(GameController*g,vector<string>&b,int t){g->gameType=t;g->mf->resize(w,h);for(int y=0;y<h;y++)for(int x=0;x<w;x++)if(b[y][x]=='*'){g->mf->cells(x,y)->isBomb=true;for(int i=-1;i<2;i++)for(int j=-1;j<2;j++)g->mf->cells(x+i,y+j)->neighbourBombs++;}}
 void all(vector<string>&b,int t){set(&s,b,t);for(auto g:c)set(g,b,t);}
 void local(int who,GUI::Mouse_Action a,int x,int y){sendingClient=who;Point p(x,y);c[who-1]->mouseEventMinefield(0,&p,a,0);}
 void serve(){while(up.size()){Click k=up.front();up.pop_front();s.mouseEventMinefield(k.who,&k.p,k.a,0);}}
 void deliver(int who){auto&q=down[who-1];while(q.size()){Down d=q.front();q.pop_front();if(d.kind==0)c[who-1]->mouseEventMinefield(d.s.current_player,&d.c.p,d.c.a,0);c[who-1]->updatePlayerScore(d.s);}}
 void go(int who,GUI::Mouse_Action a,int x,int y){local(who,a,x,y);serve();for(int i=1;i<=(int)c.size();i++)deliver(i);}
 int sc(int p){return s.players[p].score;}
 const char* st(GameController*g,int x,int y){static const char*n[]={"untouched","pressed","flagged","revealed"};return n[g->mf->cells(x,y)->cState];}
};
#define L GUI::ma_left_up
#define M GUI::ma_middle_up
#define F GUI::ma_right_down
void vals(int fl,int mine,int prev,int end,double m){Score::FlaggedCell=fl;Score::RevealedBombCell=mine;Score::PreviousPlayerIncorrectlyFlaggedCellDeduction=prev;Score::EndGameIncorrectlyFlaggedCell=end;Score::PointsForNeighboursMultiplier=m;Score::ThreeBeeVee=(int)m;}

void GameControllerServer::CARGameOff(){endGame=true;}
string row(W&w,GameController*g){string r;for(int y=0;y<w.h;y++){for(int x=0;x<w.w;x++)r+=w.st(g,x,y)[0];r+=' ';}return r;}
void show(const char*t,W&w){cout<<t<<"\n   server "<<row(w,&w.s)<<" player 1 "<<row(w,w.c[0])<<" player 2 "<<row(w,w.c[1])<<" scores "<<w.sc(1)<<"/"<<w.sc(2)<<"\n";}
int main(){vals(5,20,30,40,1);vector<string> b={"......*.","......*.","......*."};
 for(int m=0;m<3;m++){cout<<"MODE "<<m<<"  (player 2 flags empty (2,1) and number (5,1))\n";
  W a(4,2,b,m);a.go(2,F,2,1);a.go(2,F,5,1);show(" flags placed",a);a.go(1,L,0,1);show(" player 1 opens empty (0,1)",a);a.go(1,L,2,1);show(" player 1 clicks the empty flagged cell",a);a.go(1,L,5,1);show(" player 1 clicks the flagged number",a);
  W c(4,2,b,m);c.go(2,F,2,1);c.go(2,F,5,1);c.go(1,L,2,1);show(" fresh board: player 1 clicks the empty flagged cell first",c);
  W d(4,2,b,m);d.go(2,F,2,0);d.go(2,F,2,1);d.go(2,F,2,2);d.go(1,L,0,1);show(" a column of flags",d);
  W e(4,2,b,m);e.local(2,F,2,1);e.serve();e.local(1,L,0,1);e.serve();e.deliver(1);e.deliver(2);show(" player 1 opens before seeing the flag, server gets the flag first",e);}
 cout.flush();_exit(0);}
