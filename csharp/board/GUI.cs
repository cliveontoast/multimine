using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class GUI
	{
		/** All the mouse actions that a GUI accepts and passes along, they should be pretty self
		*	explanatory.
		*/
		public enum Mouse_Action : int
		{
			ma_mouse_move,
			ma_left_down,
			ma_left_up,
			ma_middle_down,
			ma_middle_up,
			ma_right_down,
			ma_right_up,
		};

		public Pen pen;	/**<	The Pen object that this BlockGUI uses to draw itself.
					*
	*****************
	*
	*	The pen object is usually created by the object that created this BlockGUI and any
	*	items that it would use to draw to the screen.
	*
	*************************************************************************/

		//public Graphics g_memory;	
		/**<	A pointer to a graphics pointer
					*
	*****************
	*
	*	This pointer holds the address of the pointer to a graphics object.
	*	The BlockGUI will use the graphics object to draw itself.
	*
	*************************************************************************/

		//public Graphics g;

		//public Graphics g_screen;

		//	SolidBrush* solidBrush;
		public Brush brush;
		public IForm topForm;

		public int thickShadow = 3;
		public int thinShadow = 1;
		public int normShadow = 2;

		public Color cBg;//= new Color(Color.LightGray);
		public Color cDark;// = new Color(Color.DarkGray);
		public Color cLight;// = new Color(Color.White);

		public Color cPlayer; /**< this will be moved later on i hope!!! meanwhile its the colour of the player */

		//	Container<Point> start;//(9,9);
		public Container<Point> brick;//(16,16);
		public Container<Point> bricks;//(30, 16);
		public Container<Point> board;//(thickShadow*2+bricks.X*brick.X, thickShadow*2+bricks.Y*brick.Y);

		public Container<Point> pSmilie; /**< The point where the smilie display is located. */ // = new Point(start.X+normShadow+board.X/2, start.Y+6);

		public Container<Point> pBombCounter; /**< The point where the bomb counter display is located. */

		public Container<Point> pTimer; /**< The point where the timer displaye is located. */

		public Container<Point> pTopbar; /**<	The point where the top bar begins. */

		public Container<Point> clientArea;	/**< The total client area of the GUI, this means everything in the GUI!*/

		public Container<Point> spacing;	/**< The spacing between the edge of the window on the right, and the space between 
					*	the top bar and minefield height. */

		public Digits d;
		public SmilieGUI sgui;
		public CellGUI cellgui;


		public Topbar tb;	/**< The top bar for the gui. */

		public DigitalDisplayGUI timerDisplay; /**< timer counter gui */

		public DigitalDisplayGUI bombDisplay; /**< bomb counter gui */

		public Container<Point> mf_tl;	/**< the top left of the minefield */
		public Container<Size> blockSize;	/**< the size of the cells in the minefield */

		public GameControllerClient gcc; /**< The pointer to the game controller associated with this GUI */

		public MinefieldGUI mfgui;

		public bool adjusted;

		private bool bMenu;	/**< Specifies whether the window has a menu.*/

	/** Creates a GUI... dunno what else.. i'm sure there's more to it... but at the moment
	*	i'm the only one working on this project so documentation doesnt matter right?
	*	@param dwStyle Sets the GUI's dwStyle to this value.
	*	@param bMenu Sets the GUI's bMenu to this value.
	*	@param dwExStyle Sets the GUI's dwExStyle to this value.
	*/
		public GUI(IForm form, GameControllerClient _gcc, bool _bMenu){
			this.topForm = form;

			adjusted = false;
			timerDisplay = null;
			bombDisplay = null;

			gcc = _gcc;

			bMenu = _bMenu;
			
			cLight = SystemColors.ButtonHighlight;
			cBg = SystemColors.ButtonFace;
			cDark = SystemColors.ButtonShadow;

			pSmilie = new Container<Point>(new Point());

			pBombCounter = new Container<Point>(new Point());

			pTimer = new Container<Point>(new Point());

			clientArea = new Container<Point>(new Point());

			thickShadow = 3;
			thinShadow = 1;
			normShadow = 2;

			pTopbar = new Container<Point>(new Point(9,9 + topForm.MenuHeight));

			spacing = new Container<Point>(new Point(5,7));

			brick = new Container<Point>(new Point(16,16));
			bricks = new Container<Point>(new Point(30,16));

			board = new Container<Point>(new Point(thickShadow * 2 + bricks.value.X * brick.value.X, thickShadow * 2 + bricks.value.Y * brick.value.Y));

			SolidBrush solidBrush = new SolidBrush(cBg);
			brush = (SolidBrush)solidBrush.Clone();
			pen = new Pen(cLight);
			solidBrush = null;

			d = new Digits(this);
			cellgui = new CellGUI(this);

		//	These three variables really should be set using the setWindowStyle after the programs
		//	window has been created. who knows maybe later on in production the gui will be created
		//	before the window has actually been created. who knows :)


			//dwStyle = WS_OVERLAPPEDWINDOW & ~WS_MAXIMIZEBOX & ~WS_THICKFRAME;
			//dwExStyle = WS_EX_WINDOWEDGE;
			//bMenu = true;
			
			cPlayer = Color.LightGreen;

			//hdc = g.GetHdc();
			//hdcMem = null;

			//g_memory = null;
			//g = null;
			

			//ReleaseDC(hWnd, hdc);

		}


		~GUI(){
	//delete cBg;
	//delete cDark;
	//delete cLight;
	//delete brick;
	//delete bricks;
	//delete board;

	//delete pSmilie;
	//delete pBombCounter;
	//delete pTimer;
	//delete pTopbar;

	//delete mf_tl;
	//delete sgui;
	//delete blockSize;
	//delete mfgui;
	//delete tgui;
	//delete bgui;
	//delete tb;

	////delete solidBrush;
	//delete brush;
	//delete pen;
	//delete d;
	//delete cellgui;
	//delete clientArea;
	//delete cPlayer;

	////Delete previous DC and HBITMAP
	//delete g_memory;
			//SelectObject(hdcMem, hbmOld);
			//DeleteObject(hbmMem);
			//DeleteDC(hdcMem);
			
		}

		public int paint(Graphics g)
		{
			object obj = new object();
			//if (gcc != null && gcc.net != null && gcc.net.socketMessages != null)
			//    obj = gcc.net.socketMessages;
			lock (obj)
			{
				//http://msdn.microsoft.com/library/default.asp?url=/library/en-us/dngdi/html/msdn_flicker.asp
				//
				//flicker free display tutorial

				//hdc = BeginPaint(hWnd, &ps);

				//if (!adjusted)
				//{
				if (!adjustClientArea(g))
				{
					gcc.unableToDisplayMinefield(g);
					adjusted = true;
					return 1;
				}
				tb.setDisplayCoordinates();

				g.FillRectangle(brush, 0, 0, clientArea.value.X, clientArea.value.Y);

				pen.Width = 1;
				timerDisplay.drawDigitalDisplayGUI(g);
				bombDisplay.drawDigitalDisplayGUI(g);

				for (int i = 0; i < (gcc.getmaxplayers() + 1); i++)
				{
					if (gcc.getplayer(i).ddgui != null)
					{
						gcc.getplayer(i).ddgui.drawDigitalDisplayGUI(g);
					}
				}

				sgui.drawSmilie(g);
				mfgui.drawCells(g);
				//adjusted = true;
				tb.drawBorder(g);

				pen.Width = 3;
				pen.Color = cLight;
				g.DrawLine(pen, 1, 0, 1, clientArea.value.Y);
				g.DrawLine(pen, 0, 1 + topForm.MenuHeight, clientArea.value.X, 1 + topForm.MenuHeight);
				pen.Width = 1;
				//}
				return 0;
			}
		}

		//public int draw()
		//{
			//hdc = GetDC(hWnd);
			//BitBlt(hdc, 0, 0, clientArea.value.X, clientArea.value.Y, hdcMem, 0, 0, SRCCOPY);
			//ReleaseDC(hWnd, hdc);
		//    return 0;
		//}

		public void drawCells(Graphics g, List<Point> list)
		{
			//int drawThreshhold = 10;
			mfgui.drawCells(g, list);
			//if (list.Count > drawThreshhold)
			//{
			//    draw();
			//}
			//else
			//{
				//mfgui.drawCells(list);
			//}

		}

		public void redrawMinefieldCell(Graphics g, Point cell)
		{

			//hdc = GetDC(hWnd);

			//g = g_memory;
			mfgui.redrawCell(g, cell);

			//g = new Graphics(hdc);
			//mfgui.value.redrawCell(cell);
			//delete g;
			////	BitBlt(hdc, 0, 0, clientArea.value.X, clientArea.value.Y, hdcMem, 0, 0, SRCCOPY);

			//ReleaseDC(hWnd, hdc);
		}

		public void redrawSmilie()
		{
			topForm.BeginInvokeDrawGraphicsMethod(redrawSmilie);
		}
		
		public void redrawSmilie(Graphics g)
		{

			//hdc = GetDC(hWnd);

			//g = g_memory;
			sgui.drawSmilie(g);

			//g = new Graphics(hdc);
			//sgui.value.drawSmilie();
			//delete g;

			//ReleaseDC(hWnd, hdc);

		}

		public void redrawDigitalDisplayGUI(Graphics g, DigitalDisplayGUI ddgui)
		{

			//hdc = GetDC(hWnd);

			//g = g_memory;
			ddgui.drawDigitalDisplayGUI(g);

			//g = new Graphics(hdc);
			//ddgui.value.drawDigitalDisplayGUI();
			//delete g;

			//ReleaseDC(hWnd, hdc);

		}

		public bool mouseEvent(Point p, Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state){
			Container<Point> q = new Container<Point>(new Point(p.X, p.Y));
			topForm.BeginInvokeMouseEvent(mouseEvent, p, mouse_action, button_state, q);
			return true;
		}

		public delegate void mouseEventDelegate(Point p, Graphics g, Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state, Container<Point> q);
		private void mouseEvent(Point p, Graphics g, Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state, Container<Point> q)
		{
			gcc.mouseEventSmilie(g, sgui.pointInSmilie(p), mouse_action, button_state);
			gcc.mouseEventMinefield(g, 0, mfgui.getCellFromPoint(q), mouse_action, button_state);
		}

		public bool addSmilie(Smilie s){
			sgui = new SmilieGUI(this, pSmilie, cLight, cDark, cBg, s);
			return true;
		}

		public bool addMinefield(Minefield mf){
			mf_tl = new Container<Point>(new Point(50, 50));
			blockSize = new Container<Size>(new Size(16, 16));
			mfgui = new MinefieldGUI(this, mf, mf_tl, cDark, cLight, thickShadow,
					blockSize, cLight, cDark, normShadow, thinShadow);
			return true;
		}

		public bool addTimer(DigitalDisplay t){
			if (timerDisplay != null)
				//delete tgui;
				timerDisplay = null;
			timerDisplay = new DigitalDisplayGUI(this, pTimer, cDark, cLight, thinShadow, cPlayer, d, t);
			return true;
		}

		public bool addBombCounter(DigitalDisplay t){
			if (bombDisplay != null)
				//delete bgui;
				bombDisplay = null;
			bombDisplay = new DigitalDisplayGUI(this, pBombCounter, cDark, cLight, thinShadow, cPlayer, d, t);
			return true;
		}

		public bool addTopbar(){
			tb = new Topbar(this, timerDisplay, bombDisplay, sgui, pTopbar, cDark, cLight, 2, gcc.players);
			tb.players = gcc.players;
			return true;
		}

		public bool adjustClientArea(Graphics g){
			//get the right size of the client area	
			tb.topLeft.value.Y = 9 + topForm.MenuHeight;
			int tbmin = tb.getMinWidth();
			int mfmin = mfgui.fieldSize_plusBorder.value.Width;
			int minwidth = f<int>.MAX(tbmin, mfmin);
			tb.size.value.Width = minwidth;
			tb.size.value.Height = tb.getMinHeight(tb.size.value.Width);

			mf_tl.value.X = pTopbar.value.X;
			mf_tl.value.Y = pTopbar.value.Y + tb.size.value.Height + spacing.value.Y;

			clientArea.value.X = pTopbar.value.X + tb.size.value.Width + spacing.value.X;
			clientArea.value.Y = pTopbar.value.Y + tb.size.value.Height + spacing.value.Y + mfgui.fieldSize_plusBorder.value.Height + spacing.value.X; //please note that this last spacing.value.X is in fact correct.. and it SHOULD NOT be a Y

			if (!adjustWindowSize())
				return false;

			Rectangle clientRectangle = topForm.GetClientRectangle();

			//Delete previous DC and HBITMAP
			//SelectObject(hdcMem, hbmOld);
			//DeleteObject(hbmMem);
			//DeleteDC(hdcMem);

			//Create a compatible DC.
			//hdcMem = CreateCompatibleDC(hdc);

			//SelectObject(hdcMem, hbmOld);
			//DeleteObject(hbmMem);
			// Create a bitmap big enough for our client rectangle.
			//hbmMem = CreateCompatibleBitmap(hdc, clientArea.X, clientArea.Y);

			// Select the bitmap into the off-screen DC.
			//hbmOld = (HBITMAP)SelectObject(hdcMem, hbmMem);

			//Size lpSize = new Size();
			//GetBitmapDimensionEx(hbmMem, lpSize);

			// Erase the background.
			//hbrBkGnd = CreateSolidBrush(GetSysColor(COLOR_3DFACE));
			g.FillRectangle(new SolidBrush(SystemColors.ButtonFace), clientRectangle);
			//DeleteObject(hbrBkGnd);

			//delete lpRect;
			//delete g_memory;
			//g_memory = new Graphics(hdcMem);
			
			return true;
		}

	/** Adjusts the window Size by using the dwStyle, bMenu, dwExStyle, minefield, and 
	*	the desired client area.
	*	@return True if the window changes size, false otherwise.
	*/
		public bool adjustWindowSize(){
	        //Rectangle lpRect;
	
			//topForm.GetClientRectangle
	//GetWindowRect(hWnd, &lpRect);
			
	//        Point topleft;
	//        topleft.x = lpRect.left;
	//        topleft.y = lpRect.top;

	//        lpRect.left += GetSystemMetrics(SM_CXFIXEDFRAME);

	//        lpRect.top +=	GetSystemMetrics(SM_CXFIXEDFRAME) +	// border
	//                        GetSystemMetrics(SM_CYSIZE) +		// title bar
	//                        GetSystemMetrics(SM_CYBORDER) +		// space between title and menu
	//                        GetSystemMetrics(SM_CYMENU);		// menu
							
	//lpRect.bottom = lpRect.top+clientArea.value.Y;
	//lpRect.right = lpRect.left+clientArea.value.X;
			
	//        Rectangle workArea;
	//SystemParametersInfo(SPI_GETWORKAREA, 0, &workArea, 0); 

	//BOOL blingblong = AdjustWindowRectEx(&lpRect, dwStyle, bMenu, dwExStyle);	
	//        //ShowWindow(hWnd, SW_RESTORE);

	//        topleft.x = MAX(workArea.left,MIN(topleft.x,workArea.right-(lpRect.right-lpRect.left)));
	//        topleft.y = MAX(workArea.top,MIN(topleft.y,workArea.bottom-(lpRect.bottom-lpRect.top)));
			
	//        if(		topleft.x < workArea.left 
	//            ||	topleft.y < workArea.top
	//            ||	lpRect.right - lpRect.left > workArea.right
	//            ||	lpRect.bottom - lpRect.top > workArea.bottom)
	//            return false;

	//        ShowWindow(hWnd, SW_RESTORE);

	//        SetWindowPos(hWnd, HWND_TOP, 
	//            topleft.x,
	//            topleft.y,
	//            lpRect.right - lpRect.left, 
	//            lpRect.bottom - lpRect.top, 
	//            SWP_SHOWWINDOW);
			return true;
		}

		public void changeMyColour(Graphics g, Color colour){
			gcc.players[0].colour = colour;
	//        //communicate this to the network instead of tihs
			redrawDigitalDisplayGUI(g, gcc.players[0].ddgui);
		}
	}
}
