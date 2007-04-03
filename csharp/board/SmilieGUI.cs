using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
	unsafe public class SmilieGUI : DBlockGUI
	{
		public new static Point size = new Point(24, 24);	/**<	The size of a Smilie block. */
		public static Point spot = new Point(4,4);	/**<	The spot in the Smilie where pictures are drawn. */
		public static Point depressedSpot = new Point(5,5);	/**<	The spot in the depressed Smilie where pictures are drawn. */
		public static int outer_border = 1; /**< The border of the outer block */
		public new static int border = 2;	/**< The border of the smilie block */
		public static Color cDef = Color.White;	/**< The colour of the bitmaps background */
		public static Point faceSize = new Point(17,17);	/**< The size of the face bitmaps. */

		private Bitmap[] smilies = new Bitmap[4] ;		/**< The array where the smilies bitmaps are stored. 
									*
		*****************************
		*
		*	position 0 to 9 holds the bitmaps for their respective number.
		*	Position Digits::dash holds... you guessed it, the dash. Position Digits::nothing holds...
		*	yup, the nothing bitmap.
		*
		**/

		private BlockGUI outer;	/**<	A smilie requires outer block.. it's just the way it is. */
		
		private Point outer_topLeft;	/**< The position of the outer top left spot */
		private Point outer_size;		/**< the position of the outer block's size */

		private Color	cBackground;	/**< The colour of the background of minesweeper. */

		private Smilie smilie;	/**< Pointer to the Smilie to be drawn. */

		public SmilieGUI(GUI* _gui, Point* topLeft, Color* cTop, Color* cBottom, Color* _cBackground, Smilie* _smilie):
		base(_gui, topLeft, &size, cTop, cBottom, border, outer_border, _smilie){
			
			gui = _gui;
	outer_topLeft = new Point(*topLeft-Point(outer_border,outer_border));
			outer_size = new Point(size+Point(outer_border*2,outer_border*2));
			outer = new BlockGUI(gui, outer_topLeft, outer_size, cBottom, cBottom, outer_border);
			cBackground = _cBackground;
			HBITMAP temp;

			smilie = _smilie;
			temp = LoadBitmap(GetModuleHandle(null), MAKEINTRESOURCE(IDB_SMILIE_SMILE));
			smilies[Smilie.Smile] = new Bitmap(temp, null);
			DeleteObject(temp);
			
			temp = LoadBitmap(GetModuleHandle(null), MAKEINTRESOURCE(IDB_SMILIE_SHADES));
			smilies[Smilie.Shades] = new Bitmap(temp, null);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(null), MAKEINTRESOURCE(IDB_SMILIE_DEAD));
			smilies[Smilie.Dead] = new Bitmap(temp, null);
			DeleteObject(temp);

			temp = LoadBitmap(GetModuleHandle(null), MAKEINTRESOURCE(IDB_SMILIE_SCARED));
			smilies[Smilie.Scared] = new Bitmap(temp, null);
			DeleteObject(temp);
			
	Color * currentColour = new Color();
			for(int k=0;k<4;k++){

			}
	delete currentColour;
		}

		~SmilieGUI(){
			for(int i=0;i<4;i++){
				//delete smilies[i];
				smilies[i] = null;
			}
			//delete outer;
			//delete outer_topLeft;
			//delete outer_size;
			*outer = null;
			*outer_topLeft = null;
			*outer_size = null;
		}

		public int drawSmilie(){
	Point* p;
			drawBorder();
	outer->drawBorder();
	if(smilie->depressed){
				p = &depressedSpot;
		gui->g->FillRectangle(gui->brush, topLeft->X+dBorder, topLeft->Y+dBorder, size.X-dBorder, size.Y-dBorder);
			}
			else{
		gui->g->FillRectangle(gui->brush, topLeft->X+border, topLeft->Y+border, size.X-border*2, size.Y-border*2);
				p = &spot;
			}


	Smilie::STATE tState = smilie->state;
	if(smilie->state == Smilie.Scared_left || smilie->state == Smilie.Scared_double)
				tState = Smilie.Scared;
	Color* currentColour = new Color();
	Bitmap* b = smilies[tState]->Clone(0,0, smilies[tState]->GetWidth(), smilies[tState]->GetHeight(), PixelFormat32bppARGB);
			
			for(int i=0;i<faceSize.X;i++){
				for(int j=0;j<faceSize.Y;j++){
			b->GetPixel(i,j,currentColour);
			if(currentColour->GetValue() == cDef.GetValue()){
				b->SetPixel(i,j, Color(0,0,0,0));
					}
				}
			}


	gui->g->DrawImage(b, (*topLeft)+(*p));

	delete currentColour;
	delete b;
			return 0;
		}
			
		/** Handles the mouse event for the Smilie.
		*	@param p The point where the mouse is located.
		*	@param mouse_action What mouse action has taken place, 
		*	left/middle/right button down/up or mouse movement
		*/
		public bool pointInSmilie(POINTS* p){
	if(	topLeft->X <= p->x && p->x <= bottomRight->X && topLeft->Y <= p->y  && p->y <= bottomRight->Y)
				return true;
			return false;
		}

		void setTopLeft(int x, int y){
	topLeft->X = x;
	topLeft->Y = y;
	outer->topLeft->X = x-outer_border;
	outer->topLeft->Y = y-outer_border;
		}


	}
}
