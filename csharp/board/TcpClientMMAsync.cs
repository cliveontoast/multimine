using System;
using System.Collections.Generic;
using System.Text;
using System.Net.Sockets;

namespace Multimine
{
    public class TcpClientMMException : Exception 
    {
        public TcpClientMMException(string message, Exception innerException)
        : base(message, innerException){}
    }

    public class TcpClientMMAsync
    {
		private static readonly log4net.ILog log = log4net.LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);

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

        public TcpClientMMAsync(AddressFamily family)
        {
            RealTcpClient = new System.Net.Sockets.TcpClient(family);
        }

        
        public TcpClientMMAsync(TcpListener OnAcceptCallBack, IAsyncResult ar)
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

        public void BeginRead(byte[] buffer, int offset, int size, AsyncCallback callback)
        {
            lock (_ASyncReadTakingPlace)
            {
                if (ASyncReadTakingPlace)
                    throw new Exception("An ASync read is already taking place");

                RealTcpClient.GetStream().BeginRead(buffer, offset, size, callback, this);
                ASyncReadTakingPlace = true;
            }
        }

        public void EndRead(IAsyncResult ar)
        {
            lock (_ASyncReadTakingPlace)
            {
                try
                {
                    RealTcpClient.GetStream().EndRead(ar);
                }
                catch (System.IO.IOException ex)
                {
                    string msg = "Remote Host closed connection";
                    log.Warn(msg);
                    if (ex.Message == "Unable to read data from the transport connection: An existing connection was forcibly closed by the remote host.")
                        throw new TcpClientMMException(msg, ex);
					throw;
                }
                ASyncReadTakingPlace = false;
            }
        }

        public void BeginWrite(byte[] buffer, int offset, int size, AsyncCallback callback)
        {
            lock (_ASyncWriteTakingPlace)
            {
                if (ASyncWriteTakingPlace)
                    throw new Exception("An ASync write is already taking place");

                ASyncWriteTakingPlace = true;
                RealTcpClient.GetStream().BeginWrite(buffer, offset, size, callback, this);
            }
        }

        public void EndWrite(IAsyncResult ar)
        {
            lock (_ASyncReadTakingPlace)
            {
                //try
                //{
                RealTcpClient.GetStream().EndWrite(ar);
                //}
                //catch (System.IO.IOException ex)
                //{
                //    if (ex.Message = "Unable to write data from the transport connection: An existing connection was forcibly closed by the remote host.")
                //        throw new TcpClientMMException("Remote Host closed connection", ex);
                //}
                ASyncWriteTakingPlace = false;
            }
        }

        
    }
}
