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
    public partial struct ProcessInformation 
    {
        public int ProcessId { get; set; }


        public string ProcessName { get; set; }


        public string WindowName { get; set; }


        public int WindowHandler { get; set; }

  
        public long WorkingSet64 { get; set; }


        public int Threads { get; set; }

  
        public int SessionId { get; set; }

        public string User { get; set; }

        public string LocalPath { get; set; }
    }
}
