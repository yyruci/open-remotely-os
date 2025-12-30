using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Bash.Core
{
    [MemoryPackable]
    public partial struct BashStreamInput
    {
        public byte[] Content { get; set; }
    }

    [MemoryPackable]
    public partial struct BashStreamOut
    {
        public byte[] Content { get; set; }
    }
}
