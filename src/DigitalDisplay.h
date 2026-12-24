#ifndef _HAVE_DIGITALDISPLAY_H
#define _HAVE_DIGITALDISPLAY_H 1

#include "multimine.h"

/** Used to hold a number for a DigitalDisplayGUI to displays on the screen.
*
*/
class DigitalDisplay {

public:
	bool pint_created;	/**<	Defines whether or not the digit being displayed was created
						*		by this object, or if it points to an integer elsewhere.
	*********************
	*
	*	True if the integer was created by this object, false otherwise.
	*
	**/
	int *pinteger;	/**<	The integer displayed by this object. 
					*
	*****************
	*
	*	Feel free to change this integer as you want.. you wanted it displayed didnt you!
	*	Just make sure that if you do change it, you draw it. it doesn't draw itself!
	*
	**/
	
	int digits_displayed;	/**< How many digits of the integer to displayed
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
	DigitalDisplay(int digits_displayed, int integer);
	
	/** Creates the Digital display object from the set of inputs
	*	@param digits_displayed Sets the number of digits to display, DigitalDisplay::digits_displayed
	*	@param integer	Sets the pointer to the integer to be displayed.
	**/
	DigitalDisplay(int digits_displayed, int* integer);

	/** Destroys the digital display object.
	*
	*	Deletes the displayPosition pointer
	*/
	~DigitalDisplay();
	
	/** This function has been depreciated. Gets the integer from the digital display.
	*/
	int getInt();

	/** This function has been depreciated. Gets the pointer to the integer for the digital display.
	*/
	int* getPInt();

	/** This function has been depreciated. Sets the integer for the digital display.
	*/
	void setInt(int i);

	/** This function has been depreciated. Increments the integer for the digital display
	*/
	void plusplus();

	/** This function has been depreciated. Decrements the integer for the digital display.
	*/
	void minusminus();

private:

	
};

#endif /* _HAVE_DIGITALDISPLAY_H */