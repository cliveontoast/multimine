using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
/** A cell is a single block in the minefield.
*	It inherits the depressed attribute from the DBlock
*/
    public class Cell : DBlock
    {
	/** Describes the current state of the cell. This can be one of four values,
	   <br><b>pressed</b>, the cell has been pressed down
	   <br><b>flagged</b>, the cell has been flagged by a player
	   <br><b>revealed</b>, the cell has been revealed (and is therefore depressed too)
	   <br><b>untouched</b>, none of the othe values, it's undepressed, not flagged, and not revealed. */
    	public enum STATE {
		    untouched, 
		    pressed, 
		    flagged, 
		    revealed,
	    };

    	public bool isBomb;	/**<	If this cell holds a bomb, then this is set to true, it is false otherwise.*/

        public int neighbourBombs;	/**< the number of neighbours surrounding this cell contain bombs. */

        public int player;	/**<	The player's number who revealed the cell */

        public STATE cState;	/**< The current state of the cell. */

        public STATE pState; /**< The previous state of the cell. */

        public int scoreAvailable; 

	    /**	Creates a new empty Cell.
	    *
	    *	When the cell is created, it sets the following variables to the following values:
	    *
	    *	isBomb set to false.
	    *	neighbourBombs set to zero.
	    *	player set to zero.
	    *	set cState to untouched.
	    *	set pState to untouched.
	    */
        public Cell()
        {
            clear();
        }

	    /**	Clears a cell of all its attributes so it can be used in a new game
	    */
        public void clear(){
	        depressed = false;
	        isBomb = false;
	        neighbourBombs = 0;
	        player = 0;
	        cState = STATE.untouched;
	        pState = STATE.untouched;
	        scoreAvailable = 1;
        } 

	    /** Sets the cell's cState to flagged or unflagged depending on the current state.
	    *	@param player the player who is flagging or unflagging the cell. 
	    *	This is set  to the game controller's current player
	    *	@param player_zero_No the clients player number that isnt 0
	    *	@return True if the cell is now flagged, false otherwise
	    */
        public bool flag(int _player, int player_zero_No, Container<bool> flagged_now){
            if (cState == STATE.untouched && _player == player_zero_No)
            {
		        return false;
	        }
            else if (cState == STATE.untouched)
            {
		        pState = cState;
		        cState = STATE.flagged;
		        flagged_now.value = true;
		        player = _player;
		        return true;
	        }
            if (cState == STATE.flagged && (player == 0 && _player != 0) /*client previously clicked*/ )
            {
		        pState = cState;
                cState = STATE.flagged;
		        flagged_now.value = true;
		        player = _player;
		        return true;
	        }
            if (cState == STATE.flagged && (player == _player || player == player_zero_No))
            {
		        pState = cState;
				cState = STATE.untouched;
		        flagged_now.value = false;
		        player = 0;
		        return true;
	        }
        	
	        return false;
        }

        /**	Reveals the cell and assigns the player to that cell
        *	@param player the player who is revealing the cell
        *	@param neighbourBombs A pointer that will be overwritten with the number of 
        *	neigbouring bombs the cell has.
        *	@return true if the cell is set to revealed, false otherwise
        */
        public bool reveal(int _player, Container<int> _neighbourBombs, bool revealing_Surroundings, int player_at_zero, ref Score.scoreSheet score){
            if (cState == STATE.revealed) 
		        return false;

            if (cState == STATE.flagged && revealing_Surroundings)
		        return false;

            if (cState == STATE.flagged && (_player == player || _player == player_at_zero || (_player == 0 && player == player_at_zero)) && !revealing_Surroundings)
		        return false;

        /*	if(cState == flagged && _player != player && player != player_at_zero && !revealing_Surroundings)
		        do 
        */	
	        pState = cState;
            cState = STATE.revealed;
	        base.depressed = true;
	        score.previous_player = player;
	        player = _player;
	        _neighbourBombs.value = neighbourBombs;
	        return true;
        }

	    /**	Depresses a cell
	    *	@return true if it sucessfully undepresses the cell, false if it was already depressed.
	    */
        public bool depress(){
			if (cState == STATE.untouched)
			{
		        pState = cState;
				cState = STATE.pressed;
		        return this.depressed = true;
	        }
	        return false;
        }

        public bool undepress(){
			if (cState == STATE.pressed && pState == STATE.untouched)
			{
		        cState = pState;
				pState = STATE.pressed;
		        this.depressed = false;
		        return true;
	        }
	        return false;
        }
    }
}
