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
    public partial struct ResourceUpdateCommandData 
    {
        public long Target { get; set; }

        public OnlineStatus Status { get; set; }
    }


    public enum OnlineStatus
    {
        Online = 1,
        Offline
    }
}
