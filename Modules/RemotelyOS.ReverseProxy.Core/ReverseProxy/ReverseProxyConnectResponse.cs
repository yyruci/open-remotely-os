using MemoryPack;
using RemotelyOS.Basic;

namespace RemotelyOS.ReverseProxy.Core
{
    [MemoryPackable]
    public partial struct ReverseProxyConnectResponse 
    {

        public int ConnectionId { get; set; }


        public bool IsConnected { get; set; }


        public byte[] LocalAddress { get; set; }


        public int LocalPort { get; set; }


        public string HostName { get; set; }
    }
}
