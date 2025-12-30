using RemotelyOS.Basic;
using RemotelyOS.ProcessManager.Core;
using RemotelyOS7.Core;

namespace RemotelyOS.FileManagement.Application
{
    public class RemoteProcessController : RemotelyOSSubscribeController, IRemotelyOSLife
    {
        public event EventHandler AppReady;
        public event EventHandler AppClosed;
        public override string Name => "进程管理";

        protected override Task OnBegin()
        {
            Task.Run(async () =>
            {
                if (await this.RequestAsync(ProcessCommand.GetBasicInfo, 20_000) is { } res)
                {
                    AppReady?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    await Connection.StopAsync();
                    throw new Exception("找不到目标通道,连接已关闭!");
                }

            });

            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            AppClosed?.Invoke(this, EventArgs.Empty);
            return base.OnEnd();
        }

        protected override Task OnDataHandle(IPacketReader reader)
        {
            return Task.CompletedTask;
        }

        public Task<GetProcessResponse?> GetProceseAsync()
        {
            return this.RequestCommandDataAsync<ProcessCommand, GetProcessResponse>(ProcessCommand.GetProcessInformation, timeout: 60_000);
        }

        public Task<SystemInformationResponse?> GetSystemInfo()
        {
            return this.RequestCommandDataAsync<ProcessCommand, SystemInformationResponse>(ProcessCommand.GetSystemInfo, timeout: 60_000);
        }

        public Task KillProcess(List<int> ids)
        {
            return this.RequestAsync(ProcessCommand.KillProcess, new KillProcessRequest
            {
                ProcessIds = ids
            }, timeout: 50_000);
        }

        public Task<TcpConnectionItemResult?> GetNetworkItems()
        {
            return this.RequestCommandDataAsync<ProcessCommand, TcpConnectionItemResult>(ProcessCommand.GetNetworkItems, timeout: 60_000);
        }

        public Task KillNetworkItem(KillTcpConnection tcpConnection)
        {
            return this.RequestAsync(ProcessCommand.KillNetworkItem, tcpConnection, timeout: 50_000);
        }

        /// <summary>
        /// 设置窗口状态
        /// </summary>
        /// <param name="handles">窗口句柄数组</param>
        /// <param name="state">窗口状态（0=最小化, 1=最大化）</param>
        public Task SetWindowState(int[] handles, int state)
        {
            return this.RequestAsync(ProcessCommand.SetWindowState, new SetWindowStateRequest
            {
                State = state,
                Handlers = handles
            }, timeout: 50_000);
        }

        /// <summary>
        /// 获取窗口列表
        /// </summary>
        /// <returns>窗口列表响应</returns>
        public Task<GetWindowsResponse?> GetWindowsAsync()
        {
            return this.RequestCommandDataAsync<ProcessCommand, GetWindowsResponse>(ProcessCommand.GetWindows, timeout: 60_000);
        }

        /// <summary>
        /// 关闭窗口（批量）
        /// </summary>
        /// <param name="windowHandles">窗口句柄数组</param>
        public Task CloseWindow(int[] windowHandles)
        {
            return this.RequestAsync(ProcessCommand.CloseWindow, new CloseWindowRequest
            {
                WindowHandles = windowHandles
            }, timeout: 50_000);
        }

        public void Close()
        {
            Connection?.StopAsync();
        }


    }
}
