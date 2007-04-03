using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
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
	unsafe public class Minefield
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

        public Cell* field;			/**< The cells of the minefield */
        public int bombs;				/**< The number of bombs in the minefield */
        public GameController* gc;		/**< The game controller that this minefield belongs to */
        public Point* previousCell;	/**< The previous cell the mouse was over */

        private int randSeed;
        /**< The random number used to produce the minefield */
        private int hash;	/**< The hash of the current minefield */
        private Point* size; /**<	The size of the minefield */

        private bool minefield_created; /**< True if a minefield has been created, false otherwise
							*
	    *************************
	    *
	    * minefield_created is used by the resize method to decide whether or not to delete the
	    * minefield array. In the begining it is set to false, after that it's set to true
	    *
	    *************************/
/* what!*/
        private List<Cell> revealedCells;
        private bool revealingCells = false;

	/** Creates a new minefield.
	*	@param size The size of the minefield.
	*	@param gc Sets the Minefield's gc to this.
	*/
public unsafe Minefield(Point* size, GameController* gc){
	Minefield(size->X, size->Y, gc);
		}

		public Minefield(int x, int y, GameController* _gc){
			field = null;
			size = new Point(0, 0);
			resize(x, y);
			bombs = 0;
			gc = _gc;

			previousCell = new Point(-3,-3);	/**< The previous cell the mouse was over */
		}

	/** destroys the minefield
	*/
	~Minefield(){
	delete [] field;
	delete size;
}

		public bool resize(Point* size){
	resize(size->X, size->Y);
			return true;
		}

	/** Resize the minefield's array to this new size
	*	@param size The new size of the minefield's array
	*	@return True if it was resized, false otherwise
	*/
		public bool resize(int x, int y){
	if(size->X == x && size->Y == y){
				for(int i=0;i<(x+2)*(y+2);i++){
					field[i].clear();
				}  
			}
			else {
		delete [] field;
		size->X = x;
		size->Y = y;
		field = new Cell[(size->X+2)*(size->Y+2)];
			}

			Score.scoreSheet score;
			int tmp;

	for(int i=-1;i<size->X+1;i++){
		cells(i, -1)->reveal(0, &tmp, false, 0, &score);
		cells(i, size->Y)->reveal(0, &tmp, false, 0, &score);
			}
	for(int j=-1;j<size->Y+1;j++){
		cells(-1, j)->reveal(0, &tmp, false, 0, &score);
		cells(size->X, j)->reveal(0, &tmp, false, 0, &score);
			}

			return true;
		}

		/** Randomly selects a position in the field
	*	@param b The point chosen
	*/
	private void randomizeBomb(Point* b){
	b->X = rand() % (size->X);
	b->Y = rand() % (size->Y);
		}

	/** Populates the minefield with bombs.
	*	@param rand The random seed used to generate the minefield.
	*	@param bombs The number of bombs to put into the minefield.
	*/
		public int populate(int _srand, int _bombs){
			bombs = _bombs;
			randSeed = _srand;
			srand(randSeed);

			Point bomb_position = Point(); //this is the point to place the next bomb
			int max_retries = 10; //a counter for the maximum retries before failure

	randomizeBomb(&bomb_position);

			int bombs_created = 0;
			int attempts;
			while (bombs_created < bombs){

				attempts = 0;

				while (true){
					if (attempts > max_retries){
						return MAX_RETRY_LIMIT_ERROR;
					}
			if (cells(&bomb_position)->isBomb){
				attempts++;
				randomizeBomb(&bomb_position);
					}
					else{
				cells(&bomb_position)->isBomb = true;

						for(int i=-1;i<2;i++)
							for(int j=-1;j<2;j++){ //this does ++ the actual bomb position, but who cares
						cells(bomb_position.X+i,bomb_position.Y+j)->neighbourBombs++;
							}
						bombs_created++;
				randomizeBomb(&bomb_position);
						break;
					}


				}
			}
			hash=0;
	for(int i=1;i<=size->X;i++){
		for(int j=1;j<=size->Y;j++){
			if(cells(i,j)->isBomb)
						hash += i*j;
				}
			}

			return ARRAY_POPULATED;
		}

	/**	Depresses a cell.
	*	@param cell Point of the cell, not pointer to the cell.
	*	@return True if it sucessfully depressed the cell, false otherwise.
	*/
		public bool depress(Point* cell){
	return cells(cell)->depress();
		}

	/** Undepress a cell.
	*	@param cell Point of the cell, not pointer to the cell
	*	@return True if it sucessfully undepressed the cell, false otherwise.
	*/
		public bool undepress(Point* cell){
	return cells(cell)->undepress();
		}

	/**	Reveal a cell.
	*	@param cell Point of the cell, not pointer to the cell
	*	@param player the player's number. This should be set to the game controllers current_player
	*	@return True if it sucessfully revealed the cell, false otherwise.
	*/
		public bool reveal(Point* cell, int player, bool revealing_surroundings, Score.scoreSheet* score, bool first_revealer){
			int n=-1;
	bool r = cells(cell)->reveal(player, &n, revealing_surroundings, gc->players[0].playerNo, score);
			if(n == 0){
				revealSurroundings(cell, player, score);
			}
			if(r){
				Score.getPointsFromRevealing(this, gc->gameType, cell, revealing_surroundings, first_revealer, score);
			}
			return r;
		}

		// go through all the neighboring cells, if the cell is empty, then set all cells
		// connected to that empty cell to not scoreAvailable
	/** New for 3BV
	*/
		public void changeScoreAvailability(Point* p)
		{
	//if (!gc->isClient())
	//    bool hey = true;

	for(int x=MAX(0,p->X-1);x<=MIN(size->X-1,p->X+1);x++)
			{
		for(int y=MAX(0,p->Y-1);y<=MIN(size->Y-1,p->Y+1);y++)
				{
			if (cells(x,y)->neighbourBombs == 0 && cells(x,y)->scoreAvailable)
					{
						setScoreToUnavailableToNeighbours(x, y);
					}
				}
			}
		}

		public void setScoreToUnavailableToNeighbours(int x, int y)
		{
	cells(x, y)->scoreAvailable = false;
	for(int i=MAX(0,x-1);i<=MIN(size->X-1,x+1);i++)
			{
		for(int j=MAX(0,y-1);j<=MIN(size->Y-1,y+1);j++)
				{
			if (cells(i,j)->neighbourBombs == 0 && cells(i, j)->scoreAvailable)
					{
						setScoreToUnavailableToNeighbours(i, j);
					}
			cells(i, j)->scoreAvailable = false;
				}
			}
		}

	/**	Flag or unflags a cell.
	*	@param cell point of the cell, not pointer to the cell
	*	@param player the player's number. This should be set to the game controllers current_player.
	*	@param real_player the real player's number. This should be set to the game controllers real_player.
	*	@return True if it sucessfully flags/unflags the cell, false otherwise.
	*/
		public bool flag(Point* cell, int player, Score.scoreSheet* score){
			bool flagged;
	bool ret = cells(cell)->flag(player, gc->players[0].playerNo, &flagged);
			if(ret)
		Score.getPointsFromFlaging(this, gc->gameType, cell, flagged, score);
			return ret;
		}

	public bool isEndOfGame(){
	for(int i=0;i<(size->X+2)*(size->Y+2);i++){
		if(field[i].cState == Cell.untouched && !field[i].isBomb){
					return false;
				}
			}
			return true;
		}

	public void getEndScoreForPlayer(Score.scoreSheet* score){
	for(int i=0;i<(size->X+2)*(size->Y+2);i++){
		if(!field[i].isBomb && field[i].cState == Cell.flagged && field[i].player == score->current_player){
			Score.getPointsFromBadFlagging(gc->gameType, score);
				}
			}
		}

	/**	Gets the size of the minefield. (in cells, not pixels)
	*	@param size, the point location where the size is written to.
	*/
	public void getSize(Point* _size){
	_size->X = size->X;
	_size->Y = size->Y;
		}

	/**	@return The number of horizontal cells in the minefield.
	*/
		public int getSizeX(){
	return size->X;
		}

	/**	@return The number of vertical cells in the minefield.
	*/
		public int getSizeY(){
	return size->Y;
		}

		public int getRandSeed(){
			return randSeed;
		}

	public Cell* cells(Point* position){
	return cells(position->X, position->Y);
		}

	/**	Does what cells(unsigned int x, unsigned int y) says.
	*	@param position of the cell
	*	@return A pointer to the requested cell.
	*/
		public Cell* cells(int i, int j){
	Cell* r = field;
	return &r[(i+1)*(size->Y+2)+(j+1)];
		}

		public void removePlayer(int player){
		//	if(this != null){
		for(int i=0;i<(size->X+2)*(size->Y+2);i++){
					if(field[i].player == player)
						field[i].player = -1;
				}
		//	}
		}

	/** Takes the mouse input, and redirects it to the appropriate Cell class. They deal with it.
	*	@returns If the state of the minefield changes that the server needs to know about it,
	*	this returns the appropriate message required
	*/
	public Minefield.mfReturnMessage mouseEvent(int player, Point* p, GUI.Mouse_Action mouse_action, int button_state, Score.scoreSheet* score){
			//do stuff, redraw necessary (through redrawMinefieldCell(Point* cell);
			mfReturnMessage r = mfrm_nothing;
			//cout << "polly wally crappy " << p << " " << mouse_action << endl;
			switch(mouse_action){
				case GUI.ma_left_down:{
					if(depress(p)){
				gc->redrawMinefieldCell(p);
					}
					break;
				}
				case GUI.ma_left_up:{
					if(reveal(p, player, false, score, false)){
				gc->redrawMinefieldCell(p);
						r = mfrm_reveal_point;
					}
					break;
				}
				case GUI.ma_middle_down:{
					deUnpressSet(p, true);
					break;
				}
				case GUI.ma_middle_up:{
			int flag_count=0, x=p->X, y=p->Y;
			if(cells(p)->cState == Cell.revealed && !cells(p)->isBomb){
						for(int i=x-1;i<=x+1;i++){
					p->X = i;
					for(int j=y-1;j<=y+1;j++){
						p->Y = j;
						if(cells(i,j)->cState == Cell.flagged ||
							cells(i,j)->cState == Cell.revealed && cells(i,j)->isBomb == true)
									flag_count++;
							}
						}
				p->X=x;
				p->Y=y;
				if(flag_count == cells(p)->neighbourBombs){
							revealSurroundings(p, player, score);
							r = mfrm_reveal_surroundings_of_point;
						}
						else{
							deUnpressSet(p, false);
						}
					}
					else{
						deUnpressSet(p, false);
					}
					break;
				 }
				case GUI.ma_right_down:{
					if(flag(p, player, score)){
				gc->redrawMinefieldCell(p);
						r = mfrm_flag_point;
					}
					break;
				}
				case GUI.ma_right_up:{

				}
				case GUI.ma_mouse_move:{
			if(!p->Equals(*previousCell)){

						if(button_state & MK_LBUTTON){
							if(undepress(previousCell))
						gc->redrawMinefieldCell(previousCell);
							if(depress(p))
						gc->redrawMinefieldCell(p);

						}

						if(button_state & MK_MBUTTON){
							deUnpressSet(previousCell, false);
							deUnpressSet(p, true);
						}
					}
					break;
				}
			}
	previousCell->X = p->X;
	previousCell->Y = p->Y;
			return r;
		}

	/** depresses or undepresses a set of points sourounding point p
	*/
	public void deUnpressSet(Point* p, bool dep){
			int left, right, top, bottom, px, py;
	px = p->X;
	py = p->Y;

	left = MAX(p->X-1,0);
	right = MIN(p->X+1,size->X-1);
	top = MAX(p->Y-1,0);
	bottom = MIN(p->Y+1,size->Y-1);

			for(int i=left;i<=right;i++){
		p->X = i;
				for(int j=top;j<=bottom;j++){
			p->Y = j;
					if(dep){
						if(depress(p)){
					gc->redrawMinefieldCell(p);
						}
					}
					else{
						if(undepress(p)){
					gc->redrawMinefieldCell(p);
						}
					}
				}
			}
	p->X = px;
	p->Y = py;
		}

	/** Reveals the surroundings of the current cell.
	*	@param cell the cell to reveal its neighbours
	*	@param player, the player's number that is doing the revealing.
	*/
	public void revealSurroundings(Point* cell, int player, Score.scoreSheet* score){
	int x=cell->X;
	int y=cell->Y;
			bool firstRevealer = false;
			if(!revealingCells){
				revealedCells = new SLList();
				revealingCells = true;
				firstRevealer = true;
			}
			
	for(int i=MAX(0,x-1);i<=MIN(size->X-1,x+1);i++){
		cell->X = i;
		for(int j=MAX(0,y-1);j<=MIN(size->Y-1,y+1);j++){
			cell->Y = j;
					if(reveal(cell, player, true, score, firstRevealer)){
				Point* temp = new Point(cell->X, cell->Y);
				revealedCells->AddANode();
				revealedCells->Tail->Data = (long)temp;
					}
				}
			}
			if(firstRevealer){
		gc->revealCells(revealedCells);
				revealingCells = false;
				
		List* temp = revealedCells->Head;
		revealedCells->CurrentPtr = revealedCells->Head;
				
		while(revealedCells->CurrentPtr != NULL){
			revealedCells->CurrentPtr = revealedCells->CurrentPtr->Next;
			//delete (Point*)temp->Data;
			*(((Point*)temp)->Data) = null;
			temp=revealedCells->CurrentPtr;
				}
				delete revealedCells;
			}
	cell->X = x;
	cell->Y = y;
		}

		public int getHash(){
			return hash;
		}
    }
}
