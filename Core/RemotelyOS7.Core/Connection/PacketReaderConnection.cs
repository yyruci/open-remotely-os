using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.PortableExecutable;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public interface IPacketReaderConnection
    {
        public Header Header { get; }
        public NetworkClientContext ClientContext { get; }
        public long ConnectionId { get; }
        public bool IsConnected { get; }
        public IConnection Source { get; }
        public Task<IPacketReader?> WaitForDataPacket(int messageId, int timeout = -1);
        public Task SendTryLock(Func<Task> func);
        public Task<int> SendAsync(byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1);
        public Task<int> SendAsync(int messageId, byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1);
        public Task<IPacketReader?> RequestDataAsync(byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1);
        public Task<IPacketReader?> RequestDataAsync(int messageId, byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1);
        public Task<Response?> RequestAsync(int messageId, byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1);
        public Task<Response?> RequestAsync(byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1);

        public Task RunAsync();
        public Task StopAsync();
    }

    public class PacketReaderConnection : IPacketReaderConnection
    {
        public Header Header => options.Header;

        public NetworkClientContext ClientContext => options;

        public long ConnectionId { get; }

        public IConnection Source => connection;

        public bool IsConnected { get; private set; } = true;

        public PacketReaderConnection(IConnection connection, long id, IDataHandler dataHandler, NetworkClientContext options)
        {
            this.options = options;
            this.connection = connection;
            this.ConnectionId = id;
            this.dataHandler = dataHandler;
        }

        private readonly IConnection connection;
        private readonly IDataHandler dataHandler;
        private readonly NetworkClientContext options;
        private readonly CancellationTokenSource tokenSource = new CancellationTokenSource();
        private readonly TaskContextUtils taskContextUtils = new TaskContextUtils();
        private readonly System.Threading.SemaphoreSlim _slimlock = new(1, 1);

        async Task IPacketReaderConnection.SendTryLock(Func<Task> task)
        {

            try
            {
                await _slimlock.WaitAsync();
                await task();
            }
            catch (Exception)
            {

            }
            finally
            {
                _slimlock.Release();
            }


        }

        public Task<IPacketReader?> WaitForDataPacket(int messageId, int timeout = -1)
        {
            return taskContextUtils.WaitForSignal<IPacketReader>(messageId, timeout);
        }

        public async Task RunAsync()
        {
            IsConnected = true;
            while (!tokenSource.IsCancellationRequested)
            {
                if (!connection.IsConnected)
                {
                    options.Logger?.Error($"{nameof(PacketReaderConnection)} Disconnected {connection.IsConnected}");
                    break;
                }
                try
                {
                    var token = tokenSource.Token;
                    var packet = await options.PacketCreator.AcquireNextPacket(connection, options.PacketReadOnlyHead, token: token);
                    if (packet is { })
                    {
                        if (taskContextUtils.IsWaiting(packet.MessageId) && options.PacketReadOnlyHead)
                        {
                            await packet.WaitReadToEndAsync(token);
                        }
                        if (!taskContextUtils.SetForSignal(packet.MessageId, packet))
                        {
                            await this.dataHandler.OnPacketHandle(this, packet);
                        }
                    }
                }
                catch (NetworkConnectException ex)
                {
                    options.Logger?.Error($"{nameof(PacketReaderConnection)} NetworkConnectException error:{ex.Message + ex.StackTrace}");
                    break;
                }
                catch (Exception ex)
                {

                    options.Logger?.Error($"{nameof(PacketReaderConnection)} OnDataHandle while error:{ex.Message + ex.StackTrace}");
                }
            }
            IsConnected = false;

            await dataHandler.OnDisconnected(this);
        }
        public Task<int> SendAsync(byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1)
        {
            return SendAsync(CommonUtils.GenerateId(), data, target, switchs, qoS);
        }
        public async Task<int> SendAsync(int messageId, byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1)
        {
            var id = messageId;
            var packetBuilder = options.PacketCreator.NewPacketBuilder(id, switchs, qoS, target, data);
            if (packetBuilder is { })
            {
                int len = 0;
                await ((IPacketReaderConnection)this).SendTryLock(async () =>
                {
                    var buffer = packetBuilder.ToBuffer();
                    len = await connection.WriteAsync(buffer, 0, buffer.Length);
                });
                return len;
            }

            return 0;
        }

        public async Task<IPacketReader?> RequestDataAsync(int messageId, byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1)
        {
            var id = messageId;
            var task = taskContextUtils.WaitForSignal<IPacketReader>(id, timeout);
            await SendAsync(id, data, target, switchs: switchs, qoS: qoS);
            return await task;
        }

        public async Task<IPacketReader?> RequestDataAsync(byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1)
        {
            var id = CommonUtils.GenerateId();
            return await RequestDataAsync(id, data, target, switchs, qoS, timeout);
        }
        public async Task<Response?> RequestAsync(int messageId, byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1)
        {
            if (await RequestDataAsync(messageId, data, target, switchs, qoS, timeout) is { } res)
            {
                var header = res.Header.ToHeader<NormHeader>();
                Response? response = null;
                if (header.Switchs.HasFlag(Switch.OK))
                {
                    response = Response.Ok(res.Buffer);
                }
                else if (header.Switchs.HasFlag(Switch.No))
                {
                    response = Response.No(res.Buffer);
                }
                else
                {
                    options.Logger?.Error($"{nameof(PacketReaderConnection)} NetworkConnectException else ex:{header.Switchs.HasFlag(Switch.Exception)} reject:{header.Switchs.HasFlag(Switch.ServRejected)}");
                }
                return response;
            }
            return null;
        }

        public async Task<Response?> RequestAsync(byte[] data, long target, Switch switchs = Switch.None, QoS qoS = QoS.QoS1, int timeout = -1)
        {
            var id = CommonUtils.GenerateId();
            return await RequestAsync(id, data, target, switchs, qoS, timeout);
        }
        private const int WORK = 1;
        private const int STOP = 0;

        private int _workStatus = WORK;
        public async Task StopAsync()
        {
            if (Interlocked.CompareExchange(ref _workStatus, STOP, WORK) == WORK)
            {
                tokenSource.Cancel();
                await connection.Close();
            }

        }


    }
}
