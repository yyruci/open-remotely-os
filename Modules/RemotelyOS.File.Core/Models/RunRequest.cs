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
    public partial struct RunRequest 
    {
        public bool NormalStart { get; set; }

        public string Url { get; set; }
    }
}
