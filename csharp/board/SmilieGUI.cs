using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class SmilieGUI : DBlockGUI
	{
		public static Size SmilieSize = new Size(24, 24);	/**<	The size of a Smilie block. */
		public static Point spot = new Point(4, 4);	/**<	The spot in the Smilie where pictures are drawn. */
		public static Point depressedSpot = new Point(5, 5);	/**<	The spot in the depressed Smilie where pictures are drawn. */
		public static int outer_border = 1; /**< The border of the outer block */
		public static int SmilieBorder = 2;	/**< The border of the smilie block */
		public static Color cDef = Color.White;	/**< The colour of the bitmaps background */
		public static Point faceSize = new Point(17, 17);	/**< The size of the face bitmaps. */

		private Bitmap[] smilies = new Bitmap[4];		/**< The array where the smilies bitmaps are stored. 
									*
		*****************************
		*
		*	position 0 to 9 holds the bitmaps for their respective number.
		*	Position Digits::dash holds... you guessed it, the dash. Position Digits::nothing holds...
		*	yup, the nothing bitmap.
		*
		**/

		private BlockGUI outer;	/**<	A smilie requires outer block.. it's just the way it is. */

		private Container<Point> outer_topLeft;	/**< The position of the outer top left spot */
		private Container<Size> outer_size;		/**< the position of the outer block's size */

		private Color cBackground;	/**< The colour of the background of minesweeper. */

		private Smilie smilie;	/**< Pointer to the Smilie to be drawn. */

		public SmilieGUI(GUI _gui, Container<Point> topLeft, Color cTop, Color cBottom, Color _cBackground, Smilie _smilie)
			:
		base(_gui, topLeft, new Container<Size>(SmilieGUI.SmilieSize), cTop, cBottom, SmilieGUI.SmilieBorder, outer_border, _smilie)
		{

			gui = _gui;
			outer_topLeft = new Container<Point>(new Point(topLeft.value.X - outer_border, topLeft.value.Y - outer_border));
			outer_size = new Container<Size>(new Size(size.value.Width + outer_border * 2, size.value.Height + outer_border * 2));
			outer = new BlockGUI(gui, outer_topLeft, outer_size, cBottom, cBottom, outer_border);
			cBackground = _cBackground;
			
			smilie = _smilie;

			smilies[(int)Smilie.STATE.Smile] =
				(Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream(
				this.GetType().Namespace + ".smilie.smile.bmp")); 
			smilies[(int)Smilie.STATE.Shades] =
				(Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream(
				this.GetType().Namespace + ".smilie.shades.bmp"));
			smilies[(int)Smilie.STATE.Dead] =
				(Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream(
				this.GetType().Namespace + ".smilie.dead.bmp"));
			smilies[(int)Smilie.STATE.Scared] =
				(Bitmap)Bitmap.FromStream(this.GetType().Assembly.GetManifestResourceStream(
				this.GetType().Namespace + ".smilie.scared.bmp"));
		}

		~SmilieGUI()
		{
			for (int i = 0; i < 4; i++)
			{
				//delete smilies[i];
				smilies[i] = null;
			}
			//delete outer;
			//delete outer_topLeft;
			//delete outer_size;
			outer = null;
			//outer_topLeft = null;
			outer_size = null;
		}

		public int drawSmilie(Graphics g)
		{
			Point p;
			drawBorder(g);
			outer.drawBorder(g);
			if (smilie.depressed)
			{
				p = depressedSpot;
				g.FillRectangle(gui.brush, topLeft.value.X + dBorder, topLeft.value.Y + dBorder, size.value.Width - dBorder, size.value.Height - dBorder);
			}
			else
			{
				g.FillRectangle(gui.brush, topLeft.value.X + border, topLeft.value.Y + border, size.value.Width - border * 2, size.value.Height - border * 2);
				p = spot;
			}


			Smilie.STATE tState = smilie.state;
			if (smilie.state == Smilie.STATE.Scared_left || smilie.state == Smilie.STATE.Scared_double)
				tState = Smilie.STATE.Scared;
			
            Bitmap b = smilies[(int)tState].Clone(new Rectangle(0, 0, smilies[(int)tState].Width, smilies[(int)tState].Height), System.Drawing.Imaging.PixelFormat.Format32bppArgb);

            DrawBitmap.DrawIcon(g, b, topLeft.value + new Size(p), cDef, Color.Transparent); 
            //for (int i = 0; i < faceSize.X; i++)
            //{
            //    for (int j = 0; j < faceSize.Y; j++)
            //    {
            //        currentColour = b.GetPixel(i, j);
            //        if (currentColour.Equals(cDef))
            //        {
            //            b.SetPixel(i, j, Color.FromArgb(0, 0, 0, 0));
            //        }
            //    }
            //}


            //g.DrawImage(b, topLeft.value + new Size(p));

			//delete currentColour;
			// currentColour = null;
//			delete b;
			b = null;
			return 0;
		}

		/** Handles the mouse event for the Smilie.
		*	@param p The point where the mouse is located.
		*	@param mouse_action What mouse action has taken place, 
		*	left/middle/right button down/up or mouse movement
		*/
		public bool pointInSmilie(Point p)
		{
			if (topLeft.value.X <= p.X && p.X <= bottomRight.value.X && topLeft.value.Y <= p.Y && p.Y <= bottomRight.value.Y)
				return true;
			return false;
		}

		public void setTopLeft(int x, int y)
		{
			topLeft.value.X = x;
			topLeft.value.Y = y;
			outer.topLeft.value.X = x - outer_border;
			outer.topLeft.value.Y = y - outer_border;
		}
	}
}
