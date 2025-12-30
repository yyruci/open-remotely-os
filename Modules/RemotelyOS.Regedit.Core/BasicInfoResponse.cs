using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Clipboard.Core
{
    [MemoryPackable]
    public partial struct BasicInfoResponse 
    {
        public bool IsOK { get; set; }
    }
}
