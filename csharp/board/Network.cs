using System;
using System.Drawing;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;
using System.Reflection;

namespace Multimine
{
	public partial class Network
	{
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
		
		public MMPSocket[] myConnections;
		public MMPSocket[] newConnections;
		
		public List<MMPSocket> shuffle;

		public bool isClient;
		public int client_count;

		public int ListeningPort;
		public ListeningSocket listener;
		
		private GameController gc;
		private GameControllerClient gcc;
		private GameControllerServer gcs;

		private BackgroundWorker worker = new BackgroundWorker();

		public Queue<mmpMSG> socketMessages = new Queue<mmpMSG>();

		private List<System.Threading.Thread> myThreads = new List<System.Threading.Thread>();

		private delegate void ProcessDequeuedSocketMessageDelegate(mmpMSG poppedMessage);
		private delegate void LeaveServerDelegate();

		private bool _destroying;
		public bool Destroying
		{
			get { return _destroying; }
			set { _destroying = value;}
		}

		#region removing mmpSocket knowing about GC!

		public int CurrentPlayer
		{
			get { return gc.currentPlayer; }
		}

		public void PlayerHasLeft(int playerNo)
		{
		}

		public void LeaveServer()
		{
			if (!isClient) return;

			gc.BeginInvokeLeaveServer(new LeaveServerDelegate(gcc.leaveServer));
		}

		#endregion

		public Network(GameController gc, bool client, string ip, int port)
		{
			isClient = client;
			this.gc = gc;
			if (isClient)
			{
				gcc = (GameControllerClient)gc;
				myConnections = new MMPSocket[1];
				myConnections[0] = new MMPSocket(this, ip, port);
			}
			else
			{
				ListeningPort = port;
				myConnections = new MMPSocket[gc.maxPlayers];
				newConnections = new MMPSocket[gc.maxPlayers];
				for (int i = 0; i < gc.maxPlayers; i++)
				{
					myConnections[i] = new MMPSocket();
					newConnections[i] = new MMPSocket();
				}
				listener = new ListeningSocket(this, port);

				client_count = 0;
				gcs = (GameControllerServer)gc;
			}
			worker.DoWork += new DoWorkEventHandler(worker_DoWork);
			worker.RunWorkerAsync();
		}

		~Network()
		{
			DestroyNetwork();
		}

		public void DestroyNetwork()
		{
			Destroying = true;
			if (isClient)
			{
				if (myConnections[0] == null) return;

				myConnections[0].Destruct();
				myConnections[0] = null;
			}
			else
			{
				if (listener != null)
				{
					listener.Destruct_ListeningSocket();
					listener = null;
				}
				if (myConnections != null)
				{
					for (int i = 0; i < gc.maxPlayers; i++)
					{
						if (myConnections[i] != null)
						{
							myConnections[i].Destruct();
							myConnections[i] = null;
						}
						if (newConnections[i] != null)
						{
							newConnections[i].Destruct();
							newConnections[i] = null;
						}
					}
				}
			}
		}

		public void addMMPSocket(TcpClientMMSync sock)
		{
			if (isClient) return;
			int i = 0;
			if (client_count == gc.maxPlayers)
				denyClient(sock);
			for (; i < gc.maxPlayers; i++)
			{
				if (newConnections[i].net == null)
				{
					newConnections[i].Construct(this, -(i + 1));
					newConnections[i].Attach(sock); // true
					break;
				}
			}
			if (i == gc.maxPlayers)
			{
				denyClient(sock);
				return;
			}
			mmpMSG_server_request_client_data msg = new mmpMSG_server_request_client_data();
			msg.server_hash = gc.server_hash;
			msg.maxPlayers = gc.maxPlayers;

			newConnections[i].queueMessage(MMP.mmp_server_request_client_data, msg);
		}

		//public void closeSocket(int player)
		//{
		//    if (isClient)
		//    {
		//        // i'm sure this will be 100% 0  :)
		//        if (player == 0)
		//        {
		//            // send the gc saying your connection is lost.. which is very bad!	
		//            myConnections[0].closClose();
		//        }
		//    }
		//    else
		//    {
		//        //		myConnections[player]->close;
		//        //		myConnections[player]->n = NULL;
		//    }
		//}


		private void worker_DoWork(object sender, DoWorkEventArgs e)
		{
			try
			{
				if (System.Threading.Thread.CurrentThread.Name == null)
					System.Threading.Thread.CurrentThread.Name = "Network Processor" + (isClient ? "Client " + gc.currentPlayer.ToString() : "Server ");

				ProcessSocketMessages();
			}
			catch (Exception ex)
			{
				log.Error("worker thread failed", ex);
				throw;
			}
		}

		public void processPendingMessage(mmpMSG head)
		{
			lock (socketMessages)
			{
				socketMessages.Enqueue(head);
			}
		}

		private void ProcessSocketMessages()
		{
			mmpMSG poppedMessage;
			while (true)
			{
				System.Threading.Thread.Sleep(1);
				lock (socketMessages)
				{
					if (socketMessages.Count == 0) continue;

					poppedMessage = socketMessages.Dequeue();
					gc.BeginInvokeNetworkMessage(new ProcessDequeuedSocketMessageDelegate(ProcessDequeuedSocketMessage), poppedMessage);
					//ProcessDequeuedSocketMessage(poppedMessage);
				}
			}
		}

		private void ProcessDequeuedSocketMessage(mmpMSG poppedMessage)
		{
			if (System.Threading.Thread.CurrentThread.Name == null)
				System.Threading.Thread.CurrentThread.Name = (isClient ? "Client " + gcc.realPlayer.ToString() : "Server " + poppedMessage.playerNo);

            if (poppedMessage.mmpHead == MMP.mmp_RemoteHostClosedConnection)
            {

                return;
            }
			
			try
			{
				if (isClient)
					ProcessPendingMessageForClient(poppedMessage, poppedMessage.playerNo);
				else
					ProcessPendingMessageForServer(poppedMessage, poppedMessage.playerNo);
			}
			catch (Exception ex)
			{
				log.Error("Couldn't properly process message " + poppedMessage.ToString(), ex);
				throw;
			}
		}

		public void LogNetworkMessage(mmpMSG head, INetworkMessage msg, int player)
		{
			StringBuilder sb = new StringBuilder();
			sb.AppendFormat("Received network message {2} from {0}{1}", isClient ? "server" : "client " + player, Environment.NewLine, head.mmpHead);
			if (msg != null)
			{
				sb.AppendLine(msg.GetType().ToString());
				foreach (FieldInfo fieldInfo in msg.GetType().GetFields())
				{
					sb.AppendFormat("field: {0}{1}value{2}{3}", fieldInfo.Name, "\t", fieldInfo.GetValue(msg), Environment.NewLine);
				}
			}
			else
			{
			}
			log.Info(sb.ToString());
		}

		public void ProcessPendingMessageForClient(mmpMSG head, int player)
		{
			if (!isClient) return;
			
			switch (head.mmpHead)
				{
					case MMP.mmp_server_request_client_data:
						{
							mmpMSG_server_request_client_data msg = Deserialize<mmpMSG_server_request_client_data>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.ServerAcceptedConnection(msg.server_hash, msg.maxPlayers);
							break;
						}
					case MMP.mmp_server_accept_new_client:
						{
							mmpMSG_client_details msg = Deserialize<mmpMSG_client_details>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.ServerAcceptedClient(msg.colour, msg.name.ToString(), msg.playerNo);
							break;
						}

					case MMP.mmp_server_deny_new_client:
						{
							mmpMSG_server_deny_new_client msg = Deserialize<mmpMSG_server_deny_new_client>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							string s = String.Empty;
							switch (msg.deny_reason)
							{
								case denyReason.dr_server_full:
									{
										s += "The server now has ";
										s += msg.extra_information.ToString();
										s += " and is full. Please try again later";
										gcc.gui.topForm.DisplayMessage("Server full", s);
										break;
									}
								case denyReason.dr_invalid_hash:
									{
										s += "The server has a different hash to ";
										s += msg.extra_information.ToString();
										s += ". The most likely cause is bad transmittion. If you are paranoid, perhaps someone is packet sniffing or something.";
										gcc.gui.topForm.DisplayMessage("Server rejects hash", s);
										break;
									}
								case denyReason.dr_version_mismatch:
									{
										s += "The server is multimine version ";
										s += msg.extra_information.ToString();
										s += ". You are using version ";
										s += MiningConstants.MULTI_MINE_VERSION;
										if (msg.extra_information > MiningConstants.MULTI_MINE_VERSION)
											s += ". Please get the newer version or find another server.";
										else
											s += ". Please get the older version or find another server.";
										gcc.gui.topForm.DisplayMessage("Server uses different version", s);
										break;
									}
								case denyReason.dr_game_in_progress:
									{
										gcc.gui.topForm.DisplayMessage("Try again soon", "Server is currently playing a game.. give it a few minutes");
										break;
									}
							}

							myConnections[0].Destruct();
							break;
						}
					case MMP.mmp_server_full:

						LogNetworkMessage(head, null, player);
						break;

					case MMP.mmp_server_variable_change:
						{
							mmpMSG_server_variable_change msg = Deserialize<mmpMSG_server_variable_change>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.variableChange(msg.variable, msg.value);
							break;
						}
					case MMP.mmp_server_send_another_client: // fall through.
					case MMP.mmp_server_broadcast_new_client:
						{
							mmpMSG_client_details msg = Deserialize<mmpMSG_client_details>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							if (msg.playerNo != gcc.players[0].playerNo)
								gcc.addPlayer(msg.colour, msg.name.ToString(), msg.playerNo);
							break;
						}
					case MMP.mmp_server_details:
						{
							mmpMSG_server_details msg = Deserialize<mmpMSG_server_details>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.ServerSendingDetails(msg.serverTitle.ToString(), msg.port, msg.combo_size,
								msg.combo_game_type, msg.height, msg.width, msg.mines, msg.endGame,
								msg.incorrectFlagPenalty, msg.flaggedCell, msg.previousPlayerFlagPenalty, msg.revealMine, msg.cellMultiplier);
							break;
						}
					case MMP.mmp_server_broadcast_client_name:
						{
							mmpMSG_server_broadcast_client_name msg = Deserialize<mmpMSG_server_broadcast_client_name>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.changePlayerName(msg.player, msg.name.ToString());
							break;
						}
					case MMP.mmp_server_broadcast_client_colour:
						{
							mmpMSG_server_broadcast_client_colour msg = Deserialize<mmpMSG_server_broadcast_client_colour>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.changePlayerColour(msg.player, msg.colour);
							break;
						}
					case MMP.mmp_server_broadcast_client_leaving:
						{
							mmpMSG_server_broadcast_client_leaving msg = Deserialize<mmpMSG_server_broadcast_client_leaving>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.PlayerHasLeft(msg.player);
							break;
						}
					case MMP.mmp_server_broadcast_begin_game:
						{
							mmpMSG_server_broadcast_begin_game msg = Deserialize<mmpMSG_server_broadcast_begin_game>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.beginNewGame(msg.width, msg.height, msg.mines, msg.seed, msg.game_type);
							break;
						}
					case MMP.mmp_server_hash_reply:
						{
							mmpMSG_server_hash_reply msg = Deserialize<mmpMSG_server_hash_reply>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.ServerHashTest(msg.accepted);
							break;
						}
					case MMP.mmp_server_broadcast_accepting_clicks:
						LogNetworkMessage(head, null, player);
						gcc.GameOn();
						break;
					case MMP.mmp_server_broadcast_minefield_click:
						{
							mmpMSG_server_broadcast_minefield_click msg = Deserialize<mmpMSG_server_broadcast_minefield_click>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							
							ServerBroadcastMinefieldClick(msg);

							break;
						}
					case MMP.mmp_server_broadcast_end_game:
						LogNetworkMessage(head, null, player);
						gcc.CARGameOff();
						break;
					case MMP.mmp_server_broadcast_player_change_score:
						{
							mmpMSG_server_broadcast_player_change_score msg = Deserialize<mmpMSG_server_broadcast_player_change_score>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.updatePlayerScore(msg.score);
							break;
						}
					case MMP.mmp_server_broadcast_chat_message:
						{
							mmpMSG_chat_message msg = Deserialize<mmpMSG_chat_message>.ByteArrayToStructure(head.data);
							LogNetworkMessage(head, msg, player);
							gcc.incommingChatMessage(msg.player, msg.length_of_text, msg.text.ToString());
							break;
						}

				}
			}

		private void ServerBroadcastMinefieldClick(mmpMSG_server_broadcast_minefield_click msg)
		{
			gcc.ServerBroadcastMinefieldClick(msg);
		}

		public void ProcessPendingMessageForServer(mmpMSG head, int player)
		{
			if (isClient) return;

			if (player < 0)
			{
				ProcessUnknownPlayer(head, player);
			}
			if (player > 0)
			{
				ProcessKnownPlayer(head, player);
			}
		}

		private void ProcessKnownPlayer(mmpMSG head, int player)
		{
			switch (head.mmpHead)
			{
				case MMP.mmp_client_request_server_details:
					LogNetworkMessage(head, null, player);
					gcs.sendServerDetails(player);
					break;

				case MMP.mmp_client_change_name:
					{
						mmpMSG_client_change_name msg = Deserialize<mmpMSG_client_change_name>.ByteArrayToStructure(head.data);
						LogNetworkMessage(head, msg, player);
						gcs.changePlayerName(player, msg.name.ToString());
						break;
					}
				case MMP.mmp_client_change_colour:
					{
						mmpMSG_client_change_colour msg = Deserialize<mmpMSG_client_change_colour>.ByteArrayToStructure(head.data);
						LogNetworkMessage(head, msg, player);
						gcs.changePlayerColour(player, msg.colour);
						break;
					}
				case MMP.mmp_client_returns_minefield_hash:
					{
						mmpMSG_client_returns_minefield_hash msg = Deserialize<mmpMSG_client_returns_minefield_hash>.ByteArrayToStructure(head.data);
						LogNetworkMessage(head, msg, player);
						gcs.checkClientHash(player, msg.hash);
						break;
					}
				case MMP.mmp_client_minefield_click:
					{
						mmpMSG_client_minefield_click msg = Deserialize<mmpMSG_client_minefield_click>.ByteArrayToStructure(head.data);
						LogNetworkMessage(head, msg, player);
						gcs.mouseEventMinefield(null, player, new Container<Point>(msg.p), msg.ma, 0);
						break;
					}
				case MMP.mmp_client_chat_message:
					{
						mmpMSG_chat_message msg = Deserialize<mmpMSG_chat_message>.ByteArrayToStructure(head.data);
						LogNetworkMessage(head, msg, player);
						gcs.incommingChatMessage(player, msg);
						break;
					}
			}
		}

		private void ProcessUnknownPlayer(mmpMSG head, int player)
		{
			MMPSocket mmps = null;
			if (isClient)
			{
				mmps = myConnections[0];
			}
			else
			{
				if (player > 0)
				{
					mmps = myConnections[player];
				}
				else if (player < 0)
				{
					mmps = newConnections[-(player + 1)];
				}
			}

			switch (head.mmpHead)
			{
				case MMP.mmp_client_reply_client_data:
					{
						mmpMSG_client_reply_client_data msg = Deserialize<mmpMSG_client_reply_client_data>.ByteArrayToStructure(head.data);
						LogNetworkMessage(head, msg, player);
						mmpMSG_server_deny_new_client reply = new mmpMSG_server_deny_new_client();

						if (msg.server_hash != gc.server_hash)
						{
							reply.deny_reason = denyReason.dr_invalid_hash;
							reply.extra_information = msg.server_hash;
							SendAndRemove(mmps, reply);

						}
						else if (msg.version < MiningConstants.MULTI_MINE_VERSION_MINIMUM_COMPATIBILITY)
						{
							reply.deny_reason = denyReason.dr_version_mismatch;
							reply.extra_information = MiningConstants.MULTI_MINE_VERSION;
							SendAndRemove(mmps, reply);
						}
						// game is now full
						else if (client_count == gc.maxPlayers)
						{
							reply.deny_reason = denyReason.dr_server_full;
							reply.extra_information = 0;
							SendAndRemove(mmps, reply);
						}
						else
						{
							int i = 0;
							for (; i < gc.maxPlayers; i++)
							{
								if (myConnections[i].net == null)
								{
									// transfer connection to players
									myConnections[i] = newConnections[-(player + 1)];
									myConnections[i].playerNo = i + 1;

									mmpMSG_client_details myReply = new mmpMSG_client_details();
									myReply.colour = msg.colour;
									myReply.name = msg.name;
									myReply.playerNo = myConnections[i].playerNo;
									myConnections[i].queueMessage(MMP.mmp_server_accept_new_client, myReply);
									
									// write to own data
									gc.addPlayer(myReply.colour, myReply.name.ToString(), myReply.playerNo);

									break;
								}
							}
							if (i == gcs.maxPlayers)
							{
								mmps.queueMessage(MMP.mmp_server_full, null);
								mmps.Destruct();
							}
						}

						break;
					}
			}
		}

		public void broadcastMessageBarSelfClient(MMP head, INetworkMessage data)
		{
			for (int i = 1; i < gc.maxPlayers; i++)
			{
				sendMessage(myConnections[i], head, data);
			}
		}

		public void broadcastMessage(MMP head, INetworkMessage data)
		{
			int upperBound = isClient ? 1 : gc.maxPlayers;

			for (int i = 0; i < upperBound; i++)
			{
				sendMessage(myConnections[i], head, data);
			}
		}

		public void sendMessage(int player, MMP head, INetworkMessage data)
		{
			sendMessage(myConnections[player - 1], head, data);
		}

		public void sendMessage(MMP head, INetworkMessage data)
		{
			sendMessage(myConnections[0], head, data);
		}

		private void sendMessage(MMPSocket mmps, MMP head, INetworkMessage data)
		{
			if (isClient)
			{
				bool b = true;
			}
			
			if (mmps != null && mmps.net != null)
				mmps.queueMessage(head, data);
			else
			{
				log.Debug( "This is normally when a broadcast is taking place, but this socket isn't being used. There was no network object for the MM Socket, so not sending the message");
			}
		}
		
		public void denyClient(TcpClientMMSync sock)
		{
			MMPSocket temp = new MMPSocket();
			temp.Attach(sock); // false
			temp.Construct(this, 0);
			temp.queueMessage(MMP.mmp_server_deny_new_client, null);
			temp.Destruct();
			temp = null;
		}

		public void SendAndRemove(MMPSocket mmps, INetworkMessage data)
		{
			mmps.queueMessage(MMP.mmp_server_deny_new_client, data);
			mmps.Destruct();
		}
	}
}
