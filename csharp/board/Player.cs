using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	/** BLing bling bling bling blisng
	*/
	public class Player
	{
		public Color colour;
        public static Color MixedColour(Color colour, Color BackgroundColour)
        {
            return Color.FromArgb(  BackgroundColour.R + (colour.R - BackgroundColour.R) / 6,
                                    BackgroundColour.G + (colour.G - BackgroundColour.G) / 6,
                                    BackgroundColour.B + (colour.B - BackgroundColour.B) / 6);
            
        }
		public string name;
		public int playerNo;
		public int flags; /**< How many flags they have revealed */
		public Container<int> score; /**< The score of the player */
		public int row;	/**<	The row on the top bar that this player is found. */
		public Container<Point> tl; /**< Top left spot */
		public DigitalDisplay dd;
		public DigitalDisplayGUI ddgui;

		public Player()
		{
			playerNo = 0;
			tl = new Container<Point>(new Point(0, 0));
			colour = new Color();
			score = new Container<int>(0);
			flags = 0;
			dd = null;
			ddgui = null;
		}

		~Player(){
	//delete tl;
	//delete colour;
	//if(dd != NULL)
	//    delete dd;
	//if(ddgui != NULL)
	//    delete ddgui;
			tl = null;
			//colour = null;
			if(dd != null)
			    dd = null;
			if(ddgui != null)
			    ddgui = null;
		}
	}
}
