using MemoryPack;
using RemotelyOS.Regedit.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace RemotelyOS.Regedit.Core
{
    [MemoryPackable]
    public partial struct RegSeekerMatchPacket 
    {
        public string Key { get; set; }

        public RegValueData[] Data { get; set; }

        public bool HasSubKeys { get; set; }

        public override string ToString()
        {
            return $"({Key}:{Data})";
        }
    }
}
