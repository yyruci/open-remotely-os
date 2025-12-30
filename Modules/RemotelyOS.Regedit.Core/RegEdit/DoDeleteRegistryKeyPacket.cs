using MemoryPack;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct DoDeleteRegistryKeyPacket 
    {
        public string ParentPath { get; set; }

        public string KeyName { get; set; }
    }
}
