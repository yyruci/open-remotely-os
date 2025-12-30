using RemotelyOS.Basic;
using RemotelyOS.ReverseProxy.Core;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Diagnostics;
using System.Linq;
using System.Reflection;

namespace RemotelyOS.ReverseProxy
{
    public class RemoteProxyController : RemotelyOSSubscribeController, IRemotelyOSLife
    {
        public event EventHandler AppReady;
        public event EventHandler AppClosed;
        public event Action<ReverseProxyClient[]> OnConnectionChanged;

        public RemoteProxyController()
        {
            _socksServer = new ReverseProxyServer();
        }

        public override string Name => "远程代理";

        protected override Task OnDataHandle(IPacketReader reader)
        {
            if (CommandAnalyzer.CommandParse<ProxyCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case ProxyCommand.ReverseProxyConnectResponse:
                        {
                            var input = SerializerUtils.Deserialize<ReverseProxyConnectResponse>(playload);
                            Debug.WriteLine($"{input.ConnectionId} 收到远程连接响应");
                            Execute(input);
                            break;
                        }
                    case ProxyCommand.ReverseProxyData:
                        {
                            var input = SerializerUtils.Deserialize<ReverseProxyData>(playload);
                            Debug.WriteLine($"{input.ConnectionId} 收到远程数据 {input.Data.Length}");
                            Execute(input);
                            break;
                        }
                    case ProxyCommand.ReverseProxyDisconnect:
                        {
                            var input = SerializerUtils.Deserialize<ReverseProxyDisconnect>(playload);
                            Debug.WriteLine($"{input.ConnectionId} 收到远程断开");
                            Execute(input);
                            break;
                        }
                }
            }
            return Task.CompletedTask;
        }


        protected override Task OnBegin()
        {
            Task.Run(async () =>
            {
                //TODO 不能阻塞Begin方法
                var response = await RequestAsync(ProxyCommand.IsOK, 20_000);
                if (response is not { } || !response)
                {
                    await Connection.StopAsync();
                    throw new Exception("找不到目标通道,连接已关闭!");
                }
                AppReady?.Invoke(this, EventArgs.Empty);
            });

            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            AppClosed?.Invoke(this, EventArgs.Empty);
            return base.OnEnd();
        }


        /// <summary>
        /// The reverse proxy server to accept & serve SOCKS5 connections.
        /// </summary>
        private readonly ReverseProxyServer _socksServer;



        /// <summary>
        /// Starts the reverse proxy server using the given port.
        /// </summary>
        /// <param name="port">The port to listen on.</param>
        public void StartReverseProxyServer(ushort port)
        {
            _socksServer.OnConnectionEstablished += socksServer_onConnectionEstablished;
            _socksServer.OnUpdateConnection += socksServer_onUpdateConnection;
            _socksServer.StartServer(this, "0.0.0.0", port);
        }

        /// <summary>
        /// Stops the reverse proxy server.
        /// </summary>
        public void StopReverseProxyServer()
        {
            _socksServer.Stop();
            _socksServer.OnConnectionEstablished -= socksServer_onConnectionEstablished;
            _socksServer.OnUpdateConnection -= socksServer_onUpdateConnection;
        }

        private void Execute(ReverseProxyConnectResponse message)
        {
            ReverseProxyClient socksClient = _socksServer.GetClientByConnectionId(message.ConnectionId);
            socksClient?.HandleCommandResponse(message);
        }

        private void Execute(ReverseProxyData message)
        {
            ReverseProxyClient socksClient = _socksServer.GetClientByConnectionId(message.ConnectionId);
            socksClient?.SendToClient(message.Data);
        }

        private void Execute(ReverseProxyDisconnect message)
        {
            ReverseProxyClient socksClient = _socksServer.GetClientByConnectionId(message.ConnectionId);
            socksClient?.Disconnect();
        }

        void socksServer_onUpdateConnection(ReverseProxyClient proxyClient)
        {
            OnConnectionChanged?.Invoke(_socksServer.OpenConnections);
        }

        void socksServer_onConnectionEstablished(ReverseProxyClient proxyClient)
        {
            OnConnectionChanged?.Invoke(_socksServer.OpenConnections);
        }

        public void Close()
        {
            Connection?.StopAsync();
            StopReverseProxyServer();
        }


    }
}
