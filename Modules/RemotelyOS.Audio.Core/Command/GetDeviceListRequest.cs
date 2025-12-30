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
    public partial struct GetDeviceListRequest 
    {
        public string Name { get; set; }
    }

    [MemoryPackable]
    public partial struct GetDeviceListResponse 
    {
        public bool IsOK { get; set; }

        public string Message { get; set; }

        public List<MicroDevice> MicroDevices { get; set; }

        public List<PlaySoundDevice> PlaySoundDevices { get; set; }
    }

    [MemoryPackable]
    public partial struct MicroDevice
    {
        public int Id { get; set; }
        public string ProductName { get; set; }

        public int Channels {  get; set; }
    }

    [MemoryPackable]
    public partial struct PlaySoundDevice
    {
        public int Id { get; set; }
        public string ProductName { get; set; }

        public int Channels { get; set; }
    }
}
