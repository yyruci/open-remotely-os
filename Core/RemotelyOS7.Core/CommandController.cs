using RemotelyOS7.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    /// <summary>
    /// 服务端指令控制基类(支持数据转发)
    /// </summary>
    public abstract class CommandController : PacketTransitController
    {
        public override bool IsOriginal => false;

        public sealed override ControlleRole Role => ControlleRole.Command;
        /// <summary>
        /// 异步处理数据
        /// </summary>
        public virtual bool DataHandleAsync => false;

        public override Task<bool> CanTransit(IPacketReader packet, SessionContext session)
        {
            return Task.FromResult(true);
        }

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
                    Logger?.Error($"{nameof(CommandController)} OnDataHandle Err:{ex.Message + ex.StackTrace}");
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





}
