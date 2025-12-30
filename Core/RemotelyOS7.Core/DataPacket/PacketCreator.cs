using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public abstract class PacketCreator
    {
        public abstract IPacketBuilder NewPacketBuilder(int messageId, Switch switchs, QoS qoS, long target, byte[] body);

        protected abstract IPacketReader NewPacketReader(byte[] head, IConnection connection);

        protected abstract Task<byte[]> AcquireHead(IConnection connection);

        public async Task<IPacketReader?> AcquireNextPacket(IConnection connection, bool readonlyHead = false, CancellationToken? token = null)
        {
            var head = await AcquireHead(connection);

            var packet = NewPacketReader(head, connection);
            if (!readonlyHead)
            {
                if (!await packet.WaitReadToEndAsync(token ?? CancellationToken.None))
                    return null;
            }

            return packet;
        }
    }


}
