using MemoryPack;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct GetDeleteRegistryValueResponsePacket 
    {
        public string KeyPath { get; set; }

        public string ValueName { get; set; }

        public bool IsError { get; set; }

        public string ErrorMsg { get; set; }
    }
}
