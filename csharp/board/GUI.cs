using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
	unsafe public class GUI
	{
		/** All the mouse actions that a GUI accepts and passes along, they should be pretty self
		*	explanatory.
		*/
		public enum Mouse_Action
		{
			ma_mouse_move,
			ma_left_down,
			ma_left_up,
			ma_middle_down,
			ma_middle_up,
			ma_right_down,
			ma_right_up,
		};

		public Pen* pen;	/**<	The Pen object that this BlockGUI uses to draw itself.
					*
	*****************
	*
	*	The pen object is usually created by the object that created this BlockGUI and any
	*	items that it would use to draw to the screen.
	*
	*************************************************************************/

		public Graphics* g_memory;	/**<	A pointer to a graphics pointer
					*
	*****************
	*
	*	This pointer holds the address of the pointer to a graphics object.
	*	The BlockGUI will use the graphics object to draw itself.
	*
	*************************************************************************/

		public Graphics* g;

		public Graphics* g_screen;

		//	SolidBrush* solidBrush;
		public Brush* brush;
		public HDC hdc;
		public HDC hdcMem;


		public HWND hWnd;
		public PAINTSTRUCT ps;

		public int thickShadow;// = 3;
		public int thinShadow;// = 1;
		public int normShadow;// = 2;

		public Color* cBg;//= new Color(Color.LightGray);
		public Color* cDark;// = new Color(Color.DarkGray);
		public Color* cLight;// = new Color(Color.White);

		public Color* cPlayer; /**< this will be moved later on i hope!!! meanwhile its the colour of the player */

		//	Point* start;//(9,9);
		public Point* brick;//(16,16);
		public Point* bricks;//(30, 16);
		public Point* board;//(thickShadow*2+bricks.X*brick.X, thickShadow*2+bricks.Y*brick.Y);

		public Point* pSmilie; /**< The point where the smilie display is located. */ // = new Point(start.X+normShadow+board.X/2, start.Y+6);

		public Point* pBombCounter; /**< The point where the bomb counter display is located. */

		public Point* pTimer; /**< The point where the timer displaye is located. */

		public Point* pTopbar; /**<	The point where the top bar begins. */

		public Point* clientArea;	/**< The total client area of the GUI, this means everything in the GUI!*/

		public Point* spacing;	/**< The spacing between the edge of the window on the right, and the space between 
					*	the top bar and minefield height. */

		public Digits* d;
		public SmilieGUI* sgui;
		public CellGUI* cellgui;


		public Topbar* tb;	/**< The top bar for the gui. */

		public DigitalDisplayGUI* tgui; /**< timer counter gui */

		public DigitalDisplayGUI* bgui; /**< bomb counter gui */

		public Point* mf_tl;	/**< the top left of the minefield */
		public Point* blockSize;	/**< the size of the cells in the minefield */

		public GameControllerClient* gcc; /**< The pointer to the game controller associated with this GUI */

		public MinefieldGUI* mfgui;

		public HBRUSH g_hbrBackground;

		public bool adjusted;

		private DWORD dwStyle; /**<	Specifies the window style of the window whose required size is to 
				   *	be calculated.
	****************
	*
	*	Note that you cannot specify the WS_OVERLAPPED style. 
	*	 
	*/

		private bool bMenu;	/**< Specifies whether the window has a menu.*/

		private Bitmap hbmMem;	/**< The bitmap of the GUI window held in memory. */
		private Bitmap hbmOld;	/**< The HDC's old bitmap... this needs to be saved so it can be 
						written back when the HDC is destroyed. */
		private HBRUSH hbrBkGnd;

		private DWORD dwExStyle;	/**< Specifies the extended window style of the window whose required 
						*	size is to be calculated, For more information, see CreateWindowEx. */

	/** Creates a GUI... dunno what else.. i'm sure there's more to it... but at the moment
	*	i'm the only one working on this project so documentation doesnt matter right?
	*	@param dwStyle Sets the GUI's dwStyle to this value.
	*	@param bMenu Sets the GUI's bMenu to this value.
	*	@param dwExStyle Sets the GUI's dwExStyle to this value.
	*/
		public GUI(HWND _hWnd, GameControllerClient* _gcc, bool _bMenu, DWORD _dwStyle, DWORD _dwExStyle){
			hWnd = _hWnd;
			gcc = _gcc;
			adjusted = false;
			tgui = 0;
			bgui = 0;

			bMenu = _bMenu;
			dwStyle = _dwStyle;
			dwExStyle = _dwExStyle;

			int temp = GetSysColor(COLOR_3DHILIGHT);
			cLight = new Color(GetRValue(temp), GetGValue(temp), GetBValue(temp));
			
			temp = GetSysColor(COLOR_3DFACE);
			cBg = new Color(GetRValue(temp), GetGValue(temp), GetBValue(temp));

			temp = GetSysColor(COLOR_3DSHADOW);
			cDark = new Color(GetRValue(temp), GetGValue(temp), GetBValue(temp));
			


			pSmilie = new Point();
			pBombCounter = new Point();
			pTimer = new Point();
			

			clientArea = new Point();


			thickShadow = 3;
			thinShadow = 1;
			normShadow = 2;

			pTopbar = new Point(9,9);
			
			spacing = new Point(5, 7);
			brick = new Point(16,16);
			bricks = new Point(30, 16);
	board = new Point(thickShadow*2+bricks->X*brick->X, thickShadow*2+bricks->Y*brick->Y);

	SolidBrush* solidBrush = new SolidBrush(*cBg);
	brush = solidBrush->Clone();
	pen = new Pen(*cLight);
	delete solidBrush;

			d = new Digits(this);
			cellgui = new CellGUI(this);

		//	These three variables really should be set using the setWindowStyle after the programs
		//	window has been created. who knows maybe later on in production the gui will be created
		//	before the window has actually been created. who knows :)


			dwStyle = WS_OVERLAPPEDWINDOW & ~WS_MAXIMIZEBOX & ~WS_THICKFRAME;
			dwExStyle = WS_EX_WINDOWEDGE;
			bMenu = true;
			
			cPlayer = new Color(Color.LightGreen);

			hdc = GetDC(hWnd);
			hdcMem = null;

			g_memory = null;
			g = null;

			ReleaseDC(hWnd, hdc);

		}


		~GUI(){
	delete cBg;
	delete cDark;
	delete cLight;
	delete brick;
	delete bricks;
	delete board;

	delete pSmilie;
	delete pBombCounter;
	delete pTimer;
	delete pTopbar;

	delete mf_tl;
	delete sgui;
	delete blockSize;
	delete mfgui;
	delete tgui;
	delete bgui;
	delete tb;

	//delete solidBrush;
	delete brush;
	delete pen;
	delete d;
	delete cellgui;
	delete clientArea;
	delete cPlayer;

	//Delete previous DC and HBITMAP
	delete g_memory;
			SelectObject(hdcMem, hbmOld);
			DeleteObject(hbmMem);
			DeleteDC(hdcMem);
			
		}

		public int paint(){

		//http://msdn.microsoft.com/library/default.asp?url=/library/en-us/dngdi/html/msdn_flicker.asp
		//
		//flicker free display tutorial
		  
	hdc = BeginPaint(hWnd, &ps);
			
			if(!adjusted){
				if(!adjustClientArea()){
			gcc->unableToDisplayMinefield();
					adjusted = true;
					return 1;
				}
		tb->setDisplayCoordinates();
				//g = new Graphics(hdc);
				
				g = g_memory;
		g->FillRectangle(brush, 0, 0, clientArea->X, clientArea->Y);
				
		pen->SetWidth(1);
		tgui->drawDigitalDisplayGUI();
		bgui->drawDigitalDisplayGUI();

		for(int i=0;i<(gcc->getmaxplayers()+1);i++){
			if(gcc->getplayer(i)->ddgui != NULL){
				gcc->getplayer(i)->ddgui->drawDigitalDisplayGUI();
					}
				}

		sgui->drawSmilie();
		mfgui->drawCells();
				adjusted = true;
		tb->drawBorder();

		pen->SetWidth(3);
		pen->SetColor(*cLight);
		g->DrawLine(pen, 1, 0, 1, clientArea->Y);
		g->DrawLine(pen, 0, 1, clientArea->X, 1);
		pen->SetWidth(1);
			}

			draw();
	//BitBlt(hdc, 0, 0, clientArea->X, clientArea->Y, hdcMem, 0, 0, SRCCOPY);
			
	EndPaint(hWnd, &ps);

			return 0;
		}

		public int draw(){
			hdc = GetDC(hWnd);
	BitBlt(hdc, 0, 0, clientArea->X, clientArea->Y, hdcMem, 0, 0, SRCCOPY);
			ReleaseDC(hWnd, hdc);
			return 0;
		}

		public void drawCells(List<Cell> list){
			int drawThreshhold = 10;
			g = g_memory;
	mfgui->drawCells(list);
	if(list->count > drawThreshhold){
				draw();
			}
			else{
				hdc = GetDC(hWnd);
				g = new Graphics(hdc);
		mfgui->drawCells(list);
		delete g;
				ReleaseDC(hWnd, hdc);
			}
			
		}

		public void redrawMinefieldCell(Point* cell){
			
			hdc = GetDC(hWnd);

			g = g_memory;
	mfgui->redrawCell(cell);
			
			g = new Graphics(hdc);
	mfgui->redrawCell(cell);
	delete g;
//	BitBlt(hdc, 0, 0, clientArea->X, clientArea->Y, hdcMem, 0, 0, SRCCOPY);
			
			ReleaseDC(hWnd, hdc);
		}

		public void redrawSmilie(){

			hdc = GetDC(hWnd);
			
			g = g_memory;
	sgui->drawSmilie();

			g = new Graphics(hdc);
	sgui->drawSmilie();
	delete g;
			
			ReleaseDC(hWnd, hdc);

		}

		public void redrawDigitalDisplayGUI(DigitalDisplayGUI* ddgui){
			
			hdc = GetDC(hWnd);

			g = g_memory;
	ddgui->drawDigitalDisplayGUI();
			
			g = new Graphics(hdc);
	ddgui->drawDigitalDisplayGUI();
	delete g;

			ReleaseDC(hWnd, hdc);

		}

		public bool mouseEvent(POINTS p, GUI.Mouse_Action mouse_action, int button_state){
	Point* q = new Point(p.x, p.y);
	gcc->mouseEventSmilie(sgui->pointInSmilie(&p), mouse_action, button_state);
	gcc->mouseEventMinefield(0, mfgui->getCellFromPoint(q), mouse_action, button_state);
	delete q;
			return true;
		}

		public bool addSmilie(Smilie* s){
			sgui = new SmilieGUI(this, pSmilie, cLight, cDark, cBg, s);
			return true;
		}

		public bool addMinefield(Minefield* mf){
			mf_tl = new Point(50,50);
			blockSize = new Point(16,16);
			mfgui = new MinefieldGUI(this, mf, mf_tl, cDark, cLight, thickShadow,
					blockSize, cLight, cDark, normShadow, thinShadow);
			return true;
		}

		public bool addTimer(DigitalDisplay* t){
			if (tgui)
				//delete tgui;
				*tgui = null;
			tgui = new DigitalDisplayGUI(this, pTimer, cDark, cLight, thinShadow, cPlayer, d, t);
			return true;
		}

		public bool addBombCounter(DigitalDisplay* t){
			if (bgui)
				//delete bgui;
				*bgui = null;
			bgui = new DigitalDisplayGUI(this, pBombCounter, cDark, cLight, thinShadow, cPlayer, d, t);
			return true;
		}

		public bool addTopbar(){
			tb = new Topbar(this, tgui, bgui, sgui, pTopbar, cDark, cLight, 2);
			return true;
		}


		public bool adjustClientArea(){
			//get the right size of the client area	
	int tbmin = tb->getMinWidth();
	int mfmin = mfgui->fieldSize_plusBorder->X;
			int minwidth = MAX(tbmin,mfmin);
	tb->size->X = minwidth;
	tb->size->Y = tb->getMinHeight(tb->size->X);
			
	mf_tl->X = pTopbar->X;
	mf_tl->Y = pTopbar->Y + tb->size->Y + spacing->Y;
			
	clientArea->X = pTopbar->X + tb->size->X + spacing->X;
	clientArea->Y = pTopbar->Y + tb->size->Y + spacing->Y + mfgui->fieldSize_plusBorder->Y + spacing->X; //please note that this last spacing->X is in fact correct.. and it SHOULD NOT be a Y
			
			if(!adjustWindowSize())
				return false;

			LPRECT lpRect = new RECT();
			GetClientRect(hWnd, lpRect);

			
			//Delete previous DC and HBITMAP
			SelectObject(hdcMem, hbmOld);
			DeleteObject(hbmMem);
			DeleteDC(hdcMem);
			
			//Create a compatible DC.
			hdcMem = CreateCompatibleDC(hdc);

			SelectObject(hdcMem, hbmOld);
			DeleteObject(hbmMem);
			// Create a bitmap big enough for our client rectangle.
			hbmMem = CreateCompatibleBitmap(hdc, clientArea.X, clientArea.Y);
			
			// Select the bitmap into the off-screen DC.
			hbmOld = (HBITMAP)SelectObject(hdcMem, hbmMem);
		 
			Size lpSize = new Size();
			GetBitmapDimensionEx(hbmMem, lpSize);

			// Erase the background.
			hbrBkGnd = CreateSolidBrush(GetSysColor(COLOR_3DFACE));
			FillRect(hdcMem, lpRect, hbrBkGnd);
			DeleteObject(hbrBkGnd);
			
	delete lpRect;
	delete g_memory;
			g_memory = new Graphics(hdcMem);
			
			return true;
		}

	/** Adjusts the window Size by using the dwStyle, bMenu, dwExStyle, minefield, and 
	*	the desired client area.
	*	@return True if the window changes size, false otherwise.
	*/
		public bool adjustWindowSize(){
			Rectangle lpRect;
			
	GetWindowRect(hWnd, &lpRect);
			
			Point topleft;
			topleft.x = lpRect.left;
			topleft.y = lpRect.top;

			lpRect.left += GetSystemMetrics(SM_CXFIXEDFRAME);

			lpRect.top +=	GetSystemMetrics(SM_CXFIXEDFRAME) +	// border
							GetSystemMetrics(SM_CYSIZE) +		// title bar
							GetSystemMetrics(SM_CYBORDER) +		// space between title and menu
							GetSystemMetrics(SM_CYMENU);		// menu
							
	lpRect.bottom = lpRect.top+clientArea->Y;
	lpRect.right = lpRect.left+clientArea->X;
			
		 	Rectangle workArea;
	SystemParametersInfo(SPI_GETWORKAREA, 0, &workArea, 0); 

	BOOL blingblong = AdjustWindowRectEx(&lpRect, dwStyle, bMenu, dwExStyle);	
			//ShowWindow(hWnd, SW_RESTORE);

			topleft.x = MAX(workArea.left,MIN(topleft.x,workArea.right-(lpRect.right-lpRect.left)));
			topleft.y = MAX(workArea.top,MIN(topleft.y,workArea.bottom-(lpRect.bottom-lpRect.top)));
			
			if(		topleft.x < workArea.left 
				||	topleft.y < workArea.top
				||	lpRect.right - lpRect.left > workArea.right
				||	lpRect.bottom - lpRect.top > workArea.bottom)
				return false;

			ShowWindow(hWnd, SW_RESTORE);

			SetWindowPos(hWnd, HWND_TOP, 
				topleft.x,
				topleft.y,
				lpRect.right - lpRect.left, 
				lpRect.bottom - lpRect.top, 
				SWP_SHOWWINDOW);
			return true;
		}

		public void changeMyColour(COLORREF colour){
	gcc->players[0].colour->SetFromCOLORREF(colour);
			//communicate this to the network instead of tihs
	redrawDigitalDisplayGUI(gcc->players[0].ddgui);
		}
	}
}
