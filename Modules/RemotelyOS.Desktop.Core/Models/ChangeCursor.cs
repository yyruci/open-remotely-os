
using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core.Models
{

    [MemoryPackable]
    public partial struct ChangeCursor 
    {
   
        public byte[] ImageBytes { get; set; }


        public int HotSpotX { get; set; }

        public int HotSpotY { get; set; }

        public string CssOverride { get; set; }
    }
}
