using System;
using System.Collections.Generic;
using System.Text;
using System.Drawing;
using System.Runtime.InteropServices;

namespace Multimine
{
	public interface INetworkMessage { }

	partial class Network
	{
		public const int NAME_MAX = 32;
		public const int CHAT_MAX = 100;
	
		public struct mmpMSG
		{
			public MMP mmpHead;
			public int length;
			public uint bytesTransfered;
			public byte[] data; // data is message head + actual data
			public int playerNo;

			/// <summary>
			/// Displays a string representation to create the object
			/// </summary>
			/// <returns></returns>
			public new string ToString()
			{
				string mmpString = " new mmpMSG(MMP." + mmpHead.ToString() + ", " + length.ToString() + ", " + bytesTransfered.ToString() + ", new byte[]{ ";
				
				for (int i = 0; i < this.data.Length; i++)
				{
					mmpString += this.data[i].ToString() + ", ";
				}
				return mmpString.Substring(0, mmpString.Length - 2) + " })";
			}

			public mmpMSG(MMP _mmpHead, int _length, uint _bytesTransfered, byte[] _data, int _playerNo)
			{
				this.mmpHead = _mmpHead;
				this.length = _length;
				this.bytesTransfered = _bytesTransfered;
				this.data = _data;
				this.playerNo = _playerNo;
			}
		}

		public enum denyReason
		{
			dr_server_full,
			dr_version_mismatch,
			dr_invalid_hash,
			dr_game_in_progress,
		}

		public static int messageSizes(MMP head)
		{
			switch (head)
			{
				case MMP.mmp_server_deny_new_client: return Marshal.SizeOf(typeof(mmpMSG_server_deny_new_client));
				case MMP.mmp_server_request_client_data: return Marshal.SizeOf(typeof(mmpMSG_server_request_client_data));
				case MMP.mmp_client_reply_client_data: return Marshal.SizeOf(typeof(mmpMSG_client_reply_client_data));
				case MMP.mmp_server_full: return 0;
				case MMP.mmp_server_accept_new_client: return Marshal.SizeOf(typeof(mmpMSG_client_details));

				case MMP.mmp_server_send_another_client: // fall through
				case MMP.mmp_server_broadcast_new_client: return Marshal.SizeOf(typeof(mmpMSG_client_details));

				case MMP.mmp_server_variable_change: return Marshal.SizeOf(typeof(mmpMSG_server_variable_change));
				case MMP.mmp_server_details: return Marshal.SizeOf(typeof(mmpMSG_server_details));
				case MMP.mmp_client_request_server_details: return 0;
				case MMP.mmp_client_change_name: return Marshal.SizeOf(typeof(mmpMSG_client_change_name));
				case MMP.mmp_client_change_colour: return Marshal.SizeOf(typeof(mmpMSG_client_change_colour));
				case MMP.mmp_server_broadcast_client_name: return Marshal.SizeOf(typeof(mmpMSG_server_broadcast_client_name));
				case MMP.mmp_server_broadcast_client_colour: return Marshal.SizeOf(typeof(mmpMSG_server_broadcast_client_colour));
				case MMP.mmp_server_broadcast_client_leaving: return Marshal.SizeOf(typeof(mmpMSG_server_broadcast_client_leaving));
				case MMP.mmp_server_broadcast_begin_game: return Marshal.SizeOf(typeof(mmpMSG_server_broadcast_begin_game));
				case MMP.mmp_server_broadcast_accepting_clicks: return 0;
				case MMP.mmp_client_returns_minefield_hash: return Marshal.SizeOf(typeof(mmpMSG_client_returns_minefield_hash));
				case MMP.mmp_server_hash_reply: return Marshal.SizeOf(typeof(mmpMSG_server_hash_reply));
				case MMP.mmp_client_minefield_click: return Marshal.SizeOf(typeof(mmpMSG_client_minefield_click));
				case MMP.mmp_server_broadcast_minefield_click: return Marshal.SizeOf(typeof(mmpMSG_server_broadcast_minefield_click));
				case MMP.mmp_server_broadcast_player_change_score: return Marshal.SizeOf(typeof(mmpMSG_server_broadcast_player_change_score));
				case MMP.mmp_server_broadcast_end_game: return 0;

				// these two stay together
				case MMP.mmp_server_broadcast_chat_message:					//fall through
				case MMP.mmp_client_chat_message: return Marshal.SizeOf(typeof(mmpMSG_chat_message));
			}
			throw new Exception("the header " + head.ToString() + " wasn't catered for");
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_request_client_data : INetworkMessage
		{
			public int server_hash;
			public int maxPlayers;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_deny_new_client : INetworkMessage
		{
			public denyReason deny_reason;
			public int extra_information;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_variable_change : INetworkMessage
		{
			public int variable;
			public int value;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_client_change_colour : INetworkMessage
		{
			public Color colour;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_broadcast_client_colour : INetworkMessage
		{
			public int player;
			public Color colour;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_broadcast_client_leaving : INetworkMessage
		{
			public int player;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_broadcast_begin_game : INetworkMessage
		{
			public int seed;
			public int height;
			public int width;
			public int mines;
			public int game_type;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_client_returns_minefield_hash : INetworkMessage
		{
			public int hash;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_hash_reply : INetworkMessage
		{
			public bool accepted;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_client_minefield_click : INetworkMessage
		{
			public GUI.Mouse_Action ma;
			public Point p;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_broadcast_minefield_click : INetworkMessage
		{
			public mmpMSG_client_minefield_click click;
			public Score.scoreSheet score;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_broadcast_player_change_score : INetworkMessage
		{
			public Score.scoreSheet score;
		}


		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_details : INetworkMessage
		{
			//[MarshalAs(UnmanagedType.ByValTStr, SizeConst = Network.NAME_MAX)]
			public char serverTitle;
			public double cellMultiplier;
			public int port;
			public int combo_size;
			public int combo_game_type;
			public int height;
			public int width;
			public int mines;
			public bool endGame;
			public int incorrectFlagPenalty;
			public int flaggedCell;
			public int previousPlayerFlagPenalty;
			public int revealMine;
		}
		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_client_reply_client_data : INetworkMessage
		{
			public Color colour;
			//[MarshalAs(UnmanagedType.ByValTStr, SizeConst = Network.NAME_MAX)]
			public char name;
			public int server_hash;
			public int version;
		}
		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_client_details : INetworkMessage
		{
			public Color colour;
			//[MarshalAs(UnmanagedType.ByValTStr, SizeConst = Network.NAME_MAX)]
			public char name;
			public int playerNo;
		}
		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_client_change_name : INetworkMessage
		{
			//[MarshalAs(UnmanagedType.ByValTStr, SizeConst = Network.NAME_MAX)]
			public char name;
		}
		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_server_broadcast_client_name : INetworkMessage
		{
			public int player;
			//[MarshalAs(UnmanagedType.ByValTStr, SizeConst = Network.NAME_MAX)]
			public char name;
		}
		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_chat_message : INetworkMessage
		{
			public int length_of_text;
			public int player;
			//[MarshalAs(UnmanagedType.ByValTStr, SizeConst = Network.CHAT_MAX)]
			public char text;
		}

		[StructLayout(LayoutKind.Sequential, Pack = 1, CharSet = CharSet.Ansi)]
		public struct mmpMSG_Header : INetworkMessage
		{
			public MMP mmp;
			public mmpMSG_Header(MMP _mmp)
			{
				mmp = _mmp;
			}
		}

		public enum MMP : int
		{
			// multimine protocol _ server/client sends message _ message type

			// denys the client into the game
			mmp_server_deny_new_client,
			// server requests client information to add player
			mmp_server_request_client_data,

			// client sends player information
			mmp_client_reply_client_data,
			// server response: 
			// server is full
			mmp_server_full,
			// accepts the new client to the game.
			mmp_server_accept_new_client,
			// server broadcasts a new player to the game
			mmp_server_broadcast_new_client,
			// server sends new player all other player details
			mmp_server_send_another_client,


			// client changes their settings
			mmp_client_change_name,
			mmp_client_change_colour,

			// server broadcasts the changes to the player
			mmp_server_broadcast_client_name,
			mmp_server_broadcast_client_colour,


			// client sending click
			mmp_client_minefield_click,
			// server broadcasts client left click on the board
			mmp_server_broadcast_minefield_click,


			// server broadcasts the game has started
			mmp_server_broadcast_begin_game,

			// server boardcasts the game has finally begun
			mmp_server_broadcast_accepting_clicks,

			// server ends game
			mmp_server_broadcast_end_game,

			// server changes a players score cause it feels like it
			mmp_server_broadcast_player_change_score,

			// client leaves the game
			mmp_client_leave_server,
			// server broadcasts tha player has left
			mmp_server_broadcast_client_leaving,

			// client returns the hash of the minefield it created
			mmp_client_returns_minefield_hash,
			// server accepts or rejects the hash
			mmp_server_hash_reply,


			// client send chat to server
			mmp_client_chat_message,
			// server broadcasts received chat
			mmp_server_broadcast_chat_message,

			// sent if the server receives a bad packet. reason follows presumably.
			mmp_server_received_bad_packet,

			// a variable in the pre game settings has been changed
			mmp_server_variable_change,

			mmp_client_request_server_details,

			mmp_server_details,

			/*****************************************************
			this stays at the end at all times
			*****************************************************/
			mmp_counter,
		}
	}

	/// <summary>
	/// WinSock Error Codes.
	/// <remarks>
	/// 10000 to 11999. WinSock error codes are also defined in Winerror.h and WinSock.h and WinSock2.h
	/// </remarks>
	/// </summary>
	/// 
	public class WSA_ErrorCode
	{
		/// <summary>
		/// MessageId: WSAEINTR.
		///
		/// <remarks> A blocking operation was interrupted by a call to WSACancelBlockingCall.</remarks>
		/// </summary>
		public const int WSAEINTR                         = 10004;

		/// <summary>
		/// MessageId: WSAEBADF.
		///
		/// <remarks> The file handle supplied is not valid.</remarks>
		/// </summary>
		public const int WSAEBADF                         = 10009;

		/// <summary>
		/// MessageId: WSAEACCES.
		///
		/// <remarks> An attempt was made to access a socket in a way forbidden by its access permissions.</remarks>
		/// </summary>
		public const int WSAEACCES                        = 10013;

		/// <summary>
		/// MessageId: WSAEFAULT.
		///
		/// <remarks> The system detected an invalid pointer address in attempting to use a pointer argument in a call.</remarks>
		/// </summary>
		public const int WSAEFAULT                        = 10014;

		/// <summary>
		/// MessageId: WSAEINVAL.
		///
		/// <remarks> An invalid argument was supplied.</remarks>
		/// </summary>
		public const int WSAEINVAL                        = 10022;

		/// <summary>
		/// MessageId: WSAEMFILE.
		///
		/// <remarks> Too many open sockets.</remarks>
		/// </summary>
		public const int WSAEMFILE                        = 10024;

		/// <summary>
		/// MessageId: WSAEWOULDBLOCK.
		///
		/// <remarks> A non-blocking socket operation could not be completed immediately.</remarks>
		/// </summary>
		public const int WSAEWOULDBLOCK                   = 10035;

		/// <summary>
		/// MessageId: WSAEINPROGRESS.
		///
		/// <remarks> A blocking operation is currently executing.</remarks>
		/// </summary>
		public const int WSAEINPROGRESS                   = 10036;

		/// <summary>
		/// MessageId: WSAEALREADY.
		///
		/// <remarks> An operation was attempted on a non-blocking socket that already had an operation in progress.</remarks>
		/// </summary>
		public const int WSAEALREADY                      = 10037;

		/// <summary>
		/// MessageId: WSAENOTSOCK.
		///
		/// <remarks> An operation was attempted on something that is not a socket.</remarks>
		/// </summary>
		public const int WSAENOTSOCK                      = 10038;

		/// <summary>
		/// MessageId: WSAEDESTADDRREQ.
		///
		/// <remarks> A required address was omitted from an operation on a socket.</remarks>
		/// </summary>
		public const int WSAEDESTADDRREQ                  = 10039;

		/// <summary>
		/// MessageId: WSAEMSGSIZE.
		///
		/// <remarks> A message sent on a datagram socket was larger than the internal message buffer or some other network limit, or the buffer used to receive a datagram into was smaller than the datagram itself.</remarks>
		/// </summary>
		public const int WSAEMSGSIZE                      = 10040;

		/// <summary>
		/// MessageId: WSAEPROTOTYPE.
		///
		/// <remarks> A protocol was specified in the socket function call that does not support the semantics of the socket type requested.</remarks>
		/// </summary>
		public const int WSAEPROTOTYPE                    = 10041;

		/// <summary>
		/// MessageId: WSAENOPROTOOPT.
		///
		/// <remarks> An unknown, invalid, or unsupported option or level was specified in a getsockopt or setsockopt call.</remarks>
		/// </summary>
		public const int WSAENOPROTOOPT                   = 10042;

		/// <summary>
		/// MessageId: WSAEPROTONOSUPPORT.
		///
		/// <remarks> The requested protocol has not been configured into the system, or no implementation for it exists.</remarks>
		/// </summary>
		public const int WSAEPROTONOSUPPORT               = 10043;

		/// <summary>
		/// MessageId: WSAESOCKTNOSUPPORT.
		///
		/// <remarks> The support for the specified socket type does not exist in this address family.</remarks>
		/// </summary>
		public const int WSAESOCKTNOSUPPORT               = 10044;

		/// <summary>
		/// MessageId: WSAEOPNOTSUPP.
		///
		/// <remarks> The attempted operation is not supported for the type of object referenced.</remarks>
		/// </summary>
		public const int WSAEOPNOTSUPP                    = 10045;

		/// <summary>
		/// MessageId: WSAEPFNOSUPPORT.
		///
		/// <remarks> The protocol family has not been configured into the system or no implementation for it exists.</remarks>
		/// </summary>
		public const int WSAEPFNOSUPPORT                  = 10046;

		/// <summary>
		/// MessageId: WSAEAFNOSUPPORT.
		///
		/// <remarks> An address incompatible with the requested protocol was used.</remarks>
		/// </summary>
		public const int WSAEAFNOSUPPORT                  = 10047;

		/// <summary>
		/// MessageId: WSAEADDRINUSE.
		///
		/// <remarks> Only one usage of each socket address (protocol/network address/port) is normally permitted.</remarks>
		/// </summary>
		public const int WSAEADDRINUSE                    = 10048;

		/// <summary>
		/// MessageId: WSAEADDRNOTAVAIL.
		///
		/// <remarks> The requested address is not valid in its context.</remarks>
		/// </summary>
		public const int WSAEADDRNOTAVAIL                 = 10049;

		/// <summary>
		/// MessageId: WSAENETDOWN
		///
		/// <remarks>
		///  A socket operation encountered a dead network.</remarks>
		/// </sumary>
		public const int WSAENETDOWN = 10050;

		/// <summary>
		/// MessageId: WSAENETUNREACH
		///
		/// <remarks>
		///  A socket operation was attempted to an unreachable network.</remarks>
		/// </summary>
		public const int WSAENETUNREACH = 10051;

		/// <summary>
		/// MessageId: WSAENETRESET
		///
		/// <remarks>
		///  The connection has been broken due to keep-alive activity detecting a failure while the operation was in progress.</remarks>
		/// </summary>
		public const int WSAENETRESET = 10052;

		/// <summary>
		/// MessageId: WSAECONNABORTED
		///
		/// <remarks>
		///  An established connection was aborted by the software in your host machine.</remarks>
		/// </summary>
		public const int WSAECONNABORTED = 10053;

		/// <summary>
		/// MessageId: WSAECONNRESET
		///
		/// <remarks>
		///  An existing connection was forcibly closed by the remote host.</remarks>
		/// </summary>
		public const int WSAECONNRESET = 10054;

		/// <summary>
		/// MessageId: WSAENOBUFS
		///
		/// <remarks>  An operation on a socket could not be performed because the system lacked sufficient buffer space or because a queue was full.</remarks>
		/// </summary>
		public const int WSAENOBUFS                       = 10055;

		/// <summary>
		/// MessageId: WSAEISCONN
		///
		/// <remarks>  A connect request was made on an already connected socket.</remarks>
		/// </summary>
		public const int WSAEISCONN                       = 10056;

		/// <summary>
		/// MessageId: WSAENOTCONN
		///
		/// <remarks>  A request to send or receive data was disallowed because the socket is not connected and (when sending on a datagram socket using a sendto call) no address was supplied.</remarks>
		/// </summary>
		public const int WSAENOTCONN                      = 10057;

		/// <summary>
		/// MessageId: WSAESHUTDOWN
		///
		/// <remarks>  A request to send or receive data was disallowed because the socket had already been shut down in that direction with a previous shutdown call.</remarks>
		/// </summary>
		public const int WSAESHUTDOWN                     = 10058;

		/// <summary>
		/// MessageId: WSAETOOMANYREFS
		///
		/// <remarks>  Too many references to some kernel object.</remarks>
		/// </summary>
		public const int WSAETOOMANYREFS                  = 10059;

		/// <summary>
		/// MessageId: WSAETIMEDOUT
		///
		/// <remarks>  A connection attempt failed because the connected party did not properly respond after a period of time, or established connection failed because connected host has failed to respond.</remarks>
		/// </summary>
		public const int WSAETIMEDOUT                     = 10060;

		/// <summary>
		/// MessageId: WSAECONNREFUSED
		///
		/// <remarks>  No connection could be made because the target machine actively refused it.</remarks>
		/// </summary>
		public const int WSAECONNREFUSED                  = 10061;

		/// <summary>
		/// MessageId: WSAELOOP
		///
		/// <remarks>  Cannot translate name.</remarks>
		/// </summary>
		public const int WSAELOOP                         = 10062;

		/// <summary>
		/// MessageId: WSAENAMETOOLONG
		///
		/// <remarks>  Name component or name was too long.</remarks>
		/// </summary>
		public const int WSAENAMETOOLONG                  = 10063;

		/// <summary>
		/// MessageId: WSAEHOSTDOWN
		///
		/// <remarks>  A socket operation failed because the destination host was down.</remarks>
		/// </summary>
		public const int WSAEHOSTDOWN                     = 10064;

		/// <summary>
		/// MessageId: WSAEHOSTUNREACH
		///
		/// <remarks>  A socket operation was attempted to an unreachable host.</remarks>
		/// </summary>
		public const int WSAEHOSTUNREACH                  = 10065;

		/// <summary>
		/// MessageId: WSAENOTEMPTY
		///
		/// <remarks>  Cannot remove a directory that is not empty.</remarks>
		/// </summary>
		public const int WSAENOTEMPTY                     = 10066;

		/// <summary>
		/// MessageId: WSAEPROCLIM
		///
		/// <remarks>  A Windows Sockets implementation may have a limit on the number of applications that may use it simultaneously.</remarks>
		/// </summary>
		public const int WSAEPROCLIM                      = 10067;

		/// <summary>
		/// MessageId: WSAEUSERS
		///
		/// <remarks>  Ran out of quota.</remarks>
		/// </summary>
		public const int WSAEUSERS                        = 10068;

		/// <summary>
		/// MessageId: WSAEDQUOT
		///
		/// <remarks>  Ran out of disk quota.</remarks>
		/// </summary>
		public const int WSAEDQUOT                        = 10069;

		/// <summary>
		/// MessageId: WSAESTALE
		///
		/// <remarks>  File handle reference is no longer available.</remarks>
		/// </summary>
		public const int WSAESTALE                        = 10070;

		/// <summary>
		/// MessageId: WSAEREMOTE
		///
		/// <remarks>  Item is not available locally.</remarks>
		/// </summary>
		public const int WSAEREMOTE                       = 10071;

		/// <summary>
		/// MessageId: WSASYSNOTREADY
		///
		/// <remarks>  WSAStartup cannot function at this time because the underlying system it uses to provide network services is currently unavailable.</remarks>
		/// </summary>
		public const int WSASYSNOTREADY                   = 10091;

		/// <summary>
		/// MessageId: WSAVERNOTSUPPORTED
		///
		/// <remarks>  The Windows Sockets version requested is not supported.</remarks>
		/// </summary>
		public const int WSAVERNOTSUPPORTED               = 10092;

		/// <summary>
		/// MessageId: WSANOTINITIALISED
		///
		/// <remarks>  Either the application has not called WSAStartup, or WSAStartup failed.</remarks>
		/// </summary>
		public const int WSANOTINITIALISED                = 10093;

		/// <summary>
		/// MessageId: WSAEDISCON
		///
		/// <remarks>  Returned by WSARecv or WSARecvFrom to indicate the remote party has initiated a graceful shutdown sequence.</remarks>
		/// </summary>
		public const int WSAEDISCON                       = 10101;

		/// <summary>
		/// MessageId: WSAENOMORE
		///
		/// <remarks>  No more results can be returned by WSALookupServiceNext.</remarks>
		/// </summary>
		public const int WSAENOMORE                       = 10102;

		/// <summary>
		/// MessageId: WSAECANCELLED
		///
		/// <remarks>  A call to WSALookupServiceEnd was made while this call was still processing. The call has been canceled.</remarks>
		/// </summary>
		public const int WSAECANCELLED                    = 10103;

		/// <summary>
		/// MessageId: WSAEINVALIDPROCTABLE
		///
		/// <remarks>  The procedure call table is invalid.</remarks>
		/// </summary>
		public const int WSAEINVALIDPROCTABLE             = 10104;

		/// <summary>
		/// MessageId: WSAEINVALIDPROVIDER
		///
		/// <remarks>  The requested service provider is invalid.</remarks>
		/// </summary>
		public const int WSAEINVALIDPROVIDER              = 10105;

		/// <summary>
		/// MessageId: WSAEPROVIDERFAILEDINIT
		///
		/// <remarks>  The requested service provider could not be loaded or initialized.</remarks>
		/// </summary>
		public const int WSAEPROVIDERFAILEDINIT           = 10106;

		/// <summary>
		/// MessageId: WSASYSCALLFAILURE
		///
		/// <remarks>  A system call that should never fail has failed.</remarks>
		/// </summary>
		public const int WSASYSCALLFAILURE                = 10107;

		/// <summary>
		/// MessageId: WSASERVICE_NOT_FOUND
		///
		/// <remarks>  No such service is known. The service cannot be found in the specified name space.</remarks>
		/// </summary>
		public const int WSASERVICE_NOT_FOUND             = 10108;

		/// <summary>
		/// MessageId: WSATYPE_NOT_FOUND
		///
		/// <remarks>  The specified class was not found.</remarks>
		/// </summary>
		public const int WSATYPE_NOT_FOUND                = 10109;

		/// <summary>
		/// MessageId: WSA_E_NO_MORE
		///
		/// <remarks>  No more results can be returned by WSALookupServiceNext.</remarks>
		/// </summary>
		public const int WSA_E_NO_MORE                    = 10110;

		/// <summary>
		/// MessageId: WSA_E_CANCELLED
		///
		/// <remarks>  A call to WSALookupServiceEnd was made while this call was still processing. The call has been canceled.</remarks>
		/// </summary>
		public const int WSA_E_CANCELLED                  = 10111;

		/// <summary>
		/// MessageId: WSAEREFUSED
		///
		/// <remarks>  A database query failed because it was actively refused.</remarks>
		/// </summary>
		public const int WSAEREFUSED                      = 10112;

		/// <summary>
		/// MessageId: WSAHOST_NOT_FOUND
		///
		/// <remarks>  No such host is known.</remarks>
		/// </summary>
		public const int WSAHOST_NOT_FOUND                = 11001;

		/// <summary>
		/// MessageId: WSATRY_AGAIN
		///
		/// <remarks>  This is usually a temporary error during hostname resolution and means that the local server did not receive a response from an authoritative server.</remarks>
		/// </summary>
		public const int WSATRY_AGAIN                     = 11002;

		/// <summary>
		/// MessageId: WSANO_RECOVERY
		///
		/// <remarks>  A non-recoverable error occurred during a database lookup.</remarks>
		/// </summary>
		public const int WSANO_RECOVERY                   = 11003;

		/// <summary>
		/// MessageId: WSANO_DATA
		///
		/// <remarks>  The requested name is valid, but no data of the requested type was found.</remarks>
		/// </summary>
		public const int WSANO_DATA                       = 11004;

		/// <summary>
		/// MessageId: WSA_QOS_RECEIVERS
		///
		/// <remarks>  At least one reserve has arrived.</remarks>
		/// </summary>
		public const int WSA_QOS_RECEIVERS                = 11005;

		/// <summary>
		/// MessageId: WSA_QOS_SENDERS
		///
		/// <remarks>  At least one path has arrived.</remarks>
		/// </summary>
		public const int WSA_QOS_SENDERS                  = 11006;

		/// <summary>
		/// MessageId: WSA_QOS_NO_SENDERS
		///
		/// <remarks>  There are no senders.</remarks>
		/// </summary>
		public const int WSA_QOS_NO_SENDERS               = 11007;

		/// <summary>
		/// MessageId: WSA_QOS_NO_RECEIVERS
		///
		/// <remarks>  There are no receivers.</remarks>
		/// </summary>
		public const int WSA_QOS_NO_RECEIVERS             = 11008;

		/// <summary>
		/// MessageId: WSA_QOS_REQUEST_CONFIRMED
		///
		/// <remarks>  Reserve has been confirmed.</remarks>
		/// </summary>
		public const int WSA_QOS_REQUEST_CONFIRMED        = 11009;

		/// <summary>
		/// MessageId: WSA_QOS_ADMISSION_FAILURE
		///
		/// <remarks>  Error due to lack of resources.</remarks>
		/// </summary>
		public const int WSA_QOS_ADMISSION_FAILURE        = 11010;

		/// <summary>
		/// MessageId: WSA_QOS_POLICY_FAILURE
		///
		/// <remarks>  Rejected for administrative reasons - bad credentials.</remarks>
		/// </summary>
		public const int WSA_QOS_POLICY_FAILURE           = 11011;

		/// <summary>
		/// MessageId: WSA_QOS_BAD_STYLE
		///
		/// <remarks>  Unknown or conflicting style.</remarks>
		/// </summary>
		public const int WSA_QOS_BAD_STYLE                = 11012;

		/// <summary>
		/// MessageId: WSA_QOS_BAD_OBJECT
		///
		/// <remarks>  Problem with some part of the filterspec or providerspecific buffer in general.</remarks>
		/// </summary>
		public const int WSA_QOS_BAD_OBJECT               = 11013;

		/// <summary>
		/// MessageId: WSA_QOS_TRAFFIC_CTRL_ERROR
		///
		/// <remarks>  Problem with some part of the flowspec.</remarks>
		/// </summary>
		public const int WSA_QOS_TRAFFIC_CTRL_ERROR       = 11014;

		/// <summary>
		/// MessageId: WSA_QOS_GENERIC_ERROR
		///
		/// <remarks>  General QOS error.</remarks>
		/// </summary>
		public const int WSA_QOS_GENERIC_ERROR            = 11015;

		/// <summary>
		/// MessageId: WSA_QOS_ESERVICETYPE
		///
		/// <remarks>  An invalid or unrecognized service type was found in the flowspec.</remarks>
		/// </summary>
		public const int WSA_QOS_ESERVICETYPE             = 11016;

		/// <summary>
		/// MessageId: WSA_QOS_EFLOWSPEC
		///
		/// <remarks>  An invalid or inconsistent flowspec was found in the QOS structure.</remarks>
		/// </summary>
		public const int WSA_QOS_EFLOWSPEC                = 11017;

		/// <summary>
		/// MessageId: WSA_QOS_EPROVSPECBUF
		///
		/// <remarks>  Invalid QOS provider-specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_EPROVSPECBUF             = 11018;

		/// <summary>
		/// MessageId: WSA_QOS_EFILTERSTYLE
		///
		/// <remarks>  An invalid QOS filter style was used.</remarks>
		/// </summary>
		public const int WSA_QOS_EFILTERSTYLE             = 11019;

		/// <summary>
		/// MessageId: WSA_QOS_EFILTERTYPE
		///
		/// <remarks>  An invalid QOS filter type was used.</remarks>
		/// </summary>
		public const int WSA_QOS_EFILTERTYPE              = 11020;

		/// <summary>
		/// MessageId: WSA_QOS_EFILTERCOUNT
		///
		/// <remarks>  An incorrect number of QOS FILTERSPECs were specified in the FLOWDESCRIPTOR.</remarks>
		/// </summary>
		public const int WSA_QOS_EFILTERCOUNT             = 11021;

		/// <summary>
		/// MessageId: WSA_QOS_EOBJLENGTH
		///
		/// <remarks>  An object with an invalid ObjectLength field was specified in the QOS provider-specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_EOBJLENGTH               = 11022;

		/// <summary>
		/// MessageId: WSA_QOS_EFLOWCOUNT
		///
		/// <remarks>  An incorrect number of flow descriptors was specified in the QOS structure.</remarks>
		/// </summary>
		public const int WSA_QOS_EFLOWCOUNT               = 11023;

		/// <summary>
		/// MessageId: WSA_QOS_EUNKOWNPSOBJ
		///
		/// <remarks>  An unrecognized object was found in the QOS provider-specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_EUNKOWNPSOBJ             = 11024;

		/// <summary>
		/// MessageId: WSA_QOS_EPOLICYOBJ
		///
		/// <remarks>  An invalid policy object was found in the QOS provider-specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_EPOLICYOBJ               = 11025;

		/// <summary>
		/// MessageId: WSA_QOS_EFLOWDESC
		///
		/// <remarks>  An invalid QOS flow descriptor was found in the flow descriptor list.</remarks>
		/// </summary>
		public const int WSA_QOS_EFLOWDESC                = 11026;

		/// <summary>
		/// MessageId: WSA_QOS_EPSFLOWSPEC
		///
		/// <remarks>  An invalid or inconsistent flowspec was found in the QOS provider specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_EPSFLOWSPEC              = 11027;

		/// <summary>
		/// MessageId: WSA_QOS_EPSFILTERSPEC
		///
		/// <remarks>  An invalid FILTERSPEC was found in the QOS provider-specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_EPSFILTERSPEC            = 11028;

		/// <summary>
		/// MessageId: WSA_QOS_ESDMODEOBJ
		///
		/// <remarks>  An invalid shape discard mode object was found in the QOS provider specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_ESDMODEOBJ               = 11029;

		/// <summary>
		/// MessageId: WSA_QOS_ESHAPERATEOBJ
		///
		/// <remarks>  An invalid shaping rate object was found in the QOS provider-specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_ESHAPERATEOBJ            = 11030;

		/// <summary>
		/// MessageId: WSA_QOS_RESERVED_PETYPE
		///
		/// <remarks>  A reserved policy element was found in the QOS provider-specific buffer.</remarks>
		/// </summary>
		public const int WSA_QOS_RESERVED_PETYPE          = 11031;

		/// <summary>
		/// MessageId: ERROR_IO_PENDING
		///
		/// <remarks> Overlapped I/O operation is in progress.</remarks>
		/// </summary>
		public const int WSA_IO_PENDING = ERROR_IO_PENDING;
		public const int ERROR_IO_PENDING = 997;
		/// <summary>
		/// MessageId: ERROR_IO_INCOMPLETE
		///
		/// <remarks> Overlapped I/O event is not in a signaled state.</remarks>
		/// </summary>
		public const int WSA_IO_INCOMPLETE = ERROR_IO_INCOMPLETE;
		public const int ERROR_IO_INCOMPLETE = 996;

		/// <summary>
		/// MessageId: ERROR_INVALID_HANDLE
		///
		/// <remarks> The handle is invalid.</remarks>
		/// </summary>
		public const int WSA_INVALID_HANDLE = ERROR_INVALID_HANDLE;
		public const int ERROR_INVALID_HANDLE = 6;
		/// <summary>
		/// MessageId: ERROR_INVALID_PARAMETER
		///
		/// <remarks> The parameter is incorrect.</remarks>
		/// </summary>
		public const int WSA_INVALID_PARAMETER = ERROR_INVALID_PARAMETER;
		public const int ERROR_INVALID_PARAMETER = 87;
		/// <summary>
		/// MessageId: ERROR_NOT_ENOUGH_MEMORY
		///
		/// <remarks> Not enough storage is available to process this command.</remarks>
		/// </summary>
		public const int WSA_NOT_ENOUGH_MEMORY = ERROR_NOT_ENOUGH_MEMORY;
		public const int ERROR_NOT_ENOUGH_MEMORY = 8;
		/// <summary>
		/// MessageId: ERROR_OPERATION_ABORTED
		///
		/// <remarks> The I/O operation has been aborted because of either a thread exit or an application request.</remarks>
		/// </summary>
		public const int WSA_OPERATION_ABORTED = ERROR_OPERATION_ABORTED;
		public const int ERROR_OPERATION_ABORTED = 995;
	}
}
