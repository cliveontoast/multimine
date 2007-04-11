using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Multimine
{
	public class Score
    {

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct scoreSheet
		{
		    public int current_player;
            public int cp_score;
            public int previous_player;
            public int pp_score;
	    }

	    public static int PreviousPlayerIncorrectlyFlaggedCellDeduction;
	    public static int RevealedBombCell;
	    public static double PointsForNeighboursMultiplier;
	    public static int FlaggedCell;
	    public static int EndGameIncorrectlyFlaggedCell;
	    public static int ThreeBeeVee; 

        public static void getPointsFromRevealing(Minefield mf, int howToScore, Container<Point> point, bool reveal_surroundings, bool first_revealer, scoreSheet score)
        {
	        switch(howToScore)
	        {
		        case MiningConstants.DEATHMATCH:
		        {
					if (mf.cells(point).pState == Cell.STATE.flagged && !mf.cells(point).isBomb)
                    {
				        score.pp_score += -30;
			        }

			        if(mf.cells(point).isBomb)
                    {
				        score.cp_score += -20;
						return; 
			        }

			        else if(reveal_surroundings)
					{
				        if(first_revealer)
						{
							score.cp_score += mf.cells(point).neighbourBombs;
					        return;
				        }
			        }
			        else
					{
						score.cp_score += mf.cells(point).neighbourBombs;
				        return;
			        }
					break;
		        }
		        case MiningConstants.TOURNAMENT:
		        {
					if(mf.cells(point).pState == Cell.STATE.flagged && !mf.cells(point).isBomb){
						score.pp_score += -Score.PreviousPlayerIncorrectlyFlaggedCellDeduction;
			        }

					if(mf.cells(point).isBomb){
						score.cp_score += -Score.RevealedBombCell;
						return;
			        }
			        else if(reveal_surroundings){
				        if(first_revealer){
							score.cp_score += (int)(mf.cells(point).neighbourBombs * Score.PointsForNeighboursMultiplier);
					        return;
				        }
			        }
			        else {
        				
						score.cp_score += (int)(mf.cells(point).neighbourBombs * Score.PointsForNeighboursMultiplier);
				        return;
			        }
					break;
		        }
		        case MiningConstants.THREE_BEE_VEE:
		        {
					if (mf.cells(point).pState == Cell.STATE.flagged && !mf.cells(point).isBomb)
					{
						score.pp_score += -Score.PreviousPlayerIncorrectlyFlaggedCellDeduction;
			        }

					if(mf.cells(point).isBomb){
						score.cp_score += -Score.RevealedBombCell;
				        return;
			        }
			        else if(reveal_surroundings){
				        if(first_revealer){
					if (mf.cells(point).scoreAvailable != 0)
						score.cp_score += Score.ThreeBeeVee;
						mf.changeScoreAvailability(point);
					        return;
				        }
			        }
					else if (mf.cells(point).scoreAvailable != 0){
						score.cp_score += Score.ThreeBeeVee;
						mf.changeScoreAvailability(point);
				        return;
			        }
					break;
		        }
	        }
        }

		public static void getPointsFromFlaging(Minefield mf, int howToScore, Container<Point> point,
								         bool flagged, scoreSheet score)
        {
	        switch(howToScore){
				case MiningConstants.DEATHMATCH:
		        {
			        if(flagged){
						score.cp_score += 5;
				        return;
			        }
			        else {
				score.cp_score += -5;
				        return;
			        }
		        }
			case MiningConstants.TOURNAMENT:
			case MiningConstants.THREE_BEE_VEE:
		        {
			        if(flagged){
				score.cp_score += Score.FlaggedCell;
				        return;
			        }
			        else {
				score.cp_score += -Score.FlaggedCell;
				        return;
			        }
		        }
	        }
        }

		public static void getPointsFromBadFlagging(int howToScore, scoreSheet score){
				Score.FlaggedCell = 8;
				switch (howToScore)
				{
					case MiningConstants.DEATHMATCH:
						{
							score.cp_score += -40;
							return;
						}
					case MiningConstants.TOURNAMENT:
					case MiningConstants.THREE_BEE_VEE:
						{
							score.cp_score += -Score.EndGameIncorrectlyFlaggedCell;
							return;
						}
				}
			}
        }
    }

