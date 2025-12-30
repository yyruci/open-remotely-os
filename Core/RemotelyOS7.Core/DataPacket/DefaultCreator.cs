using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{

    public class DefaultCreator : PacketCreator
    {
        public override IPacketBuilder NewPacketBuilder(int messageId, Switch switchs, QoS qoS, long target, byte[] body)
        {
            return new PacketBuilder(messageId, switchs, qoS, target, body);
        }
        protected override IPacketReader NewPacketReader(byte[] head, IConnection connection)
        {
            return new PacketReader(head, connection);
        }

        protected override async Task<byte[]> AcquireHead(IConnection connection)
        {
            //接收动态头
            var head = new List<byte>();

            var temp = await ReadAsync(connection, 2 + 4 + 2);//sum + messageId + headSize
            var headSize = BitConverter.ToUInt16(temp, 6);
            if (headSize > 1024)
                throw new NetworkPacketLimitException($"{headSize} headSize Limit!");

            head.AddRange(temp);
            head.AddRange(await ReadAsync(connection, headSize + 4));//headBody+bodySize
            return head.ToArray();
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private async Task<byte[]> ReadAsync(IConnection connection, int size)
        {
            var offset = 0;
            var head = new byte[size];

            //sum + time + messageId + part + Qos + size
            //var head = new byte[2 + 4 + 1 + 4]; // sum + messageId + Qos + size
            while (offset < head.Length)
            {
                var len = await connection.ReadAsync(head, offset, head.Length - offset);
                if (len <= 0)
                    throw new NetworkConnectException("channel is disconnect");
                offset += len;
            }

            return head;
        }
    }

    public class PacketBuilder : DataPacket, IPacketBuilder
    {
        private readonly NormHeader header;
        public PacketBuilder(int messageId, Switch switchs, QoS qoS, long target, byte[] body) :
            base(messageId, Array.Empty<byte>(), body)
        {
            header = new NormHeader(switchs, qoS, target);
        }


        public virtual byte[] ToBuffer()
        {
            var buffer = new List<byte>();
            buffer.AddRange(BitConverter.GetBytes(MessageId)); //id 

            Header = header.ToHeaderData();
            buffer.AddRange(BitConverter.GetBytes((ushort)Header.Length)); //动态头 
            buffer.AddRange(Header);

            buffer.AddRange(BitConverter.GetBytes(Buffer.Length)); //len
            buffer.AddRange(Buffer);

            var sum = CommonUtils.CheckDigit(buffer.ToArray(), 0, buffer.Count);
            buffer.InsertRange(0, BitConverter.GetBytes(sum));
            return buffer.ToArray();
        }
    }


    public class PacketReader : DataPacket, IPacketReader
    {
        private readonly byte[] _head;
        private readonly IConnection _connection;
        private ushort _sum = 0;

        public PacketReader(byte[] head, IConnection connection)
        {
            var index = 0;
            _sum = BitConverter.ToUInt16(head, index);
            index += sizeof(ushort);

            MessageId = BitConverter.ToInt32(head, index);
            index += sizeof(int);

            var headSize = BitConverter.ToUInt16(head, index);
            index += sizeof(ushort);

            if (headSize > 1024)
                throw new NetworkPacketLimitException($"PacketReader Header limit ERROR ******************* size{headSize}");

            Header = new byte[headSize];
            Array.Copy(head, index, Header, 0, headSize);

            index += headSize;


            var size = BitConverter.ToInt32(head, index);
            index += sizeof(int);

            if (size > 1024 * 1024 * 10)// > 10 limit
            {
                Console.WriteLine($"******************* size{size} LIMIT _sum:{_sum} m:{MessageId}");
                throw new NetworkPacketLimitException($"PacketReader ERROR ******************* size{size}");
            }

            if (size > 0)
            {
                Buffer = new byte[size];
            }
            else
                Buffer = Array.Empty<byte>();

            _head = head;
            _connection = connection;
        }
        public byte[] GetPacketHeadData()
        {
            return _head;
        }

        public IConnection Connection => _connection;

        private System.Threading.SemaphoreSlim _slimlock = new(1, 1);

        public event EventHandler<int> OnReading;

        public bool IsCompleted => Offset >= Length;

        public virtual Task<int> ReadAsync(int offset, int length, CancellationToken token)
        {
            if (offset + length > Length)
                throw new IndexOutOfRangeException($"{length}");

            return Task.Run(async () =>
            {
                while (Offset < offset + length)
                {
                    await Task.Delay(50, token);
                }
                return length;
            });
        }
        public virtual async Task<bool> WaitReadToEndAsync(CancellationToken token)
        {
            try
            {
                await _slimlock.WaitAsync(token);

                while (Offset < Length)
                {
                    var len = await _connection.ReadAsync(Buffer, Offset, Length - Offset);
                    if (len <= 0)
                    {
                        throw new NetworkConnectException($"ReadAsync len=0 err :OFFSET:{Offset} Length:{Length}");
                    }

                    Offset += len;

                    RaiseOnReading(len);

                    token.ThrowIfCancellationRequested();
                }

                return true;
            }
            catch
            {
                return false;
            }
            finally
            {

                _slimlock.Release();
            }


        }

        protected void RaiseOnReading(int len)
        {
            OnReading?.Invoke(this, len);
        }
    }

    public class NormHeader : HeaderBase
    {
        public NormHeader()
        {

        }
        public NormHeader(Switch switchs, QoS qoS, long target)
        {
            Switchs = switchs;
            QoS = qoS;
            Target = target;
        }
        public Switch Switchs { get; private set; }

        public QoS QoS { get; private set; }

        public long Target { get; private set; }

        public override bool FromBuffer(byte[] header)
        {
            Switchs = (Switch)header[Index];
            Index++;

            QoS = (QoS)header[Index];
            Index++;

            Target = BitConverter.ToInt64(header, Index);
            Index += sizeof(long);

            return true;
        }

        public override List<byte> ToBytes()
        {
            var bytes = new List<byte>
            {
                (byte)Switchs,
                (byte)QoS
            };
            bytes.AddRange(BitConverter.GetBytes(Target));
            return bytes;
        }
    }
}
