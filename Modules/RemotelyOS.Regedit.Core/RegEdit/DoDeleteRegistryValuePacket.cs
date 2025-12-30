using MemoryPack;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct DoDeleteRegistryValuePacket 
    {
        public string KeyPath { get; set; }

        public string ValueName { get; set; }
    }
}
