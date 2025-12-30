using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.ProcessManager.Core
{
    [MemoryPackable]
    public partial struct GetProcessResponse 
    {
        public bool IsOK { get; set; }
        public List<ProcessInformation> List { get; set; }
    }
}
