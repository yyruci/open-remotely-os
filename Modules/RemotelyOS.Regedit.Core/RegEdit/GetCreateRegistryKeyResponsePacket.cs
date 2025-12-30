using MemoryPack;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct GetCreateRegistryKeyResponsePacket 
    {
        public string ParentPath { get; set; }

        public RegSeekerMatchPacket Match { get; set; }

        public bool IsError { get; set; }

        public string ErrorMsg { get; set; }
    }
}
