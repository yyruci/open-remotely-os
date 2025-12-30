using MemoryPack;
using RemotelyOS.Regedit.Core;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct GetCreateRegistryValueResponsePacket 
    {
        public string KeyPath { get; set; }

        public RegValueData Value { get; set; }

        public bool IsError { get; set; }

        public string ErrorMsg { get; set; }
    }
}
