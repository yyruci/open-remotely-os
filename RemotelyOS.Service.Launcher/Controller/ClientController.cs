using Microsoft.AspNetCore.Mvc;
using RemotelyOS.Basic;
using RemotelyOS.Basic.Enums;
using RemotelyOS.Basic.Utils;
using RemotelyOS.Client.Core;
using RemotelyOS.FileManagement.Core;
using RemotelyOS.Service.Launcher.Authorization;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Enums;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Service.Launcher.Controller
{
    public class ClientController : CommonController
    {
        public override string Name => nameof(ClientController);

        public UserService UserService { get; } = new UserService();

        /// <summary>
        /// 并发处理请求
        /// </summary>
        public override bool DataHandleAsync => true;

        protected override Task<Response> OnDataHandle(byte[] data, int lenght)
        {
            var response = default(Response?);
            if (CommandAnalyzer.CommandParse(data, out SystemCommand command, out var playload))
            {
                switch (command)
                {
                    case SystemCommand.GetResourceList:
                        {
                            var allSession = ((IController)this).AllSessions;
                            var slaves = allSession.Select(c => c.Value).Where(s =>
                            {
                                var val = string.Empty;
                                var header = s.NetworkConnection.Header;
                                if (header.TryGetValue(Header.Variable.Controller, out val) &&
                                    Enum.TryParse<ControlleRole>(val, out var controller) &&
                                    controller == ControlleRole.Command)
                                {
                                    if (header.TryGetValue(nameof(Agent), out val) &&
                                         Enum.TryParse<Agent>(val, out var agent) &&
                                         agent == Agent.Slave)
                                    {

                                        //判断是否有权限
                                        return UserService.IsGroupSame(Store, s.Store);
                                    }
                                }

                                return false;
                            }).ToList();

                            response = Response.Ok(new GetResourceListCommandData
                            {
                                Targets = slaves.Select(s => s.NetworkConnection.ConnectionId).ToList()
                            });
                        }
                        break;
                }
            }
            if (response is { })
                return Task.FromResult(response);
            else
                return base.OnDataHandle(data, lenght);
        }


    }
}
