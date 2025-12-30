using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.ReverseProxy.Core
{
    public enum ProxyCommand
    {
        IsOK,
        ReverseProxyConnect = 0x0000_0001,
        ReverseProxyConnectResponse,

        ReverseProxyData ,
        ReverseProxyDisconnect
    }
}
