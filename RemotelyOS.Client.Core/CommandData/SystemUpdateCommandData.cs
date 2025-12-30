using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.Core
{
    [MemoryPackable]
    public partial struct SystemUpdateCommandData 
    {
        public string FileName { get; set; }

        public bool Reset { get; set; }
    }
}
