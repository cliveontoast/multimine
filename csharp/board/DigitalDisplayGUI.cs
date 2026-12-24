using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class DigitalDisplayGUI : DBlockGUI
	{
		DigitalDisplay dd;	/**<	The display that this DDGUI draws to it's gui. */

		public Digits digits;	/**<	Pointer to the Digits object that draws numbers.
						*
		*****************
		*
		*	This should point to a Digits object created previousy and used globally
		*	for the calling object.
		*
		*************************************************************************/

		public Container<Size> block_size;	/**<	The DigitalDisplayGUI's size. 
							*
		*********************
		*
		*	Because the block size is determined from dd, the size of the block is unknown
		*	before it is created. Thus the pointer for the BlockGUI size needs to be stored
		*	somewhere. In this case that somewhere is within the DigitalDisplayGUI.
		*
		*/

		public Color digitsColour;	/**<	Colour of the digits being displayed
								*
		*************************
		*
		*	This should point to a colour object created by the calling object.
		*	This would usually be the colour of the player that it's drawing.
		*
		*************************************************************************/

		private int tInteger;	/**<	Temporary integer used for display purposes. Clive is not sure
						*	if it's better to store the int and access it when required, or if
		*****************	it's quicker to just declare a new int each time you need it i mean, 
		*	it's only 2 bytes.... but i would like to know in C what is a better way of doing things.
		**/

		private int tDisplayInteger;	/**< Temporary integer to be displayed, ranges from 0-9
								*	same reasons as the tInteger. **/

		private Container<Point> displayPosition;	/**<	Position of the current digit to be displayed
									*
		*****************************
		*
		*	This point is used to describe the point where each digit is drawn.
		*	It changes as each digit is drawn. But reset each time the DigitalDisplayGUI it's drawn.
		*
		*************************************************************************/

		/** Creates the Digital display object from the set of inputs
		*	@param dd The digitalDisplay this sets its dd to. :)
		*	@param digitsColour The pointer that the DigitalDisplayGUI sets its digitsColour to.
		*	@param digits The pointer that the DigitalDisplayGUI sets its digits to.
		*	
		**/
		public DigitalDisplayGUI(GUI _gui, Container<Point> topLeft, Color cTop, Color cBottom, 
					int border, Color _digitsColour, Digits _digits, DigitalDisplay d):
			base(_gui, topLeft, new Container<Size>(new Size(d.digits_displayed*Digits.digitSize.X+border*2, Digits.digitSize.Y+border*2)), cTop, cBottom, border){
				block_size = size;
				digitsColour = _digitsColour;
				digits =  _digits;
				displayPosition = new Container<Point>(new Point());
				displayPosition.value.Y = topLeft.value.Y+border;
				dd = d;
		}

	/** Destroys the digital display object.
	*
	*	Deletes the displayPosition, and block size from memory. Well that's the plan at least.
	*/
		~DigitalDisplayGUI(){
	//delete displayPosition;
	//delete block_size;
			displayPosition = null;
			block_size = null;
		}

		/**	Draws integer to the screen
		*
		*	If integer lies outside the range between 10^-digits_displayed +1 exclusive and 
		*	10^digits_displayed -1 inclusive, it is drawn as follows:
		*
		*	If the number is below 10^-digits_displayed +1 then it will draw
		*	integer modulus 10^-digits_displayed.
		*
		*	If the number is above 10^digits_displayed -1 then it will draw
		*	integer modulus 10^digits_displayed.
		**/
		public int drawDigitalDisplayGUI(Graphics g){
			drawBorder(g);
			//if digitaldispalyguy was given a topleft set method, this would be unnecessary.
			displayPosition.value.X = topLeft.value.X+border+dd.digits_displayed*Digits.digitSize.X;
			displayPosition.value.Y = topLeft.value.Y+border;

			if(dd.pinteger.value < 0)
				tInteger = -dd.pinteger.value;
			else
				tInteger = dd.pinteger.value;

			for(int i=0;i<dd.digits_displayed-1;i++){
				tDisplayInteger = tInteger % 10;
				displayPosition.value.X -= Digits.digitSize.X;
				digits.drawDigit(g, tDisplayInteger, digitsColour, displayPosition);
				tInteger /= 10;
			}
			
			tDisplayInteger = tInteger % 10;
			displayPosition.value.X -= Digits.digitSize.X;

			if (dd.pinteger.value < 0)
				digits.drawDigit(g, Digits.dash, digitsColour, displayPosition);
			else
				digits.drawDigit(g, tDisplayInteger, digitsColour, displayPosition);

			return 0;
		}

	}
}
