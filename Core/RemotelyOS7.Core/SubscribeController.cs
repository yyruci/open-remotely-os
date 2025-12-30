using RemotelyOS7.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace RemotelyOS7.Core
{
    public class SubscribeController : QosController
    {
        private const int BIND = 1;
        private const int UNBIND = 0;

        private int _bindStatus = UNBIND;

        private CancellationTokenSource _doWorkTokenSource = new();


        public override ControlleRole Role => ControlleRole.Subscribe;

        public PublishController? BindTarget { get; set; }
        public bool IsBind => _bindStatus == BIND;

        public virtual bool BindConnection(IPacketReaderConnection publish)
        {
            var allSession = ((IController)this).AllSessions;
            if (Interlocked.CompareExchange(ref _bindStatus, BIND, UNBIND) == UNBIND)
            {
                if (publish is { } target && allSession.TryGetValue(target.ConnectionId, out var session) && session.Controller is PublishController { } pulic)
                {
                    Logger.Info($"订阅通道BindConnection {pulic.Connection.ConnectionId} ******************************************");
                    pulic.Subscribe(Connection);
                    pulic.OnStopEventHandler += Pulic_OnStopEventHandler;
                    BindTarget = pulic;
                    return true;
                }
            }

            return false;
        }



        public virtual bool UnBindPulisherConnection()
        {
            var allSession = ((IController)this).AllSessions;
            if (Interlocked.CompareExchange(ref _bindStatus, UNBIND, BIND) == BIND)
            {
                if (BindTarget is { } target)
                {
                    Logger.Info($"订阅通道UnBindPulisherConnection {target.Connection.ConnectionId} ******************************************");
                    target.UnSubscribe(Connection);
                    target.OnStopEventHandler -= Pulic_OnStopEventHandler;
                    BindTarget = null;
                    return true;
                }
            }

            return false;
        }

        public override Task<bool> CanTransit(IPacketReader packet, SessionContext session)
        {
            return Task.FromResult(true);
        }

        public override async Task OnPacketHandle(IPacketReader dataPacket)
        {
            //Logger.Info("订阅通道开始处理数据!");
            if (IsBind && BindTarget is { } pulishController)
            {
                while (true)
                {
                    if (pulishController.QueueCount >= pulishController.MaxQueue)
                    {
                        await Task.Delay(200, _doWorkTokenSource.Token);
                        continue;
                    }
                    break;
                }

                if (CanSend())
                {
                    pulishController?.EnqueueAsync(dataPacket);
                }
                await dataPacket.WaitReadToEndAsync(_doWorkTokenSource.Token);
            }
        }

        public virtual bool CanSend()
        {
            return true;
        }
        public override Task OnStart()
        {
            Logger.Info("订阅通道创建");

            var allSession = ((IController)this).AllSessions;
            if (Connection.Header.TryGetValue(Header.Variable.PublishId, out var str) && long.TryParse(str, out var targetId))
            {
                //var context = allSession.FirstOrDefault(c => c.Value.Controller.Type == ControllerMode.Publish);
                if (allSession.TryGetValue(targetId, out var session) && session.Controller.Role == ControlleRole.Publish)
                {
                    BindConnection(session.NetworkConnection);
                }
            }

            if (!IsBind)
                throw new ApplicationException("目标通道不存在!");

            Logger.Info("已找到目标发布通道!");

            Connection.ClientContext.PacketReadOnlyHead = true;
            return base.OnStart();
        }
        public override Task OnStop()
        {
            Logger.Info($"订阅通道StopAsync {IsBind} {(IsBind ? BindTarget?.Connection.ConnectionId : string.Empty)}");
            if (IsBind)
            {
                if (BindTarget is { } &&
                    Connection.Header.ContainsKey(Header.Variable.BreakBind) &&
                    !BindTarget.Connection.Header.ContainsKey(Header.Variable.BreakProtect))
                {
                    BindTarget?.Connection.StopAsync();
                }

                UnBindPulisherConnection();
            }
            _doWorkTokenSource.Cancel();

            return base.OnStop();
        }
        private async void Pulic_OnStopEventHandler(object? sender, EventArgs e)
        {
            await Connection.StopAsync();
        }
    }
}
