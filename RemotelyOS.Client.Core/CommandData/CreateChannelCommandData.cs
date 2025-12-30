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
    public partial struct CreateChannelCommandData 
    {
        public bool IsOK {  get; set; }
        public long Target { get; set; }
        public string Message { get; set; }
    }
}
