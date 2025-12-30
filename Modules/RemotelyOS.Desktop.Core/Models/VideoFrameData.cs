using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core.Models
{
    [MemoryPackable]
    public partial struct VideoFrameData 
    {

        public byte[] Data { get; set; }


        public int Height { get; set; }


        public int Width { get; set; }


        public bool IsIFrame { get; set; }
    }
    [MemoryPackable]
    public partial struct ImageBlock 
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
        public byte[] Data { get; set; }
    }
}
