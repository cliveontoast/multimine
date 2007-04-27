using System;
using System.Drawing;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
/** Draws the minefield to the GUI
*
*/
	public class MinefieldGUI : BlockGUI
	{
		public Minefield mf;	/**< The minefield to draw to the screen */
		public DBlockGUI cellsBorderGUI;	/**<	the GUI object to draw all the cell's borders*/
		public Container<Size> fieldSize_plusBorder;	/**< The total size of the MinefieldGUI object. */
		public Cell temp_cell;	/**< The pointer to the cell that is being drawn currently */
		public CellGUI cgui;	/**< the cell GUI for this minefield to draw all the bitmaps from */

		public MinefieldGUI(GUI _gui, Minefield _mf, Container<Point> _topLeft, Color _cTop, Color _cBottom, int _border,
			Container<Size> cbg_size, Color cbg_cTop, Color cbg_cBottom, int cbg_border, int cbg_dBorder):
			base(_gui, _topLeft, new Container<Size>(new Size(_border*2 + _mf.getSizeX() * (cbg_size.value.Width), _border*2 + _mf.getSizeY() * cbg_size.value.Height)),
				 _cTop, _cBottom, _border){
			fieldSize_plusBorder = size;
			mf = _mf;
			cellsBorderGUI = new DBlockGUI(_gui, new Container<Point>(new Point()), cbg_size, cbg_cTop, cbg_cBottom, cbg_border, cbg_dBorder, null);
			cgui = new CellGUI(gui);
		}

		/** Destroyes the minefield gui object
		*
		*/
		~MinefieldGUI(){
		//delete cbg_pTop;
		//delete cellsBorderGUI;
		//delete fieldSize_plusBorder;
		//delete cgui;
		}

		public void mfChange(){
			fieldSize_plusBorder.value.Width = border*2+mf.getSizeX() * (cellsBorderGUI.size.value.Width);
			fieldSize_plusBorder.value.Height = border*2+mf.getSizeY() * (cellsBorderGUI.size.value.Height);
		}

		/** Draws all the cells from scratch to the gui. 
		*	It assumes that the cellspace has been cleared previously.
		*/
		public void drawCells(Graphics g)
		{
			drawBorder(g);
			for (int i = 0; i < mf.getSizeX(); i++)
			{
				for (int j = 0; j < mf.getSizeY(); j++)
				{
					drawCell(g, new Point(i, j));
				}
			}
		}

	/**	Draws all the cells listed
	*	@param cells Draws the cells held by this Linked List
	*/
		public void drawCells(Graphics g, List<Point> cells)
		{
			foreach (Point cell in cells)
				redrawCell(g, cell);
		} 
	

		/// <summary>
		/// Draws a cell from scratch to the gui.
		/// <remarks>
		/// It assumes that the cell has been cleared previously.
		/// </remarks>
		/// <param name="cell">The cell to draw</param>
		/// </summary>
		public void drawCell(Graphics g, Point cell)
		{
			cellsBorderGUI.topLeft.value = topLeft.value + new Size(border + cell.X * cellsBorderGUI.size.value.Width, border + cell.Y * cellsBorderGUI.size.value.Height);
			cellsBorderGUI.dblock = mf.cells(cell);
			Cell c = mf.cells(cell);
			cellsBorderGUI.drawBorder(g);
			switch (c.cState)
			{
				case Cell.STATE.untouched:

					break;
				case Cell.STATE.flagged:
					{
						Color colour;
						if (c.player != -1)
							colour = gui.gcc.players[c.player].colour;
						else
							colour = Color.Gray;
						cgui.drawPicture(g, CellGUI.flag, colour, cellsBorderGUI.topLeft);
						break;
					}
				case Cell.STATE.pressed:

					break;
				case Cell.STATE.revealed:
					drawRevealed(g, cellsBorderGUI, c);
					break;

			}
		}

		/** Draws a cell's changes after it's state has changed.
		*	@param cell	The cell to draw.
		*/
		public void redrawCell(Graphics g, Point cell)
		{
			cellsBorderGUI.topLeft.value = topLeft.value + new Size(border + cell.X * cellsBorderGUI.size.value.Width, border + cell.Y * cellsBorderGUI.size.value.Height);
			cellsBorderGUI.dblock = mf.cells(cell);
			Cell c = mf.cells(cell);

			switch (c.cState)
			{
				case Cell.STATE.untouched:
					{
						if (c.pState == Cell.STATE.flagged)
						{
							cgui.wipePicture(g, CellGUI.flag, cellsBorderGUI.topLeft);
						}
						if (c.pState == Cell.STATE.pressed)
						{
							cellsBorderGUI.wipeShadow(g);
							cellsBorderGUI.drawBorder(g);
						}
						break;
					}
				case Cell.STATE.flagged:
					{
						if (c.pState == Cell.STATE.untouched)
						{

						}
						if (c.pState == Cell.STATE.pressed)
						{
							cellsBorderGUI.wipeShadow(g);
							cellsBorderGUI.drawBorder(g);
						}
						cgui.drawPicture(g, CellGUI.flag, gui.gcc.players[c.player].colour, cellsBorderGUI.topLeft);
						break;
					}
				case Cell.STATE.pressed:
					{
						if (c.pState == Cell.STATE.flagged)
						{
							cgui.wipePicture(g, CellGUI.flag, cellsBorderGUI.topLeft);
						}
						if (c.pState == Cell.STATE.untouched)
						{

						}
						cellsBorderGUI.wipeBorder(g);
						cellsBorderGUI.drawBorder(g);
						break;
					}
				case Cell.STATE.revealed:
					{
						if (c.pState == Cell.STATE.flagged)
						{
							cgui.wipePicture(g, CellGUI.flag, cellsBorderGUI.topLeft);
							cellsBorderGUI.wipeBorder(g);
							cellsBorderGUI.drawBorder(g);
						}
						if (c.pState == Cell.STATE.pressed)
						{

						}
						if (c.pState == Cell.STATE.untouched)
						{
							cellsBorderGUI.wipeBorder(g);
							cellsBorderGUI.drawBorder(g);
						}
						drawRevealed(g, cellsBorderGUI, c);
						break;
					}
			}
		}

		/** This draws the revealed bit of a cell, in all states of the game...
		*	Well that's the plan, it's not quite there just yet.
		*	@param cellgui The cell's GUI pointer... it's border.
		*	@param c The actuall cell in the minefield.
		*/
		public int drawRevealed(Graphics g, DBlockGUI cellgui, Cell c)
		{
			SolidBrush sbrush = new SolidBrush(Color.Transparent);
            Color revealingPlayerColour = Color.Red;
			if (c.player != -1)
			{
                revealingPlayerColour = gui.gcc.players[c.player].colour;
                sbrush.Color = Player.MixedColour(revealingPlayerColour, gui.cBg);
			}

			Brush brush = (Brush)sbrush.Clone();
			g.FillRectangle(brush,
				cellsBorderGUI.topLeft.value.X + cellsBorderGUI.dBorder,
				cellsBorderGUI.topLeft.value.Y + cellsBorderGUI.dBorder,
				cellsBorderGUI.size.value.Width - cellsBorderGUI.dBorder,
				cellsBorderGUI.size.value.Height - cellsBorderGUI.dBorder);

			if (c.isBomb)
			{
                cgui.drawPicture(g, CellGUI.bomb, revealingPlayerColour, cellsBorderGUI.topLeft);
			}
			else
			{
				if (gui.gcc.getEndGame())
				{
					if(c.cState == Cell.STATE.flagged && c.isBomb){
                        cgui.drawPicture(g, CellGUI.falseBomb, revealingPlayerColour, cellgui.topLeft);
					}
					else{
						if(c.isBomb){
							cgui.drawPicture(g, CellGUI.bomb, Color.Empty, cellgui.topLeft);
						}

					}
				}
				if (c.neighbourBombs != 0)
				{
                    cgui.drawPicture(g, c.neighbourBombs, revealingPlayerColour, cellsBorderGUI.topLeft);
				}
			}
			return 0;
		}

	/**	Converts the mouse location within the GUI to the mouse position on the minefield
	*	@param	mouseLocation The location of the mouse in the GUI.
	*	@return the location of the mouse in to the minefield cells.
	*/
		public Container<Point> getCellFromPoint(Container<Point> ml){
			return new Container<Point>(new Point((ml.value.X - (topLeft.value.X + border)) / cellsBorderGUI.size.value.Width,
						(ml.value.Y - (topLeft.value.Y + border)) / cellsBorderGUI.size.value.Height));
		}
	}
}
