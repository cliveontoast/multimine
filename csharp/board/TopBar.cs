using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class Topbar : BlockGUI
	{
		public DigitalDisplayGUI timer;	/**< The timer for the top bar. */

		public DigitalDisplayGUI bombCounter;	/**< The total count of the bombs left in the minefield */

		public SmilieGUI smilie;	/**< The smilie for this top bar. */

		public List<Player> players;	/**< The players to be drawn */

		public Container<Point> spacing;	/**< The space horizontally between stuff, and vertically. */

	/** Creates a top bar given the inputs.
	*	@param gui sets the gui to this value.
	*	@param timer sets the timer to this value.
	*/
		public Topbar(GUI gui, DigitalDisplayGUI _timer, DigitalDisplayGUI _bomb_counter, SmilieGUI _smilie,
			   Container<Point> topLeft, Color cTop, Color cBottom, int border, List<Player> players) 
			: base(gui, topLeft,new Container<Size>(new Size(0,0)), cTop, cBottom, border){
			timer = _timer;
			bombCounter = _bomb_counter;
			smilie = _smilie;
			spacing = new Container<Point>(new Point(6, 6));
		//	players = new List<Player>();
			this.players = players;
		}

		~Topbar(){
            // delete size;
            //delete spacing;
	        //delete players;
            players = null;
		}

		/** Adds a player to the top bar, finds where to put it, and changes its size if required.
		*	@param player The player number of the new player. 
		*/
		public void addPlayer(Player player)
		{
			//players.Add(player);
			player.dd = new DigitalDisplay(4, player.score);
			player.ddgui = new DigitalDisplayGUI(gui, player.tl, gui.cDark, gui.cLight,
							1, player.colour, gui.d, player.dd);
			requestRedraw();
		}

		public void deleteAllPlayers()
		{
			//players = new List<Player>();
			requestRedraw();
		}

		/** Deletes a player from the top bar.
		*	@param player The player number of the player to delete.
		*	@return True if it finds and deletes the player, false otherwise.
		*/
		public bool delPlayer(Player player){
			//players.Remove(player);
			requestRedraw();
			return true;
		}
		public void requestRedraw(){
			gui.adjusted = false;
			
			gui.topForm.PostMessage(PlatformConstants.WM_PAINT, 0, 0);
		}

		/** finds the minimum width that this top bar requires
		*	@return the minimum width required to display the bar.
		*/
		public int getMinWidth()
		{
			return timer.size.value.Width +
				bombCounter.size.value.Width +
				smilie.size.value.Width +
				spacing.value.X * 5 +
				players[0].ddgui.size.value.Width +
						border * 2;
		}

		/** finds the minimum height that is required for this bar
		*	@param width The width the bar wants to be.
		*	@return the minimum height required to display the bar.
		*/
		public int getMinHeight(int width)
		{
			int heightcount = 1;
			width -= border * 2;
			bool new_line = true;
			Player cplayer = players[0];
			cplayer.row = heightcount;
			int old_width = 0;
			heightcount++;
			bool other_players = false;
			int cwidth = 0;

			for(int i=1;i<players.Count;i++)
			{
				if (cplayer.playerNo != i || cplayer.playerNo == players[0].playerNo)
					continue;

				cplayer = players[i];
				other_players = true;
				if (new_line)
				{
					cwidth = spacing.value.X;
					cwidth += old_width;
					new_line = false;
				}
				 cwidth += cplayer.ddgui.size.value.Width + spacing.value.X;
				cplayer.row = heightcount;

				if (cwidth > width)
				{
					old_width = cplayer.ddgui.size.value.Width;
					new_line = true;
					heightcount++;
					cplayer.row = heightcount;
				}
			}
			if (!other_players)
				heightcount--;

			return (heightcount * (cplayer.ddgui.size.value.Height + spacing.value.Y) + spacing.value.Y + border * 2);
		}

		public new void drawBorder(Graphics g){
			base.drawBorder(g);
		}

		/** Once the size has been agreed apon, this is called to set the locations
		*	of all the top bar's children, the timer, smilie etc...
		*	assumes the topLeft spot has been set!
		*/
		public void setDisplayCoordinates()
		{
			Player cplayer = players[0];
			cplayer.tl.value.X = topLeft.value.X + border + spacing.value.X;
			cplayer.tl.value.Y = topLeft.value.Y + border + spacing.value.Y;

			int beginning = cplayer.tl.value.X;

			timer.topLeft.value.X = topLeft.value.X + size.value.Width - border - spacing.value.X - timer.size.value.Width;
			timer.topLeft.value.Y = cplayer.tl.value.Y;

			bombCounter.topLeft.value.X = timer.topLeft.value.X - spacing.value.X - bombCounter.size.value.Width;
			bombCounter.topLeft.value.Y = timer.topLeft.value.Y;

			smilie.setTopLeft(f<int>.MIN(bombCounter.topLeft.value.X - spacing.value.X - smilie.size.value.Width, topLeft.value.X + size.value.Width / 2 - smilie.size.value.Width), timer.topLeft.value.Y);

			bool new_line = true;
			int cX = beginning, cY = topLeft.value.X + border + spacing.value.Y, cLine = 1;


			for (int i = 1; i < players.Count; i++)
			{
				cplayer = players[i];
				if (cplayer.playerNo != i || cplayer.playerNo == players[0].playerNo)
					continue;

				if (cplayer.row != cLine)
				{
					new_line = true;
					cLine = cplayer.row;
				}
				if (new_line)
				{
					cX = beginning;
					cY += cplayer.ddgui.size.value.Height + spacing.value.Y;
					new_line = false;
				}

				cplayer.tl.value.X = cX;
				cplayer.tl.value.Y = cY;

				cX += cplayer.ddgui.size.value.Width + spacing.value.X;

			}
		}
	}
}
