using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Basic
{
    public interface IRemotelyOSLife
    {
        public event EventHandler AppReady;

        public event EventHandler AppClosed;
    }
}
