using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class DBlockGUI : BlockGUI
	{
		public int dBorder;	/**<	The size of the depressed top border.
						*
		*****************
		*
		*	This integer holds the number of pixels in bredth of the BlockGUI's depressed border.
		*
		*************************************************************************/

		public DBlock dblock;		/**<	The depressable Block that this GUI is to draw.*/

		/**	Creates a BlockGUI object, with depressable abilities
		*	@param dBorder The border of the depressed BlockGUI.
		*	@param dblock The DBlock that this block is drawing.
		*	@see BlockGUI::BlockGUI() for variable definitions
		*/
		public DBlockGUI(GUI gui, Container<Point> topLeft, Container<Size> size, Color cTop, Color cBottom, int border, int _dBorder, DBlock _dblock):
			base(gui, topLeft, size, cTop, cBottom, border){
			dBorder = _dBorder;
			dblock = _dblock;
		}
		
		public DBlockGUI(GUI _gui, Container<Point> _topLeft, Container<Size> _size, Color _cTop, Color _cBottom, int _border):
			base(_gui, _topLeft, _size, _cTop, _cBottom, _border)
		{
			dblock = new DBlock();
		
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
		public new int drawBorder(Graphics g){
			if(!dblock.depressed)
				base.drawBorder(g);
			else 
			{
				bottomRight.value = topLeft.value+size.value-one_one;
				gui.pen.Color = cBottom;
				for(int i=0;i<dBorder;i++){
					g.DrawLine(gui.pen, topLeft.value.X+i, topLeft.value.Y+i, topLeft.value.X+i, bottomRight.value.Y);
					g.DrawLine(gui.pen, topLeft.value.X+i, topLeft.value.Y+i, bottomRight.value.X, topLeft.value.Y);
				}
			}
			return 0;
		}

	/** Erases the border back to the gui's background colour
	*	
	**/	
		public int wipeShadow(Graphics g){
			bool d = dblock.depressed;
			dblock.depressed = true;
			Color cBottom_real = cBottom;
			//may need to initalise this, unsure about pointers.
			cBottom = gui.cBg;
			drawBorder(g);
			cBottom = cBottom_real;
			dblock.depressed = d;
			return 0;
		}
	}
}
