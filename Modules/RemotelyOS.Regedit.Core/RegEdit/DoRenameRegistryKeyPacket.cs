using MemoryPack;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct DoRenameRegistryKeyPacket 
    {
        public string ParentPath { get; set; }

        public string OldKeyName { get; set; }

        public string NewKeyName { get; set; }
    }
}
