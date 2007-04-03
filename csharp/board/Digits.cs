using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
	unsafe public class Digits
	{
		public GUI* gui;		/**<	Pointer to the GUI object that BlockGUI uses to draw itself.*/

		public static Point digitSize = new Point(13,23);		/**< The size of a digit bitmap. */
		public static Color digitBright = Color.White;	/**< Colour of the digits in the bitmap files.
									*
		*****************************
		*
		*	This is used for testing what colour to change it to
		*
		*************************************************************************/

		public static Color digitDark = Color.Gray;	/**< Colour of the shaded colour in the bitmap files.
								*
		*************************
		*
		*	This is used for testing what colour to change it to, ie.. the darker one.
		*
		*************************************************************************/
		public static int dash = 10; /**<	The location of the dash digit in the numbers array. **/
		public static int nothing = 11;	/**<	The location of the nothing digit in the numbers array. **/

	Bitmap* numbers = new Bitmap[12];	/**< The array where the number bitmaps are stored. 
								*
	*****************************
	*
	*	position 0 to 9 holds the bitmaps for their respective number.
	*	Position Digits::dash holds... you guessed it, the dash. Position Digits::nothing holds...
	*	yup, the nothing bitmap.
	*
	**/
		
	/**	Loads the set of bitmaps that resemble 0 1 2 3 4 5 6 7 8 9 - --> <-- (nothing).
	*	@param gui The pointer that the Digits sets its gui to.
	*/
		Digits(GUI* _gui){
			gui = _gui;

	memset(numbers, 0, sizeof(Bitmap*)*12);

			numbers[0] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_ZERO));
			numbers[1] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_ONE));
			numbers[2] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_TWO));
			numbers[3] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_THREE));
			numbers[4] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_FOUR));
			numbers[5] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_FIVE));
			numbers[6] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_SIX));
			numbers[7] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_SEVEN));
			numbers[8] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_EIGHT));
			numbers[9] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_NINE));
			numbers[dash] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_DASH));
			numbers[nothing] = Bitmap.FromResource(GetModuleHandle(NULL), (WCHAR*)MAKEINTRESOURCE(IDB_DIGIT_NOTHING));
			

		}

	/** Unloads the set of bitmaps that resemble 0 1 2 3 4 5 6 7 8 9 - --> <-- (nothing).
	*/
		~Digits(){
	Bitmap* temp;
			// i cant delete numbers[0]!
			for(int i=0;i<12;i++){
		temp = (Bitmap*)numbers[i];
		delete temp;
			}
			numbers = null;
		}

	/**	Draws a digit to the screen.
	*	@param digit The digit to draw to the graphics object
	*	@param c The colour to draw the digit.
	*	@param p The location of the point where the digit is to be drawn in the gui
	*/
		public int drawDigit(int* digit, Color* player, Point* p){
			int temp;
	Bitmap* b = numbers[*digit]->Clone(0,0, digitSize.X, digitSize.Y, PixelFormat32bppARGB);
	temp = player->GetR();
	temp = player->GetG();
	temp = player->GetB();
	Color* dark = new Color(player->GetRed()/2, player->GetGreen()/2, player->GetBlue()/2);
	temp = dark->GetB();
	temp = dark->GetR();
	temp = dark->GetG();


	Color* currentColour = new Color();
	for(int i=0;i<digitSize.X;i++){
		for(int j=0;j<digitSize.Y;j++){
			b->GetPixel(i,j,currentColour);
			
			temp = currentColour->GetR();
			temp = currentColour->GetG();
			temp = currentColour->GetB();
			if(temp != 255 && temp != 0)
				temp = temp;
			
			temp = digitDark.GetR();
			temp = digitDark.GetG();
			temp = digitDark.GetB();

			if(currentColour->GetValue() != digitBright.GetValue() && currentColour->GetR() != 0){
				b->SetPixel(i,j, *dark);
			}
			if(currentColour->GetValue() == digitBright.GetValue()){
				b->SetPixel(i,j, *player);
			}
		}
	}

	gui->g->DrawImage(b, *p);
	
	delete b;
	delete dark;
	delete currentColour;
	
			return 1;
		}

	}
}
