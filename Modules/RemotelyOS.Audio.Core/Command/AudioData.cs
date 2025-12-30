using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Audio.Core.Command
{
    [MemoryPackable]
    public partial struct AudioData 
    {
        public byte[] Data { get; set; }
    }
}
