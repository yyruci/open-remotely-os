using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.FileManagement.Core.Models
{
    [MemoryPackable]
    public partial struct CopyRequest 
    {
        public string[] Dest { get; set; }

        public string Target { get; set; }

        public bool IsMove { get; set; }
    }
}
