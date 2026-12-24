#ifndef _SCORE_H
#define _SCORE_H

class Score {
public:

	struct scoreSheet {
		int current_player;
		int cp_score;
		vector<int> wrongFlagOwners;	/**< whose wrong flags have been opened. listed once for each flag */

		scoreSheet(int player=0){
			current_player = player;
			cp_score = 0;
		}
	};

	static void getPointsFromRevealing(Minefield* mf, int howToScore, Point* point, 
		bool reveal_surroundings, bool first_revealer, scoreSheet* score);

	static void getPointsFromFlaging(Minefield* mf, int howToScore, Point* point,
		bool flagged, scoreSheet* score);

	static void getPointsFromBadFlagging(int howToScore, scoreSheet* score);

	/** What the owner of a wrong flag loses when another player opens that cell */
	static int getWrongFlagPenalty(int howToScore);

	static int PreviousPlayerIncorrectlyFlaggedCellDeduction;
	static int RevealedBombCell;
	static double PointsForNeighboursMultiplier;
	static int FlaggedCell;
	static int EndGameIncorrectlyFlaggedCell;
	static int ThreeBeeVee; 

};

#endif // _SCORE_H