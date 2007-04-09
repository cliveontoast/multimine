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


	public class SocketException: Exception{
		public int WSAError;
		public int sockError;
		public SocketException(string msg, int _sockError, int _WSAError)
			:base(msg){
			WSAError = _WSAError;
			sockError = _sockError;
		}
	}


	public Network n;
	public bool hasNetwork;

	public Socket sock;
	public sockaddr_in address;
	public size_t socklen;

//	WSAEVENT socket_event;

	public Network.mmpMSG currentMSG;

	public uint windowsMessage;
	public long eventFlags;


	public List<object> outQueue;

	// 0 if its a client...
	// 1 to infinity if it's the server's assigned player number.
	public int playerNo;

	public MMPSocket(Network n, char[] ip, int port){}

	public MMPSocket(){}

	public void registerSocket(){}

	public void registerSocket(uint windowsMessage, long eventFlags){}

	public void Detach(int SD_SEND__SD_RECEIVE__SD_BOTH){}

	public void Attach(Socket s, sockaddr_in sockAddr, int adLen){}

		~MMPSocket() { }

		public void Connect(char[] ip, char[] port) { }

		public void Connect(char[] ip, short port) { }

		public void Connect2(char[] ip, short port) { }

		public void Construct(Network n, int player) { }

		public void Destruct() { }

		public void Transfer(MMPSocket new_socket) { }

		public void OnReceive() { }

		public void OnSend() { }

		public void OnConnect() { }

		public void OnAccept() { }

		public void OnOutOfBandData() { }

		public void OnClose() { }

		public void queueMessage(Network.MMP head, Container<object> data) { }

		public void SendData() { }

	// last variable should be NULL.
		public static void constructErrorMessage(int SocketError, int WSAErrorNo, char[] file, int line, char[] ip, short port) { }

	}
}
