using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
/**
 * The BlockGUI class is a small rectangle object drawn onto the screen (or other Device Context).
 * 
 * The BlockGUI class is the building BlockGUIs (har-har) for many other classes. Such as the
 * DigitalDisplay and and the minefield's cell. Everything drawn on the screen is actually a
 * BlockGUI because on closer inspection, everything has shaded borders.
 *
 * The BlockGUI holds pointers to the colours it needs to draw for that block. If the colour 
 * changes then the colour the block draws also changes.
 *
 * The same goes for it's position. if the Point that is passed to the BlockGUI when it's created
 * changes, then it will change too. This makes it quite easy to move blocks around.
 * 
 */
	unsafe public class BlockGUI
	{
		public Pnt<GUI>	gui;		/**<	Pointer to the GUI object that BlockGUI uses to draw itself.
						*
		*********************
		*
		*	The gui is the steping stone to all other graphical objects that the BlockGUI uses to
		*	draw. Such as the graphics object, and the pen object.
		*
		*****************************************************/

		public Point*	topLeft;	/**<	This describes the position of the
							*		BlockGUI's top left point relative to the DC's 0,0
		*********************	
		*
		*	If the Point this points to changes, then the next time this BlockGUI is drawn to 
		*	the gui's DC, it will draw to the new position.
		*																						
		****************************************************************************************/
		
		public Point*	size;	/**<	The size in pixels of the BlockGUI.
						*
		*****************
		*	
		*	The size in pixels of the BlockGUI. That's all it is, I'm not sure
		*	how else to describe it.
		*
		*************************************************************************/			
		
		public Pnt<Color>	cTop;	/**<	A pointer to the Colour used to draw the top and left sides 
						*		of the BlockGUI.
		*****************
		*	
		*	If the pointer changes colour, this will be reflected on this BlockGUI when it is
		*	drawn to the gui's DC.
		*	
		*************************************************************************/
		
		public Pnt<Color>	cBottom;	/**<	A pointer to the Colour used to draw the bottom and right 
							*		sides of the BlockGUI.
		*********************
		*	
		*	If the pointer changes colour, this will be reflected on this BlockGUI when it is
		*	drawn to the gui's DC.
		*	
		*************************************************************************/
		
		public char*	border;	/**<	The width of the border the BlockGUI draws in pixels. It should
						*		have a value from 0 to 255
		*****************
		*
		*	Changing this variable could have unwanted consequences from objects that are
		*	derived from this class. This has not ever been tested because I've never wanted
		*	to change the border. Writing a getBorder is a waste of an extra line of code.
		*
		*	The border has a maximum size of 255, if it goes over that, it goes back to zero
		*
		*************************************************************************/
		
		public static Point* one_one = new Point(1,1);	/**< a point of size 1,1 Used in the BlockGUI somewhere.
								*
		*************************
		*
		*	Clive figures it's better to have a static Point instead of going Point(1,1) each time
		*	the BlockGUI is drawn. If there isn't any memory or speed advantage, tell him about it.
		*
		************************/
	
		protected Point*	bottomRight;	/**<	The bottom right position (pixel) of the BlockGUI from the
										*		Device Context's 0,0.
		*************************		
		*
		*	bottomRight is set when the BlockGUI object is about be drawn, from the topLeft and size.
		*	bottomRight can be useful to know where it is safe to place a new class 
		*	on the DC without overwriting this one. bottomRight 
		*
		*************************************************************************/

	/**	Creates a BlockGUI object from the set of inputs.
	*	
	*	@param topLeft	The pointer for BlockGUI to set it's topLeft variable to.
	*	@param size		The pointer for BlockGUI to set it's size variable to.
	*	@param cTop		The pointer for BlockGUI to set it's cTop variable to.
	*	@param cBottom	The pointer for BlockGUI to set it's cTop variable to.
	*	@param border	The border size for the BlockGUI.
	*/
public BlockGUI(Pnt<GUI> _gui, Point* _topLeft, Point* _size, Pnt<Color> _cTop, Pnt<Color> _cBottom, char _border){
			topLeft = _topLeft;
			size = _size;
			bottomRight = new Point();
			
			cTop = _cTop;
			cBottom = _cBottom;
			
			gui = _gui;
			_gui._pointer
			border = _border;
		}

		~BlockGUI(){
	delete bottomRight;
		}

		public int drawBorder(){
	*bottomRight = *topLeft+*size-one_one;
	for(int i=0; i<border; i++){
		gui->pen->SetColor(*cTop);
		gui->g->DrawLine(gui->pen, topLeft->X+i, topLeft->Y+i, topLeft->X+i, bottomRight->Y-i-1);
		gui->g->DrawLine(gui->pen, topLeft->X+i, topLeft->Y+i, bottomRight->X-i-1, topLeft->Y+i);
		gui->pen->SetColor(*cBottom);
		gui->g->DrawLine(gui->pen, bottomRight->X-i, bottomRight->Y-i, bottomRight->X-i, topLeft->Y+i+1);
		gui->g->DrawLine(gui->pen, bottomRight->X-i, bottomRight->Y-i, topLeft->X+i+1, bottomRight->Y-i);
			}
			return 0;
		}

		public int wipeBorder(){
	Color cBottom_real = *cBottom;
	*cBottom = *(gui->cBg);
	Color cTop_real = *cTop;
	*cTop = *(gui->cBg);
	drawBorder();
	*cBottom = cBottom_real;
	*cTop = cTop_real;
	return 0;
		}

	}
}
