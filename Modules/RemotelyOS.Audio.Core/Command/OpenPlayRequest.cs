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
    public partial struct OpenAudioPlayRequest 
    {
        public string Device { get; set; }

        public short SamplesPerSecond { get; set; }

        public short BitsPerSample { get; set; }

        public short Channels { get; set; }
    }
}
