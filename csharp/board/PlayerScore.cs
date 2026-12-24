using System;
using System.Collections.Generic;
using System.Text;

namespace board
{
	public class PlayerScore
	{
		private int score;
		public int Score
		{ 
			get { return score; }
			set { score = value; }
		}
		public PlayerScore(int score) {Score = score;}
	}
}
