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
    public partial struct WriteFileRequest 
    {

        public string FileName { get; set; }


        public long Offset { get; set; }

        public byte[] Data { get; set; }
    }

    [MemoryPackable]
    public partial struct SetLenghtRequest 
    {

        public string FileName { get; set; }


        public long Lenght { get; set; }
    }
}
