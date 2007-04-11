using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
/** The Minefield class. This creates a minefield with a buffer of cells around the edges.
*	IE an extra layer of cells around the edges. Sometimes you should be careful to see if 
*	the cell you are accessing is out of the bounds...
*
*	Perhaps i should return a NULL cell if it's below 0.. but then it would mean constant checking
*	and i dont like constant checking! it's up to the caller to make sure they dont call
*	a cell that's outside the boundaries. this isnt too mard MAX(0,your_cell_#) and MIN(other_bound,your_cell_#).
*
*/
	public class Minefield
    {
	/** The returning message from a Minefield protocol.
	*	Depending on what this is, the gameController will do different things.
	*	for example if the GC is a GCC, and it gets the reveal_surroundings_of_point message
	*	then it will send that message to the IO class, which will convert that into the MMSP
	*	and send it along to the server to do with what it chooses.
	*
	*	reveal_point is sent when a player has revealed a point
	*	reveal_surroundings_of_point is returned when a player has revealed all surrounding points
	*	flag_point is sent when a player has sent the 'flag_point' message, this could be either
	*	flag or unflag, depending on the state of the flag.
	*
	*	problems here would be perhaps if the flag or unflag messages get lost.
	*	but those sorts of transmission errors hopefully wont ever happen. if they do.. well too bad.
	*/
        public enum mfReturnMessage
        {
            mfrm_nothing,
            mfrm_reveal_point,
            mfrm_reveal_surroundings_of_point,
            mfrm_flag_point,
        }

        public Cell[] field;			/**< The cells of the minefield */
        public int bombs;				/**< The number of bombs in the minefield */
        public GameController gc;		/**< The game controller that this minefield belongs to */
        public Container<Point> previousCell;	/**< The previous cell the mouse was over */

        private int randSeed;
        /**< The random number used to produce the minefield */
        private int hash;	/**< The hash of the current minefield */
        private Container<Point> size; /**<	The size of the minefield */

        /*private bool minefield_created; /**< True if a minefield has been created, false otherwise
							*
	    *************************
	    *
	    * minefield_created is used by the resize method to decide whether or not to delete the
	    * minefield array. In the begining it is set to false, after that it's set to true
	    *
	    *************************/
/* what!*/
        private List<Point> revealedCells;
        private bool revealingCells = false;

	/** Creates a new minefield.
	*	@param size The size of the minefield.
	*	@param gc Sets the Minefield's gc to this.
	*/
        public Minefield(Container<Point> size, GameController gc)
			:this(size.value.X, size.value.Y, gc)
		{		}

		public Minefield(int x, int y, GameController _gc){
			field = null;

			size = new Container<Point>(new Point(0, 0));
			resize(x, y);
			bombs = 0;
			gc = _gc;
			previousCell = new Container<Point>(new Point(-3, -3));	/**< The previous cell the mouse was over */
		}

	    /** destroys the minefield
	    */
	    ~Minefield(){
            //delete [] field;
            //delete size;
            field = null;
           // size = null;
        }

		public bool resize(Container<Point> size){
	        resize(size.value.X, size.value.Y);
			return true;
		}

	    /** Resize the minefield's array to this new size
	    *	@param size The new size of the minefield's array
	    *	@return True if it was resized, false otherwise
	    */
		public bool resize(int x, int y){
	        if(size.value.X == x && size.value.Y == y){
				for(int i=0;i<(x+2)*(y+2);i++){
					field[i].clear();
				}  
			}
			else {
		        //delete [] field;
                field = null;
		        size.value.X = x;
		        size.value.Y = y;
		        field = new Cell[(size.value.X+2)*(size.value.Y+2)];
				for (int i = 0; i < field.Length; i++)
				{
					field[i] = new Cell();
				}
			}

			Score.scoreSheet score = new Score.scoreSheet();
			Container<int> tmp = new Container<int>(0);

	        for(int i=-1;i<size.value.X+1;i++){
		        cells(i, -1).reveal(0, tmp, false, 0, ref score);
		        cells(i, size.value.Y).reveal(0, tmp, false, 0, ref score);
			}
	        for(int j=-1;j<size.value.Y+1;j++){
		        cells(-1, j).reveal(0, tmp, false, 0, ref score);
		        cells(size.value.X, j).reveal(0, tmp, false, 0, ref score);
			}

			return true;
		}

		/** Randomly selects a position in the field
		*	@param b The point chosen
		*/
		private void randomizeBomb(Container<Point> b){
			Random rand = new Random();
			b.value.X = rand.Next(size.value.X);
			b.value.Y = rand.Next(size.value.Y);
		}

		/** Populates the minefield with bombs.
		*	@param rand The random seed used to generate the minefield.
		*	@param bombs The number of bombs to put into the minefield.
		*/
		public int populate(int _srand, int _bombs)
		{
			bombs = _bombs;
			randSeed = _srand;
			Random rand = new Random(randSeed);

			Container<Point> bomb_position = new Container<Point>(new Point()); //this is the point to place the next bomb
			int max_retries = 10; //a counter for the maximum retries before failure

			randomizeBomb(bomb_position);

			int bombs_created = 0;
			int attempts;
			while (bombs_created < bombs)
			{

				attempts = 0;

				while (true)
				{
					if (attempts > max_retries)
					{
						return MiningConstants.MAX_RETRY_LIMIT_ERROR;
					}
					if (cells(bomb_position).isBomb)
					{
						attempts++;
						randomizeBomb(bomb_position);
					}
					else
					{
						cells(bomb_position).isBomb = true;

						for (int i = -1; i < 2; i++)
							for (int j = -1; j < 2; j++)
							{ //this does ++ the actual bomb position, but who cares
								cells(bomb_position.value.X+i,bomb_position.value.Y+j).neighbourBombs++;
							}
						bombs_created++;
						randomizeBomb(bomb_position);
						break;
					}


				}
			}
			hash = 0;
			for (int i = 1; i <= size.value.X; i++)
			{
				for (int j = 1; j <= size.value.Y; j++)
				{
					if (cells(i,j).isBomb)
						hash += i * j;
				}
			}

			return MiningConstants.ARRAY_POPULATED;
		}

		/**	Depresses a cell.
		*	@param cell Point of the cell, not pointer to the cell.
		*	@return True if it sucessfully depressed the cell, false otherwise.
		*/
		public bool depress(Container<Point> cell){
			return cells(cell).depress();
		}

	/** Undepress a cell.
	*	@param cell Point of the cell, not pointer to the cell
	*	@return True if it sucessfully undepressed the cell, false otherwise.
	*/
		public bool undepress(Container<Point> cell){
	        return cells(cell).undepress();
		}

	    /**	Reveal a cell.
	    *	@param cell Point of the cell, not pointer to the cell
	    *	@param player the player's number. This should be set to the game controllers current_player
	    *	@return True if it sucessfully revealed the cell, false otherwise.
	    */
		public bool reveal(Container<Point> cell, int player, bool revealing_surroundings, ref Score.scoreSheet score, bool first_revealer){
			Container<int> n = new Container<int>(-1);
	        bool r = cells(cell).reveal(player, n, revealing_surroundings, gc.players[0].playerNo, ref score);
			if(n.value == 0){
				revealSurroundings(cell, player, ref score);
			}
			if(r){
				Score.getPointsFromRevealing(this, gc.gameType, cell, revealing_surroundings, first_revealer, score);
			}
			return r;
		}

		/** New for 3BV
		*/
		public void changeScoreAvailability(Container<Point> p)
		{
			for (int x = f<int>.MAX(0, p.value.X - 1); x <= f<int>.MIN(size.value.X - 1, p.value.X + 1); x++)
			{
				for (int y = f<int>.MAX(0, p.value.Y - 1); y <= f<int>.MIN(size.value.Y - 1, p.value.Y + 1); y++)
				{
					if (cells(x,y).neighbourBombs == 0 && cells(x,y).scoreAvailable != 0)
					{
						setScoreToUnavailableToNeighbours(x, y);
					}
				}
			}
		}

		public void setScoreToUnavailableToNeighbours(int x, int y)
		{
			cells(x, y).scoreAvailable = 0;
			for (int i = f<int>.MAX(0, x - 1); i <= f<int>.MIN(size.value.X - 1, x + 1); i++)
			{
				for (int j = f<int>.MAX(0, y - 1); j <= f<int>.MIN(size.value.Y - 1, y + 1); j++)
				{
					if (cells(i,j).neighbourBombs == 0 && cells(i, j).scoreAvailable != 0)
					{
						setScoreToUnavailableToNeighbours(i, j);
					}
					cells(i, j).scoreAvailable = 0;
				}
			}
		}

		/**	Flag or unflags a cell.
		*	@param cell point of the cell, not pointer to the cell
		*	@param player the player's number. This should be set to the game controllers current_player.
		*	@param real_player the real player's number. This should be set to the game controllers real_player.
		*	@return True if it sucessfully flags/unflags the cell, false otherwise.
		*/
		public bool flag(Container<Point> cell, int player, Score.scoreSheet score){
			Container<bool> flagged = new Container<bool>(false);
	        bool ret = cells(cell).flag(player, gc.players[0].playerNo, flagged);
			if(ret)
				Score.getPointsFromFlaging(this, gc.gameType, cell, flagged.value, score);
			return ret;
		}

	public bool isEndOfGame(){
	for(int i=0;i<(size.value.X+2)*(size.value.Y+2);i++){
		if(field[i].cState == Cell.STATE.untouched && !field[i].isBomb){
					return false;
				}
			}
			return true;
		}

	public void getEndScoreForPlayer(Score.scoreSheet score){
	    for(int i=0;i<(size.value.X+2)*(size.value.Y+2);i++){
		    if(!field[i].isBomb && field[i].cState == Cell.STATE.flagged && field[i].player == score.current_player){
			    Score.getPointsFromBadFlagging(gc.gameType, score);
		    }
	    }
    }

	/**	Gets the size of the minefield. (in cells, not pixels)
	*	@param size, the point location where the size is written to.
	*/
	public void getSize(Container<Point> _size){
			_size.value.X = size.value.X;
			_size.value.Y = size.value.Y;
		}

	/**	@return The number of horizontal cells in the minefield.
	*/
		public int getSizeX(){
	return size.value.X;
		}

	/**	@return The number of vertical cells in the minefield.
	*/
		public int getSizeY(){
	return size.value.Y;
		}

		public int getRandSeed(){
			return randSeed;
		}

		public Cell cells(Container<Point> position)
		{
			return cells(position.value.X, position.value.Y);
		}

	    public Cell cells(Point position){
	        return cells(position.X, position.Y);
		}

	    /**	Does what cells(unsigned int x, unsigned int y) says.
	    *	@param position of the cell
	    *	@return A pointer to the requested cell.
	    */
		public Cell cells(int i, int j){
	        return field[(i+1)*(size.value.Y+2)+(j+1)];
		}

		public void removePlayer(int player){
		//	if(this != null){
		    for(int i=0;i<(size.value.X+2)*(size.value.Y+2);i++){
					if(field[i].player == player)
						field[i].player = -1;
				}
		//	}
		}

	    /** Takes the mouse input, and redirects it to the appropriate Cell class. They deal with it.
	    *	@returns If the state of the minefield changes that the server needs to know about it,
	    *	this returns the appropriate message required
	    */
		public Minefield.mfReturnMessage mouseEvent(int player, Container<Point> p, GUI.Mouse_Action mouse_action, PlatformConstants.MouseButtonState button_state, Score.scoreSheet score)
		{
			Graphics g = null;
			try
			{
				if (gc.isClient())
					g = gc.MyTopForm.GetGraphics();

				//do stuff, redraw necessary (through redrawMinefieldCell(Container<Point> cell);
				mfReturnMessage r = mfReturnMessage.mfrm_nothing;
				//cout << "polly wally crappy " << p << " " << mouse_action << endl;
				switch (mouse_action)
				{
					case GUI.Mouse_Action.ma_left_down:
						{
							if (depress(p))
							{
								gc.redrawMinefieldCell(g, p);
							}
							break;
						}
					case GUI.Mouse_Action.ma_left_up:
						{
							if (reveal(p, player, false, ref score, false))
							{
								gc.redrawMinefieldCell(g, p);
								r = mfReturnMessage.mfrm_reveal_point;
							}
							break;
						}
					case GUI.Mouse_Action.ma_middle_down:
						{
							deUnpressSet(p, true);
							break;
						}
					case GUI.Mouse_Action.ma_middle_up:
						{
							int flag_count = 0, x = p.value.X, y = p.value.Y;
							if (cells(p).cState == Cell.STATE.revealed && !cells(p).isBomb)
							{
								for (int i = x - 1; i <= x + 1; i++)
								{
									p.value.X = i;
									for (int j = y - 1; j <= y + 1; j++)
									{
										p.value.Y = j;
										if (cells(i, j).cState == Cell.STATE.flagged ||
											cells(i, j).cState == Cell.STATE.revealed && cells(i, j).isBomb == true)
											flag_count++;
									}
								}
								p.value.X = x;
								p.value.Y = y;
								if (flag_count == cells(p).neighbourBombs)
								{
									revealSurroundings(p, player, ref score);
									r = mfReturnMessage.mfrm_reveal_surroundings_of_point;
								}
								else
								{
									deUnpressSet(p, false);
								}
							}
							else
							{
								deUnpressSet(p, false);
							}
							break;
						}
					case GUI.Mouse_Action.ma_right_down:
						{
							if (flag(p, player, score))
							{
								gc.redrawMinefieldCell(g, p);
								r = mfReturnMessage.mfrm_flag_point;
							}
							break;
						}
					case GUI.Mouse_Action.ma_right_up:
						{

							break;
						}
					case GUI.Mouse_Action.ma_mouse_move:
						{
							if (!p.value.Equals(previousCell.value))
							{

								if ((button_state & PlatformConstants.MouseButtonState.MK_LBUTTON) != PlatformConstants.MouseButtonState.Nothing)
								{
									if (undepress(previousCell))
										gc.redrawMinefieldCell(g, previousCell);
									if (depress(p))
										gc.redrawMinefieldCell(g, p);

								}

								if ((button_state & PlatformConstants.MouseButtonState.MK_MBUTTON) != PlatformConstants.MouseButtonState.Nothing)
								{
									deUnpressSet(previousCell, false);
									deUnpressSet(p, true);
								}
							}
							break;
						}
				}
				previousCell.value.X = p.value.X;
				previousCell.value.Y = p.value.Y;
				return r;
			}
			finally
			{
				if (g != null)
				{
					g.Dispose();
					g = null;
				}
			}	
			}

	/** depresses or undepresses a set of points sourounding point p
	*/
		public void deUnpressSet(Container<Point> p, bool dep)
		{
			Graphics g = null;
			try
			{
				if (gc.isClient())
					g = gc.MyTopForm.GetGraphics();


				int left, right, top, bottom, px, py;
				px = p.value.X;
				py = p.value.Y;

				left = f<int>.MAX(p.value.X - 1, 0);
				right = f<int>.MIN(p.value.X + 1, size.value.X - 1);
				top = f<int>.MAX(p.value.Y - 1, 0);
				bottom = f<int>.MIN(p.value.Y + 1, size.value.Y - 1);

				for (int i = left; i <= right; i++)
				{
					p.value.X = i;
					for (int j = top; j <= bottom; j++)
					{
						p.value.Y = j;
						if (dep)
						{
							if (depress(p))
							{
								gc.redrawMinefieldCell(g, p);
							}
						}
						else
						{
							if (undepress(p))
							{
								gc.redrawMinefieldCell(g, p);
							}
						}
					}
				}
				p.value.X = px;
				p.value.Y = py;
			}
			finally
			{
				if (g != null)
				{
					g.Dispose();
					g = null;
				}
			}
		}

        /** Reveals the surroundings of the current cell.
	    *	@param cell the cell to reveal its neighbours
	    *	@param player, the player's number that is doing the revealing.
	    */
		public void revealSurroundings(Container<Point> cell, int player, ref Score.scoreSheet score)
		{
			Graphics g = null;
			try
			{
				if (gc.isClient())
					g = gc.MyTopForm.GetGraphics();

				int x = cell.value.X;
				int y = cell.value.Y;
				bool firstRevealer = false;
				if (!revealingCells)
				{
					revealedCells = new List<Point>();
					revealingCells = true;
					firstRevealer = true;
				}

				for (int i = f<int>.MAX(0, x - 1); i <= f<int>.MIN(size.value.X - 1, x + 1); i++)
				{
					cell.value.X = i;
					for (int j = f<int>.MAX(0, y - 1); j <= f<int>.MIN(size.value.Y - 1, y + 1); j++)
					{
						cell.value.Y = j;
						if (reveal(cell, player, true, ref score, firstRevealer))
						{
							Point temp = new Point(cell.value.X, cell.value.Y);
							revealedCells.Add(temp);
						}
					}
				}
				if (firstRevealer)
				{
					gc.revealCells(g, revealedCells);
					revealingCells = false;


					revealedCells = null;
				}
				cell.value.X = x;
				cell.value.Y = y;
			}
			finally
			{
				if (g != null)
				{
					g.Dispose();
					g = null;
				}
			}
		}

		public int getHash(){
			return hash;
		}
    }
}
