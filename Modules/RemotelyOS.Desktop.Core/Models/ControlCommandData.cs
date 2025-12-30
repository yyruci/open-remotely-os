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
    public partial struct ControlCommandData
    {
        public int Size { get; set; }
    }
}
