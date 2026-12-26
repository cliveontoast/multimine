#include "fake-windows.h"
#include "programs.h"
#undef SetWindowPos	// fakeSetWindowPos calls the real one

using namespace std;

FakeNetwork fakeNetwork;
FakeWindows fakeWindows;

// ---- the network ----

struct FakeSocket {
	SOCKET id;
	Program* program;	// the computer it is on
	SOCKET other;	// the other end
	string arrived;	// not read yet
	int port;
	bool listening;
	vector<SOCKET> callers;	// have connected, and are waiting to be accepted
	bool otherHasClosed;
	int brokenBecause;	// a WSA error number, or 0

	// what Windows has been asked to report, and where
	HWND hWnd;
	UINT message;
	long events;
	// Windows reports each of these once, until the program does something about it
	bool readReported, acceptReported, closeReported;
	bool connectWaiting, connectFailed, writeWaiting, isFull;
};

static map<SOCKET, FakeSocket> sockets;
static SOCKET nextSocket = 1000;
static SOCKET lastServed = 0;
static int lastError = 0;

static FakeSocket* find(SOCKET s){
	map<SOCKET, FakeSocket>::iterator i = sockets.find(s);
	return i == sockets.end() ? NULL : &i->second;
}

static int fail(int error){
	lastError = error;
	return SOCKET_ERROR;
}

static SOCKET newSocket(Program* program){
	FakeSocket s;
	s.id = nextSocket++;
	s.program = program;
	s.other = INVALID_SOCKET;
	s.port = 0;
	s.listening = s.otherHasClosed = false;
	s.brokenBecause = 0;
	s.hWnd = NULL;
	s.message = 0;
	s.events = 0;
	s.readReported = s.acceptReported = s.closeReported = false;
	s.connectWaiting = s.connectFailed = s.writeWaiting = s.isFull = false;
	sockets[s.id] = s;
	return s.id;
}

SOCKET fakeSocket(){
	return newSocket(currentProgram);
}

int fakeBind(SOCKET s, const sockaddr* address){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	int port = ntohs(((const sockaddr_in*)address)->sin_port);
	for(map<SOCKET, FakeSocket>::iterator i = sockets.begin(); i != sockets.end(); ++i){
		if(i->second.port == port)
			return fail(WSAEADDRINUSE);
	}
	me->port = port;
	return 0;
}

int fakeListen(SOCKET s){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	me->listening = true;
	return 0;
}

int fakeConnect(SOCKET s, const sockaddr* address){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	int port = ntohs(((const sockaddr_in*)address)->sin_port);
	me->connectWaiting = me->connectFailed = true;
	for(map<SOCKET, FakeSocket>::iterator i = sockets.begin(); i != sockets.end(); ++i){
		if(i->second.listening && i->second.port == port){
			me->other = newSocket(i->second.program);
			find(me->other)->other = s;
			i->second.callers.push_back(me->other);
			me->connectFailed = false;
			me->writeWaiting = true;
			break;
		}
	}
	return fail(WSAEWOULDBLOCK); // the answer comes later, as an event
}

SOCKET fakeAccept(SOCKET s, sockaddr* address, int* length){
	FakeSocket* me = find(s);
	if(me == NULL || me->callers.empty()){
		fail(me == NULL ? WSAENOTSOCK : WSAEWOULDBLOCK);
		return INVALID_SOCKET;
	}
	me->acceptReported = false;
	FakeSocket* caller = find(me->callers[0]);
	me->callers.erase(me->callers.begin());
	caller->hWnd = me->hWnd;
	caller->message = me->message;
	caller->events = me->events;
	caller->writeWaiting = true;
	sockaddr_in* from = (sockaddr_in*)address;
	memset(from, 0, sizeof(*from));
	from->sin_family = AF_INET;
	from->sin_addr.s_addr = htonl(INADDR_LOOPBACK);
	*length = sizeof(*from);
	return caller->id;
}

int fakeSend(SOCKET s, const char* data, int length){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	if(me->brokenBecause)
		return fail(me->brokenBecause);
	FakeSocket* other = find(me->other);
	if(other == NULL)
		return fail(me->otherHasClosed ? WSAECONNRESET : WSAENOTCONN);
	int room = fakeNetwork.roomPerSocket - (int)other->arrived.size();
	if(room <= 0){
		me->isFull = true;
		return fail(WSAEWOULDBLOCK);
	}
	length = min(length, min(room, fakeNetwork.mostPerSend));
	other->arrived.append(data, length);
	if(fakeNetwork.record)
		fakeNetwork.senders.push_back(s);
	return length;
}

int fakeRecv(SOCKET s, char* data, int length, int flags){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	if(me->arrived.empty()){
		if(me->brokenBecause)
			return fail(me->brokenBecause);
		if(me->otherHasClosed)
			return 0;
		me->readReported = false;
		return fail(WSAEWOULDBLOCK);
	}
	length = min(length, (int)me->arrived.size());
	memcpy(data, me->arrived.data(), length);
	if(flags & MSG_PEEK)
		return length;
	me->arrived.erase(0, length);
	me->readReported = false;
	FakeSocket* other = find(me->other);
	if(other != NULL && other->isFull){
		other->isFull = false;
		other->writeWaiting = true;
	}
	return length;
}

static void tellTheOtherEnd(FakeSocket* me){
	FakeSocket* other = find(me->other);
	if(other != NULL)
		other->otherHasClosed = true;
}

int fakeShutdown(SOCKET s){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	tellTheOtherEnd(me);
	return 0;
}

int fakeCloseSocket(SOCKET s){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	tellTheOtherEnd(me);
	sockets.erase(s);
	return 0;
}

int fakeAsyncSelect(SOCKET s, HWND hWnd, UINT message, long events){
	FakeSocket* me = find(s);
	if(me == NULL)
		return fail(WSAENOTSOCK);
	me->hWnd = hWnd;
	me->message = message;
	me->events = events;
	me->readReported = me->acceptReported = false; // Windows reports again what is still waiting
	return 0;
}

int fakeGetAddrInfo(const char* name, addrinfo** result){
	static addrinfo info;
	static sockaddr_in address;
	if(strcmp(name, "nowhere") == 0){
		fail(WSAHOST_NOT_FOUND);
		return WSAHOST_NOT_FOUND;
	}
	memset(&info, 0, sizeof(info));
	memset(&address, 0, sizeof(address));
	address.sin_family = AF_INET;
	address.sin_addr.s_addr = htonl(INADDR_LOOPBACK);
	info.ai_addr = (sockaddr*)&address;
	*result = &info;
	return 0;
}

int fakeGetLastError(){
	return lastError;
}

/** @return the next thing to report about this socket, or 0 */
static long nextEvent(FakeSocket* s, int* error){
	*error = 0;
	if(s->hWnd == NULL)
		return 0;
	if(s->connectWaiting && (s->events & FD_CONNECT)){
		s->connectWaiting = false;
		if(s->connectFailed)
			*error = WSAECONNREFUSED;
		return FD_CONNECT;
	}
	if(!s->callers.empty() && !s->acceptReported && (s->events & FD_ACCEPT)){
		s->acceptReported = true;
		return FD_ACCEPT;
	}
	if(!s->arrived.empty() && !s->readReported && (s->events & FD_READ)){
		s->readReported = true;
		return FD_READ;
	}
	if(s->writeWaiting && (s->events & FD_WRITE)){
		s->writeWaiting = false;
		return FD_WRITE;
	}
	if((s->otherHasClosed || s->brokenBecause) && s->arrived.empty() && !s->closeReported && (s->events & FD_CLOSE)){
		s->closeReported = true;
		*error = s->brokenBecause;
		return FD_CLOSE;
	}
	return 0;
}

bool FakeNetwork::deliverOne(){
	if(sockets.empty())
		return false;
	map<SOCKET, FakeSocket>::iterator i;
	if(anyOrder){
		orderSeed = orderSeed * 1103515245 + 12345;
		i = sockets.begin();
		advance(i, (orderSeed >> 16) % sockets.size());
	}
	else {
		i = sockets.upper_bound(lastServed);
	}
	for(size_t n = 0; n < sockets.size(); n++){
		if(i == sockets.end())
			i = sockets.begin();
		int error;
		long event = nextEvent(&i->second, &error);
		if(event != 0){
			SOCKET s = lastServed = i->first;
			HWND hWnd = i->second.hWnd;
			UINT message = i->second.message;
			switchTo(i->second.program);
			SendMessage(hWnd, message, (WPARAM)s, MAKELPARAM(event, error));
			return true;
		}
		++i;
	}
	return false;
}

void FakeNetwork::breakConnections(Program* program){
	vector<SOCKET> gone;
	for(map<SOCKET, FakeSocket>::iterator i = sockets.begin(); i != sockets.end(); ++i){
		if(i->second.program == program)
			gone.push_back(i->first);
	}
	for(size_t g = 0; g < gone.size(); g++)
		fakeCloseSocket(gone[g]);
}

void FakeNetwork::breakConnection(SOCKET s, int error){
	FakeSocket* me = find(s);
	if(me != NULL){
		me->brokenBecause = error;
		me->arrived.clear();
	}
}

int FakeNetwork::waiting(SOCKET s){
	FakeSocket* me = find(s);
	return me == NULL ? 0 : (int)me->arrived.size();
}

void FakeNetwork::reset(){
	sockets.clear();
	mostPerSend = roomPerSocket = 1000000;
	anyOrder = record = false;
	senders.clear();
	orderSeed = 1;
}

// ---- the rest of Windows ----

void FakeWindows::reset(){
	tickCount = 1000000;
	SetRect(&workArea, 0, 0, 1600, 1000);
	messageBoxes.clear();
	timers.clear();
	dialogs.clear();
	webPages.clear();
	foreground = capture = NULL;
}

bool FakeWindows::saw(const char* text){
	for(size_t i = 0; i < messageBoxes.size(); i++){
		if(messageBoxes[i].title.find(text) != string::npos || messageBoxes[i].text.find(text) != string::npos)
			return true;
	}
	return false;
}

FakeTimer* FakeWindows::timer(HWND hWnd, UINT id){
	for(size_t i = 0; i < timers.size(); i++){
		if(timers[i].hWnd == hWnd && timers[i].id == id)
			return &timers[i];
	}
	return NULL;
}

FakeDialog* FakeWindows::dialog(int id){
	for(size_t i = 0; i < dialogs.size(); i++){
		if(dialogs[i].id == id)
			return &dialogs[i];
	}
	return NULL;
}

int fakeShowMessageBox(const char* text, const char* title){
	FakeMessageBox box;
	box.text = text;
	box.title = title;
	fakeWindows.messageBoxes.push_back(box);
	return IDOK;
}

// The real one would stop here until the player closes the window.
INT_PTR fakeDialogBox(HINSTANCE, const char* resource, HWND parent, DLGPROC proc){
	FakeDialog d;
	d.id = (int)(INT_PTR)resource;
	d.program = currentProgram;
	d.hWnd = CreateDialogParam(GetModuleHandle(NULL), resource, parent, proc, 0);
	fakeWindows.dialogs.push_back(d);
	return IDOK;
}

BOOL fakeEndDialog(HWND hWnd){
	for(size_t i = 0; i < fakeWindows.dialogs.size(); i++){
		if(fakeWindows.dialogs[i].hWnd == hWnd){
			fakeWindows.dialogs.erase(fakeWindows.dialogs.begin() + i);
			return DestroyWindow(hWnd);
		}
	}
	return FALSE;
}

UINT_PTR fakeSetTimer(HWND hWnd, UINT_PTR id, UINT milliseconds){
	fakeKillTimer(hWnd, id);
	FakeTimer t;
	t.hWnd = hWnd;
	t.id = (UINT)id;
	t.milliseconds = milliseconds;
	fakeWindows.timers.push_back(t);
	return id;
}

BOOL fakeKillTimer(HWND hWnd, UINT_PTR id){
	for(size_t i = 0; i < fakeWindows.timers.size(); i++){
		if(fakeWindows.timers[i].hWnd == hWnd && fakeWindows.timers[i].id == id){
			fakeWindows.timers.erase(fakeWindows.timers.begin() + i);
			return TRUE;
		}
	}
	return FALSE;
}

// moves the window, but doesn't show it
BOOL fakeSetWindowPos(HWND hWnd, int x, int y, int width, int height){
	return SetWindowPos(hWnd, NULL, x, y, width, height, SWP_NOZORDER | SWP_NOACTIVATE);
}

BOOL fakeSystemParametersInfo(UINT what, void* result){
	if(what != SPI_GETWORKAREA)
		return FALSE;
	*(RECT*)result = fakeWindows.workArea;
	return TRUE;
}

BOOL fakeSetForegroundWindow(HWND hWnd){
	fakeWindows.foreground = hWnd;
	return TRUE;
}

HWND fakeSetCapture(HWND hWnd){
	HWND before = fakeWindows.capture;
	fakeWindows.capture = hWnd;
	return before;
}

BOOL fakeReleaseCapture(){
	fakeWindows.capture = NULL;
	return TRUE;
}

HINSTANCE fakeShellExecute(const char* page){
	fakeWindows.webPages.push_back(page);
	return (HINSTANCE)33; // more than 32 means that it worked
}
