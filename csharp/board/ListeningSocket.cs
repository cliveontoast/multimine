using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace Multimine
{
	public class ListeningSocket
	{
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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
			if (sock == null) return;

			sock.Stop();
			sock = null;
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
			try
			{
				if (n.listener == null) return; // the network is being closed down

				TcpListener listener = (TcpListener)ar.AsyncState;
				TcpClientMMSync client = new TcpClientMMSync(listener, ar);
				n.addMMPSocket(client);
				Listen();
			}
			catch (Exception ex)
			{
				log.Error("listening error", ex);
				//throw;
			}
		}
	}
}
