using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public class NetworkConnectInternalException : Exception
    {
        public NetworkConnectInternalException(string msg) : base(msg)
        {

        }
    }
}
