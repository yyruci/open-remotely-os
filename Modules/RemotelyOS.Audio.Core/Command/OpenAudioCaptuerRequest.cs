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
    public partial struct OpenAudioCaptuerRequest 
    {
        public string Device { get; set; }

        public short SamplesPerSecond {  get; set; }

        public short BitsPerSample { get; set; }

        public short Channels { get; set; }
    }

    [MemoryPackable]
    public partial struct CloseAudioDeviceRequest 
    {
        public int Type { get; set; }
    }

    [MemoryPackable]
    public partial struct DeviceOperationResponse 
    {
        public bool IsOK { get; set; }

        public byte[] Data { get; set; }
    }
}
