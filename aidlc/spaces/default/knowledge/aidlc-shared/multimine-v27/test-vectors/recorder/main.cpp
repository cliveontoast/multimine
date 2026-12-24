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
int main(int argc,char**argv){if(argc==2){ofstream f(argv[1],ios::binary);GameControllerServer s;base(&s,4);s.net=0;int q[7][3]={{9,9,10},{16,16,40},{30,16,99},{30,30,200},{10,10,20},{16,16,180},{16,16,170}};
 for(int zi=0;zi<7;zi++)for(unsigned seed:zi<6?vector<unsigned>{0u,1u,12345u,2147483647u,3000000000u}:vector<unsigned>{30u,34u,54u,55u}){int*z=q[zi];bool ok=s.beginNewGame(z[0],z[1],z[2],(int)seed,0);f<<"{\"width\":"<<z[0]<<",\"height\":"<<z[1]<<",\"mines\":"<<z[2]<<",\"seed\":"<<seed<<",\"boardOk\":"<<(ok?"true":"false");if(ok){f<<",\"checksum\":"<<s.mf->getHash()<<",\"rows\":[";for(int y=0;y<z[1];y++){f<<(y?",":"")<<"\"";for(int x=0;x<z[0];x++){Cell*c=s.mf->cells(x,y);if(c->isBomb)f<<"*";else f<<c->neighbourBombs;}f<<"\"";}f<<"]";}f<<"}\n";}f.close();_exit(0);}int first=atoi(argv[1]),n=atoi(argv[2]);ofstream f(argv[3],ios::binary);
 const char*mult[]={"1","1.5","0.5","2","3","-1","1.9","0"};
 for(int id=first;id<first+n;id++){mt19937 r(id*7919+13);auto R=[&](int k){return (int)(r()%k);};
  int W=1+R(12),H=1+R(12);if(R(4)){W=5+R(8);H=5+R(8);}int M=R(W*H*3/10+1);unsigned seed=r();int mode=R(3),conn=1+R(4),mx=conn+R(3);
  int fp=R(4)?R(8):0,mp=R(40),wp=R(50),ep=R(60);const char*mt=mult[R(8)];
  Score::FlaggedCell=fp;Score::RevealedBombCell=mp;Score::PreviousPlayerIncorrectlyFlaggedCellDeduction=wp;Score::EndGameIncorrectlyFlaggedCell=ep;Score::PointsForNeighboursMultiplier=atof(mt);Score::ThreeBeeVee=(int)Score::PointsForNeighboursMultiplier;
  up.clear();down.assign(conn,deque<Down>());GameControllerServer s;base(&s,mx);s.net=new Network(&s,false,0,0);s.net->myConnections=new MMPSocket*[mx];
  for(int i=0;i<mx;i++){s.net->myConnections[i]=new MMPSocket;s.net->myConnections[i]->n=i<conn?s.net:0;}
  vector<GameControllerClient*> c;for(int i=0;i<conn;i++){auto g=new GameControllerClient;base(g,mx);g->net=new Network(g,true,0,0);g->players[0].playerNo=i+1;c.push_back(g);}
  for(int i=0;i<=mx;i++){s.players[i].score=100+i;for(auto g:c)g->players[i].score=100+i;}
  bool ok=s.beginNewGame(W,H,M,(int)seed,mode);
  f<<"{\"id\":"<<id<<",\"width\":"<<W<<",\"height\":"<<H<<",\"mines\":"<<M<<",\"seed\":"<<seed<<",\"mode\":"<<mode<<",\"players\":"<<conn<<",\"playerLimit\":"<<mx<<",\"flagPoints\":"<<fp<<",\"minePenalty\":"<<mp<<",\"wrongFlagPenalty\":"<<wp<<",\"endPenalty\":"<<ep<<",\"multiplier\":\""<<mt<<"\",\"boardOk\":"<<(ok?"true":"false");
  if(!ok){f<<"}\n";continue;}
  string b;for(int y=0;y<H;y++)for(int x=0;x<W;x++){Cell*q=s.mf->cells(x,y);b+=q->isBomb?'*':(char)('0'+q->neighbourBombs);}
  f<<",\"checksum\":"<<s.mf->getHash()<<",\"board\":\""<<b<<"\",\"events\":[";
  s.endGame=false;for(auto g:c){g->beginNewGame(W,H,M,(int)seed,mode);g->endGame=false;}
  sent.str("");firstSent=true;bool firstEv=true;auto ev=[&](string e){if(!firstEv)f<<",";firstEv=false;f<<e;};
  auto local=[&](int w,int a,int x,int y,int bt){auto g=c[w-1];if(a==0||a==6)if((bt&MK_LBUTTON)&&g->mf->previousCell->X==-3){g->mf->previousCell->X=-1;g->mf->previousCell->Y=-1;} // the original reads outside its memory here
    sender=w;Point p(x,y);g->mouseEventMinefield(0,&p,(GUI::Mouse_Action)a,bt);ostringstream o;o<<"[\"mouse\","<<w<<","<<a<<","<<x<<","<<y<<","<<((bt&MK_LBUTTON?1:0)+(bt&MK_MBUTTON?2:0))<<"]";ev(o.str());};
  auto serve=[&](){Up u=up.front();up.pop_front();Point p(u.x,u.y);s.mouseEventMinefield(u.who,&p,(GUI::Mouse_Action)u.a,0);ev("[\"server\"]");};
  auto deliver=[&](int w){auto g=c[w-1];Down d=down[w-1].front();down[w-1].pop_front();Point p(d.x,d.y);
    if(d.kind==0){g->mouseEventMinefield(d.s.current_player,&p,(GUI::Mouse_Action)d.a,0);g->updatePlayerScore(d.s);}
    else if(d.kind==1)g->updatePlayerScore(d.s);else if(d.kind==2)g->endGame=true;else g->PlayerHasLeft(d.a);
    ev("[\"client\","+to_string(w)+"]");};
  int lag=R(3),steps=20+R(W*H*4);vector<bool> here(conn+1,true);int alive=conn;
  for(int k=0;k<steps&&!s.endGame;k++){int w=1+R(conn);if(!here[w])continue;int x=R(W+(R(20)==0))-(R(40)==0),y=R(H);int t=R(100);
   if(t<45)local(w,2,x,y,0);else if(t<62)local(w,5,x,y,0);else if(t<80)local(w,4,x,y,0);
   else if(t<86)local(w,1,x,y,1);else if(t<90)local(w,3,x,y,2);else if(t<95)local(w,0,x,y,1+R(2));else if(t<97)local(w,6,x,y,2*R(2));
   else if(t<98&&alive>1&&R(3)==0){here[w]=false;alive--;deque<Up> q;for(auto&u:up)if(u.who!=w)q.push_back(u);up=q;s.net->myConnections[w-1]->n=0;down[w-1].clear();s.PlayerHasLeft(w);Down d;memset(&d,0,sizeof d);d.kind=3;d.a=w;toAll(s.net,d);ev("[\"leave\","+to_string(w)+"]");}
   for(int z=0;z<20;z++){int q=R(conn+1);if(q==0){if(up.size()&&(lag==0||R(lag+1)==0))serve();}else if(here[q]&&down[q-1].size()&&(lag==0||R(lag+1)==0))deliver(q);if(lag&&R(lag*4)==0)break;}
  }
  while(up.size())serve();for(int i=1;i<=conn;i++)if(here[i])while(down[i-1].size())deliver(i);
  f<<"],\"sent\":["<<sent.str()<<"],\"server\":{\"over\":"<<(s.endGame?"true":"false")<<",\"totals\":"<<totals(&s)<<",\"cells\":\""<<cells(&s)<<"\",\"owners\":"<<owners(&s)<<"},\"clients\":[";
  for(int i=0;i<conn;i++){auto g=c[i];if(i)f<<",";if(!here[i+1]){f<<"null";continue;}f<<"{\"over\":"<<(g->endGame?"true":"false")<<",\"totals\":"<<totals(g)<<",\"flagCounter\":"<<g->ddbc->v<<",\"cells\":\""<<cells(g)<<"\",\"owners\":"<<owners(g)<<"}";}
  f<<"]}\n";
 }
 f.close();cout<<"wrote "<<n<<"\n";cout.flush();_exit(0);}
