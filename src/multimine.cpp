#include "multimine.h"

//Block firsttime(start, board);

HINSTANCE g_hInstance;

const char g_szClassName[] = "myWindowClass";
#define IDC_MAIN_EDIT	101
HBITMAP g_hbmBall = NULL;
char *poo = "pooooooooo";

DWORD dwStyle = WS_OVERLAPPEDWINDOW & ~WS_MAXIMIZEBOX & ~WS_THICKFRAME;
DWORD dwExStyle = WS_EX_WINDOWEDGE;
BOOL bMenu = TRUE;

GUI* gui;
GameControllerClient* gcc;
GameControllerServer* gcs;
GameController* gc;

Point* mousePosition;

int maxPlayers = 6;

DWORD g_crItems[] = {
	RGB(  0,   0,   0),	RGB( 64,   0,   0),	RGB(128,   0,   0),	RGB(128,  64,  64),	RGB(255,   0,   0),	RGB(255, 128, 128),
	RGB(255, 255, 128),	RGB(255, 255,   0),	RGB(255, 128,  64),	RGB(255, 128,   0),	RGB(128,  64,   0),	RGB(128, 128,   0),
	RGB(128, 128,  64),	RGB(  0,  64,   0),	RGB(  0, 128,   0),	RGB(  0, 255,   0),	RGB(128, 255,   0),	RGB(128, 255, 128),
	RGB(  0, 255, 128),	RGB(  0, 255,  64),	RGB(  0, 128, 128),	RGB(  0, 128,  64),	RGB(  0,  64,  64),	RGB(128, 128, 128),
	RGB( 64, 128, 128),	RGB(  0,   0, 128),	RGB(  0,   0, 255),	RGB(  0,  64, 128),	RGB(  0, 255, 255), RGB(128, 255, 255),
	RGB(  0, 128, 255),	RGB(  0, 128, 192),	RGB(128, 128, 255),	RGB(  0,   0, 160),	RGB(  0,   0,  64),	RGB(192, 192, 192),
	RGB( 64,   0,  64),	RGB( 64,   0,  64),	RGB(128,   0, 128),	RGB(128,   0,  64),	RGB(128, 128, 192),	RGB(255, 128, 192),
	RGB(255, 128, 255),	RGB(255,   0, 255), RGB(255,   0, 128),	RGB(128,   0, 255), RGB( 64,   0, 128),	RGB(255, 255, 255),
};

DWORD g_fgColor = 0xff0000;
DWORD g_bgColor = 0x00ff00;

void networkEvent(GameController* gc, LPARAM lParam, WPARAM wParam, UINT msg){
	try {
		if(WSAGETSELECTERROR(lParam) != 0){
			gc->net->incomingError(WSAGETSELECTERROR(lParam), WSAGETSELECTEVENT(lParam), (SOCKET)wParam, msg);
		}
		else {
			gc->net->incomingEvent(WSAGETSELECTEVENT(lParam), (SOCKET)wParam, msg);
		}
	}
	catch(MMPSocket::SocketException e){
		gcc->processErrorMessage(e);
	}
}

/**
 * Callback function of "player settings" dialog box.
 */
LRESULT CALLBACK playerSettings(HWND hdlg, UINT message, WPARAM wParam, LPARAM lparam)
{
	switch (message)
	{
	case WM_INITDIALOG:
		int nColor;
		for (nColor = 0; nColor < sizeof(g_crItems)/sizeof(DWORD); nColor++)
		{
			SendDlgItemMessage(hdlg, IDC_COLOUR, CB_ADDSTRING, 0, (LPARAM) g_crItems[nColor]);
			if (g_fgColor == g_crItems[nColor])
				SendDlgItemMessage(hdlg, IDC_COLOUR, CB_SETCURSEL, nColor, 0);
		}
		return TRUE;

	case WM_MEASUREITEM:
		LPMEASUREITEMSTRUCT lpmis; 
		lpmis = (LPMEASUREITEMSTRUCT) lparam; 
		lpmis->itemWidth = 10;
		lpmis->itemHeight = 22; 
		break;

	case WM_DRAWITEM:
		HDC hdc;
		RECT rc;
		COLORREF cr;
		HBRUSH hbrush, hbrHighlight, hbrBackground;

		DRAWITEMSTRUCT * pdis;

		pdis = (DRAWITEMSTRUCT *)lparam;
		hdc = pdis->hDC;
		rc = pdis->rcItem;

		// NULL object ?
		if (pdis->itemData == -1) return 0;
		// Brushes.
		hbrHighlight = CreateSolidBrush(0xFFFFFF - g_bgColor);
		hbrBackground = CreateSolidBrush(g_bgColor);

		switch (pdis->itemAction)
		{
		case ODA_DRAWENTIRE:
			switch (pdis->CtlID)
			{
			case IDC_COLOUR:
				rc = pdis->rcItem;
				cr = (COLORREF) pdis->itemData;
				FillRect(hdc, &rc, hbrBackground);
				InflateRect(&rc, -1, -1);
				hbrush = CreateSolidBrush((COLORREF)cr);
				FillRect(hdc, &rc, hbrush);
				DeleteObject(hbrush);
				FrameRect(hdc, &rc, (HBRUSH) GetStockObject(WHITE_BRUSH));
				break;
			}
			// *** FALL THROUGH ***
		case ODA_SELECT:
			rc = pdis->rcItem;
			if (pdis->itemState & ODS_SELECTED)
				hbrush = hbrHighlight;
			else 
				hbrush = hbrBackground;
			FrameRect(hdc, &rc, hbrush);
		case ODA_FOCUS:
			break;
		}
		DeleteObject(hbrHighlight);
		DeleteObject(hbrBackground);
		return 0;

	case WM_COMMAND:
		if (LOWORD(wParam) == IDOK) 
		{
			int i;
			i = SendDlgItemMessage(hdlg, IDC_COLOUR, CB_GETCURSEL, 0, 0L);
			g_fgColor = SendDlgItemMessage(hdlg, IDC_COLOUR, CB_GETITEMDATA, i, 0L);
			gui->changeMyColour((COLORREF)g_fgColor);
			EndDialog(hdlg, LOWORD(wParam));
			InvalidateRect(GetParent(hdlg), NULL, true);
			return TRUE;
		}
		else if (LOWORD(wParam) == IDCANCEL)
		{
			EndDialog(hdlg, LOWORD(wParam));
			return TRUE;
		}
		break;
	}
    return FALSE;
}

LRESULT CALLBACK WndProc(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam)
{
	int wmId, wmEvent;

	switch(msg)
	{
/*		HFONT hfDefault;
		HWND hEdit;
*/

		case WM_CREATE:

			gcs = new GameControllerServer(hWnd, maxPlayers);
			gcc = new GameControllerClient(hWnd, bMenu, dwStyle, dwExStyle, maxPlayers);
			gui = gcc->gui;

		break;
		
		case WM_COMMAND:
			wmId    = LOWORD(wParam); 
			wmEvent = HIWORD(wParam); 
			// Parse the menu selections:
			switch (wmId)
			{
			case IDM_CLIENT_PLAYERSETTINGS:
				DialogBox(g_hInstance, (LPCTSTR)IDD_PLAYERSETTINGS, hWnd, (DLGPROC) playerSettings);
				break;

			case IDM_GAME_EXIT:
			   SendMessage(hWnd, WM_CLOSE, wParam, lParam);
			   break;

			

			case NETWORK_ERROR:
				if(lParam != NULL){
					char* err_msg = (char*)lParam;
					MessageBox(hWnd, err_msg , "Network Error", MB_OK | MB_ICONERROR);
					delete err_msg;//
				}
				else {
					MessageBox(hWnd, "Unknown Network Error, seek councelling", "Network Error", MB_OK | MB_ICONINFORMATION);
				}
				break;
			default:
			   return DefWindowProc(hWnd, msg, wParam, lParam);
			}
			break;
		
		case WM_CLOSE:
			DestroyWindow(hWnd);
		break;
		case WM_PAINT:
		{
			// Just a note, never use a MessageBox from inside WM_PAINT
			// The box will cause more WM_PAINT messages and you'll probably end up
			// stuck in a loop

			gui->paint();


		}
		break;
		case WM_ERASEBKGND:
			return (LRESULT)1; // Say we handled it.
		
		case WM_DESTROY:
			
			DeleteObject(g_hbmBall);
			PostQuitMessage(0);
		break;
		case WM_LBUTTONDOWN:

			//if no other mouse buttons are down
			if( !(wParam & (MK_MBUTTON | MK_RBUTTON)) ){
				SetCapture(hWnd);
			}
			//if right mouse button is already down, simulate middle
			if(wParam & MK_RBUTTON){
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_middle_down, wParam & (MK_LBUTTON | MK_MBUTTON));
			}
			else{ //otherwise send a left mouse down
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_left_down, wParam & (MK_LBUTTON | MK_MBUTTON));
			}

		break;
		case WM_LBUTTONUP:

			//if other other mouse buttons are not down
			if( !(wParam & (MK_MBUTTON | MK_RBUTTON)) ){
				ReleaseCapture();
			}
			// if the right button is already down send middle up
			if( wParam & MK_RBUTTON){
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_middle_up, wParam & (MK_LBUTTON | MK_MBUTTON));
			}
			else { // otherwise send a left mouse up
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_left_up, wParam & (MK_LBUTTON | MK_MBUTTON));
			}

		break;
		case WM_MBUTTONDOWN:
			//IF NO OTHER mouse buttons are down
			if( !(wParam & (MK_LBUTTON | MK_RBUTTON)) ){
				SetCapture(hWnd);
			}
			//no matter what, send a left mouse down.
			gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_middle_down, wParam & (MK_LBUTTON | MK_MBUTTON));
		break;
		case WM_MBUTTONUP:
			//no matter what, send a middle mouse up
			gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_middle_up, wParam & (MK_LBUTTON | MK_MBUTTON));
			//if no other buttons are down
			if( !(wParam & (MK_LBUTTON | MK_RBUTTON)) ){
				ReleaseCapture();
			}
		break;
		case WM_RBUTTONDOWN:
			//if no other buttons are down
			if( !(wParam & (MK_LBUTTON | MK_MBUTTON)) ){
				SetCapture(hWnd);
			}
			//if left is already down, send middle down.
			if( wParam & MK_LBUTTON){
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_middle_down, wParam & (MK_LBUTTON | MK_MBUTTON));
			}
			else{ //otherwise send a right mouse down
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_right_down, wParam & (MK_LBUTTON | MK_MBUTTON));
			}

			break;
		case WM_RBUTTONUP:
			//if no other buttons are down
			if( !(wParam & (MK_LBUTTON | MK_MBUTTON)) ){
				ReleaseCapture();
			}
			//if left button is already down, send middle up
			if( wParam & MK_LBUTTON){
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_middle_up, wParam & (MK_LBUTTON | MK_MBUTTON));
			}
			else{ //otherwise send a right mouse up
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_right_up, wParam & (MK_LBUTTON | MK_MBUTTON));
			}
			break;

		case WM_MOUSEMOVE:

			if(wParam & MK_LBUTTON && !(wParam & (MK_MBUTTON | MK_RBUTTON) )){
				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_mouse_move, /*wParam & (*/MK_LBUTTON /*| MK_MBUTTON)*/);
			}
			if(wParam & MK_MBUTTON || wParam & (MK_LBUTTON | MK_RBUTTON)){

				gui->mouseEvent(MAKEPOINTS(lParam), GUI::ma_mouse_move, /*wParam & (MK_LBUTTON |*/ MK_MBUTTON/*)*/);
			}

			break;

		case CLIENT_MMPSOCKET_EVENT:
			networkEvent(gcc, lParam, wParam, msg);
			break;
		case SERVER_MMPSOCKET_EVENT: // fall through
		case SERVER_TEMPSOCK_EVENT:
		case SERVER_LISTENING_SOCKET_EVENT:
			networkEvent(gcs, lParam, wParam, msg);
			break;

		default:
			return DefWindowProc(hWnd, msg, wParam, lParam);
	}

	return 0; 
}

int WINAPI WinMain(HINSTANCE hInstance, HINSTANCE hPrevInstance,
	LPSTR lpCmdLine, int nCmdShow)
{
	WNDCLASSEX wc;
	HWND hWnd;
	MSG Msg;
	GdiplusStartupInput gdiplusStartupInput;
	ULONG_PTR           gdiplusToken;

	// Initialize GDI+.
	GdiplusStartup(&gdiplusToken, &gdiplusStartupInput, NULL);
	g_hInstance = hInstance;

	wc.cbSize		 = sizeof(WNDCLASSEX);
	wc.style		 = 0;
	wc.lpfnWndProc	 = WndProc;
	wc.cbClsExtra	 = 0;
	wc.cbWndExtra	 = 0;
	wc.hInstance	 = hInstance;
	wc.hIcon		 = LoadIcon(GetModuleHandle(NULL), MAKEINTRESOURCE(IDI_MINESWEEPER));
	wc.hCursor		 = LoadCursor(NULL, IDC_ARROW);
	wc.hbrBackground = (HBRUSH)(COLOR_3DFACE+1);
	wc.lpszMenuName  = MAKEINTRESOURCE(IDR_MENU1);;
	wc.lpszClassName = g_szClassName;
	wc.hIconSm		 = (HICON)LoadImage(GetModuleHandle(NULL), MAKEINTRESOURCE(IDI_MINESWEEPER), IMAGE_ICON, 16, 16, 0);;


	if(!RegisterClassEx(&wc))
	{
		MessageBox(NULL, "Window Registration Failed!", "Error!",
			MB_ICONEXCLAMATION | MB_OK);
		return 0;
	}

	hWnd = CreateWindowEx(
		dwExStyle,
		g_szClassName,
		"Multi-Mine",
		dwStyle,
		CW_USEDEFAULT, CW_USEDEFAULT, 300 , 300 ,
		NULL, NULL, hInstance, NULL);

	if(hWnd == NULL)
	{
		MessageBox(NULL, "Window Creation Failed!", "Error!",
			MB_ICONEXCLAMATION | MB_OK);
		return 0;
	}

	ShowWindow(hWnd, nCmdShow);
	UpdateWindow(hWnd);

	while(GetMessage(&Msg, NULL, 0, 0) > 0)
	{
		TranslateMessage(&Msg);
		DispatchMessage(&Msg);
	}

	GdiplusShutdown(gdiplusToken);

	return Msg.wParam;
}
