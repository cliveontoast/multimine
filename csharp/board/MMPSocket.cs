using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace Multimine
{
	public class MMPSocket
	{
		public enum sockErrors {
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
        
		public TcpClientMM sock;

		public byte[] receivingMSGArray;
		public Network.MMP receivingMSGType;

		public byte[] receivingINetworkMessageArray;
		
		public uint windowsMessage;
		public long eventFlags;

		public Queue<Network.mmpMSG> outQueue;

		// 0 if its a client...
		// 1 to infinity if it's the server's assigned player number.
		public int playerNo;

		public MMPSocket(Network n, string ip, int port)
		{
			Logger.Instance.Log(this, Logger.LogLevel.Debug, "Creating MM Socket");
			try
			{
				sock = new TcpClientMM(AddressFamily.InterNetwork);
				Construct(n, 0);
				Connect(ip, port);
				ReceiveNextMmpMSG();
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

		public void Attach(TcpClientMM sock)
		{
			this.sock = sock;
            
			if (!sock.ASyncReadTakingPlace)
                ReceiveNextMmpMSG();
		}

		~MMPSocket() { }

		public void Connect(string ip, int port)
		{
			try
			{
				sock.Connect(ip, port);
			}
			catch (Exception ex)
			{
				constructErrorMessage("Colud not connect MM socket to IP " + ip + " port " + port.ToString(), ex, ip, port, true);
			}
			Logger.Instance.Log(this, Logger.LogLevel.Debug, "Connected socket to IP " + ip + " port " + port.ToString(), null); 
		}

		public void Construct(Network n, int player)
		{
			net = n;
			playerNo = player;
		}

		public void Destruct()
		{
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

		public void ReceiveNextMmpMSG()
		{
            if (net == null)
				return;
			if (System.Threading.Thread.CurrentThread.Name == null)
				System.Threading.Thread.CurrentThread.Name = (net.isClient ? "Client " + net.gc.currentPlayer.ToString() : "Server " + playerNo);

			receivingMSGArray = Serialize.DangerousStructureToByteArray(new Network.mmpMSG_Header());
            Console.WriteLine(System.Threading.Thread.CurrentThread.Name + " Trying to receive bytes of length " + receivingMSGArray.Length);
			try
			{
				sock.BeginRead(receivingMSGArray, 0, receivingMSGArray.Length, new AsyncCallback(ReceiveNextMmpMSGEndRead));
			}
			catch (Exception ex)
			{
				constructErrorMessage("Could not begin reading from MM Socket for header", ex, null, null, true);
			}
		}

		private void ReceiveNextMmpMSGEndRead(IAsyncResult result)
		{
			if (System.Threading.Thread.CurrentThread.Name == null)
				System.Threading.Thread.CurrentThread.Name = (net.isClient ? "Client " + net.gc.currentPlayer.ToString() : "Server " + playerNo);

			try
			{
                TcpClientMM myTcpClientMM = (TcpClientMM)result.AsyncState;
                myTcpClientMM.EndRead(result);
            }
            catch (TcpClientMMException)
            {
                CloseMyConnection();
                return;
            }
            try
            {
				object headerObj = new Network.mmpMSG_Header();
				Serialize.DangerousByteArrayToStructure(receivingMSGArray, ref headerObj);
				Network.mmpMSG_Header header = (Network.mmpMSG_Header)headerObj;

				receivingMSGType = header.mmpTypeBeingSent;
				Logger.Instance.Log(this, Logger.LogLevel.Debug, "Finished getting message from player " + this.playerNo + "'s socket. Of type " + receivingMSGType.ToString() + " constructing body array of length " + header.length, null);
                Console.WriteLine(System.Threading.Thread.CurrentThread.Name + " Received mmp, set to now receive full message of length " + header.length);
                receivingINetworkMessageArray = new byte[header.length];
			}
			catch (Exception ex)
			{
				constructErrorMessage("Failed to receive next MM Message correctly", ex, null, null, true);
			}
			try
			{
				sock.BeginRead(receivingINetworkMessageArray, 0, receivingINetworkMessageArray.Length, new AsyncCallback(ReceiveNextINetworkMessageEndRead));
			}
			catch (Exception ex)
			{
				constructErrorMessage("Could not begin reading from MM Socket for body", ex, null, null, true);
			}
			
		}

        private void CloseMyConnection()
        {
            lock (net)
            {
                net.processPendingMessage(new Network.mmpMSG(Network.MMP.mmp_RemoteHostClosedConnection, 0, 0, null, this.playerNo));
            }
        }

		private void ReceiveNextINetworkMessageEndRead(IAsyncResult result)
		{
			Network.mmpMSG completeMessage = new Network.mmpMSG();
			try
            {
                TcpClientMM myNetworkStream = (TcpClientMM)result.AsyncState;
				myNetworkStream.EndRead(result);
            }
            catch (TcpClientMMException)
            {
                CloseMyConnection();
                return;
            }
            
            try
			{
				Logger.Instance.Log(this, Logger.LogLevel.Debug, "Finished receving body of INetworkMessage from player " + this.playerNo, null);
				completeMessage.data = receivingINetworkMessageArray;
				completeMessage.mmpHead = receivingMSGType;
				completeMessage.playerNo = this.playerNo;
			}
			catch (Exception ex)
			{
				constructErrorMessage("Could not complete receiving INetworkMessage", ex, null, null, true);
			}
			try
			{
				lock (net)
				{
					net.processPendingMessage(completeMessage);
				}
			}
			catch (Exception ex)
			{
				constructErrorMessage("Failed to process network message " + completeMessage.ToString(), ex, null, null, true );
			}

            ReceiveNextMmpMSG();
		}

		public void queueMessage(Network.MMP head, INetworkMessage message)
		{
			Logger.Instance.Log(this, Logger.LogLevel.Debug,"Locking outQueue");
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
                    Console.WriteLine(System.Threading.Thread.CurrentThread.Name + " Enqueueing packet of length " + messageArray.Length);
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
			Logger.Instance.Log(this, Logger.LogLevel.Debug, "Unlocking outQueue");
		}

		public void SendData()
		{
			if (outQueue.Count == 0)
			{
				Logger.Instance.Log(this, Logger.LogLevel.Debug, "No more data to send");
				return;
			}
			Network.mmpMSG msg = outQueue.Peek();
            Console.WriteLine(System.Threading.Thread.CurrentThread.Name + " writing ... " + msg.length);
			Logger.Instance.Log(this, Logger.LogLevel.Debug, "Beginning writing data to MM Socket");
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
			Logger.Instance.Log(this, Logger.LogLevel.Debug,"Ending writing of message to socket");
			try
			{
                TcpClientMM myNetworkStream = (TcpClientMM)result.AsyncState;
				myNetworkStream.EndWrite(result);
			}
			catch (Exception ex)
			{
				constructErrorMessage("Could not complete writing data to socket", ex, null, null, true);
			}
			Logger.Instance.Log(this, Logger.LogLevel.Debug, "dequeueing message just sent");
			outQueue.Dequeue();
			SendData();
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
            Logger.Instance.Log(this, Logger.LogLevel.Error, "An Error occured in the MM Socket", newEx);
			if (throwException)
                throw newEx;
		}
	}
}
