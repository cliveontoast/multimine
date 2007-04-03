using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace board
{
/** Draws the minefield to the GUI
*
*/
	unsafe public class MinefieldGUI : BlockGUI
	{
		public Minefield* mf;	/**< The minefield to draw to the screen */
		public DBlockGUI* cellsBorderGUI;	/**<	the GUI object to draw all the cell's borders*/
		public Point* fieldSize_plusBorder;	/**< The total size of the MinefieldGUI object. */
		public Point* cbg_pTop;	/**< The pointer to the ctop of the dborder of the cell */
		public Cell* temp_cell;	/**< The pointer to the cell that is being drawn currently */
		public CellGUI* cgui;	/**< the cell GUI for this minefield to draw all the bitmaps from */

		private Point* temp;

		public MinefieldGUI(GUI* _gui, Minefield* _mf, Point* _topLeft, Color* _cTop, Color* _cBottom, int _border,
			Point* cbg_size, Color* cbg_cTop, Color* cbg_cBottom, int cbg_border, int cbg_dBorder):
base(_gui, _topLeft, fieldSize_plusBorder = new Point(_border*2 + _mf->getSizeX() * (cbg_size->X), _border*2 + _mf->getSizeY() * cbg_size->Y),
				 _cTop, _cBottom, _border){
			mf = _mf;
			cellsBorderGUI = new DBlockGUI(_gui, cbg_pTop = new Point(), cbg_size, cbg_cTop, cbg_cBottom, cbg_border, cbg_dBorder, null);

			cgui = new CellGUI(gui);
		}

	/** Destroyes the minefield gui object
	*
	*/
		~MinefieldGUI(){
	delete cbg_pTop;
	delete cellsBorderGUI;
	delete fieldSize_plusBorder;
	delete cgui;
		}

		public void mfChange(){
	fieldSize_plusBorder->X = border*2+mf->getSizeX() * (cellsBorderGUI->size->X);
	fieldSize_plusBorder->Y = border*2+mf->getSizeY() * (cellsBorderGUI->size->Y);
		}

	/** Draws all the cells from scratch to the gui. 
	*	It assumes that the cellspace has been cleared previously.
	*/
		public void drawCells(){
			drawBorder();
	for(int i=0;i<mf->getSizeX();i++){
		for(int j=0;j<mf->getSizeY();j++){
					drawCell(&Point(i,j));
				}
			}
		}

	/**	Draws all the cells listed
	*	@param cells Draws the cells held by this Linked List
	*/
		public void drawCells(List<Cell> cells){
			Point* current;
			cells->CurrentPtr = cells->Head;
			while(cells->Advance()){
				current = (Point*)cells->CurrentPtr->Data;
						redrawCell(current);
				 	} 
			
		}

	/** Draws a cell from scratch to the gui. 
	*	It assumes that the cell has been cleared previously.
	*	@param cell The cell to draw.
	*/
		public void drawCell(Point* cell){
	*cbg_pTop = *topLeft+Point(border +cell->X * cellsBorderGUI->size->X, border + cell->Y * cellsBorderGUI->size->Y);
	cellsBorderGUI->dblock = mf->cells(cell);
	Cell* c = mf->cells(cell);
	cellsBorderGUI->drawBorder();
	switch(c->cState){
				case Cell.untouched:
					
					break;
				case Cell.flagged:
				{
					Color colour;
			if(c->player != -1)
				colour.SetValue(gui->gcc->players[c->player].colour->GetValue());
					else
						colour.SetValue(Color.Gray);
			cgui->drawPicture(cgui->flag, &colour, cellsBorderGUI->topLeft);
					break;
				}
				case Cell.pressed:
					
					break;
				case Cell.revealed:
					drawRevealed(cellsBorderGUI, c);
					break;

			}
		}

	/** Draws a cell's changes after it's state has changed.
	*	@param cell	The cell to draw.
	*/
		public void redrawCell(Point* cell){

	*cbg_pTop = *topLeft+Point(border +cell->X * cellsBorderGUI->size->X, border + cell->Y * cellsBorderGUI->size->Y);
	cellsBorderGUI->dblock = mf->cells(cell);
	Cell* c = mf->cells(cell);
			
	switch(c->cState){
				case Cell.untouched:
				{
			if(c->pState == Cell.flagged){
				cgui->wipePicture(cgui->flag, cellsBorderGUI->topLeft);
					}
			if(c->pState == Cell.pressed){
				cellsBorderGUI->wipeShadow();
				cellsBorderGUI->drawBorder();
					}
					break;
				}
				case Cell.flagged:
				{
			if(c->pState == Cell.untouched){
						
					}
			if(c->pState == Cell.pressed){
				cellsBorderGUI->wipeShadow();
				cellsBorderGUI->drawBorder();	
					}
			cgui->drawPicture(cgui->flag, gui->gcc->players[c->player].colour, cellsBorderGUI->topLeft);
					break;
				}
				case Cell.pressed:
				{
			if(c->pState == Cell.flagged){
				cgui->wipePicture(cgui->flag, cellsBorderGUI->topLeft);
					}
			if(c->pState == Cell.untouched){
						
					}
			cellsBorderGUI->wipeBorder();
			cellsBorderGUI->drawBorder();
					break;
				}
				case Cell.revealed:
				{
			if(c->pState == Cell.flagged){
				cgui->wipePicture(cgui->flag, cellsBorderGUI->topLeft);
				cellsBorderGUI->wipeBorder();
				cellsBorderGUI->drawBorder();
					}
			if(c->pState == Cell.pressed){
						
					}
			if(c->pState == Cell.untouched){
				cellsBorderGUI->wipeBorder();
				cellsBorderGUI->drawBorder();
					}
					drawRevealed(cellsBorderGUI, c);
					break;
				}
			}
		}

	/** This draws the revealed bit of a cell, in all states of the game...
	*	Well that's the plan, it's not quite there just yet.
	*	@param cellgui The cell's GUI pointer... it's border.
	*	@param c The actuall cell in the minefield.
	*/
		public int drawRevealed(DBlockGUI* cellgui, Cell* c){
	SolidBrush* sbrush = new SolidBrush(Color.Transparent);
	if(c->player != -1){
		Color* cPlayer = gui->gcc->players[c->player].colour;
		Color together = Color(	gui->cBg->GetR() + (cPlayer->GetR() - gui->cBg->GetR()) / 6,
								gui->cBg->GetG() + (cPlayer->GetG() - gui->cBg->GetG()) / 6,
								gui->cBg->GetB() + (cPlayer->GetB() - gui->cBg->GetB()) / 6);
		sbrush->SetColor(together);
			}

	Brush* brush = sbrush->Clone();
	gui->g->FillRectangle(brush, 
		cellsBorderGUI->topLeft->X+cellsBorderGUI->dBorder,
		cellsBorderGUI->topLeft->Y+cellsBorderGUI->dBorder,
		cellsBorderGUI->size->X-cellsBorderGUI->dBorder,
		cellsBorderGUI->size->Y-cellsBorderGUI->dBorder);

	if(c->isBomb){
		cgui->drawPicture(cgui->bomb, gui->cPlayer, cellsBorderGUI->topLeft);
	}
	else{
		if(gui->gcc->getEndGame()){
			/*
			if(c->cState == Cell::flagged && c->isBomb){
				cgui->drawPicture(cgui->falseBomb, gui->cPlayer, cellgui->topLeft);
			}
			else{
				if(c->isBomb){
					cgui->drawPicture(cgui->bomb, Color(0,0,0,0), cellgui->topLeft);
				}

			}
			*/
		}
		if(c->neighbourBombs != 0){
			cgui->drawPicture(c->neighbourBombs, gui->cPlayer, cellsBorderGUI->topLeft);
				}
			}
			return 0;
		}

	/**	Converts the mouse location within the GUI to the mouse position on the minefield
	*	@param	mouseLocation The location of the mouse in the GUI.
	*	@return the location of the mouse in to the minefield cells.
	*/
		public Point getCellFromPoint(Point* ml){
	return new Point(	(ml->X - (topLeft->X + border) )/cellsBorderGUI->size->X,
						(ml->Y - (topLeft->Y + border) )/cellsBorderGUI->size->Y);
		}
	}
}
