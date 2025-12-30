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
    public partial struct MouseEvent 
    {

        public MouseEventType MouseEventType { get; set; }


        public int X { get; set; }


        public int Y { get; set; }
    }

    public enum MouseEventType
    {
        Move,
        LeftDown,
        RightDown,
        LeftUp,
        RightUp,
        Wheel
    }
}
