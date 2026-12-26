/** The game talks to Windows: it opens windows, sends messages over the network, sets timers
*	and shows message boxes. The tests build the game's own source files, unchanged, but this
*	file is read before each of them, and it points a few of those Windows functions at the
*	stand-ins in fake-windows.cpp.
*
*	With them, a whole network of players fits in one program, nothing appears on the screen,
*	nobody has to press OK, and 5 seconds can pass at once.
*/
#ifndef FAKE_WINDOWS_H
#define FAKE_WINDOWS_H

// The real functions first, so that the names below are only changed in the game.
#include <math.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <time.h>
#include <winsock2.h>
#include <windows.h>
#include <ws2tcpip.h>
#include <gdiplus.h>
#include <algorithm>
#include <functional>
#include <iostream>
#include <map>
#include <sstream>
#include <string>
#include <vector>

struct Program;

// ---- the network ----

SOCKET fakeSocket();
int fakeBind(SOCKET s, const sockaddr* address);
int fakeListen(SOCKET s);
int fakeConnect(SOCKET s, const sockaddr* address);
SOCKET fakeAccept(SOCKET s, sockaddr* address, int* length);
int fakeSend(SOCKET s, const char* data, int length);
int fakeRecv(SOCKET s, char* data, int length, int flags);
int fakeShutdown(SOCKET s);
int fakeCloseSocket(SOCKET s);
int fakeAsyncSelect(SOCKET s, HWND hWnd, UINT message, long events);
int fakeGetAddrInfo(const char* name, addrinfo** result);
int fakeGetLastError();

/** Settings and controls that the tests use */
struct FakeNetwork {
	int mostPerSend;	/**< a longer message goes out in pieces */
	int roomPerSocket;	/**< a connection that nobody reads from fills up after this many bytes */
	bool anyOrder;	/**< deliver to the computers in a random order, instead of taking turns */
	unsigned int orderSeed;
	bool record;	/**< keep a list of who sends */
	std::vector<SOCKET> senders;

	/** Hands over one event, like "a message has arrived". @return false if nothing is waiting */
	bool deliverOne();
	/** Every connection of this program breaks, as if its computer was switched off */
	void breakConnections(Program* program);
	void breakConnection(SOCKET s, int error);
	/** Is some data on its way to this socket? */
	int waiting(SOCKET s);
	void reset();
};
extern FakeNetwork fakeNetwork;

// ---- the rest of Windows ----

struct FakeMessageBox {
	std::string title, text;
};
struct FakeTimer {
	HWND hWnd;
	UINT id, milliseconds;
};
struct FakeDialog {
	HWND hWnd;
	int id;
	Program* program;
};

struct FakeWindows {
	DWORD tickCount;
	RECT workArea;	/**< the part of the screen that windows can use */
	std::vector<FakeMessageBox> messageBoxes;
	std::vector<FakeTimer> timers;
	std::vector<FakeDialog> dialogs;	/**< open windows that the game waits for, like "Player Settings" */
	std::vector<std::string> webPages;	/**< opened in the browser */
	HWND foreground;
	HWND capture;	/**< the window that gets the mouse, wherever it is */

	void reset();
	bool saw(const char* text);	/**< did a message box have this in its title or its text? */
	FakeTimer* timer(HWND hWnd, UINT id);
	FakeDialog* dialog(int id);
};
extern FakeWindows fakeWindows;

int fakeShowMessageBox(const char* text, const char* title);
INT_PTR fakeDialogBox(HINSTANCE instance, const char* resource, HWND parent, DLGPROC proc);
BOOL fakeEndDialog(HWND hWnd);
UINT_PTR fakeSetTimer(HWND hWnd, UINT_PTR id, UINT milliseconds);
BOOL fakeKillTimer(HWND hWnd, UINT_PTR id);
BOOL fakeSetWindowPos(HWND hWnd, int x, int y, int width, int height);
BOOL fakeSystemParametersInfo(UINT what, void* result);
BOOL fakeSetForegroundWindow(HWND hWnd);
HWND fakeSetCapture(HWND hWnd);
BOOL fakeReleaseCapture();
HINSTANCE fakeShellExecute(const char* page);

// ---- from here on, the names mean the stand-ins ----

#define socket(family, type, protocol) fakeSocket()
#define bind(s, address, length) fakeBind(s, address)
#define listen(s, backlog) fakeListen(s)
#define connect(s, address, length) fakeConnect(s, address)
#define accept(s, address, length) fakeAccept(s, address, length)
#define send(s, data, length, flags) fakeSend(s, data, length)
#define recv(s, data, length, flags) fakeRecv(s, data, length, flags)
#define shutdown(s, how) fakeShutdown(s)
#define closesocket(s) fakeCloseSocket(s)
#define setsockopt(s, level, name, value, length) 0
#define WSAAsyncSelect(s, hWnd, message, events) fakeAsyncSelect(s, hWnd, message, events)
#define getaddrinfo(name, port, hints, result) fakeGetAddrInfo(name, result)
#define WSAGetLastError() fakeGetLastError()

#undef MessageBox
#define MessageBox(hWnd, text, title, type) fakeShowMessageBox(text, title)
#undef DialogBox
#define DialogBox(instance, resource, parent, proc) fakeDialogBox(instance, (const char*)(resource), parent, (DLGPROC)(proc))
#define EndDialog(hWnd, result) fakeEndDialog(hWnd)
#define ShowWindow(hWnd, how) TRUE
#define SetWindowPos(hWnd, after, x, y, width, height, flags) fakeSetWindowPos(hWnd, x, y, width, height)
#undef SystemParametersInfo
#define SystemParametersInfo(what, number, result, flags) fakeSystemParametersInfo(what, result)
#define SetForegroundWindow(hWnd) fakeSetForegroundWindow(hWnd)
#define SetCapture(hWnd) fakeSetCapture(hWnd)
#define ReleaseCapture() fakeReleaseCapture()
#define SetTimer(hWnd, id, milliseconds, proc) fakeSetTimer(hWnd, id, milliseconds)
#define KillTimer(hWnd, id) fakeKillTimer(hWnd, id)
#define GetTickCount() (fakeWindows.tickCount)
#undef ShellExecute
#define ShellExecute(hWnd, verb, page, parameters, folder, how) fakeShellExecute(page)

// the tests have their own way to start
#define WinMain theGamesOwnWinMain

#endif
