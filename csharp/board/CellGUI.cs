using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
/** Holds all the bitmaps for drawing the middle parts of cells. 
*	Draws them to the screen on request.
*	Removes them from the screen on request.
*	You should create one of these in your minefield game.
*/
	public class CellGUI
	{
		GUI gui; /**<	A pointer to the GUI object that holds all drawing objects */
		Bitmap[] pictures = new Bitmap[11];	/**< The array where the pictures.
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

		public static Point pNumber = new Point(3, 3);	/**<	Where to draw the numbers, relative to the start of the cell. */
		public static Point pBomb = new Point(2, 2);	/**<	Where to draw the bomb, relative to the start of the cell. */
		public static Point pFlag = new Point(4, 3);	/**<	Where to draw the flag, relative to the start of the cell. */

		public static Color cBg = Color.FromArgb(255, 0, 255, 0);	/**<	The background colour of the bitmap images loaded from the file. 
							*	This is then turned into a colourless Color when drawn.	*/
		public static Color cPlayer = Color.Red;	/**<	The player colour of the bitmap images loaded from the file.
								**		This is then turned into the right colour when drawn. */


		/** Reads all the bitmaps required for drawing the cells into memory. 
		*	
		*/
		public CellGUI(GUI _gui)
		{
			gui = _gui;

			pictures[flag] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_flagged.bmp"));
			pictures[1] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_one.bmp"));
			pictures[2] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_two.bmp"));
			pictures[3] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_three.bmp"));
			pictures[4] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_four.bmp"));
			pictures[5] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_five.bmp"));
			pictures[6] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_six.bmp"));
			pictures[7] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_seven.bmp"));
			pictures[8] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_eight.bmp"));
			pictures[bomb] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_bomb.bmp"));
			pictures[falseBomb] = (Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream("Multimine.cells.cell_wrong_bomb.bmp"));
		}

		/** Destroys any memory being used up. Well that's the plan.
		*/
		~CellGUI()
		{
			for (int i = 0; i < 11; i++)
			{
				//delete pictures[i];	
				pictures[i] = null;
			}
		}

		/**	Draws a picture to the screen.
		*	@param digit The digit to draw to the graphics object (or bomb, flagged, falseBomb).
		*	@param c The player's colour.
		*	@param p The cell's topLeft point (where you want to draw the picture).
		*/
		public int drawPicture(Graphics g, int digit, Color player, Container<Point> p)
		{
			Bitmap b = pictures[digit].Clone(new Rectangle(0, 0, pictures[digit].Width, pictures[digit].Height), System.Drawing.Imaging.PixelFormat.Format32bppArgb);

			Point addExtra;
			if (digit == flag)
				addExtra = pFlag;
			else if (digit == bomb || digit == falseBomb)
				addExtra = pBomb;
			else
				addExtra = pNumber;

            DrawBitmap.DrawIcon(g, b, new Point(new Size(p.value + new Size(addExtra))), cBg, Player.MixedColour(player, gui.cBg));
			
			b = null;

			return 1;
		}

		/**	Paints over a picture on the screen.
		*	@param digit The digit to paint over on the graphics object (or bomb, flagged, falseBomb).
		*	@param p The cell's topLeft point (where you want to erase the picture.
		*/
		public int wipePicture(Graphics g, int digit, Container<Point> p)
		{
			Point addExtra;
			Point size = new Point(pictures[digit].Width, pictures[digit].Height);

			if (digit == flag)
				addExtra = pFlag;
			else if (digit == bomb || digit == falseBomb)
				addExtra = pBomb;
			else
				addExtra = pNumber;

			g.FillRectangle(gui.brush, p.value.X + addExtra.X,
											p.value.Y + addExtra.Y,
													size.X,
													size.Y);
			return 0;
		}
	}
}
