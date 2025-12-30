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
    public partial struct ResourceListCommandData 
    {
        public List<long> ResourceChannelCollection { get; set; }
    }
}
