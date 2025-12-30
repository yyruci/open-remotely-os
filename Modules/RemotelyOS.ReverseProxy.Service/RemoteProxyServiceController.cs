using RemotelyOS.ReverseProxy.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using RemotelyOS.Basic;
using RemotelyOS7.Core;
using static System.Runtime.InteropServices.JavaScript.JSType;
using RemotelyOS7.Core.Utils;

namespace RemotelyOS.ReverseProxy.Service
{
    public class RemoteProxyServiceController : RemotelyOSPublishController
    {
        private readonly object _proxyClientsLock = new object();
        private List<ReverseProxyClient> _proxyClients = new List<ReverseProxyClient>();
        private System.Timers.Timer _timeoutTimer = new System.Timers.Timer();
        private bool _isConnected;

        public override string Name => "远程代理被控指令";

        protected override Task OnBegin()
        {
            _timeoutTimer.Interval = 20_000;//20秒后还未收到初始化请求，说明未建立连接
            _timeoutTimer.Elapsed += (sender, e) =>
            {
                _timeoutTimer.Stop();

                if (!_isConnected)
                    _ = Connection.StopAsync();
            };
            _timeoutTimer.Start();
            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            try
            {
                foreach (var item in _proxyClients)
                {
                    item.Disconnect();
                }
                _proxyClients.Clear();
            }
            catch (Exception)
            {

            }

            return base.OnEnd();
        }

        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<ProxyCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case ProxyCommand.IsOK:
                        _isConnected = true;
                        break;
                    case ProxyCommand.ReverseProxyConnect:
                        {
                            var input = SerializerUtils.Deserialize<ReverseProxyConnect>(playload);

                            ConnectReverseProxy(input);
                            break;
                        }
                    case ProxyCommand.ReverseProxyData:
                        {
                            ReverseProxyData dataCommand = SerializerUtils.Deserialize<ReverseProxyData>(playload);
                            ReverseProxyClient? proxyClient = GetReverseProxyByConnectionId(dataCommand.ConnectionId);

                            if (proxyClient != null)
                            {
                                proxyClient.SendToTargetServer(dataCommand.Data);
                            }
                            break;
                        }
                    case ProxyCommand.ReverseProxyDisconnect:
                        {
                            ReverseProxyDisconnect disconnectCommand = SerializerUtils.Deserialize<ReverseProxyDisconnect>(playload);
                            ReverseProxyClient? socksClient = GetReverseProxyByConnectionId(disconnectCommand.ConnectionId);

                            if (socksClient != null)
                            {
                                socksClient.Disconnect();
                            }
                            break;
                        }
                    default:
                        break;
                }
            }
            return Task.FromResult(response);
        }

        public void ConnectReverseProxy(ReverseProxyConnect command)
        {
            lock (_proxyClientsLock)
            {
                var client = new ReverseProxyClient(command);
                client.ReverseProxyConnectResponse += Client_ReverseProxyConnectResponse;
                client.ReverseProxyDisconnect += Client_ReverseProxyDisconnect;
                client.ReverseProxyData += Client_ReverseProxyData;
                _proxyClients.Add(client);
            }
        }


        private void Client_ReverseProxyDisconnect(ReverseProxyDisconnect obj)
        {
            try
            {
                base.Publish<ProxyCommand, ReverseProxyDisconnect>(ProxyCommand.ReverseProxyDisconnect, obj);
            }
            catch
            {

            }
            RemoveProxyClient(obj.ConnectionId);
        }

        private void Client_ReverseProxyConnectResponse(ReverseProxyConnectResponse obj)
        {
            try
            {
                base.Publish<ProxyCommand, ReverseProxyConnectResponse>(ProxyCommand.ReverseProxyConnectResponse, obj);
            }
            catch
            {

            }
        }
        private void Client_ReverseProxyData(ReverseProxyData obj)
        {
            try
            {
                base.Publish<ProxyCommand, ReverseProxyData>(ProxyCommand.ReverseProxyData, obj);
            }
            catch
            {

            }
        }


        public ReverseProxyClient? GetReverseProxyByConnectionId(int connectionId)
        {
            lock (_proxyClientsLock)
            {
                return _proxyClients.FirstOrDefault(t => t.ConnectionId == connectionId);
            }
        }

        public void RemoveProxyClient(int connectionId)
        {
            try
            {
                lock (_proxyClientsLock)
                {
                    for (int i = 0; i < _proxyClients.Count; i++)
                    {
                        if (_proxyClients[i].ConnectionId == connectionId)
                        {
                            _proxyClients[i].ReverseProxyConnectResponse -= Client_ReverseProxyConnectResponse;
                            _proxyClients[i].ReverseProxyDisconnect -= Client_ReverseProxyDisconnect;
                            _proxyClients[i].ReverseProxyData -= Client_ReverseProxyData;
                            _proxyClients.RemoveAt(i);
                            break;
                        }
                    }
                }
            }
            catch { }
        }


    }
}
