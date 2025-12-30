

using MemoryPack;
using RemotelyOS.Basic;

namespace RemotelyOS.ReverseProxy.Core
{
    [MemoryPackable]
    public partial struct ReverseProxyConnect 
    {

        public int ConnectionId { get; set; }


        public string Target { get; set; }


        public int Port { get; set; }
    }
}
