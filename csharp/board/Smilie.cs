using System;
using System.Collections.Generic;
using System.Text;

namespace board
{
/** A Smilie is a Block with a picture of a smilie face that changes depending
*	on the actions of the user.
*
*/
	unsafe public class Smilie : DBlock
	{
		/** Defines all the states of a Smilie.
		*	<br><b>Smile</b>, The smilie is smiling.
		*	<br><b>Shades</b>, The smilie has some shades on.
		*	<br><b>Dead</b>, The smilie is dead
		*	<br><b>Scared</b>, The smilie is scared
		*	<br><b>Scared_double</b>, The smilie was scared and then gets left mouse button clicked on
		*	<br><b>Scared_left</b>, The smilie was in the scared_double, and now it's moved out of the smilie.
		**/
		public enum STATE {
			Smile,
			Shades,
			Dead,
			Scared,
			Scared_double,
			Scared_left,
		};

		GameControllerClient*	gcc;	/**< The game controller that is associated with this smilie */

		STATE state;	/** Holds the state of the Smilie.
					*
		*************
		*
		*	This can be one of five states, smiling, depressed smiling, scared, dead, or shades
		*
		*************************************************************************/

	/** Creates a new Smilie. Reads in all the bitmaps to memory.
	*
	*/
		public Smilie(GameControllerClient* _gcc):base(false){
			state = Smile;
			gcc = _gcc;
			depressed = false;
		}

	/** Destroyes anything Smilie created, then nullifies itself.
	*	So far i dont know what that is going to be.. lets wait and see
	*/
		~Smilie(){

		}

	/** Handles the mouse event for the Smilie.
	*	@param mouseInSmilie True if the mouse is within the Smilie, false otherwise.
	*	@param mouse_action What mouse action has taken place,
	*	left/middle/right button down/up or mouse movement
	*	@param buttons_state A records the state of the buttons only left and middle matter
	*	@returns boolean if the smilie needs to be redrawn
	*/
		bool mouseEvent(bool mouseInSmilie, GUI.Mouse_Action mouse_action, int button_state){
			bool change=false;

			//check state
				// check depression
					// check mouse action
						//check mouse position
							//action to take

			if(state == Smile){
				if(depressed){
					if(mouse_action == GUI.ma_left_up){
						//mouse is within smilie
							//reset the game in single player
							depressed = false;
							change=true;
					}
					if(mouse_action == GUI.ma_mouse_move){
						if(!mouseInSmilie){
							depressed = false;
							change=true;
						}
					}
				}
				else{
					if(mouse_action == GUI.ma_left_down){
						if(mouseInSmilie){
							depressed = true;
							change=true;
						}
						else {
							state = Scared;
							change=true;
						}
					}
					if(mouse_action == GUI.ma_mouse_move && (button_state & MK_LBUTTON)){
						if(mouseInSmilie){
							depressed = true;
							change=true;
						}
					}
					if(mouse_action == GUI.ma_middle_down){
						//mouse position has no effect
							state = Scared;
							change = true;
					}
				}
			}
			else if(state == Scared){
				if(depressed){
					if(mouse_action == GUI.ma_left_up){
						//point is within smilie
							//reset the game in single player
							state = Smile;
							depressed = false;
							change = true;
					}
					if(mouse_action == GUI.ma_middle_up){
						//point is within smilie
							depressed = false;
							change=true;
					}
					if(mouse_action == GUI.ma_mouse_move){
						if(!mouseInSmilie){
							depressed = false;
							state = Scared_left;
							change=true;
						}
					}
				}
				else {
					if(mouse_action == GUI.ma_left_up){
						//mouse position has no effect
							state = Smile;
							change=true;
					}
					if(mouse_action == GUI.ma_middle_up){
						//mouse position has no effect
							state = Smile;
							change = true;
					}
					if(mouse_action == GUI.ma_left_down){
						if(mouseInSmilie){
							depressed = true;
							change = true;
						}
					}
					if(mouse_action == GUI.ma_middle_down){
						//point doesnt matter
							state = Scared_double;
							change = true;
					}
				}
			}
			else if(state == Scared_left){
				//NEVER EVER DEPRESSED
					if(mouse_action == GUI.ma_middle_up){
						//never ever inside smilie
							state = Scared;
							change = true;
					}
					if(mouse_action == GUI.ma_left_up){
						//NEVER EVER inside smilie
						if(button_state & MK_MBUTTON){
							state = Scared;
						}
						else{
							state = Smile;
						}
						change = true;
					}
					if(mouse_action == GUI.ma_mouse_move){
						if(mouseInSmilie){
							state = Scared;
							depressed = true;
							change = true;
						}
					}

			}
			else if(state == Scared_double){
				//never ever depressed
					if(mouse_action == GUI.ma_middle_up && !(button_state & MK_RBUTTON)){
						//location doesnt matter
							state = Scared;
							change = true;
					}
					if(mouse_action == GUI.ma_middle_up && !(button_state & MK_LBUTTON)){
						//location doesnt matter
							state = Smile;
							change = true;
					}
			}
			else if(state == Dead){

			}
			else if(state == Shades){

			}
			if(change)
		gcc->redrawSmilie();
			return change;
		}
	}
}
