using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using RemotelyOS.ReverseProxy.Core;

namespace RemotelyOS.ReverseProxy
{
    public class ReverseProxyServer
    {
        public delegate void ConnectionEstablishedCallback(ReverseProxyClient proxyClient);

        public delegate void UpdateConnectionCallback(ReverseProxyClient proxyClient);

        public event ConnectionEstablishedCallback OnConnectionEstablished;
        public event UpdateConnectionCallback OnUpdateConnection;

        private Socket _socket;
        private readonly List<ReverseProxyClient> _clients;

        public ReverseProxyClient[] ProxyClients
        {
            get
            {
                lock (_clients)
                {
                    return _clients.ToArray();
                }
            }
        }

        public ReverseProxyClient[] OpenConnections
        {
            get
            {
                lock (_clients)
                {
                    List<ReverseProxyClient> temp = new List<ReverseProxyClient>();

                    for (int i = 0; i < _clients.Count; i++)
                    {
                        if (_clients[i].ProxySuccessful)
                        {
                            temp.Add(_clients[i]);
                        }
                    }
                    return temp.ToArray();
                }
            }
        }


        public RemoteProxyController Connection { get; private set; }

        //We can also use the Random class but not sure if that will evenly spread the connections
        //The Random class might even fail to make use of all the clients

        public ReverseProxyServer()
        {
            _clients = new List<ReverseProxyClient>();
        }

        public void StartServer(RemoteProxyController connection, string ipAddress, ushort port)
        {
            Stop();

            this.Connection = connection;
            this._socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            this._socket.Bind(new IPEndPoint(IPAddress.Parse(ipAddress), port));
            this._socket.Listen(100);
            this._socket.BeginAccept(AsyncAccept, null);
        }

        private void AsyncAccept(IAsyncResult ar)
        {
            try
            {
                lock (_clients)
                {
                    var client = new ReverseProxyClient(this._socket.EndAccept(ar), this);
                    client.ReverseProxyConnect += Client_ReverseProxyConnect;
                    client.ReverseProxyDisconnect += Client_ReverseProxyDisconnect;
                    client.ReverseProxyData += Client_ReverseProxyData;
                    _clients.Add(client);
                }

            }
            catch
            {
            }

            try
            {
                this._socket.BeginAccept(AsyncAccept, null);
            }
            catch
            {
                /* Server stopped listening */
            }
        }
        private void Client_ReverseProxyConnect(ReverseProxyConnect obj)
        {
            Debug.WriteLine($"{obj.ConnectionId} 连接本地服务器");
            Connection.RequestAsync(ProxyCommand.ReverseProxyConnect, obj);
        }

        private void Client_ReverseProxyData(ReverseProxyData obj)
        {
            //Debug.WriteLine($"{obj.ConnectionId} 本地发送数据 {obj.Data.Length}");
            Connection.RequestAsync(ProxyCommand.ReverseProxyData, obj);
        }

        private void Client_ReverseProxyDisconnect(ReverseProxyDisconnect obj)
        {

            Debug.WriteLine($"{obj.ConnectionId} 本地断开服务器");
            Connection.RequestAsync(ProxyCommand.ReverseProxyDisconnect, obj);
        }



        public void Stop()
        {
            if (_socket != null)
            {
                _socket.Close();
                _socket = null;
            }

            lock (_clients)
            {
                foreach (ReverseProxyClient client in new List<ReverseProxyClient>(_clients))
                {
                    client.ReverseProxyConnect += Client_ReverseProxyConnect;
                    client.ReverseProxyDisconnect += Client_ReverseProxyDisconnect;
                    client.ReverseProxyData += Client_ReverseProxyData;
                    client.Disconnect();
                }
                _clients.Clear();
            }
        }

        public ReverseProxyClient GetClientByConnectionId(int connectionId)
        {
            lock (_clients)
            {
                return _clients.FirstOrDefault(t => t.ConnectionId == connectionId);
            }
        }

        internal void CallonConnectionEstablished(ReverseProxyClient proxyClient)
        {
            try
            {
                OnConnectionEstablished?.Invoke(proxyClient);
            }
            catch
            {
            }
        }

        internal void CallonUpdateConnection(ReverseProxyClient proxyClient)
        {
            //remove a client that has been disconnected
            try
            {
                if (!proxyClient.IsConnected)
                {
                    lock (_clients)
                    {
                        for (int i = 0; i < _clients.Count; i++)
                        {
                            if (_clients[i].ConnectionId == proxyClient.ConnectionId)
                            {
                                _clients.RemoveAt(i);
                                break;
                            }
                        }
                    }
                }
            }
            catch
            {
            }

            try
            {
                if (OnUpdateConnection != null)
                    OnUpdateConnection?.Invoke(proxyClient);
            }
            catch
            {
            }
        }
    }
}