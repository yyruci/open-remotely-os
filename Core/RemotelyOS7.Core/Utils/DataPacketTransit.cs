using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static System.Collections.Specialized.BitVector32;

namespace RemotelyOS7.Core.Utils
{
    internal class DataPacketTransit
    {
        public static async Task<bool> Transit(IPacketReader dataPacket, IPacketReaderConnection target)
        {
            bool res = false;
            var networkConnection = target;
            await networkConnection.SendTryLock(async () =>
            {
                var source = networkConnection.Source;
                var headerBuffer = dataPacket.GetPacketHeadData();
                if (await source.WriteAsync(headerBuffer, 0, headerBuffer.Length) <= 0)
                    return;

                int offset = 0;
                while (offset < dataPacket.Length)
                {
                    var size = await dataPacket.ReadAsync(offset, dataPacket.Length - offset,
                        CancellationToken.None);
                    if (size <= 0)
                        size = dataPacket.Length - offset; //连接已经断开，报文未发送完成发0替代

                    var slen = await source.WriteAsync(dataPacket.Buffer, offset, size);
                    if (slen <= 0)
                    {
                        res = false;
                        //连接断开
                        break;
                    }

                    offset += slen;
                }

                res = true;
            });

            return res;
        }
    }
}
