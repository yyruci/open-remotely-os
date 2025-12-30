using MemoryPack;
using RemotelyOS.Basic;

namespace RemotelyOS.ReverseProxy.Core
{
    [MemoryPackable]
    public partial struct ReverseProxyData 
    {

        public int ConnectionId { get; set; }


        public byte[] Data { get; set; }
    }
}
