using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
	unsafe public class DBlockGUI : BlockGUI
	{
		int dBorder;	/**<	The size of the depressed top border.
						*
		*****************
		*
		*	This integer holds the number of pixels in bredth of the BlockGUI's depressed border.
		*
		*************************************************************************/

		Pnt<DBlock> dblock;		/**<	The depressable Block that this GUI is to draw.*/

	/**	Creates a BlockGUI object, with depressable abilities
	*	@param dBorder The border of the depressed BlockGUI.
	*	@param dblock The DBlock that this block is drawing.
	*	@see BlockGUI::BlockGUI() for variable definitions
	*/
public DBlockGUI(Pnt<GUI> gui, Pnt<Point> topLeft, Pnt<Point> size, Pnt<Color> cTop, Pnt<Color> cBottom, int border, int _dBorder, Pnt<DBlock> _dblock):
			base(gui, topLeft, size, cTop, cBottom, border){
			dBorder = _dBorder;
			dblock = _dblock;
		}

	/** Destroys the BlockGUI object.
	*
	*/
		~DBlockGUI(){

		}

	/** Draws the border to the gui
	*	
	*	The same as GUI_BlockGUI::drawBorder() unless depressed is true, 
	*	then it will draw a depressed BlockGUI
	**/	
		public new int drawBorder(){
	if(!dblock->depressed)
				base.drawBorder();
			else {
		*bottomRight = *topLeft+*size-one_one;
		gui->pen->SetColor(*cBottom);
		for(int i=0;i<dBorder;i++){
			gui->g->DrawLine(gui->pen, topLeft->X+i, topLeft->Y+i, topLeft->X+i, bottomRight->Y);
			gui->g->DrawLine(gui->pen, topLeft->X+i, topLeft->Y+i, bottomRight->X, topLeft->Y);
				}
			}
			return 0;
		}

	/** Erases the border back to the gui's background colour
	*	
	**/	
		public int wipeShadow(){
	bool d = dblock->depressed;
	dblock->depressed = true;
	Color cBottom_real = *cBottom;
	//may need to initalise this, unsure about pointers.
	*cBottom = *(gui->cBg);
	drawBorder();
	*cBottom = cBottom_real;
	dblock->depressed = d;
			return 0;
		}
	}
}
