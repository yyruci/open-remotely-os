using MemoryPack;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct GetRegistryKeysResponsePacket 
    {
        public RegSeekerMatchPacket[] Matches { get; set; }

        public string RootKey { get; set; }

        public bool IsError { get; set; }

        public string ErrorMsg { get; set; }
    }
}
