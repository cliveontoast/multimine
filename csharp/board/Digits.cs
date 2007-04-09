using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class Digits
	{
		public GUI gui;		/**<	Pointer to the GUI object that BlockGUI uses to draw itself.*/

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
		public static int dash; /**<	The location of the dash digit in the numbers array. **/
		public static int nothing;	/**<	The location of the nothing digit in the numbers array. **/

		Bitmap[] numbers = new Bitmap[12];	/**< The array where the number bitmaps are stored. 
								*
		*****************************
		*
		*	position 0 to 9 holds the bitmaps for their respective number.
		*	Position Digits::dash holds... you guessed it, the dash. Position Digits::nothing holds...
		*	yup, the nothing bitmap.
		*
		**/

		private static string[] digitsFiles = new string[]{
			"zero.bmp",
			"one.bmp",
			"two.bmp",
			"three.bmp",
			"four.bmp",
			"five.bmp",
			"six.bmp",
			"seven.bmp",
			"eight.bmp",
			"nine.bmp",
			"dash.bmp",
			"nothing.bmp"
		};

		static Digits()
		{
			dash = Array.IndexOf(digitsFiles, "dash.bmp");
			nothing = Array.IndexOf(digitsFiles, "nothing.bmp");
		}

	/**	Loads the set of bitmaps that resemble 0 1 2 3 4 5 6 7 8 9 - -.value. <-- (nothing).
	*	@param gui The pointer that the Digits sets its gui to.
	*/
		public Digits(GUI _gui)
		{
			gui = _gui;

			for (int i = 0; i < digitsFiles.Length; i++)
			{
				string file = this.GetType().Namespace + ".digits." + digitsFiles[i];
				numbers[i] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream(file));
			}
		}

	/** Unloads the set of bitmaps that resemble 0 1 2 3 4 5 6 7 8 9 - -.value. <-- (nothing).
	*/
		~Digits()
		{
			// i cant delete numbers[0]!
			for (int i = 0; i < 12; i++)
			{
				numbers[i] = null;
			}
			numbers = null;
		}

		/**	Draws a digit to the screen.
		*	@param digit The digit to draw to the graphics object
		*	@param c The colour to draw the digit.
		*	@param p The location of the point where the digit is to be drawn in the gui
		*/
		public int drawDigit(Graphics g, int digit, Color player, Container<Point> p)
		{
			// TODO can't i just have clone() ?
			Bitmap b = numbers[digit].Clone(new Rectangle(0, 0, digitSize.X, digitSize.Y), System.Drawing.Imaging.PixelFormat.Format32bppArgb);
			Color dark = Color.FromArgb(player.R / 2, player.G / 2, player.B);

			//Color currentColour = new Color();
			//for (int i = 0; i < digitSize.X; i++)
			//{
			//    for (int j = 0; j < digitSize.Y; j++)
			//    {
			//        currentColour = b.GetPixel(i, j);

			//        if (!currentColour.Equals(digitBright) && currentColour.R != 0)
			//        {
			//            b.SetPixel(i, j, dark);
			//        }
			//        if (currentColour.Equals(digitBright))
			//        {
			//            b.SetPixel(i, j, player);
			//        }
			//    }
			//}
			DrawBitmap.DrawIcon(g, b, p.value, digitBright, dark, digitBright, player);
			//gui.g.DrawImage(b, p.value);

			//delete b;
			//delete dark;
			//delete currentColour;
			b = null;
			
			return 1;
		}

	}
}
