using MemoryPack;
using Microsoft.Win32;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct DoCreateRegistryValuePacket 
    {
        public string KeyPath { get; set; }

        public RegistryValueKind Kind { get; set; }
    }
}
