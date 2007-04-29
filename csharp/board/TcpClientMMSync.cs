using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace Multimine
{
	public class TcpClientMMSync
	{
		private object _ASyncReadTakingPlace = new object();
        private bool __ASyncReadTakingPlace;

        public bool ASyncReadTakingPlace
        {
            get { return __ASyncReadTakingPlace; }
            private set { __ASyncReadTakingPlace = value; }
        }

        private object _ASyncWriteTakingPlace = new object();
        private bool __ASyncWriteTakingPlace;

        public bool ASyncWriteTakingPlace
        {
            get { return __ASyncWriteTakingPlace; }
            private set { __ASyncWriteTakingPlace = value; }
        }

        private System.Net.Sockets.TcpClient _TcpClient;

        public System.Net.Sockets.TcpClient RealTcpClient
        {
            get { return _TcpClient; }
            set { _TcpClient = value; }
        }

        public TcpClientMMSync(AddressFamily family)
        {
            RealTcpClient = new System.Net.Sockets.TcpClient(family);
        }

        
        public TcpClientMMSync(TcpListener OnAcceptCallBack, IAsyncResult ar)
        {
            RealTcpClient = OnAcceptCallBack.EndAcceptTcpClient(ar);
        }
        
        public void Close()
        {
            RealTcpClient.Close();
        }

        public void Connect(string ip, int port)
        {
            RealTcpClient.Connect(ip, port);
        }

        public void Read(byte[] buffer, int offset, int size)
        {
            try
            {
				RealTcpClient.GetStream().Read(buffer, offset, size);
            }
            catch (System.IO.IOException ex)
            {
                string msg = "Remote Host closed connection";
                Logger.Instance.Log(this, Logger.LogLevel.Warning, msg);
                if (ex.Message == "Unable to read data from the transport connection: An existing connection was forcibly closed by the remote host.")
                    throw new TcpClientMMException(msg, ex);
				throw;
            }
        }

        public void BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback)
        {
            lock (_ASyncWriteTakingPlace)
            {
                if (ASyncWriteTakingPlace)
                    throw new Exception("An ASync write is already taking place");

                ASyncWriteTakingPlace = true;
                RealTcpClient.GetStream().BeginWrite(buffer, offset, size, new AsyncCallback(EndWrite), callback);
            }
        }

        private void EndWrite(IAsyncResult ar)
        {
            lock (_ASyncReadTakingPlace)
            {
                //try
                //{
                RealTcpClient.GetStream().EndWrite(ar);
				AsyncCallback outerCallback = (AsyncCallback)ar.AsyncState;
				outerCallback(ar);
                ASyncWriteTakingPlace = false;
            }
        }
	}
}
