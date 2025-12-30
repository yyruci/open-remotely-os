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
    public partial struct FileMoveRequest 
    {

        public string Source { get; set; }


        public string Destination { get; set; }
    }
}
