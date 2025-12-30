using dotnetCampus.Threading;
using RemotelyOS7.Core.Enums;
using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Diagnostics.CodeAnalysis;
using System.Drawing;
using System.Linq;
using System.Net.Sockets;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public abstract class QosController : PacketTransitController
    {
        public int MaxQueue { get; set; } = 100;

        public int QueueCount => queue.Count;

        public override bool IsOriginal => true;

        private readonly CancellationTokenSource tokenSource = new();
        private readonly AsyncAutoResetEvent autoEvent = new AsyncAutoResetEvent(false);
        private readonly QOSPriorityQueue<IDataPacket> queue = new();

        public virtual Task EnqueueAsync(IDataPacket packet)
        {
            var header = packet.Header.ToHeader<NormHeader>();
            queue.Enqueue(packet, header.QoS);
            autoEvent.Set();
            return Task.CompletedTask;
        }
        public override Task OnStart()
        {
            Task.Factory.StartNew(async () =>
            {
                while (!tokenSource.IsCancellationRequested)
                {
                    await autoEvent.WaitOneAsync();
                    while (queue.TryDequeue(out var pack, out var qoS))
                    {
                        if (queue.Count + 1 > MaxQueue && qoS == QoS.QoS0)
                            continue;

                        var networkConnection = ((IPacketReaderConnection)Connection);
                        var source = networkConnection.Source;
                        await networkConnection.SendTryLock(async () =>
                        {
                            if (pack is IPacketReader reader)
                            {
                                var head = reader.GetPacketHeadData();
                                if (await source.WriteAsync(head, 0, head.Length) <= 0)
                                    return;

                                int offset = 0;
                                while (offset < reader.Length)
                                {
                                    var size = await reader.ReadAsync(offset, reader.Length - offset,
                                        tokenSource.Token);
                                    if (size <= 0)
                                        size = reader.Length - offset; //连接已经断开，报文未发送完成发0替代

                                    var slen = await source.WriteAsync(reader.Buffer, offset, size);
                                    if (slen <= 0)
                                    {
                                        //连接断开
                                        break;
                                    }

                                    offset += slen;
                                }
                            }
                            else if (pack is IPacketBuilder builder)
                            {
                                var sentBuffer = builder.ToBuffer();
                                await source.WriteAsync(sentBuffer, 0, sentBuffer.Length);
                            }
                        });
                    }
                }
            });
            return base.OnStart();
        }

        public override Task OnStop()
        {
            tokenSource.Cancel();
            return base.OnStop();
        }

        class MaxPriortiyComparer : IComparer<QoS>
        {
            public int Compare(QoS x, QoS y)
            {
                return y.CompareTo(x);
            }
        }

        class QOSPriorityQueue<TElement> : IDisposable
        {
            public QOSPriorityQueue()
            {

            }
            private readonly ConcurrentQueue<TElement> _qos0 = new();
            private readonly ConcurrentQueue<TElement> _qos1 = new();
            private readonly ConcurrentStack<TElement> _qos2 = new();

            public int Count => _qos0.Count + _qos1.Count + _qos2.Count;

            public void Enqueue(TElement element, QoS priority)
            {
                switch (priority)
                {
                    case QoS.QoS0:
                        _qos0.Enqueue(element);
                        break;
                    case QoS.QoS1:
                        _qos1.Enqueue(element);
                        break;
                    case QoS.QoS2:
                        _qos2.Push(element);
                        break;
                    default:
                        throw new ArgumentOutOfRangeException(nameof(priority));
                }
            }

            public bool TryDequeue([MaybeNullWhen(false)] out TElement element, out QoS qoS)
            {
                element = default;
                qoS = default;

                //todo 插队优先发送队列
                if (_qos2.TryPop(out element))
                {
                    qoS = QoS.QoS2;
                    return true;
                }
                //todo 排队发送队列
                if (_qos1.TryDequeue(out element))
                {
                    qoS = QoS.QoS1;
                    return true;
                }

                //todo 最新策略发送队列
                if (_qos0.TryDequeue(out element))
                {
                    qoS = QoS.QoS0;
                    return true;
                }

                return false;
            }

            public void Clear()
            {
                _qos0.Clear();
                _qos1.Clear();
                _qos2.Clear();
            }

            public void Dispose()
            {
                Clear();
            }
        }
    }



    public class PublishController : QosController
    {
        private readonly CancellationTokenSource _doWorkTokenSource = new();
        private readonly List<IPacketReaderConnection> _subscribers = new();

        public override ControlleRole Role => ControlleRole.Publish;
        public IReadOnlyList<IPacketReaderConnection> Subscribers => _subscribers;

        public event EventHandler<IDataPacket> OnDataPacketPulish;

        public bool Subscribe(IPacketReaderConnection connection)
        {
            lock (_subscribers)
            {
                _subscribers.Add(connection);
            }

            return true;
        }

        public bool UnSubscribe(IPacketReaderConnection connection)
        {
            lock (_subscribers)
            {
                return _subscribers.Remove(connection);
            }
        }

        public bool UnSubscribe(long connectionId)
        {
            lock (_subscribers)
            {
                if (_subscribers.FirstOrDefault(c => c.ConnectionId == connectionId) is { } connection)
                    return _subscribers.Remove(connection);
            }

            return false;
        }

        public override Task<bool> CanTransit(IPacketReader packet, SessionContext session)
        {
            return Task.FromResult(session.NetworkConnection.ConnectionId == Connection.ConnectionId);
        }

        public override async Task OnPacketHandle(IPacketReader packet)
        {
            var allSession = ((IController)this).AllSessions;
            while (true)
            {
                int min = 0;
                lock (_subscribers)
                {
                    if (_subscribers.Count > 0)
                    {
                        min = _subscribers.Min(c =>
                        {
                            if (allSession.TryGetValue(c.ConnectionId, out var session) && session.Controller is QosController { } qosController)
                            {
                                return qosController.QueueCount;
                            }
                            return 0;
                        });
                    }
                }

                if (min >= MaxQueue)
                {
                    Logger.Info($"发布通道拥塞控制{min}-{MaxQueue}!");
                    await Task.Delay(500, _doWorkTokenSource.Token);
                    continue;
                }
                break;
            }

            lock (_subscribers)
            {
                foreach (IPacketReaderConnection connection in _subscribers)
                {
                    if (allSession.TryGetValue(connection.ConnectionId, out var session) && session.Controller is QosController { } qosController)
                    {
                        _ = qosController.EnqueueAsync(packet);
                    }
                }
            }

            if (await packet.WaitReadToEndAsync(_doWorkTokenSource.Token))
            {
                OnDataPacketPulish?.Invoke(this, packet);
            }
            //var id = BitConverter.ToInt64(packet.Buffer, 0);

            //Debug.WriteLine($"Server ID:{id}");
        }

        public override Task OnStart()
        {
            Connection.ClientContext.PacketReadOnlyHead = true;
            return base.OnStart();
        }

        public override Task OnStop()
        {
            Logger.Info($"发布通道StopAsync");

            lock (_subscribers)
            {
                _subscribers.Clear();
            }

            _doWorkTokenSource.Cancel();

            return base.OnStop();
        }
    }
}
