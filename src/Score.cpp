#include "multimine.h"

int Score::PreviousPlayerIncorrectlyFlaggedCellDeduction;
int Score::RevealedBombCell;
double Score::PointsForNeighboursMultiplier;
int Score::FlaggedCell;
int Score::EndGameIncorrectlyFlaggedCell;
int Score::ThreeBeeVee;

void Score::getPointsFromRevealing(Minefield* mf, int howToScore, Point* point, bool reveal_surroundings, bool first_revealer, Score::scoreSheet* score)
{

	switch(howToScore)
	{
		case DEATHMATCH:
		{
			if(mf->cells(point)->pState == Cell::flagged && !mf->cells(point)->isBomb){
				score->pp_score += -30;
			}

			if(mf->cells(point)->isBomb){
				score->cp_score += -20;
				return; 
			}

			else if(reveal_surroundings){
				if(first_revealer){
					score->cp_score += mf->cells(point)->neighbourBombs;
					return;
				}
			}
			else {
				score->cp_score += mf->cells(point)->neighbourBombs;
				return;
			}
		}
		case TOURNAMENT:
		{
			if(mf->cells(point)->pState == Cell::flagged && !mf->cells(point)->isBomb){
				score->pp_score += -Score::PreviousPlayerIncorrectlyFlaggedCellDeduction;
			}

			if(mf->cells(point)->isBomb){
				score->cp_score += -Score::RevealedBombCell;
				return;
			}
			else if(reveal_surroundings){
				if(first_revealer){
					score->cp_score += mf->cells(point)->neighbourBombs * Score::PointsForNeighboursMultiplier;
					return;
				}
			}
			else {
				
				score->cp_score += mf->cells(point)->neighbourBombs * Score::PointsForNeighboursMultiplier ;
				return;
			}
		}
		case THREE_BEE_VEE:
		{
			if(mf->cells(point)->pState == Cell::flagged && !mf->cells(point)->isBomb){
				score->pp_score += -Score::PreviousPlayerIncorrectlyFlaggedCellDeduction;
			}

			if(mf->cells(point)->isBomb){
				score->cp_score += -Score::RevealedBombCell;
				return;
			}
			else if(reveal_surroundings){
				if(first_revealer){
					if (mf->cells(point)->scoreAvailable){
						score->cp_score += Score::ThreeBeeVee;
						mf->changeScoreAvailability(point);
					}
					return;
				}
			}
			else if (mf->cells(point)->scoreAvailable){
				score->cp_score += Score::ThreeBeeVee;
				mf->changeScoreAvailability(point);
				return;
			}
		}
	}
}

void Score::getPointsFromFlaging(Minefield* mf, int howToScore, Point* point,
								 bool flagged, scoreSheet* score)
{
	switch(howToScore){
		case DEATHMATCH:
		{
			if(flagged){
				score->cp_score += 5;
				return;
			}
			else {
				score->cp_score += -5;
				return;
			}
		}
		case TOURNAMENT:
		case THREE_BEE_VEE:
		{
			if(flagged){
				score->cp_score += Score::FlaggedCell;
				return;
			}
			else {
				score->cp_score += -Score::FlaggedCell;
				return;
			}
		}
	}
}

void Score::getPointsFromBadFlagging(int howToScore, scoreSheet* score){
	Score::FlaggedCell = 8;
	switch(howToScore)
	{
		case DEATHMATCH:
		{
			score->cp_score += -40;
			return;
		}
		case TOURNAMENT:
		case THREE_BEE_VEE:
		{
			score->cp_score += -Score::EndGameIncorrectlyFlaggedCell;
			return;
		}
	}
}