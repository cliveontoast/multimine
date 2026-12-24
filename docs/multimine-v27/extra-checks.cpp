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
int main(){ vals(0,20,30,40,1);
 {vector<string> b={"...*","....","*..."};
  W a(4,1,b,2);a.go(1,L,0,0);int p=a.sc(1);a.go(1,L,3,2);cout<<"3BV two openings, top-left first: "<<p<<" then total "<<a.sc(1)<<"\n";
  W c(4,1,b,2);c.go(1,L,3,2);p=c.sc(1);c.go(1,L,0,0);cout<<"3BV same board, bottom-right first: "<<p<<" then total "<<c.sc(1)<<"\n";}
 {vector<string> b={"*...","....","...*"};
  W w(4,2,b,0);w.local(2,GUI::ma_left_down,1,1);w.go(1,F,1,1);cout<<"FLAG while other player holds left on the cell: server "<<w.st(&w.s,1,1)<<", holder's screen "<<w.st(w.c[1],1,1)<<"\n";
  w.go(2,L,1,1);cout<<"  holder releases: server "<<w.st(&w.s,1,1)<<" scores "<<w.sc(1)<<"/"<<w.sc(2)<<"\n";
  W v(4,2,b,0);v.go(1,F,0,0);v.go(2,F,0,0);cout<<"right click on other's flag: "<<v.st(&v.s,0,0)<<" counter "<<v.c[1]->ddbc->v<<"\n";
  W x(4,2,b,0);x.go(1,F,2,1);cout<<"wrong flag then counter "<<x.c[0]->ddbc->v;x.go(2,L,2,1);cout<<", after another player opens it, flagger's counter "<<x.c[0]->ddbc->v<<"\n";}
 {vector<string> b={"*..","..."};vals(3,20,30,40,1);W w(4,1,b,1);w.go(1,L,1,0);w.go(1,L,0,1);w.go(1,L,1,1);w.go(1,L,2,0);w.go(1,F,2,1);cout<<"FlaggedCell static after a bad flag at the end: "<<Score::FlaggedCell<<" over="<<w.s.endGame<<" score "<<w.sc(1)<<"\n";}
 {vals(0,20,30,40,1.5);vector<string> b={"***",".*.","..."};W w(4,1,b,2);w.go(1,L,1,2);cout<<"3BV with 1.5 pays "<<w.sc(1);vals(0,20,30,40,0.5);W v(4,1,b,2);v.go(1,L,1,2);cout<<", with 0.5 pays "<<v.sc(1);vals(0,20,30,40,-1);W u(4,1,b,1);u.go(1,L,1,2);cout<<", Tournament with -1 pays "<<u.sc(1)<<"\n";}
 cout.flush();_exit(0);}
