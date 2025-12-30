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
    public partial struct SystemInformationResponse 
    {
        public List<SystemInfoItem> SystemInfoItems { get; set; }

        public bool IsOK { get; set; }
    }

    [MemoryPackable]
    public partial struct SystemInfoItem
    {
        public string ItemName { get; set; }
        public string Value { get; set; }
    }
}
