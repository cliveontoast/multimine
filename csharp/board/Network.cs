using System;
using System.Drawing;
using System.Net.Sockets;
using System.Collections.Generic;
using System.Text;
using System.ComponentModel;

namespace Multimine
{
	public partial class Network
	{
		private static readonly log4net.ILog _log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		public MMPSocket[] myConnections;
		public MMPSocket[] newConnections;
		
		public List<MMPSocket> shuffle;

		public bool isClient;
		public int client_count;

		public int ListeningPort;
		public ListeningSocket listener;
		
		public GameController gc;
		public GameControllerClient gcc;
		public GameControllerServer gcs;

		private BackgroundWorker worker = new BackgroundWorker();

		private Queue<mmpMSG> socketMessages = new Queue<mmpMSG>();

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
			if(isClient){
				myConnections[0].Destruct();
				myConnections[0] = null;
			}
			else
			{
				listener.Destruct_ListeningSocket();
				listener = null;
				for(int i=0;i<gc.maxPlayers;i++){
					myConnections[i].Destruct();
					myConnections[i] = null;
					newConnections[i].Destruct();
					newConnections[i] = null;
				}
			}
		}

		public void addMMPSocket(TcpClient sock)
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
					newConnections[i].Attach(sock);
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

		public void closeSocket(int player)
		{
			if (isClient)
			{
				// i'm sure this will be 100% 0  :)
				if (player == 0)
				{
					// send the gc saying your connection is lost.. which is very bad!	
					//			myConnections->Close();
				}
			}
			else
			{
				//		myConnections[player]->close;
				//		myConnections[player]->n = NULL;
			}
		}


		private void worker_DoWork(object sender, DoWorkEventArgs e)
		{
			ProcessSocketMessages();
		}

		public void processPendingMessage(mmpMSG head)
		{
			lock (socketMessages)
			{
				socketMessages.Enqueue(head);
			}
		}

		public void ProcessSocketMessages()
		{
			mmpMSG poppedMessage;
			while (true)
			{
				System.Threading.Thread.Sleep(1);
				lock (socketMessages)
				{
					if (socketMessages.Count == 0) continue;

					poppedMessage = socketMessages.Dequeue();
				}
				ProcessDequeuedSocketMessage(poppedMessage);
			}
		}

		private void ProcessDequeuedSocketMessage(mmpMSG poppedMessage)
		{
			try
			{
				if (isClient)
					ProcessPendingMessageForClient(poppedMessage, poppedMessage.playerNo);
				else
					ProcessPendingMessageForServer(poppedMessage, poppedMessage.playerNo);
			}
			catch (Exception ex)
			{
				string msg = ex.Message;
				System.Diagnostics.Debugger.Break();
				//_logError("Couldn't properly process message " + poppedMessage.ToString(), ex);
			}
		}

		public void ProcessPendingMessageForClient(mmpMSG head, int player)
		{
			if (!isClient) return;
			
			switch (head.mmpHead)
				{
					case MMP.mmp_server_request_client_data:
						{
							object msgObj = new mmpMSG_server_request_client_data();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_request_client_data msg = (mmpMSG_server_request_client_data)msgObj;
							gcc.ServerAcceptedConnection(msg.server_hash, msg.maxPlayers);
							break;
						}
					case MMP.mmp_server_accept_new_client:
						{
							object msgObj = new mmpMSG_client_details();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_client_details msg = (mmpMSG_client_details)msgObj;
							gcc.ServerAcceptedClient(msg.colour, msg.name.ToString(), msg.playerNo);
							break;
						}

					case MMP.mmp_server_deny_new_client:
						{
							object msgObj = new mmpMSG_server_deny_new_client();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_deny_new_client msg = (mmpMSG_server_deny_new_client)msgObj;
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

						break;

					case MMP.mmp_server_variable_change:
						{
							object msgObj = new mmpMSG_server_variable_change();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_variable_change msg = (mmpMSG_server_variable_change)msgObj;
							gcc.variableChange(msg.variable, msg.value);
							break;
						}
					case MMP.mmp_server_send_another_client: // fall through.
					case MMP.mmp_server_broadcast_new_client:
						{
							object msgObj = new mmpMSG_client_details();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_client_details msg = (mmpMSG_client_details)msgObj;
							if (msg.playerNo != gcc.players[0].playerNo)
								gcc.addPlayer(msg.colour, msg.name.ToString(), msg.playerNo);
							break;
						}
					case MMP.mmp_server_details:
						{
							object msgObj = new mmpMSG_server_details();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_details msg = (mmpMSG_server_details)msgObj;
							gcc.ServerSendingDetails(msg.serverTitle.ToString(), msg.port, msg.combo_size,
								msg.combo_game_type, msg.height, msg.width, msg.mines, msg.endGame,
								msg.incorrectFlagPenalty, msg.flaggedCell, msg.previousPlayerFlagPenalty, msg.revealMine, msg.cellMultiplier);
							break;
						}
					case MMP.mmp_server_broadcast_client_name:
						{
							object msgObj = new mmpMSG_server_broadcast_client_name();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_broadcast_client_name msg = (mmpMSG_server_broadcast_client_name)msgObj;
							gcc.changePlayerName(msg.player, msg.name.ToString());
							break;
						}
					case MMP.mmp_server_broadcast_client_colour:
						{
							object msgObj = new mmpMSG_server_broadcast_client_colour();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_broadcast_client_colour msg = (mmpMSG_server_broadcast_client_colour)msgObj;
							gcc.changePlayerColour(msg.player, msg.colour);
							break;
						}
					case MMP.mmp_server_broadcast_client_leaving:
						{
							object msgObj = new mmpMSG_server_broadcast_client_leaving();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_broadcast_client_leaving msg = (mmpMSG_server_broadcast_client_leaving)msgObj;
							gcc.PlayerHasLeft(msg.player);
							break;
						}
					case MMP.mmp_server_broadcast_begin_game:
						{
							object msgObj = new mmpMSG_server_broadcast_begin_game();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_broadcast_begin_game msg = (mmpMSG_server_broadcast_begin_game)msgObj;
							gcc.beginNewGame(msg.width, msg.height, msg.mines, msg.seed, msg.game_type);
							break;
						}
					case MMP.mmp_server_hash_reply:
						{
							object msgObj = new mmpMSG_server_hash_reply();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_hash_reply msg = (mmpMSG_server_hash_reply)msgObj;
							gcc.ServerHashTest(msg.accepted);
							break;
						}
					case MMP.mmp_server_broadcast_accepting_clicks:
						gcc.GameOn();
						break;
					case MMP.mmp_server_broadcast_minefield_click:
						{
							object msgObj = new mmpMSG_server_broadcast_minefield_click();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_broadcast_minefield_click msg = (mmpMSG_server_broadcast_minefield_click)msgObj;
							Graphics g = null;
							try
							{
								g = gcc.gui.topForm.GetGraphics();
								gcc.mouseEventMinefield(g, msg.score.current_player, new Container<Point>(msg.click.p), msg.click.ma, 0);
								gcc.updatePlayerScore(g, msg.score);
							}
							finally
							{
								if (g != null) g.Dispose();
							}
							
							break;
						}
					case MMP.mmp_server_broadcast_end_game:
						gcc.CARGameOff();
						break;
					case MMP.mmp_server_broadcast_player_change_score:
						{
							object msgObj = new mmpMSG_server_broadcast_player_change_score();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_server_broadcast_player_change_score msg = (mmpMSG_server_broadcast_player_change_score)msgObj;
							Graphics g = null;
							try
							{
								g = gcc.gui.topForm.GetGraphics();
								gcc.updatePlayerScore(g, msg.score);
							}
							finally
							{
								if (g != null) g.Dispose();
							}

							break;
						}
					case MMP.mmp_server_broadcast_chat_message:
						{
							object msgObj = new mmpMSG_chat_message();
							Serialize.ByteArrayToStructure(head.data, ref msgObj);
							mmpMSG_chat_message msg = (mmpMSG_chat_message)msgObj;
							gcc.incommingChatMessage(msg.player, msg.length_of_text, msg.text.ToString());
							break;
						}

				}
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
			if (MMP.mmp_client_change_name == head.mmpHead)
			{
				object msgObj = new mmpMSG_client_change_name();
				Serialize.ByteArrayToStructure(head.data, ref msgObj);
				mmpMSG_client_change_name msg = (mmpMSG_client_change_name)msgObj;
				gcs.changePlayerName(player, msg.name.ToString());
				//break;
			}
			else if (head.mmpHead == MMP.mmp_client_change_colour)
			{
				object msgObj = new mmpMSG_client_change_colour();
				Serialize.ByteArrayToStructure(head.data, ref msgObj);
				mmpMSG_client_change_colour msg = (mmpMSG_client_change_colour)msgObj;
				gcs.changePlayerColour(player, msg.colour);
			}
			else if (head.mmpHead == MMP.mmp_client_returns_minefield_hash)
			{
				object msgObj = new mmpMSG_client_returns_minefield_hash();
				Serialize.ByteArrayToStructure(head.data, ref msgObj);
				mmpMSG_client_returns_minefield_hash msg = (mmpMSG_client_returns_minefield_hash)msgObj;
				gcs.checkClientHash(player, msg.hash);
			}
			else if (head.mmpHead == MMP.mmp_client_minefield_click)
			{
				object msgObj = new mmpMSG_client_minefield_click();
				Serialize.ByteArrayToStructure(head.data, ref msgObj);
				mmpMSG_client_minefield_click msg = (mmpMSG_client_minefield_click)msgObj;
				Container<Point> myPoint = new Container<Point>(msg.p);
				int great = (int)msg.ma;
				gcs.mouseEventMinefield(null, player, new Container<Point>(msg.p), msg.ma, 0);
			}
			else if (head.mmpHead == MMP.mmp_client_chat_message)
			{
				object msgObj = new mmpMSG_chat_message();
				Serialize.ByteArrayToStructure(head.data, ref msgObj);
				mmpMSG_chat_message msg = (mmpMSG_chat_message)msgObj;
				gcs.incommingChatMessage(player, msg);
			}
		}

		private void ProcessKnownPlayer(mmpMSG head, int player)
		{
			switch (head.mmpHead)
			{
				case MMP.mmp_client_request_server_details:
					gcs.sendServerDetails(player);
					break;

				case MMP.mmp_client_change_name:
					{
						object msgObj = new mmpMSG_client_change_name();
						Serialize.ByteArrayToStructure(head.data, ref msgObj);
						mmpMSG_client_change_name msg = (mmpMSG_client_change_name)msgObj;
						gcs.changePlayerName(player, msg.name.ToString());
						break;
					}
				case MMP.mmp_client_change_colour:
					{
						object msgObj = new mmpMSG_client_change_colour();
						Serialize.ByteArrayToStructure(head.data, ref msgObj);
						mmpMSG_client_change_colour msg = (mmpMSG_client_change_colour)msgObj;
						gcs.changePlayerColour(player, msg.colour);
						break;
					}
				case MMP.mmp_client_returns_minefield_hash:
					{
						object msgObj = new mmpMSG_client_returns_minefield_hash();
						Serialize.ByteArrayToStructure(head.data, ref msgObj);
						mmpMSG_client_returns_minefield_hash msg = (mmpMSG_client_returns_minefield_hash)msgObj;
						gcs.checkClientHash(player, msg.hash);
						break;
					}
				case MMP.mmp_client_minefield_click:
					{
						object msgObj = new mmpMSG_client_minefield_click();
						Serialize.ByteArrayToStructure(head.data, ref msgObj);
						mmpMSG_client_minefield_click msg = (mmpMSG_client_minefield_click)msgObj;
						gcs.mouseEventMinefield(null, player, new Container<Point>(msg.p), msg.ma, 0);
						break;
					}
				case MMP.mmp_client_chat_message:
					{
						object msgObj = new mmpMSG_chat_message();
						Serialize.ByteArrayToStructure(head.data, ref msgObj);
						mmpMSG_chat_message msg = (mmpMSG_chat_message)msgObj;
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
						object msgObj = new mmpMSG_client_reply_client_data();
						Serialize.ByteArrayToStructure(head.data, ref msgObj);
						mmpMSG_client_reply_client_data msg = (mmpMSG_client_reply_client_data)msgObj;
						mmpMSG_server_deny_new_client reply;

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
									myConnections[i].Construct(this, i + 1);
									myConnections[i].Attach(newConnections[-(player + 1)].sock);
									mmpMSG_client_details myReply = new mmpMSG_client_details();
									myReply.colour = msg.colour;
									myReply.name = msg.name;
									myReply.playerNo = i + 1;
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
			if (mmps.net != null)
				mmps.queueMessage(head, data);
			else
			{
				//_logDebug("There was no network object for the MM Socket, so not sending the message");
			}
		}
		
		public void denyClient(TcpClient sock)
		{
			MMPSocket temp = new MMPSocket();
			temp.Attach(sock);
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
