#include "programs.h"
#include "checks.h"
#include "rules.h"

// the game's own global variables and window procedures, in multimine.cpp
extern HWND hWndServer, hWndClient, hWndClientChat, hWndMain;
extern bool editHasFocus;
extern char lastButtonPress;
extern Bitmap* mini_me;
extern GUI* gui;
extern GameControllerClient* gcc;
extern GameControllerServer* gcs;
extern DWORD dwStyle, dwExStyle;
extern HINSTANCE g_hInstance;
LRESULT CALLBACK WndProc(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam);
BOOL CALLBACK ServerProc(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam);

Program* currentProgram = NULL;
static vector<Program*> programs;
static vector<Bot*> bots;

static void remember(Program* p){
	p->hWndServer = hWndServer;
	p->hWndClient = hWndClient;
	p->hWndClientChat = hWndClientChat;
	p->hWndMain = hWndMain;
	p->editHasFocus = editHasFocus;
	p->lastButtonPress = lastButtonPress;
	p->gui = gui;
	p->gcc = gcc;
	p->gcs = gcs;
	p->mini_me = mini_me;
}

void switchTo(Program* p){
	if(currentProgram != NULL)
		remember(currentProgram); // also when it is the same one, so that p->gcs and the rest are right
	if(p == currentProgram)
		return;
	currentProgram = p;
	if(p == NULL)
		return;
	hWndServer = p->hWndServer;
	hWndClient = p->hWndClient;
	hWndClientChat = p->hWndClientChat;
	hWndMain = p->hWndMain;
	editHasFocus = p->editHasFocus;
	lastButtonPress = p->lastButtonPress;
	gui = p->gui;
	gcc = p->gcc;
	gcs = p->gcs;
	mini_me = p->mini_me;
}

/** Sends a window message to a program, and waits for it */
static LRESULT sendTo(Program* p, HWND hWnd, UINT message, WPARAM wParam, LPARAM lParam){
	switchTo(p);
	LRESULT result = SendMessage(hWnd, message, wParam, lParam);
	remember(p);
	return result;
}

static Program* newProgram(){
	switchTo(NULL);
	Program* p = new Program;
	p->hWndServer = p->hWndClient = p->hWndClientChat = p->hWndMain = NULL;
	p->editHasFocus = false;
	p->lastButtonPress = 0;
	p->gui = NULL;
	p->gcc = NULL;
	p->gcs = NULL;
	p->mini_me = NULL;
	p->buttons = 0;
	programs.push_back(p);
	switchTo(p);
	return p;
}

Program* startProgram(){
	static bool registered = false;
	g_hInstance = GetModuleHandle(NULL);
	if(!registered){
		WNDCLASSEX wc;
		memset(&wc, 0, sizeof(wc));
		wc.cbSize = sizeof(wc);
		wc.lpfnWndProc = WndProc;
		wc.hInstance = g_hInstance;
		wc.hbrBackground = (HBRUSH)(COLOR_3DFACE+1);
		wc.lpszMenuName = MAKEINTRESOURCE(IDR_MENU1);
		wc.lpszClassName = "multimineTest";
		RegisterClassEx(&wc);
		registered = true;
	}
	Program* p = newProgram();
	fakeWindows.tickCount += 1000; // so that not every player gets the same name
	hWndMain = CreateWindowEx(dwExStyle, "multimineTest", "Multimine", dwStyle, 0, 0, 300, 300, NULL, NULL, g_hInstance, NULL);
	remember(p);
	p->paint();
	return p;
}

Program* startServerAlone(int maxPlayers){
	Program* p = newProgram();
	hWndServer = CreateDialog(GetModuleHandle(NULL), MAKEINTRESOURCE(IDD_SERVER), NULL, ServerProc);
	gcs = new GameControllerServer(hWndServer, maxPlayers, DEFAULT_PORT);
	gcs->postloadSettings(NULL);
	remember(p);
	return p;
}

// ---- making things happen ----

static Program* programOf(HWND hWnd){
	HWND top = GetAncestor(hWnd, GA_ROOT);
	for(size_t i = 0; i < programs.size(); i++){
		Program* p = programs[i];
		if(top == p->hWndMain || top == p->hWndServer || top == p->hWndClient || top == p->hWndClientChat)
			return p;
	}
	for(size_t d = 0; d < fakeWindows.dialogs.size(); d++){
		if(top == fakeWindows.dialogs[d].hWnd)
			return fakeWindows.dialogs[d].program;
	}
	return NULL;
}

void settleNetwork(){
	bool busy = true;
	while(busy){
		busy = false;
		while(fakeNetwork.deliverOne())
			busy = true;
		for(size_t i = 0; i < bots.size(); i++){
			if(bots[i]->listenOnce())
				busy = true;
		}
	}
	switchTo(currentProgram); // it may have changed
}

void settle(){
	bool busy = true;
	switchTo(currentProgram);
	while(busy){
		busy = false;
		MSG m;
		while(PeekMessage(&m, NULL, 0, 0, PM_REMOVE)){
			if(m.message == WM_QUIT)
				continue; // one of the programs was closed, but the tests go on
			Program* p = programOf(m.hwnd);
			if(p != NULL)
				switchTo(p);
			TranslateMessage(&m);
			DispatchMessage(&m);
			switchTo(currentProgram);
			busy = true;
		}
		if(fakeNetwork.deliverOne())
			busy = true;
		for(size_t i = 0; i < bots.size(); i++){
			if(bots[i]->listenOnce())
				busy = true;
		}
		// Windows doesn't ask hidden windows to draw themselves, so do that here
		for(size_t p = 0; p < programs.size() && !busy; p++){
			switchTo(programs[p]);
			if(gui != NULL && IsWindow(hWndMain) && !gui->adjusted){
				programs[p]->paint();
				busy = true;
			}
		}
	}
	switchTo(currentProgram);
}

void press(HWND dialog, int button){
	HWND b = GetDlgItem(dialog, button);
	CHECK(b != NULL);
	CHECK(IsWindowEnabled(b));
	Program* p = programOf(dialog);
	CHECK(p != NULL);
	if(p != NULL)
		sendTo(p, dialog, WM_COMMAND, MAKEWPARAM(button, BN_CLICKED), (LPARAM)b);
}

bool isLocked(HWND dialog, int box){
	HWND b = GetDlgItem(dialog, box);
	return !IsWindowEnabled(b) || (GetWindowLong(b, GWL_STYLE) & ES_READONLY) != 0;
}

void typeText(HWND dialog, int box, const char* text){
	Program* p = programOf(dialog);
	HWND b = GetDlgItem(dialog, box);
	CHECK(b != NULL && p != NULL && !isLocked(dialog, box));
	if(p == NULL)
		return;
	sendTo(p, b, EM_SETSEL, 0, -1);
	sendTo(p, b, WM_CLEAR, 0, 0);
	for(; *text; text++)
		sendTo(p, b, WM_CHAR, (unsigned char)*text, 1);
}

string textOf(HWND dialog, int box){
	int length = (int)SendDlgItemMessage(dialog, box, WM_GETTEXTLENGTH, 0, 0);
	vector<char> text(length + 1);
	SendDlgItemMessage(dialog, box, WM_GETTEXT, length + 1, (LPARAM)&text[0]);
	return &text[0];
}

// ---- hosting and joining ----

void Program::openServerWindow(){
	sendTo(this, hWndMain, WM_COMMAND, IDM_SERVER_CREATE, 0);
}

void Program::startServer(){
	press(hWndServer, IDB_START_STOP_SERVER);
	settle();
}

void Program::host(){
	openServerWindow();
	startServer();
}

void Program::openJoinWindow(){
	sendTo(this, hWndMain, WM_COMMAND, IDM_CLIENT_JOINSERVER, 0);
}

void Program::join(const char* place){
	openJoinWindow();
	// typing in the box takes the selection off the list
	SendDlgItemMessage(hWndClient, IDC_COMBO_SERVER_LOCATION, CB_SETCURSEL, (WPARAM)-1, 0);
	SetDlgItemText(hWndClient, IDC_COMBO_SERVER_LOCATION, place);
	press(hWndClient, ID_JOIN);
	settle();
}

void Program::startGame(){
	CHECK(textOf(hWndServer, IDB_START_STOP_GAME).find("Start game") != string::npos);
	press(hWndServer, IDB_START_STOP_GAME);
	settle();
}

void Program::stopGame(){
	CHECK_EQUAL(string("Stop game"), textOf(hWndServer, IDB_START_STOP_GAME));
	press(hWndServer, IDB_START_STOP_GAME);
	settle();
}

void Program::countdownIsOver(){
	sendTo(this, hWndServer, WM_TIMER, ID_GAME_START_TIMER, 0);
	settle();
}

void Program::begin(){
	startGame();
	countdownIsOver();
}

void Program::aSecondPasses(){
	if(fakeWindows.timer(hWndMain, ID_GAME_SECONDS_SINCE_START) != NULL)
		sendTo(this, hWndMain, WM_TIMER, ID_GAME_SECONDS_SINCE_START, 0);
}

void Program::choose(int combo, int item){
	SendDlgItemMessage(hWndServer, combo, CB_SETCURSEL, item, 0);
	sendTo(this, hWndServer, WM_COMMAND, MAKEWPARAM(combo, CBN_SELCHANGE), (LPARAM)GetDlgItem(hWndServer, combo));
}

void Program::set(int box, const char* text){
	switchTo(this);
	SetDlgItemText(hWndServer, box, text);
}

void Program::set(int box, int number){
	switchTo(this);
	SetDlgItemInt(hWndServer, box, number, FALSE);
}

void Program::board(int width, int height, int mines, unsigned int seed){
	set(IDC_EDIT_WIDTH, width);
	set(IDC_EDIT_HEIGHT, height);
	set(IDC_EDIT_MINES, mines);
	fakeWindows.tickCount = seed; // the seed is the time that Windows has been on
}

HWND Program::chatWindow(){
	return hWndServer != NULL && IsWindow(hWndServer) ? hWndServer : hWndClientChat;
}

void Program::say(const char* text){
	typeText(chatWindow(), IDC_EDIT_CHAT, text);
	sendTo(this, chatWindow(), WM_COMMAND, 1, 0); // what Enter does
	settle();
}

string Program::chat(){
	return textOf(chatWindow(), IDC_EDIT_CHAT_HISTORY);
}

bool Program::chatHas(const char* text){
	return chat().find(text) != string::npos;
}

int Program::number(){
	return gcc->players[0].playerNo;
}

void Program::leave(){
	sendTo(this, chatWindow(), WM_CLOSE, 0, 0);
	settle();
}

void Program::crash(){
	fakeNetwork.breakConnections(this);
	switchTo(NULL);
	HWND windows[] = {hWndServer, hWndClient, hWndClientChat, hWndMain};
	for(int i = 0; i < 4; i++){
		if(IsWindow(windows[i]))
			DestroyWindow(windows[i]);
	}
	// nothing gets the chance to clean up after itself
	hWndServer = hWndClient = hWndClientChat = hWndMain = NULL;
	gcs = NULL;
	gcc = NULL;
	settle();
}

// ---- the mouse ----

void Program::mouse(UINT message, int x, int y){
	switch(message){
	case WM_LBUTTONDOWN: buttons |= MK_LBUTTON; break;
	case WM_RBUTTONDOWN: buttons |= MK_RBUTTON; break;
	case WM_MBUTTONDOWN: buttons |= MK_MBUTTON; break;
	case WM_LBUTTONUP: buttons &= ~MK_LBUTTON; break;
	case WM_RBUTTONUP: buttons &= ~MK_RBUTTON; break;
	case WM_MBUTTONUP: buttons &= ~MK_MBUTTON; break;
	}
	sendTo(this, hWndMain, message, buttons, MAKELPARAM(x, y));
}

void Program::mouseOnCell(UINT message, int x, int y){
	mouse(message, gui->mf_tl->X + gui->thickShadow + x*16 + 8, gui->mf_tl->Y + gui->thickShadow + y*16 + 8);
}

void Program::leftClick(int x, int y){
	mouseOnCell(WM_LBUTTONDOWN, x, y);
	mouseOnCell(WM_LBUTTONUP, x, y);
	settle();
}

void Program::rightClick(int x, int y){
	mouseOnCell(WM_RBUTTONDOWN, x, y);
	mouseOnCell(WM_RBUTTONUP, x, y);
	settle();
}

void Program::middleClick(int x, int y){
	mouseOnCell(WM_MBUTTONDOWN, x, y);
	mouseOnCell(WM_MBUTTONUP, x, y);
	settle();
}

void Program::chord(int x, int y){
	mouseOnCell(WM_LBUTTONDOWN, x, y);
	mouseOnCell(WM_RBUTTONDOWN, x, y);
	mouseOnCell(WM_LBUTTONUP, x, y);
	mouseOnCell(WM_RBUTTONUP, x, y);
	settle();
}

void Program::key(char letter){
	sendTo(this, hWndMain, WM_KEYDOWN, VkKeyScan(letter), 0);
}

// ---- what is on the screen ----

// The windows are hidden, but the game draws everything on a picture in memory first.
void Program::paint(){
	sendTo(this, hWndMain, WM_PAINT, 0, 0);
}

COLORREF Program::pixel(int x, int y){
	return GetPixel(gui->hdcMem, x, y);
}

static bool isClose(COLORREF a, COLORREF b){
	return abs(GetRValue(a) - GetRValue(b)) + abs(GetGValue(a) - GetGValue(b)) + abs(GetBValue(a) - GetBValue(b)) < 24;
}

/** The game's own pictures, by their number in resource.h */
struct Picture {
	int width, height;
	vector<COLORREF> pixels;
	COLORREF at(int x, int y) const { return pixels[y*width + x]; }
};
static const Picture& picture(int id){
	static map<int, Picture> pictures;
	Picture& p = pictures[id];
	if(p.pixels.empty()){
		HBITMAP bitmap = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(id));
		BITMAP size;
		GetObject(bitmap, sizeof(size), &size);
		p.width = size.bmWidth;
		p.height = size.bmHeight;
		HDC dc = CreateCompatibleDC(NULL);
		HGDIOBJ old = SelectObject(dc, bitmap);
		for(int y = 0; y < p.height; y++){
			for(int x = 0; x < p.width; x++)
				p.pixels.push_back(GetPixel(dc, x, y));
		}
		SelectObject(dc, old);
		DeleteDC(dc);
		DeleteObject(bitmap);
	}
	return p;
}

int Program::shown(DigitalDisplayGUI* d){
	static const int bitmaps[] = {IDB_DIGIT_ZERO, IDB_DIGIT_ONE, IDB_DIGIT_TWO, IDB_DIGIT_THREE, IDB_DIGIT_FOUR,
		IDB_DIGIT_FIVE, IDB_DIGIT_SIX, IDB_DIGIT_SEVEN, IDB_DIGIT_EIGHT, IDB_DIGIT_NINE, IDB_DIGIT_DASH};
	COLORREF bright = d->digitsColour->ToCOLORREF();
	int value = 0;
	bool minus = false;
	for(int place = 0; place < d->dd->digits_displayed; place++){
		int left = d->topLeft->X + 1 + place*13, top = d->topLeft->Y + 1;
		vector<bool> lit;
		for(int y = 0; y < 23; y++){
			for(int x = 0; x < 13; x++)
				lit.push_back(isClose(pixel(left+x, top+y), bright));
		}
		int digit = -1;
		for(int b = 0; b < 11 && digit == -1; b++){
			const Picture& p = picture(bitmaps[b]);
			int wrong = 0;
			for(int i = 0; i < 13*23; i++){
				if(lit[i] != (p.at(i%13, i/13) == RGB(255, 255, 255)))
					wrong++;
			}
			if(wrong < 5)
				digit = b;
		}
		if(digit == -1)
			return -99999;
		if(digit == 10)
			minus = true;
		else
			value = value*10 + digit;
	}
	return minus ? -value : value;
}

int Program::scoreShown(int player){
	return shown(gcc->players[player].ddgui);
}

int Program::smiley(){
	static const int bitmaps[] = {IDB_SMILIE_SMILE, IDB_SMILIE_SHADES, IDB_SMILIE_DEAD, IDB_SMILIE_SCARED};
	Point at = *gui->sgui->topLeft + Point(4, 4);
	if(gcc->s->depressed)
		at = at + Point(1, 1);
	for(int b = 0; b < 4; b++){
		const Picture& p = picture(bitmaps[b]);
		int wrong = 0;
		for(int y = 0; y < p.height; y++){
			for(int x = 0; x < p.width; x++){
				// white is the see-through colour in these pictures
				COLORREF expected = p.at(x, y) == RGB(255, 255, 255) ? gui->cBg->ToCOLORREF() : p.at(x, y);
				if(!isClose(expected, pixel(at.X + x, at.Y + y)))
					wrong++;
			}
		}
		if(wrong < 4)
			return b;
	}
	return -1;
}

bool Program::cellLooksLike(int x, int y, int bitmap, COLORREF background, COLORREF flag){
	Point at(3, 3); // numbers
	if(bitmap == IDB_CELL_FLAG)
		at = Point(4, 3);
	if(bitmap == IDB_CELL_BOMB || bitmap == IDB_CELL_FALSE_BOMB)
		at = Point(2, 2);
	int left = gui->mf_tl->X + gui->thickShadow + x*16, top = gui->mf_tl->Y + gui->thickShadow + y*16;
	int wrong = 0;
	for(int py = 2; py < 14; py++){
		for(int px = 2; px < 14; px++){
			COLORREF expected = background;
			if(bitmap != 0){
				const Picture& p = picture(bitmap);
				int bx = px - at.X, by = py - at.Y;
				if(0 <= bx && bx < p.width && 0 <= by && by < p.height && p.at(bx, by) != RGB(0, 255, 0)){
					expected = p.at(bx, by);
					if(expected == RGB(255, 0, 0) && (bitmap == IDB_CELL_FLAG || bitmap == IDB_CELL_FALSE_BOMB))
						expected = flag;
				}
			}
			if(!isClose(expected, pixel(left+px, top+py)))
				wrong++;
		}
	}
	return wrong < 5;
}

string Program::cells(){
	string text;
	for(int y = 0; y < gcc->mf->getSizeY(); y++){
		for(int x = 0; x < gcc->mf->getSizeX(); x++){
			Cell* c = gcc->mf->cells(x, y);
			int state = c->cState == Cell::flagged ? Rules::flagged : c->cState == Cell::revealed ? Rules::open
				: c->cState == Cell::wrongFlag ? Rules::wrongFlag : Rules::closed;
			// on a player's own screen, that player is number 0
			int owner = c->player == -1 ? 0 : c->player == 0 ? number() : c->player;
			text += Rules::cellText(state, owner);
		}
	}
	return text;
}

// ---- bots ----

Bot::Bot(const char* _name){
	name = _name;
	s = INVALID_SOCKET;
	answersBoard = true;
	connected = invited = accepted = denied = gameOn = inGame = hashAccepted = false;
	denyReason = denyInformation = -1;
	serverHash = maxPlayers = number = answered = cellsSent = serial = 0;
	memset(&details, 0, sizeof(details));
	memset(&game, 0, sizeof(game));
	memset(&change, 0, sizeof(change));
	bots.push_back(this);
}

Bot::~Bot(){
	hangUp();
	bots.erase(find(bots.begin(), bots.end(), this));
}

void Bot::dial(int port){
	Program* before = currentProgram;
	switchTo(NULL); // a bot is on its own computer
	s = socket(PF_INET, SOCK_STREAM, 0);
	sockaddr_in address;
	memset(&address, 0, sizeof(address));
	address.sin_family = AF_INET;
	address.sin_port = htons((u_short)port);
	connect(s, (sockaddr*)&address, sizeof(address));
	switchTo(before);
	connected = true;
}

void Bot::hangUp(){
	if(s != INVALID_SOCKET)
		closesocket(s);
	s = INVALID_SOCKET;
	connected = false;
}

void Bot::tellRaw(const void* data, int length){
	CHECK_EQUAL(length, send(s, (const char*)data, length, 0));
}

void Bot::tell(int kind, const void* data){
	string message((const char*)&kind, 4);
	int size = Network::messageSizes((Network::MMP)kind);
	if(size > 0)
		message.append((const char*)data, size);
	tellRaw(message.data(), (int)message.size());
}

void Bot::introduce(int version, int hashChange){
	Network::mmpMSG_client_reply_client_data m;
	memset(&m, 0, sizeof(m));
	m.colour = RGB(10, 20, 30);
	strncpy(m.name, name.c_str(), NAME_MAX-1);
	m.server_hash = serverHash + hashChange;
	m.version = version;
	tell(Network::mmp_client_reply_client_data, &m);
}

void Bot::click(int x, int y, int action){
	Network::mmpMSG_client_minefield_click m;
	m.ma = (GUI::Mouse_Action)action;
	m.p = Point(x, y);
	m.serial = ++serial;
	tell(Network::mmp_client_minefield_click, &m);
}

void Bot::say(const char* text){
	Network::mmpMSG_chat_message m;
	memset(&m, 0, sizeof(m));
	strncpy(m.text, text, CHAT_MAX-1);
	m.length_of_text = (int)strlen(m.text) + 1;
	tell(Network::mmp_client_chat_message, &m);
}

bool Bot::chatHas(const char* text){
	for(size_t i = 0; i < chat.size(); i++){
		if(chat[i].find(text) != string::npos)
			return true;
	}
	return false;
}

bool Bot::listenOnce(){
	bool heard = false;
	char data[4096];
	int length;
	while(s != INVALID_SOCKET && (length = recv(s, data, sizeof(data), 0)) != SOCKET_ERROR){
		if(length == 0){ // the server has closed the connection
			hangUp();
			heard = true;
			break;
		}
		arrived.append(data, length);
		heard = true;
	}
	size_t used = 0;
	while(arrived.size() - used >= 4){
		int kind;
		memcpy(&kind, arrived.data() + used, 4);
		size_t size = Network::messageSizes((Network::MMP)kind);
		if(arrived.size() - used < 4 + size)
			break;
		messages.push_back(kind);
		string message(arrived, used + 4, size);
		message.append(4, '\0');
		hear(kind, message.data());
		used += 4 + size;
	}
	arrived.erase(0, used);
	return heard;
}

void Bot::hear(int kind, const char* data){
	switch(kind){
	case Network::mmp_server_request_client_data:
	{
		Network::mmpMSG_server_request_client_data* m = (Network::mmpMSG_server_request_client_data*)data;
		invited = true;
		serverHash = m->server_hash;
		maxPlayers = m->maxPlayers;
		break;
	}
	case Network::mmp_server_deny_new_client:
	{
		Network::mmpMSG_server_deny_new_client* m = (Network::mmpMSG_server_deny_new_client*)data;
		denied = true;
		denyReason = m->deny_reason;
		denyInformation = m->extra_information;
		break;
	}
	case Network::mmp_server_accept_new_client:
		accepted = true;
		number = ((Network::mmpMSG_client_details*)data)->playerNo;
		break;
	case Network::mmp_server_broadcast_new_client:
	case Network::mmp_server_send_another_client:
	{
		Network::mmpMSG_client_details* m = (Network::mmpMSG_client_details*)data;
		names[m->playerNo] = m->name;
		colours[m->playerNo] = m->colour;
		break;
	}
	case Network::mmp_server_details:
		memcpy(&details, data, sizeof(details));
		break;
	case Network::mmp_server_variable_change:
		memcpy(&change, data, sizeof(change));
		break;
	case Network::mmp_server_broadcast_client_name:
	{
		Network::mmpMSG_server_broadcast_client_name* m = (Network::mmpMSG_server_broadcast_client_name*)data;
		names[m->player] = m->name;
		break;
	}
	case Network::mmp_server_broadcast_client_colour:
	{
		Network::mmpMSG_server_broadcast_client_colour* m = (Network::mmpMSG_server_broadcast_client_colour*)data;
		colours[m->player] = m->colour;
		break;
	}
	case Network::mmp_server_broadcast_client_leaving:
	{
		int gone = ((Network::mmpMSG_server_broadcast_client_leaving*)data)->player;
		names.erase(gone);
		for(size_t i = 0; i < seen.size(); i++){
			if(seen[i].player == gone)
				seen[i].player = 0;
		}
		break;
	}
	case Network::mmp_server_broadcast_begin_game:
	{
		memcpy(&game, data, sizeof(game));
		SeenCell unknown = {Rules::closed, 0, 0, false};
		seen.assign(game.width * game.height, unknown);
		winners.clear();
		scores.clear();
		gameOn = inGame = hashAccepted = false;
		board.assign(game.width * game.height, 0);
		if(game.trust == FULL_TRUST){
			GameSettings settings;
			settings.width = game.width;
			settings.height = game.height;
			settings.mines = game.mines;
			settings.seed = game.seed;
			Rules::makeBoard(settings, &board);
		}
		if(!answersBoard)
			break;
		// BOARD-7
		unsigned int hash = 2166136261u;
		hash = (hash ^ (unsigned int)game.width) * 16777619u;
		hash = (hash ^ (unsigned int)game.height) * 16777619u;
		for(int x = 0; x < game.width; x++){
			for(int y = 0; y < game.height; y++)
				hash = (hash ^ (unsigned int)board[y*game.width + x]) * 16777619u;
		}
		Network::mmpMSG_client_returns_minefield_hash m;
		memset(&m, 0, sizeof(m));
		m.hash = (int)hash;
		m.canPlay = true;
		tell(Network::mmp_client_returns_minefield_hash, &m);
		break;
	}
	case Network::mmp_server_hash_reply:
		hashAccepted = ((Network::mmpMSG_server_hash_reply*)data)->accepted;
		break;
	case Network::mmp_server_broadcast_accepting_clicks:
		gameOn = true;
		inGame = hashAccepted;
		break;
	case Network::mmp_server_broadcast_cells:
	{
		Network::mmpMSG_server_broadcast_cells* m = (Network::mmpMSG_server_broadcast_cells*)data;
		cellsSent = m->count;
		for(int i = 0; i < m->count; i++){
			Network::cellUpdate& u = m->cells[i];
			SeenCell& c = seen[u.y*game.width + u.x];
			c.state = u.state == Cell::flagged ? Rules::flagged : u.state == Cell::revealed ? Rules::open
				: u.state == Cell::wrongFlag ? Rules::wrongFlag : Rules::closed;
			c.player = u.player < 0 ? 0 : u.player;
			c.number = u.neighbourBombs;
			c.mine = u.isBomb;
			// the server must not tell what is under a cell that is not open
			if(c.state != Rules::open)
				CHECK(!c.mine && c.number == 0);
		}
		break;
	}
	case Network::mmp_server_broadcast_minefield_click:
	{
		Network::mmpMSG_server_broadcast_minefield_click* m = (Network::mmpMSG_server_broadcast_minefield_click*)data;
		if(m->player == number)
			answered = m->serial;
		break;
	}
	case Network::mmp_server_broadcast_player_change_score:
	{
		Network::mmpMSG_server_broadcast_player_change_score* m = (Network::mmpMSG_server_broadcast_player_change_score*)data;
		scores[m->player] = m->score;
		break;
	}
	case Network::mmp_server_broadcast_end_game:
		gameOn = false;
		break;
	case Network::mmp_server_broadcast_winner:
		winners.push_back(((Network::mmpMSG_server_broadcast_winner*)data)->player);
		CHECK(((Network::mmpMSG_server_broadcast_winner*)data)->winners >= (int)winners.size());
		break;
	case Network::mmp_server_broadcast_chat_message:
	{
		Network::mmpMSG_chat_message* m = (Network::mmpMSG_chat_message*)data;
		chat.push_back(m->text);
		chatFrom.push_back(m->player);
		break;
	}
	}
}

string Bot::cells(){
	string text;
	for(size_t i = 0; i < seen.size(); i++)
		text += Rules::cellText(seen[i].state, seen[i].player);
	return text;
}

Bot* joinBot(const char* name, int port){
	Bot* b = new Bot(name);
	b->dial(port);
	settle();
	CHECK(b->invited);
	if(b->invited)
		b->introduce();
	settle();
	return b;
}

void deal(Program* server, const char* layout, int gameType, int trust){
	GameSettings s;
	string rows = layout;
	s.width = (int)(rows + "/").find('/');
	s.height = ((int)rows.size() + 1) / (s.width + 1);
	s.mines = 0;
	vector<char> wanted, board;
	for(size_t i = 0; i < rows.size(); i++){
		if(rows[i] == '/')
			continue;
		wanted.push_back(rows[i] == '*');
		s.mines += rows[i] == '*';
	}
	for(s.seed = 1; s.seed < 3000000; s.seed++){
		if(Rules::makeBoard(s, &board) && board == wanted)
			break;
	}
	CHECK(board == wanted);
	server->board(s.width, s.height, s.mines, s.seed);
	SendDlgItemMessage(server->hWndServer, IDC_COMBO_GAME_TYPE, CB_SETCURSEL, gameType, 0);
	SendDlgItemMessage(server->hWndServer, IDC_COMBO_TRUST, CB_SETCURSEL, trust, 0);
	server->begin();
}

// ---- cleaning up ----

void closeEverything(){
	while(!bots.empty())
		delete bots.back();
	settle();
	for(size_t i = 0; i < programs.size(); i++){
		Program* p = programs[i];
		switchTo(p);
		if(IsWindow(p->hWndServer))
			sendTo(p, p->hWndServer, WM_CLOSE, 0, 0);
		if(IsWindow(p->hWndClient))
			sendTo(p, p->hWndClient, WM_CLOSE, 0, 0);
		if(IsWindow(p->hWndClientChat))
			sendTo(p, p->hWndClientChat, WM_CLOSE, 0, 0);
		settle();
	}
	while(!fakeWindows.dialogs.empty()){
		HWND dialog = fakeWindows.dialogs.back().hWnd;
		fakeWindows.dialogs.pop_back();
		DestroyWindow(dialog);
	}
	for(size_t i = 0; i < programs.size(); i++){
		if(IsWindow(programs[i]->hWndMain))
			sendTo(programs[i], programs[i]->hWndMain, WM_CLOSE, 0, 0);
	}
	settle();
	switchTo(NULL);
	for(size_t i = 0; i < programs.size(); i++)
		delete programs[i];
	programs.clear();
	fakeNetwork.reset();
	fakeWindows.reset();
}
