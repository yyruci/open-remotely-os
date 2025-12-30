using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;
using static RemotelyOS7.Core.HeaderUtils;

namespace RemotelyOS7.Core
{
    public class AESPacketCreator : DefaultCreator
    {
        private readonly string key;
        private readonly int encrypSize;


        public const int PartSize = 100; //AES加密块大小

        /// <summary>
        /// AES加密包构造器
        /// </summary>
        /// <param name="key">密钥</param>
        /// <param name="encrypSize">加密部分长度(加密数据会增长，同时需要更多cpu资源，只加密部分)</param>
        public AESPacketCreator(string key, int encrypSize)
        {
            this.key = AdjustStringLength(key, 32, 'X');
            this.encrypSize = encrypSize;
        }


        string AdjustStringLength(string input, int targetLength, char paddingChar)
        {
            if (input.Length < targetLength)
            {
                // 如果字符串长度不足，用指定字符填充到目标长度
                return input.PadRight(targetLength, paddingChar);
            }
            else if (input.Length > targetLength)
            {
                // 如果字符串长度超过，截断到目标长度
                return input.Substring(0, targetLength);
            }
            return input; // 如果字符串长度正好等于目标长度，直接返回原字符串
        }

        public override IPacketBuilder NewPacketBuilder(int messageId, Switch switchs, QoS qoS, long target, byte[] body)
        {
            return new AESPacketBuilder(messageId, switchs, qoS, target, body, key, encrypSize);
        }

        protected override IPacketReader NewPacketReader(byte[] head, IConnection connection)
        {
            return new AESPacketReader(head, connection, key, encrypSize);
        }
    }

    public class AESPacketBuilder : PacketBuilder
    {
        private readonly string key;
        private readonly int size;
        private readonly AESHeader header;
        private readonly byte[] block;
        public AESPacketBuilder(int messageId, Switch switchs, QoS qoS, long target, byte[] body, string key, int size) : base(messageId, switchs, qoS, target, body)
        {
            var srcLen = body.Length;
            var partLen = 0;
            var temp = new List<byte>();
            if (body.Length >= size)
            {
                var block = EncryptionUtils.EncryptionAES_ECB(Buffer, 0, size, key);
                temp.AddRange(block);
                partLen = block.Length;

                block = new byte[this.Buffer.Length - size];
                Array.Copy(Buffer, size, block, 0, block.Length);
                temp.AddRange(block);
            }
            else
            {
                var block = EncryptionUtils.EncryptionAES_ECB(Buffer, 0, Buffer.Length, key);
                temp.AddRange(block);
                partLen = block.Length;
            }
            block = temp.ToArray();

            this.header = new AESHeader(switchs, qoS, target, srcLen, partLen);
            this.key = AdjustStringLength(key, 32, 'X');
            this.size = size;
        }

        string AdjustStringLength(string input, int targetLength, char paddingChar)
        {
            if (input.Length < targetLength)
            {
                // 如果字符串长度不足，用指定字符填充到目标长度
                return input.PadRight(targetLength, paddingChar);
            }
            else if (input.Length > targetLength)
            {
                // 如果字符串长度超过，截断到目标长度
                return input.Substring(0, targetLength);
            }
            return input; // 如果字符串长度正好等于目标长度，直接返回原字符串
        }

        public override byte[] ToBuffer()
        {
            var buffer = new List<byte>();
            buffer.AddRange(BitConverter.GetBytes(MessageId)); //id 

            Header = this.header.ToHeaderData();

            buffer.AddRange(BitConverter.GetBytes((ushort)Header.Length)); //动态头 
            buffer.AddRange(Header);

            buffer.AddRange(BitConverter.GetBytes(block.Length));
            buffer.AddRange(block);

            var sum = CommonUtils.CheckDigit(buffer.ToArray(), 0, buffer.Count);
            buffer.InsertRange(0, BitConverter.GetBytes(sum));
            return buffer.ToArray();
        }
    }

    public class AESPacketReader : PacketReader
    {
        private readonly string key;
        private readonly int size;
        private byte[] buffer;
        private int offset;
        private AESHeader header;
        public override byte[] Buffer => buffer;

        public override int Offset
        {
            get => offset;
            protected set => offset = value;
        }

        public AESPacketReader(byte[] head, IConnection connection, string key, int size) : base(head, connection)
        {
            this.key = key;
            this.size = size;
            this.header = Header.ToHeader<AESHeader>();
            var srcLen = header.SourceSize;//加密前数据长度
            var partLen = header.PartSize;//加密后数据长度
            DataSizeInVaild(srcLen);
            DataSizeInVaild(partLen);


            buffer = new byte[srcLen];
        }

        private void DataSizeInVaild(int len)
        {
            if (len > 1024 * 1024 * 10)// > 10 limit
            {
                Console.WriteLine($"******************* AESPacketReader srcLen size{len} LIMIT m:{MessageId}");
                throw new NetworkPacketLimitException($"PacketReader ERROR ******************* size{len}");
            }
        }

        private volatile int _ok;

        public async override Task<int> ReadAsync(int offset, int length, CancellationToken token)
        {
            return await base.ReadAsync(offset, length, token);
        }

        public async override Task<bool> WaitReadToEndAsync(CancellationToken token)
        {
            if (Interlocked.CompareExchange(ref _ok, 1, 0) == 0)
                await ReceiveAESBlock(token);

            RaiseOnReading(Offset);

            return await base.WaitReadToEndAsync(token);
        }


        private async Task ReceiveAESBlock(CancellationToken token)
        {
            var partLen = this.header.PartSize;//加密后数据长度
            var block = new byte[partLen];

            var s = 0;
            while (s < partLen)
            {
                var len = await Connection.ReadAsync(block, s, partLen - s);
                if (len <= 0)
                {
                    throw new NetworkConnectException($"ReadAsync err :OFFSET:{Offset} Length:{Length}");
                }
                s += len;
            }
            block = EncryptionUtils.DecryptionAES_ECB(block, 0, block.Length, key);
            if (block.Length > 0)
            {
                Array.Copy(block, 0, this.buffer, 0, block.Length);
                offset += block.Length;
            }

        }
    }



    public class AESHeader : NormHeader
    {
        public AESHeader()
        {

        }
        public AESHeader(Switch switchs, QoS qoS, long target, int sourceSize, int partSize) : base(switchs, qoS, target)
        {
            SourceSize = sourceSize;
            PartSize = partSize;
        }

        public int SourceSize { get; private set; }

        public int PartSize { get; private set; }

        public override bool FromBuffer(byte[] header)
        {
            base.FromBuffer(header);

            SourceSize = BitConverter.ToInt32(header, Index);
            Index += sizeof(int);
            PartSize = BitConverter.ToInt32(header, Index);
            Index += sizeof(int);

            return true;
        }
        public override List<byte> ToBytes()
        {
            var list = base.ToBytes();
            list.AddRange(BitConverter.GetBytes(SourceSize));
            list.AddRange(BitConverter.GetBytes(PartSize));
            return list;
        }
    }
}
