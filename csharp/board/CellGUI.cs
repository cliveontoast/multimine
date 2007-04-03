using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
/** Holds all the bitmaps for drawing the middle parts of cells. 
*	Draws them to the screen on request.
*	Removes them from the screen on request.
*	You should create one of these in your minefield game.
*/
	unsafe public class CellGUI
	{
	GUI gui; /**<	A pointer to the GUI object that holds all drawing objects */
	Bitmap[]	pictures = new Bitmap[11];	/**< The array where the pictures.
								*
		*************************
		*
		*	Position 1 to 9 holds the bitmaps for their respective number.
	*	<br>Position CellGUI::bomb holds... you guessed it, the bomb. 
	*	<br>Position CellGUI::flagged holds...yup, the flag bitmap.
	*	<br>Position CellGUI::falseBomb... holds the falseBomb bitmap.
		*
		**/

		public static int bomb = 9;	/**< The number of the bomb bitmap in the pictures array */
		public static int flag = 0;	/**< The number of the flag bitmap in the pictures array */
		public static int falseBomb = 10;	/**< The number of the false bomb bitmap in the pictures array */

		public static Point pNumber = new Point(3,3);	/**<	Where to draw the numbers, relative to the start of the cell. */
		public static Point pBomb = new Point(2,2);	/**<	Where to draw the bomb, relative to the start of the cell. */
		public static Point pFlag = new Point(4,3);	/**<	Where to draw the flag, relative to the start of the cell. */

		public static Color cBg = new Color(0xff00ff00);	/**<	The background colour of the bitmap images loaded from the file. 
							*	This is then turned into a colourless Color when drawn.	*/
		public static Color cPlayer = new Color(Color.Red);	/**<	The player colour of the bitmap images loaded from the file.
								**		This is then turned into the right colour when drawn. */

	/** Reads all the bitmaps required for drawing the cells into memory. 
	*	
	*/
		public CellGUI(GUI _gui){
			gui = _gui;
			
			HBITMAP temp;

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_FLAG));
			pictures[flag] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_ONE));
			pictures[1] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_TWO));
			pictures[2] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_THREE));
			pictures[3] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_FOUR));
			pictures[4] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_FIVE));
			pictures[5] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_SIX));
			pictures[6] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_SEVEN));
			pictures[7] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_EIGHT));
			pictures[8] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_BOMB));
			pictures[bomb] = new Bitmap(temp, NULL);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(NULL), MAKEINTRESOURCE(IDB_CELL_FALSE_BOMB));
			pictures[falseBomb] = new Bitmap(temp, NULL);
			DeleteObject(temp);
		}

	/** Destroys any memory being used up. Well that's the plan.
	*/
		~CellGUI(){
			for(int i=0; i<11; i++){
				//delete pictures[i];	
				pictures[i] = null;
			}
		}

	/**	Draws a picture to the screen.
	*	@param digit The digit to draw to the graphics object (or bomb, flagged, falseBomb).
	*	@param c The player's colour.
	*	@param p The cell's topLeft point (where you want to draw the picture).
	*/
		public int drawPicture(int digit, Color player, Point* p){
	Bitmap* b = pictures[digit]->Clone(0,0, pictures[digit]->GetWidth(), pictures[digit]->GetHeight(), PixelFormat32bppARGB);
			
	Color* currentColour = new Color();
	
	for(uint i=0;i < (b->GetWidth());i++){
		for(uint j=0;j<b->GetHeight();j++){
			b->GetPixel(i,j,currentColour);
			ARGB bbb = currentColour->GetValue();
			if(currentColour->GetValue() == cBg.GetValue()){
				b->SetPixel(i,j, Color(0,0,0,0));
			}
			if(flag == digit || digit == falseBomb ){
				if(currentColour->GetValue() == cPlayer.GetValue()){
					b->SetPixel(i,j, *player);
						}
					}
				}
			}

			Point addExtra;
			if(digit == flag)
				addExtra=pFlag;
			else if(digit == bomb || digit == falseBomb)
				addExtra=pBomb;
			else
				addExtra=pNumber;
			
	gui->g->DrawImage(b, *p+addExtra);

	delete b;
	delete currentColour;
			
			return 1;
		}

	/**	Paints over a picture on the screen.
	*	@param digit The digit to paint over on the graphics object (or bomb, flagged, falseBomb).
	*	@param p The cell's topLeft point (where you want to erase the picture.
	*/
		public int wipePicture(int digit, Point* p){
			Point addExtra;
	Point size = Point(pictures[digit]->GetWidth(), pictures[digit]->GetHeight());

			if(digit == flag)
				addExtra=pFlag;
			else if(digit == bomb || digit == falseBomb)
				addExtra=pBomb;
			else
				addExtra=pNumber;

	gui->g->FillRectangle(gui->brush, p->X + addExtra.X,
									p->Y + addExtra.Y,
											size.X,
											size.Y);
			return 0;
		}
	}
}
