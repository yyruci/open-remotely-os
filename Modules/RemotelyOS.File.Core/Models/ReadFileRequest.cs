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
    public partial struct ReadFileRequest 
    {

        public string FileName { get; set; }


        public long Offset { get; set; }

        public long Size { get; set; }
    }
}
