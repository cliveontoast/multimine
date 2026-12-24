using System;
using System.Collections.Generic;
using System.Text;

namespace Multimine
{
	public class MiningConstants
	{
		public const int NETWORK_ERROR			= 29971;
		public const int SERVER_MMPSOCKET_EVENT	= 29972;
		public const int CLIENT_MMPSOCKET_EVENT	= 29973;
		public const int SERVER_LISTENING_SOCKET_EVENT	= 29974;
		public const int SERVER_TEMPSOCK_EVENT	= 29975;
		public const int SERVER_ACCEPTED_CLIENT_CONNECTION = 29976;
		public const int ID_GAME_START_TIMER = 29977;
		public const int CREATE_GAME_BEGINNING_DIALOG = 29978;
		public const int ID_GAME_SECONDS_SINCE_START = 29979;
		public const int LUIGI_MMPSOCKET_EVENT = 29980;

		public const int DEATHMATCH = 0;
		public const int CAPTURE_THE_FLAG = 99;
		public const int TOURNAMENT = 1;
		public const int THREE_BEE_VEE = 2;

		public const int BEGINNER = 0 ;
		public const int INTERMEDIATE = 1;
		public const int EXPERT = 2;
		public const int HUGE = 3;

		public const int DEFAULT_END_GAME_INCORRECT_FLAG_PENALTY = 40;
		public const int DEFAULT_FLAGGED_CELL = 0;
		public const int DEFAULT_PREVIOUS_PLAYER_INCORRECT_FLAG_PENALTY = 30;
		public const int DEFAULT_REVEAL_MINE = 20;
		public const int DEFAULT_MULTIPLIER = 1;
		public const int DEFAULT_PLAYERS = 4;
		
		
		public const int CLIENT_TIMEOUT = 5000;
		public const int ONE_SECOND_IN_MILLISECONDS = 1000;

		public const int MAX_RETRY_LIMIT_ERROR = 1;
		public const int ARRAY_POPULATED = 0;

		// hopefully this version number doesnt go over.. 5 characters wide.
		// the about box proc has this limit on the text

		public const string MULTIMINE_VERSION_STRING = "28";
		public const int MULTI_MINE_VERSION = 28;
		public const int MULTI_MINE_VERSION_MINIMUM_COMPATIBILITY = 28;

		public const int DEFAULT_PORT = 14988;

		public const int SERVER_DEFAULT_MAX_PLAYERS = 4;
		public const string SERVER_DEFAULT_NAME = "Anonymous Multimine Server";
		
	}
}
