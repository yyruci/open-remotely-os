using RemotelyOS.Basic.Enums;
using RemotelyOS.Client.Core;
using RemotelyOS.Service.Launcher.Controller;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Enums;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Service.Launcher
{
    public static class RemotelyOSServerEventHandler
    {
        public static void OnlineEvent(this RemotelyOSServer remotelyOSServer)
        {
            var logger = remotelyOSServer.LoggerFactory.CreateLogger("RemotelyOSServer");
            var ifAgent = (IPacketReaderConnection e, ControlleRole role, Agent a) =>
            {
                var val = string.Empty;
                var header = e.Header;
                if (header.TryGetValue(Header.Variable.Controller, out val) &&
                    Enum.TryParse<ControlleRole>(val, out var controller) &&
                    controller == role)
                {
                    if (header.TryGetValue(nameof(Agent), out val) &&
                         Enum.TryParse<Agent>(val, out var agent) &&
                         agent == a)
                    {
                        return true;
                    }
                }

                return false;
            };
            var getAllClientContexts = () =>
            {
                var allSession = ((INetworkServerProvider)remotelyOSServer).AllSessions;
                var slaves = allSession.Select(c => c.Value).Where(s => ifAgent(s.NetworkConnection, ControlleRole.Command, Agent.Client)).ToList();
                return slaves;
            };

            var requestResourceUpdate = async (IPacketReaderConnection connection, OnlineStatus status) =>
            {
                if ((((INetworkServerProvider)remotelyOSServer).AllSessions).TryGetValue(connection.ConnectionId, out var slaveSession))
                {
                    var allContexts = getAllClientContexts();
                    foreach (var ctx in allContexts)
                    {
                        if (ctx.Controller is ClientController { } client)
                        {

                            //根据权限通知主控端
                            if (remotelyOSServer.UserService.IsGroupSame(client.Store, slaveSession.Store))
                            {
                                var response = await client.RequestAsync(SystemCommand.ResourceUpdate, new ResourceUpdateCommandData
                                {
                                    Target = connection.ConnectionId,
                                    Status = status
                                });
                                if (response is { })
                                {
                                    var log = $"通知客户端[{ctx.NetworkConnection.ConnectionId}]更新资源状态[{connection.ConnectionId}]-[{status}] {(response ? "成功" : "失败")}";
                                    logger?.Info(log);
                                    Console.WriteLine(log);
                                }
                            }
                        }
                    }
                }
            };

            remotelyOSServer.OnAcceptConnection += async (sender, e) =>
            {
                if (ifAgent(e, ControlleRole.Command, Agent.Slave))
                {
                    await requestResourceUpdate(e, OnlineStatus.Online);
                }

            };
            remotelyOSServer.OnDisconnectedConnection += async (sender, e) =>
            {
                if (ifAgent(e, ControlleRole.Command, Agent.Slave))
                {
                    await requestResourceUpdate(e, OnlineStatus.Offline);
                }
            };
        }
    }
}
