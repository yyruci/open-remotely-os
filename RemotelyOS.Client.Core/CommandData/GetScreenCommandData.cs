using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.Core;

[MemoryPackable]
public partial struct GetScreenCommandData 
{

    public int Width { get; set; }

    public int Height { get; set; }
}
