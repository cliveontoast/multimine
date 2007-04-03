using System;
using System.Collections.Generic;
using System.Text;

namespace board
{
	unsafe public class DigitalDisplay
	{

		public bool pint_created;	/**<	Defines whether or not the digit being displayed was created
							*		by this object, or if it points to an integer elsewhere.
		*********************
		*
		*	True if the integer was created by this object, false otherwise.
		*
		**/
		
		public int* pinteger;	/**<	The integer displayed by this object. 
						*
		*****************
		*
		*	Feel free to change this integer as you want.. you wanted it displayed didnt you!
		*	Just make sure that if you do change it, you draw it. it doesn't draw itself!
		*
		**/

		public int digits_displayed;	/**< How many digits of the integer to displayed
								*
		*************************
		*
		*	This value should not be changed once the object has been created.
		*
		*************************************************************************/

	/** Creates the Digital display object from the set of inputs
	*	@param digits_displayed Sets the number of digits to display, DigitalDisplay::digits_displayed
	*	@param integer	Sets the integer to be displayed
	**/
		DigitalDisplay(int _digits_displayed, int _integer){
	digits_displayed = _digits_displayed;
	pinteger = new int();
	pint_created = true;
	*pinteger = _integer;
		}
	/** Creates the Digital display object from the set of inputs
	*	@param digits_displayed Sets the number of digits to display, DigitalDisplay::digits_displayed
	*	@param integer	Sets the pointer to the integer to be displayed.
	**/

	DigitalDisplay(int digits_displayed, int* integer){
			digits_displayed = _digits_displayed;
			pinteger = integer;
			pint_created = false;
		}

	/** This function has been depreciated. Gets the integer from the digital display.
	*/
		int getInt(){
			return *pinteger;
		}

	/** This function has been depreciated. Gets the pointer to the integer for the digital display.
	*/
		int* getPInt(){
			return pinteger;
		}

	/** This function has been depreciated. Sets the integer for the digital display.
	*/
		void setInt(int i){
	*pinteger = i;
		}

	/** This function has been depreciated. Increments the integer for the digital display
	*/
		void plusplus(){
	*pinteger = *pinteger + 1;
		}

	/** This function has been depreciated. Decrements the integer for the digital display.
	*/
		void minusminus(){
	*pinteger = *pinteger - 1;
		}

		~DigitalDisplay(){
			if (pint_created)
				//delete pinteger;
				*pinteger = null;
		}
	}
}
