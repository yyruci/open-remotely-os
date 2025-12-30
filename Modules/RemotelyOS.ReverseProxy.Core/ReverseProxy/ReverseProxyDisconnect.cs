using MemoryPack;
using RemotelyOS.Basic;

namespace RemotelyOS.ReverseProxy.Core
{
    [MemoryPackable]
    public partial struct ReverseProxyDisconnect 
    {
        public int ConnectionId { get; set; }
    }
}
