using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public class NetworkConnectException : Exception
    {
        public NetworkConnectException(string msg) : base(msg)
        {

        }
    }
}
