using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace Multimine
{
	public class MMPSocket
	{
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

		public enum sockErrors
		{
			se_socket_not_created,
			se_host_not_found,
			se_asyncselect,
			se_eventselect,
			se_cannot_connect_to_server,
			se_connection_refused,
			se_reached_unallowed_default_case,
			se_bind_failure,
			se_listen,
			se_new_client_socket_creation,
			se_sending_data_error,
			se_socket_not_found,
			se_unknown_error,
			se_close_socket,
			se_receive_failure,
			se_listening_socket_error,
			se_retry_creating_server_error,
		}

		public Network net;
		public bool hasNetwork;
        
		public TcpClientMMSync sock;

		public uint windowsMessage;
		public long eventFlags;

		public Queue<Network.mmpMSG> outQueue;

		private System.ComponentModel.BackgroundWorker receivingWorker = new System.ComponentModel.BackgroundWorker();


		// 0 if its a client...
		// 1 to infinity if it's the server's assigned player number.
		public int playerNo;

		public MMPSocket(Network n, string ip, int port)
		{
			log.Debug( "Creating MM Socket");
			try
			{
				sock = new TcpClientMMSync(AddressFamily.InterNetwork);
				Construct(n, 0);
				Connect(ip, port);

				BeginReceivingMmpMessages();
			}
			catch (Exception se)
			{
				constructErrorMessage("Could not create MM Socket", se, ip, port, true);
			}
			outQueue = new Queue<Network.mmpMSG>();
		}

		public MMPSocket()
		{
			net = null;
			outQueue = new Queue<Network.mmpMSG>();
		}

		public void Attach(TcpClientMMSync sock)
		{
			this.sock = sock;

			BeginReceivingMmpMessages();

		}

		~MMPSocket() { }

		public void Connect(string ip, int port)
		{
			try
			{
				sock.Connect(ip, port);
				log.Debug("Connected socket to IP " + ip + " port " + port.ToString(), null); 
			}
			catch (Exception ex)
			{
				constructErrorMessage("Colud not connect MM socket to IP " + ip + " port " + port.ToString(), ex, ip, port, true);
			}
		}

		public void Construct(Network n, int player)
		{
			net = n;
			playerNo = player;
		}

		public void Destruct()
		{

			if (receivingWorker.IsBusy)
			{
				try
				{
					if (!receivingWorker.WorkerSupportsCancellation)
						receivingWorker.WorkerSupportsCancellation = true;
					receivingWorker.CancelAsync();
				}
				catch (Exception ex)
				{
					log.Error("Couldn't cancel async", ex);
				}
				int i=0;
				while (i<200 && receivingWorker.IsBusy)
				{
					ConsoleWrite(Network.MMP.aNothing, "Still waiting for receiving worker to die");
					i++;
					System.Threading.Thread.Sleep(1);
				}
			}

			if (sock != null)
			{
				try
				{
					sock.Close();
				}
				catch (Exception ex)
				{
					constructErrorMessage("Could not close socket", ex, null, null, false);
				}
			}
		}

		public void BeginReceivingMmpMessages()
		{
			if (receivingWorker.IsBusy) return;

			receivingWorker.DoWork += new System.ComponentModel.DoWorkEventHandler(receivingWorker_DoWork);
			receivingWorker.RunWorkerAsync();
		}

		public bool TransferFromUnknownPlayerToKnownPlayer(MMPSocket knownPlayer)
		{
			receivingWorker.CancelAsync();
			int i = 0;
			while (receivingWorker.CancellationPending)
			{
				i++;
				System.Threading.Thread.Sleep(1);
				if (i > 500)
					return false;
			}
			return true;
		}

		void receivingWorker_DoWork(object sender, System.ComponentModel.DoWorkEventArgs e)
		{
			try
			{
				if (System.Threading.Thread.CurrentThread.Name == null)
					System.Threading.Thread.CurrentThread.Name = "Receiver" + (net.isClient ? "Client " + net.CurrentPlayer.ToString() : "Server " + playerNo);

				receivingWorker.WorkerSupportsCancellation = true;
				while (!receivingWorker.CancellationPending)
				{
					System.Threading.Thread.Sleep(1);
					ReceiveNextMmpMessage();
				}
			}
			catch (TcpClientMMException ex)
			{
				log.Error("Receiving worker thread exception", ex);
				if (net.isClient)
				{
					net.LeaveServer();
					System.Windows.Forms.MessageBox.Show("Server closed connection");
				}
				else
				{
					net.PlayerHasLeft(playerNo);
				}
			}
			catch (Exception ex)
			{
				if (net.Destroying)
					log.Debug("an exception occured while destroying the network", ex);
				else if (net.isClient)
				{
					net.LeaveServer();
					log.Info(ex);
					System.Windows.Forms.MessageBox.Show("An unknown exception occurred, left server");
				}
				else
				{
					constructErrorMessage("Another Server Exception", ex, null, null, true);
				}
			}
			log.Debug("leaving receiving worker thread");
		}

		void ReceiveNextMmpMessage()
		{
			if (net == null)
				return;
			if (System.Threading.Thread.CurrentThread.Name == null)
				System.Threading.Thread.CurrentThread.Name = (net.isClient ? "Client " + net.CurrentPlayer.ToString() : "Server " + playerNo);

			byte[] headArray;				// The first part of the message
			Network.mmpMSG_Header head;		// the header object
			Network.MMP bodyType;			// Message Type
			byte[] bodyArray;				// body array
			Network.mmpMSG bodyContainer;	// 

			headArray = Serialize.DangerousStructureToByteArray(new Network.mmpMSG_Header());
			ConsoleWrite(Network.MMP.aNothing, "Trying to receive bytes of length " + headArray.Length);
			sock.Read(headArray);

			head = Deserialize<Network.mmpMSG_Header>.DangerousByteArrayToStructure(headArray);
				
			bodyType = head.mmpTypeBeingSent;
			log.Debug("Finished getting message from player " + this.playerNo + "'s socket. Of type " + bodyType.ToString() + " constructing body array of length " + head.length, null);
            log.Debug("Received mmp " + bodyType + " set to now receive full message of length " + head.length);

			bodyArray = new byte[head.length];
			sock.Read(bodyArray);

			bodyContainer = new Network.mmpMSG();
			log.Debug("Fully Read Mine Message for type " + bodyType + " it was " + bodyArray.Length.ToString());
			
			log.Debug("Finished receving body of INetworkMessage from player " + this.playerNo, null);
			bodyContainer.data = bodyArray;
			bodyContainer.mmpHead = bodyType;
			bodyContainer.playerNo = this.playerNo;
			
			try
			{
				lock (net)
				{
					net.processPendingMessage(bodyContainer);
				}
			}
			catch (Exception ex)
			{
				constructErrorMessage("Failed to process network message " + bodyContainer.ToString(), ex, null, null, true );
			}
		}

		private void CloseMyConnection()
		{
			lock (net)
			{
				net.processPendingMessage(new Network.mmpMSG(Network.MMP.mmp_RemoteHostClosedConnection, 0, 0, null, this.playerNo));
			}
		}

		private void ConsoleWrite(Network.MMP mmp, string message)
		{
			log.Debug(System.Threading.Thread.CurrentThread.ManagedThreadId + " " + System.Threading.Thread.CurrentThread.Name + " " + mmp.ToString() + " " + message);
		}

		public void queueMessage(Network.MMP head, INetworkMessage message)
		{
			log.Debug("Locking outQueue");
			lock (outQueue)
			{
				try
				{

					byte[] messageArray = new byte[] { };
					if (message != null)
					{
						messageArray = Serialize.StructureToByteArray(message);
					}

					byte[] headArray = Serialize.DangerousStructureToByteArray(new Network.mmpMSG_Header(head, messageArray.Length));
					Network.mmpMSG msg = new Network.mmpMSG();
					msg.mmpHead = head;
                    ConsoleWrite(msg.mmpHead, "Enqueueing packet of length " + messageArray.Length);
					msg.length = headArray.Length + messageArray.Length;

					msg.bytesTransfered = 0;
					msg.data = new byte[msg.length];
					Array.Copy(headArray, 0, msg.data, 0, headArray.Length);
					if (message != null)
						Array.Copy(messageArray, 0, msg.data, headArray.Length, messageArray.Length);

					outQueue.Enqueue(msg);

					//_logDebug("");
				}
				catch (Exception ex)
				{
					constructErrorMessage("Could not queue message of type " + head.ToString(), ex, null, null, true);
				}

				if (outQueue.Count == 1)
					SendData();
			}
			log.Debug("Unlocking outQueue");
		}

		public void SendData()
		{
			if (outQueue.Count == 0)
			{
				log.Debug("No more data to send");
				return;
			}
			Network.mmpMSG msg = outQueue.Peek();
            ConsoleWrite(msg.mmpHead, "writing ... " + msg.length);
			log.Debug("Beginning writing data to MM Socket");
			try
			{
				sock.BeginWrite(msg.data, 0, msg.length, new AsyncCallback(SendDataEndWrite));
			}
			catch (Exception ex)
			{
				constructErrorMessage("Could not begin writing message to socket", ex, null, null, true);
			}
		}

		private void SendDataEndWrite(IAsyncResult result)
		{
			log.Debug("Ending writing of message to socket");
			outQueue.Dequeue();
			if (!sock.Connected)
			{
				while (outQueue.Count > 0)
					outQueue.Dequeue();
			}
			else
			{
				SendData();
			}
		}

		private static SocketException GetSocketException(Exception ex)
		{
			if (ex.GetType() == typeof(SocketException))
				return (SocketException)ex;
			else if (ex.InnerException != null)
				return GetSocketException(ex.InnerException);
			else return null;
		}

		// last variable should be NULL.
		public void constructErrorMessage(string DevelopmentMessage, Exception ex, string ip, int? port, bool throwException)
		{
			string errorCodeText = string.Empty;

			SocketException se = GetSocketException(ex);

			if (se == null)
			{
				errorCodeText = "There was no Socket Exception Error Code";
			}
			else
			{
				switch (se.ErrorCode)
				{

					//assumes that only one other parameter has been given.
					//that parameter is the 
					case WSA_ErrorCode.WSAHOST_NOT_FOUND:
						errorCodeText += "The host address '";
						errorCodeText += ip;
						errorCodeText += "' could not be found.\nPlease check if this host exists and try again";
						break;
					case WSA_ErrorCode.WSAEPFNOSUPPORT:
						errorCodeText += "Protocol family not supported.";
						break;
					case WSA_ErrorCode.WSAEAFNOSUPPORT:
						errorCodeText += "Address family not supported by protocol family.";
						break;
					// assumes that the ip and port have been given as extras
					case WSA_ErrorCode.WSAECONNREFUSED:
						errorCodeText += "Connection refused.\nThe server ";
						errorCodeText += ip;
						errorCodeText += " has refused the connection on port ";
						errorCodeText += port.ToString();
						errorCodeText += " because the target computer actively refused it. This usually results from trying to connect to a service that is inactive on the foreign host, that is, one with no multimine server running.";
						break;

					case WSA_ErrorCode.WSAETIMEDOUT:
						errorCodeText += "Connection timed out to the server ";
						errorCodeText += ip;
						errorCodeText += ".\nThe connection attempt failed because the other computer did not properly respond after a period of time, or the established connection failed because the connected host has failed to respond.";
						break;


					case WSA_ErrorCode.WSAEHOSTDOWN:
					case WSA_ErrorCode.WSAEINTR:
					case WSA_ErrorCode.WSAEACCES:
					case WSA_ErrorCode.WSAEFAULT:
					case WSA_ErrorCode.WSAEINVAL:
					case WSA_ErrorCode.WSAEMFILE:
					case WSA_ErrorCode.WSAEWOULDBLOCK:
					case WSA_ErrorCode.WSAEINPROGRESS:
					case WSA_ErrorCode.WSAEALREADY:
					case WSA_ErrorCode.WSAENOTSOCK:
					case WSA_ErrorCode.WSAEDESTADDRREQ:
					case WSA_ErrorCode.WSAEMSGSIZE:
					case WSA_ErrorCode.WSAEPROTOTYPE:
					case WSA_ErrorCode.WSAENOPROTOOPT:
					case WSA_ErrorCode.WSAEPROTONOSUPPORT:
					case WSA_ErrorCode.WSAESOCKTNOSUPPORT:
					case WSA_ErrorCode.WSAEOPNOTSUPP:
					case WSA_ErrorCode.WSAEADDRINUSE:
					case WSA_ErrorCode.WSAEADDRNOTAVAIL:
					case WSA_ErrorCode.WSAENETDOWN:
					case WSA_ErrorCode.WSAENETUNREACH:
					case WSA_ErrorCode.WSAENETRESET:
					case WSA_ErrorCode.WSAECONNABORTED:
					case WSA_ErrorCode.WSAECONNRESET:
					case WSA_ErrorCode.WSAENOBUFS:
					case WSA_ErrorCode.WSAEISCONN:
					case WSA_ErrorCode.WSAENOTCONN:
					case WSA_ErrorCode.WSAESHUTDOWN:
					case WSA_ErrorCode.WSAEHOSTUNREACH:
					case WSA_ErrorCode.WSAEPROCLIM:
					case WSA_ErrorCode.WSASYSNOTREADY:
					case WSA_ErrorCode.WSAVERNOTSUPPORTED:
					case WSA_ErrorCode.WSANOTINITIALISED:
					case WSA_ErrorCode.WSAEDISCON:
					case WSA_ErrorCode.WSATYPE_NOT_FOUND:
					case WSA_ErrorCode.WSATRY_AGAIN:
					case WSA_ErrorCode.WSANO_RECOVERY:
					case WSA_ErrorCode.WSANO_DATA:
					case WSA_ErrorCode.WSA_INVALID_HANDLE:
					case WSA_ErrorCode.WSA_INVALID_PARAMETER:
					case WSA_ErrorCode.WSA_IO_INCOMPLETE:
					case WSA_ErrorCode.WSA_IO_PENDING:
					case WSA_ErrorCode.WSA_NOT_ENOUGH_MEMORY:
					case WSA_ErrorCode.WSA_OPERATION_ABORTED:
					//	case WSAINVALIDPROCTABLE:
					//	case WSAINVALIDPROVIDER:
					//	case WSAPROVIDERFAILEDINIT:
					case WSA_ErrorCode.WSASYSCALLFAILURE:
					default:
						errorCodeText += "The error code " + se.ErrorCode + " has yet to be documented.";
						break;
				}
			}
			Exception newEx = new Exception(errorCodeText, se);
            log.Error("An Error occured in the MM Socket", newEx);
			if (throwException)
                throw newEx;
		}
	}
}
