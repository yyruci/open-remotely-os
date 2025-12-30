using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public class DataPacket : IDataPacket
    {
        private int _messageId;

        private volatile int _offset;
        private byte[] _buffer;
        private byte[] _head;
        public int MessageId
        {
            get => _messageId;
            protected set => _messageId = value;
        }


        public virtual byte[] Buffer
        {
            get => _buffer;
            protected set => _buffer = value;
        }

        public virtual byte[] Header
        {
            get => _head;
            protected set => _head = value;
        }

        public virtual int Offset
        {
            get => _offset;
            protected set => _offset = value;
        }

        public virtual int Length => Buffer.Length;

        public DataPacket(int messageId, byte[] header, byte[] payload)
        {
            _messageId = messageId;
            _head = header;
            _buffer = payload;
        }

        public DataPacket()
        {

        }
    }


    
}
