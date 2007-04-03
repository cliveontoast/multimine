using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace board
{
	unsafe public class ListeningSocket
	{
		public Network* n;
		public Socket sock;
		public sockaddr_in address;
		public size_t socklen;

	//	WSAEVENT socket_event;

		public static int normalFlags;

		public ListeningSocket(Network* n, int port){}

	//	~ListeningSocket();

		public void Destruct_ListeningSocket(){}

		public void OnAccept(){}

		public void OnClose(){}

		public void Bind(short port){}

		public void Listen(){}

		public void incomingError(short error,short _event){}

		public void incomingEvent(short _event){}

		public void registerSocket(int wMsg, int flags){}
	}
}
