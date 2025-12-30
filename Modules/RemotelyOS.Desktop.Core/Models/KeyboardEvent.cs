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
    public partial struct KeyboardEvent 
    {
 
        public KeyboardType KeyboardType { get; set; }


        public int VirtualCode { get; set; }
    }
    public enum KeyboardType
    {
        Down,
        Up,
    }
}
