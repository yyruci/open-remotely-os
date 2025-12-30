using RemotelyOS.Basic;
using RemotelyOS.Basic.Utils;
using RemotelyOS.Client.Core;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.Windows
{
    public class RemotelyOSClientController : RemotelyOSCommandController
    {
        public override string Name => "客户端指令控制";

        protected override Task<Response> OnDataHandle(byte[] data, int lenght)
        {
            if (CommandAnalyzer.CommandParse<SystemCommand>(data, out var sysCommand, out var sysPlayload))
            {
                switch (sysCommand)
                {
                    case SystemCommand.ResourceUpdate:
                        {
                            var resource = SerializerUtils.Deserialize<ResourceUpdateCommandData>(sysPlayload);
                            ResourceUpdate?.Invoke(this, resource);
                            break;
                        }
                        //case SystemCommand.Update:
                        //    {
                        //        var resource = SerializerUtils.Deserialize<SystemUpdateCommandData>(sysPlayload);
                        //        SystemUpdate?.Invoke(this, resource);
                        //        break;
                        //    }
                }
            }

            return Task.FromResult(Response.Ok());
        }

        public event EventHandler<ResourceUpdateCommandData> ResourceUpdate;

        public event EventHandler<SystemUpdateCommandData> SystemUpdate;

        const int TimeOut = 10_000;



        public Task<ResourceBasicInfoCommandData?> RequestBasicInfoAsync(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, ResourceBasicInfoCommandData>(ClientCommand.GetBasicInfo, target: target, timeout: 60_000);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="target"></param>
        /// <param name="type">0=高速，1=差异</param>
        /// <returns></returns>
        public Task<CreateRDChannelCommandData?> RequestCreateRemoteDesktopAsync(long target, int type = 0)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateRDChannelCommandData>(ClientCommand.CreateDesktop, data: BitConverter.GetBytes(type), target: target, timeout: TimeOut);
        }

        public Task<CreateChannelCommandData?> RequestCreateRemoteFileAsync(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateRemoteFile, target: target, timeout: TimeOut);
        }

        public Task<CreateChannelCommandData?> RequestCreateProxyAsync(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateProxy, target: target, timeout: TimeOut);
        }

        public Task<CreateChannelCommandData?> RequestCreateProcessManagerAsync(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateProcessManager, target: target, timeout: TimeOut);
        }

        public Task<CreateChannelCommandData?> RequestCreateKeyboardAsync(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateKeyboard, target: target, timeout: TimeOut);
        }

        public Task<CreateChannelCommandData?> RequestCreateBashAsync(long target, int type = 0)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateBash, data: BitConverter.GetBytes(type), target: target, timeout: TimeOut);
        }

        public Task<CreateChannelCommandData?> RequestCreateAudioAsync(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateAudio, target: target, timeout: TimeOut);
        }

        public Task<CreateChannelCommandData?> RequestCreateClipboardAsync(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateClipboard, target: target, timeout: TimeOut);
        }
        public Task<CreateChannelCommandData?> RequestCreateRegedit(long target)
        {
            return this.RequestCommandDataAsync<ClientCommand, CreateChannelCommandData>(ClientCommand.CreateRegedit, target: target, timeout: TimeOut);
        }
        public async Task<Bitmap?> GetScreenAsync(long target, int width, int height)
        {
            if (await this.RequestAsync(ClientCommand.GetScreen, new GetScreenCommandData
            {
                Width = width,
                Height = height,
            }, target: target, timeout: TimeOut) is { } response)
            {
                if (response)
                {
                    using MemoryStream ms = new MemoryStream(response.Data);
                    return (Bitmap)Bitmap.FromStream(ms);
                }
            }


            return null;
        }

        public async Task<bool> SystemCommandAsync(long target, SessionCommand command)
        {
            var res = await this.RequestAsync(ClientCommand.SystemCommand, new SessionCommandData()
            {
                Command = command
            }, target: target, timeout: TimeOut);

            if (res is { })
            {
                return res;
            }
            return false;
        }

        public async Task<bool> SetDescribeAsync(long target, string desc)
        {
            var res = await this.RequestAsync(ClientCommand.SetDescribe, new DescribeCommandData
            {
                Description = desc
            }, target: target, timeout: TimeOut);

            if (res is { })
            {
                return res;
            }
            return false;
        }

        public async Task<bool> SetGroupAsync(long target, string group)
        {
            var res = await this.RequestAsync(ClientCommand.SetGroup, new DescribeCommandData
            {
                Description = group
            }, target: target, timeout: TimeOut);

            if (res is { })
            {
                return res;
            }
            return false;
        }

        public async Task<bool> SystemUpdateAsync(long target, string path, bool reset)
        {
            var res = await this.RequestAsync(ClientCommand.SystemUpdate, new SystemUpdateCommandData
            {
                FileName = path,
                Reset = reset
            }, target: target, timeout: TimeOut);

            if (res is { })
            {
                return res;
            }
            return false;
        }

        public async Task<bool> MessageBoxAsync(long target, MessageIcon icon, string title, string content)
        {
            var res = await this.RequestAsync(ClientCommand.MessageBox, new MessageBoxCommandData
            {
                MessageIcon = icon,
                Title = title,
                Body = content
            }, target: target, timeout: TimeOut);

            if (res is { })
            {
                return res;
            }
            return false;
        }


    }
}
