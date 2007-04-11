using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace Multimine
{
	public class ListeningSocket
	{
		public Network n;
		public TcpListener sock;
		public int listeningPort;
		
		public static int normalFlags;

		public ListeningSocket(Network n, int port)
		{
			this.n = n;
			sock = new TcpListener(System.Net.IPAddress.Any, port);
			//sock.ExclusiveAddressUse = true;
			Bind(port);
			Listen();
		}

		~ListeningSocket()
		{
			Destruct_ListeningSocket();
		}

		public void Destruct_ListeningSocket()
		{
			sock.Stop();
		}

		public void Bind(int port)
		{
			sock.Start();
		}

		public void Listen()
		{
			sock.BeginAcceptTcpClient(new AsyncCallback(DoAcceptTcpClientCallback), sock);
		}
		
		// Process the client connection.
		public void DoAcceptTcpClientCallback(IAsyncResult ar)
		{
			TcpListener listener = (TcpListener)ar.AsyncState;
			TcpClient client = listener.EndAcceptTcpClient(ar);
			n.addMMPSocket(client);
			Listen();
		}
	}
}
