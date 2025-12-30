using RemotelyOS7.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    /// <summary>
    /// 远程端指令控制基类
    /// </summary>
    public abstract class RemoteCommandController : PacketCommonController
    {
        public override ControlleRole Role => ControlleRole.Command;

        /// <summary>
        /// 异步处理数据
        /// </summary>
        public virtual bool DataHandleAsync => false;

        public sealed override async Task OnPacketHandle(IPacketReader dataPacket)
        {
            var task = async () =>
            {
                try
                {
                    var response = await OnDataHandle(dataPacket.Buffer, dataPacket.Buffer.Length);
                    await Connection.SendAsync(dataPacket.MessageId, response.Data, 0, response ? Switch.OK : Switch.No);
                }
                catch (Exception ex)
                {
                    Logger?.Error($"{nameof(RemoteCommandController)} OnDataHandle Err:{ex.Message + ex.StackTrace}");
                    await Connection.SendAsync(dataPacket.MessageId, Array.Empty<byte>(), 0, Switch.Exception);
                }

            };
            if (DataHandleAsync)
            {
                _ = Task.Run(task);
            }
            else
                await task();
        }
        protected abstract Task<Response> OnDataHandle(byte[] data, int lenght);

        public sealed override Task OnStart()
        {
            //指令控制需完整接收处理
            Connection.ClientContext.PacketReadOnlyHead = false;

            base.OnStart();

            return OnBegin();
        }

        public sealed override Task OnStop()
        {
            base.OnStop();

            return OnEnd();
        }

        protected virtual Task OnBegin()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnEnd()
        {
            return Task.CompletedTask;
        }

    }

    /// <summary>
    /// 远程端订阅控制器
    /// </summary>
    public abstract class RemoteSubscribeController : PacketCommonController
    {
        public sealed override ControlleRole Role => ControlleRole.Subscribe;

        private long publishId;
        public long PublishId => publishId;

        public sealed async override Task OnPacketHandle(IPacketReader dataPacket)
        {
            try
            {
                await OnDataHandle(dataPacket);
            }
            finally
            {
                await dataPacket.WaitReadToEndAsync(CancellationToken.None);//确保每个数据包都读取完成
            }
        }

        protected abstract Task OnDataHandle(IPacketReader reader);

        public sealed override async Task OnStart()
        {
            if (!Connection.ClientContext.Header.TryGetValue(Header.Variable.PublishId, out var id) || !long.TryParse(id, out publishId))
            {
                throw new NetworkConnectInternalException($"publish id not vaild！");
            }

            Connection.ClientContext.PacketReadOnlyHead = false;

            await OnBegin();

            await base.OnStart();
        }

        public sealed override async Task OnStop()
        {
            await OnEnd();

            await base.OnStop();
        }


        protected virtual Task OnBegin()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnEnd()
        {
            return Task.CompletedTask;
        }

        protected Task<Response?> RequestAsync(int messageId, byte[] data, int timeout = -1)
        {
            return Connection.RequestAsync(messageId, data, PublishId, Switch.None, QoS.QoS1, timeout);
        }
        protected Task<Response?> RequestAsync(byte[] data, int timeout = -1)
        {
            return Connection.RequestAsync(data, PublishId, Switch.None, QoS.QoS1, timeout);
        }
    }

    /// <summary>
    /// 远程端发布控制器
    /// </summary>
    public abstract class RemotePublishController : PacketCommonController
    {
        /// <summary>
        /// 发布通道ID
        /// </summary>
        public long Pulish_Id => Connection.ConnectionId;

        public sealed override ControlleRole Role => ControlleRole.Publish;

        public sealed async override Task OnPacketHandle(IPacketReader dataPacket)
        {
            try
            {
                var header = dataPacket.Header.ToHeader<NormHeader>();
                if (header.Switchs.HasFlag(Switch.Nores))
                {
                    await OnNoresDataHandle(dataPacket);
                }
                else
                if (await OnDataHandle(dataPacket) is { } response && await dataPacket.WaitReadToEndAsync(CancellationToken.None))//确保每个数据包都读取完成
                {
                    await Connection.SendAsync(dataPacket.MessageId, response.Data, 0, response ? Switch.OK : Switch.No);
                }
            }
            catch (Exception ex)
            {
                Logger?.Error($"{nameof(RemotePublishController)} OnDataHandle Err:{ex.Message + ex.StackTrace}");
                await Connection.SendAsync(dataPacket.MessageId, Array.Empty<byte>(), 0, Switch.Exception);
            }
        }

        protected abstract Task<Response> OnDataHandle(IPacketReader reader);

        protected virtual Task OnNoresDataHandle(IPacketReader reader)
        {
            return Task.CompletedTask;
        }

        public sealed override async Task OnStart()
        {
            Connection.ClientContext.PacketReadOnlyHead = false;

            await OnBegin();

            await base.OnStart();
        }


        public sealed override async Task OnStop()
        {
            await OnEnd();

            await base.OnStop();
        }


        protected virtual Task OnBegin()
        {
            return Task.CompletedTask;
        }

        protected virtual Task OnEnd()
        {
            return Task.CompletedTask;
        }

        protected Task<int> Publish(int messageId, byte[] data, QoS qoS)
        {
            return Connection.SendAsync(messageId, data, 0, qoS: qoS);
        }

        protected Task<int> Publish(byte[] data, QoS qoS)
        {
            return Connection.SendAsync(data, 0, qoS: qoS);
        }
    }
}
