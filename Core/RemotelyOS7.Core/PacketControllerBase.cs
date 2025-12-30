using RemotelyOS7.Core.Enums;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public abstract class PacketControllerBase : IController
    {
        public IPacketReaderConnection Connection { get; set; }

        ISessionCollection IController.AllSessions { get; set; }

        public Store Store { get; set; }

        public ILogger Logger => Connection.ClientContext.Logger!;

        public event EventHandler OnStartEventHandler;

        public event EventHandler OnStopEventHandler;

        public abstract ControlleRole Role { get; }

        public abstract Task OnPacketHandle(IPacketReader dataPacket);

        public virtual Task OnStart()
        {
            OnStartEventHandler?.Invoke(this, EventArgs.Empty);
            return Task.CompletedTask;
        }
        public virtual Task OnStop()
        {
            OnStopEventHandler?.Invoke(this, EventArgs.Empty);
            return Task.CompletedTask;
        }
    }
    public abstract class PacketCommonController : PacketControllerBase, IDataHandler
    {
        async Task IDataHandler.OnPacketHandle(IPacketReaderConnection connection, IPacketReader dataReader)
        {
            await OnPacketHandle(dataReader);
        }

        async Task IDataHandler.OnDisconnected(IPacketReaderConnection connection)
        {
            await OnStop();
        }
    }

    public abstract class PacketTransitController : PacketControllerBase, IDataHandler
    {
        /// <summary>
        /// 是否转发原始数据
        /// </summary>
        public abstract bool IsOriginal { get; }
        /// <summary>
        /// 是否允许中转
        /// </summary>
        /// <param name="packet"></param>
        /// <param name="targetId"></param>
        /// <returns></returns>
        public abstract Task<bool> CanTransit(IPacketReader packet, SessionContext targetSession);

        async Task IDataHandler.OnPacketHandle(IPacketReaderConnection connection, IPacketReader dataReader)
        {
            var header = dataReader.Header.ToHeader<NormHeader>();
            if (header.Target != 0)
            {
                if (((IController)this).AllSessions.TryGetValue(header.Target, out var session))
                {
                    if (connection.ClientContext.PacketReadOnlyHead)
                    {
                        //如果是转发，则读取完整
                        if (!await dataReader.WaitReadToEndAsync(CancellationToken.None))
                        {
                            Logger?.Error($"{dataReader.MessageId} transit error");
                            return;
                        }
                    }

                    if (await CanTransit(dataReader, session))
                    {
                        //TODO 线程,为不影响其他请求
                        _ = Task.Run(async () =>
                        {
                            if (IsOriginal)
                            {
                                //TODO: 发送原始数据
                                var targetChannel = ((IPacketReaderConnection)session.NetworkConnection);
                                var task = targetChannel.WaitForDataPacket(dataReader.MessageId, 60_000);
                                if (!await DataPacketTransit.Transit(dataReader, targetChannel))
                                {
                                    return;
                                }
                                var response = await task;
                                if (response is not { })
                                {
                                    return;
                                }

                                var sourceChannel = ((IPacketReaderConnection)Connection);
                                if (!await DataPacketTransit.Transit(response, sourceChannel))
                                {
                                    return;
                                }
                            }
                            else
                            {
                                //转发数据
                                if (await session.NetworkConnection.RequestDataAsync(dataReader.MessageId, dataReader.Buffer, 0, header.Switchs, header.QoS, 60_000) is { } reader)
                                {
                                    var header = reader.Header.ToHeader<NormHeader>();
                                    //约束返回消息id一致
                                    await Connection.SendAsync(reader.MessageId, reader.Buffer, 0, header.Switchs, header.QoS);
                                }
                            }
                        });
                    }
                    else
                    {
                        //拒绝转发请求
                        _ = Connection.SendAsync(dataReader.MessageId, Array.Empty<byte>(), 0, Switch.ServRejected, QoS.QoS0);

                    }
                }
            }
            else
            {
                await OnPacketHandle(dataReader);

            }
        }
        async Task IDataHandler.OnDisconnected(IPacketReaderConnection connection)
        {
            await OnStop();
        }
    }
}
