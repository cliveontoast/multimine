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
int main(){
 vals(0,20,30,40,1);
 cout<<"MODES flag/unflag/mine/number3/openWrongFlag(numbered)/endWrongFlag\n";
 for(int t=0;t<3;t++){vals(7,21,31,41,2);vector<string> b={"***..","....."};
  {W w(4,2,b,t);w.go(1,F,0,0);cout<<" type"<<t<<" flag "<<w.sc(1);w.go(1,F,0,0);cout<<" afterUnflag "<<w.sc(1);w.go(1,L,1,0);cout<<" mine "<<w.sc(1)<<" over="<<w.s.endGame;}
  {W w(4,2,b,t);w.go(1,L,1,1);cout<<" n3 "<<w.sc(1);}
  {W w(4,2,b,t);w.go(2,F,1,1);int a=w.sc(2);w.go(1,L,1,1);cout<<" wrongflag flagger "<<a<<"->"<<w.sc(2)<<" opener "<<w.sc(1);}
  {W w(4,2,b,t);w.go(1,F,0,1);int a=w.sc(1);w.go(2,L,1,1);w.go(2,L,2,1);w.go(2,L,3,1);w.go(2,L,4,1);w.go(2,L,3,0);w.go(2,L,4,0);cout<<" end over="<<w.s.endGame<<" flagger "<<a<<"->"<<w.sc(1)<<" client sees "<<w.c[0]->players[0].score<<"/"<<w.c[1]->players[1].score;}
  cout<<"\n";}
 vals(0,20,30,40,1);
 {vector<string> b={".....",".....",".....",".....","....*"};
  W w(4,2,b,0);w.go(2,F,0,0);w.go(1,L,0,0);cout<<"WRONG FLAG ON ZERO, neighbours closed: flagger "<<w.sc(2)<<" opener "<<w.sc(1)<<" player0 "<<w.sc(0)<<" over="<<w.s.endGame<<"\n";
  W v(4,2,b,0);v.go(2,F,0,0);v.go(1,L,1,1);cout<<"WRONG FLAG ON ZERO, neighbours already open: over="<<v.s.endGame<<" flagger "<<v.sc(2)<<" (closed by end penalty: 5-40)\n";
  vector<string> b2={".....",".....",".....","*....","*...*"};
  W x(4,2,b2,0);x.go(2,F,0,0);x.go(1,L,1,1);x.go(1,L,0,0);cout<<"  same, game still on before="<<x.s.endGame<<" flagger "<<x.sc(2)<<"\n";}
 {// cascade: ring order
  vector<string> b={".......",".......",".......","*......",".......",".......","......."};
  for(int x=0;x<7;x+=3)for(int y=0;y<7;y+=3){if(x==0&&y==3)continue;W w(4,1,b,0);w.go(1,L,x,y);int ring=0;for(int i=x-1;i<=x+1;i++)for(int j=y-1;j<=y+1;j++)if(i>=0&&j>=0&&i<7&&j<7)ring+=w.s.mf->cells(i,j)->neighbourBombs;cout<<"CASCADE click("<<x<<","<<y<<") got "<<w.sc(1)<<" ring sum "<<ring<<" own number "<<w.s.mf->cells(x,y)->neighbourBombs<<"\n";}
  mt19937 r(1);int diff=0,zero=0,maxd=0;for(int k=0;k<20000;k++){vector<string> q(16,string(16,'.'));for(int m=0;m<40;){int x=r()%16,y=r()%16;if(q[y][x]=='.'){q[y][x]='*';m++;}}
   static W*w=0;if(!w)w=new W(4,1,q,0);else{w->set(&w->s,q,0);w->s.players[1].score=0;w->s.endGame=false;for(auto&d:down)d.clear();}
   int x=r()%16,y=r()%16;Cell*c=w->s.mf->cells(x,y);if(c->isBomb||c->neighbourBombs)continue;zero++;Point p(x,y);int ring=0;for(int i=max(0,x-1);i<=min(15,x+1);i++)for(int j=max(0,y-1);j<=min(15,y+1);j++)ring+=w->s.mf->cells(i,j)->neighbourBombs;
   w->s.mouseEventMinefield(1,&p,L,0);if(w->sc(1)!=ring){diff++;maxd=max(maxd,ring-w->sc(1));if(w->sc(1)>ring)cout<<"MORE THAN RING\n";}}
  cout<<"CASCADE random intermediate boards: zero clicks "<<zero<<", scored less than the 8 neighbours' sum in "<<diff<<", largest shortfall "<<maxd<<"\n";}
 {// chord
  vector<string> b={"*..","...","..*"};W w(4,2,b,0);w.go(1,L,1,1);int a=w.sc(1);w.go(2,F,0,0);w.go(1,M,1,1);cout<<"CHORD 1 of 2 flags: no change "<<(a==w.sc(1));w.go(2,F,1,0);w.go(1,M,1,1);cout<<"; 2 flags (one wrong, other player's) -> score "<<a<<"->"<<w.sc(1)<<" flagger "<<w.sc(2)<<" wrong flag cell "<<w.st(&w.s,1,0)<<" mine cell "<<w.st(&w.s,2,2)<<"\n";
  W v(4,1,b,0);v.go(1,L,1,1);v.go(1,L,0,0);v.go(1,F,2,2);int z=v.sc(1);v.go(1,M,1,1);cout<<"CHORD opened mine counts as flag: "<<z<<"->"<<v.sc(1)<<" over="<<v.s.endGame<<"\n";}
 {vector<string> b={"*.*",".*.","..."};for(double m:{0.5,1.5,1.9}){vals(0,20,30,40,m);cout<<"TOURNAMENT x"<<m<<":";for(int n=1;n<=8;n++){vector<string> q(3,"...");int k=0;for(int i=0;i<9&&k<n;i++)if(i!=4){q[i/3][i%3]='*';k++;}W w(4,1,q,1);w.go(1,L,1,1);cout<<" "<<n<<"="<<w.sc(1);}cout<<"\n";}
  vals(0,20,30,40,1.5);vector<string> q={"*..","...",".*."};W w(4,1,q,1);w.go(1,L,1,1);int a=w.sc(1);w.go(1,F,2,0);w.go(1,F,2,1);w.go(1,M,1,1);cout<<"TOURNAMENT x1.5 chord into mines, delta "<<w.sc(1)-a<<"; each product truncated alone would be: ";int e=0;for(int x=0;x<3;x++)for(int y=0;y<3;y++){Cell*c=w.s.mf->cells(x,y);if((x==1&&y==1)||c->cState!=Cell::revealed)continue;e+=c->isBomb?-20:(int)(c->neighbourBombs*1.5);}cout<<e<<"\n";}
 {vals(0,20,30,40,1);mt19937 r(7);int eq=0,less=0,more=0;long tot=0,tru=0;for(int k=0;k<400;k++){vector<string> q(16,string(16,'.'));for(int m=0;m<40;){int x=r()%16,y=r()%16;if(q[y][x]=='.'){q[y][x]='*';m++;}}W w(4,1,q,2);
   vector<int> o(256);for(int i=0;i<256;i++)o[i]=i;shuffle(o.begin(),o.end(),r);
   int bbbv=0;{vector<int> seen(256);auto N=[&](int x,int y){return w.s.mf->cells(x,y);};for(int i=0;i<256;i++){int x=i%16,y=i/16;if(N(x,y)->isBomb||N(x,y)->neighbourBombs||seen[i])continue;bbbv++;vector<int> st(1,i);seen[i]=1;while(st.size()){int j=st.back();st.pop_back();if(N(j%16,j/16)->neighbourBombs)continue;for(int a=max(0,j%16-1);a<=min(15,j%16+1);a++)for(int b=max(0,j/16-1);b<=min(15,j/16+1);b++)if(!seen[b*16+a]){seen[b*16+a]=1;st.push_back(b*16+a);}}}for(int i=0;i<256;i++)if(!seen[i]&&!N(i%16,i/16)->isBomb)bbbv++;}
   for(int i:o)if(q[i/16][i%16]=='.'){Point p(i%16,i/16);w.s.mouseEventMinefield(1,&p,L,0);}
   int g=w.sc(1);tot+=g;tru+=bbbv;g==bbbv?eq++:g<bbbv?less++:more++;}
  cout<<"3BV: 400 boards cleared by random left clicks, awarded=true 3BV in "<<eq<<", less in "<<less<<", more in "<<more<<" (totals "<<tot<<" vs "<<tru<<")\n";
  vector<string> b={"....*....","....*....","........."};vector<string> b3={"..*..","..*..","....."};
  vector<string> b1={"*....",".....","....."};W w(4,1,b1,2);w.go(1,L,1,1);int a=w.sc(1);w.go(1,L,4,2);cout<<"3BV number beside an opening first: "<<a<<", then the opening: "<<w.sc(1)<<" over="<<w.s.endGame<<"\n";}
 {vector<string> b={"*...","....","...*"};W w(4,2,b,0);
  w.local(1,F,1,1);w.local(1,F,1,1);w.local(1,F,1,1);w.serve();w.deliver(1);w.deliver(2);cout<<"FAST flag/unflag/flag before the server answers: server "<<w.st(&w.s,1,1)<<", own screen "<<w.st(w.c[0],1,1)<<", other screen "<<w.st(w.c[1],1,1)<<", own counter "<<w.c[0]->ddbc->v<<"\n";
  W v(4,2,b,0);v.local(1,F,1,1);v.local(2,F,1,1);v.serve();v.deliver(1);v.deliver(2);cout<<"FLAG RACE: owner on server "<<(int)v.s.mf->cells(1,1)->player<<" on loser's screen "<<(int)v.c[1]->mf->cells(1,1)->player<<" loser counter "<<v.c[1]->ddbc->v<<" score "<<v.sc(2)<<"\n";
  W x(4,2,b,0);x.local(1,L,1,1);x.local(2,L,1,1);x.serve();x.deliver(1);x.deliver(2);cout<<"OPEN RACE: server owner "<<(int)x.s.mf->cells(1,1)->player<<", scores "<<x.sc(1)<<"/"<<x.sc(2)<<", loser's own screen shows owner "<<(int)x.c[1]->mf->cells(1,1)->player<<" (0=me)\n";
  W y(4,2,b,0);y.go(1,F,1,1);y.go(2,F,1,1);cout<<"UNFLAG other's flag: "<<y.st(&y.s,1,1)<<"; open own flag: ";y.go(1,L,1,1);cout<<y.st(&y.s,1,1)<<"\n";
  y.s.PlayerHasLeft(1);cout<<"LEAVER: flag owner now "<<(int)y.s.mf->cells(1,1)->player<<" still "<<y.st(&y.s,1,1);Point p(1,1);int before=y.sc(2);y.s.players[-1].score=0;y.s.mouseEventMinefield(2,&p,L,0);cout<<"; opened by 2: +"<<y.sc(2)-before<<", players[-1].score "<<y.s.players[-1].score<<"\n";}
 {vector<string> b={"*.","..","*."};W w(4,1,b,0);GameControllerClient*g=w.c[0];g->players[0].playerNo=0;g->net=0;w.local(1,F,1,1);cout<<"OFFLINE right click: cell "<<w.st(g,1,1)<<" counter "<<g->ddbc->v;w.local(1,L,1,1);cout<<"; left click: "<<w.st(g,1,1)<<" score "<<g->players[0].score<<"\n";}
 {vector<string> b={"*..","...","..."};W w(2,2,b,0);w.s.players[1].score=11;w.s.players[2].score=22;w.s.beginNewGame(3,3,1,5,0);cout<<"NEW GAME, 2 max players, old scores 11/22 -> "<<w.sc(1)<<"/"<<w.sc(2)<<"\n";
  W v(1,1,b,0);v.go(1,GUI::ma_left_down,1,1);cout<<"SENT left_down over the wire: client sends nothing, server cell "<<v.st(&v.s,1,1)<<"; forged: ";for(int x=0;x<3;x++)for(int y=0;y<3;y++){Point p(x,y);v.s.mouseEventMinefield(1,&p,GUI::ma_left_down,0);}cout<<"after 9 forged presses over="<<v.s.endGame<<"\n";}
 {GameControllerServer s;base(&s,4);s.net=0;int H,Wd,B;for(int k=0;k<4;k++){s.getGameSizeInformation(k,&H,&Wd,&B);int f=0;for(int i=0;i<20000;i++)f+=!s.beginNewGame(Wd,H,B,i*16+12345,0);cout<<"PRESET "<<k<<" "<<Wd<<"x"<<H<<"/"<<B<<" failed starts "<<f<<"/20000\n";}
  for(int pc:{40,50,60,70,80,90,100}){int f=0;for(int i=0;i<4000;i++)f+=!s.beginNewGame(16,16,256*pc/100,i*16+999,0);cout<<"16x16 "<<pc<<"% mines: failed "<<f/40.0<<"%\n";}
  cout<<"0 mines ok="<<s.beginNewGame(9,9,0,1,0)<<" 0 wide ok="<<s.beginNewGame(0,9,1,1,0)<<" 1x1/1 ok="<<s.beginNewGame(1,1,1,1,0)<<"\n";
  s.beginNewGame(9,9,10,12345,0);cout<<"SEED 12345 beginner hash "<<s.mf->getHash()<<" mines";for(int y=0;y<9;y++)for(int x=0;x<9;x++)if(s.mf->cells(x,y)->isBomb)cout<<" ("<<x<<","<<y<<")";cout<<"\n";}
 {typedef Network N;cout<<"SIZES deny "<<sizeof(N::mmpMSG_server_deny_new_client)<<" request "<<sizeof(N::mmpMSG_server_request_client_data)<<" reply "<<sizeof(N::mmpMSG_client_reply_client_data)<<" client_details "<<sizeof(N::mmpMSG_client_details)<<" name "<<sizeof(N::mmpMSG_client_change_name)<<" colour "<<sizeof(N::mmpMSG_client_change_colour)<<" bcname "<<sizeof(N::mmpMSG_server_broadcast_client_name)<<" bccolour "<<sizeof(N::mmpMSG_server_broadcast_client_colour)<<" click "<<sizeof(N::mmpMSG_client_minefield_click)<<" bcclick "<<sizeof(N::mmpMSG_server_broadcast_minefield_click)<<" begin "<<sizeof(N::mmpMSG_server_broadcast_begin_game)<<" score "<<sizeof(N::mmpMSG_server_broadcast_player_change_score)<<" leaving "<<sizeof(N::mmpMSG_server_broadcast_client_leaving)<<" hash "<<sizeof(N::mmpMSG_client_returns_minefield_hash)<<" hashreply "<<sizeof(N::mmpMSG_server_hash_reply)<<" chat "<<sizeof(N::mmpMSG_chat_message)<<" variable "<<sizeof(N::mmpMSG_server_variable_change)<<" details "<<sizeof(N::mmpMSG_server_details)<<"\n";
  N::mmpMSG_server_details d;char*q=(char*)&d;cout<<"details offsets mult "<<(d.cellMultiplier-q)<<" port "<<((char*)&d.port-q)<<" endGame "<<((char*)&d.endGame-q)<<" incorrect "<<((char*)&d.incorrectFlagPenalty-q)<<"\n";}

 vals(0,20,30,40,1);cout<<"---- EXTRA\n";
 {vector<string> b={".....*.",".....*.",".....*."};W w(4,2,b,0);w.go(2,F,0,0);w.go(1,L,1,1);int a=w.sc(2);w.go(1,L,0,0);cout<<"WRONG FLAG ON ZERO, neighbours open, game on (over="<<w.s.endGame<<"): flagger "<<a<<"->"<<w.sc(2)<<"\n";
  W v(4,2,b,0);v.go(2,F,0,0);a=v.sc(2);v.go(1,L,0,0);cout<<"WRONG FLAG ON ZERO, neighbours closed, game on (over="<<v.s.endGame<<"): flagger "<<a<<"->"<<v.sc(2)<<" player0 "<<v.sc(0)<<"\n";}
 {vector<string> b={"....*","....*",".....","*....","....."};cout<<"CASCADE example numbers:\n";W w(4,1,b,0);for(int y=0;y<5;y++){for(int x=0;x<5;x++){Cell*c=w.s.mf->cells(x,y);if(c->isBomb)cout<<" *";else cout<<" "<<c->neighbourBombs;}cout<<"\n";}
  for(int y=0;y<5;y++)for(int x=0;x<5;x++){W v(4,1,b,0);Cell*c=v.s.mf->cells(x,y);if(c->isBomb||c->neighbourBombs)continue;int r=0;for(int i=max(0,x-1);i<=min(4,x+1);i++)for(int j=max(0,y-1);j<=min(4,y+1);j++)r+=v.s.mf->cells(i,j)->neighbourBombs;v.go(1,L,x,y);cout<<" click("<<x<<","<<y<<") got "<<v.sc(1)<<" of "<<r<<";";}cout<<"\n";}
 {vector<string> b={"...*","....","*..."};W w(4,1,b,2);w.go(1,L,1,1);int a=w.sc(1);w.go(1,L,0,0);w.go(1,L,3,2);cout<<"3BV number touching two openings: "<<a<<" then both openings, total "<<w.sc(1)<<"; ";W v(4,1,b,2);v.go(1,L,0,0);v.go(1,L,3,2);cout<<"openings clicked first total "<<v.sc(1)<<"\n";}
 {vector<string> b={"*....",".....","....*"};W w(4,2,b,0);w.go(2,L,1,1);w.go(1,F,0,0);w.local(1,F,0,0);w.local(2,M,1,1);int a=w.sc(2);w.serve();w.deliver(1);w.deliver(2);cout<<"CHORD v UNFLAG race: server cell(0,1) "<<w.st(&w.s,0,1)<<", chorder's screen "<<w.st(w.c[1],0,1)<<", other screen "<<w.st(w.c[0],0,1)<<", chorder points "<<a<<"->"<<w.sc(2);
  w.go(2,L,0,1);cout<<"; chorder clicks it again: server "<<w.st(&w.s,0,1)<<"\n";}
 {vector<string> b={"*.."};W w(4,2,b,0);w.go(1,L,1,0);w.go(1,F,2,0);cout<<"ENDS on a wrong flag over last safe cell: over="<<w.s.endGame<<" score "<<w.sc(1)<<"\n";W v(4,2,b,0);v.go(1,L,1,0);v.go(1,L,2,0);cout<<"ENDS with mine untouched: over="<<v.s.endGame<<"; ";v.go(1,L,0,0);cout<<"click after the end changes nothing: "<<v.sc(1)<<"\n";}
 cout.flush();_exit(0);
}
