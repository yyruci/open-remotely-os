using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.Core
{
    [MemoryPackable]
    public partial struct SessionCommandData 
    {
        public SessionCommand Command { get; set; }
    }

    public enum SessionCommand
    {
        Shutdown,
        Reboot,
        LogOut,
        Unstall,
        Restart
    }
}
