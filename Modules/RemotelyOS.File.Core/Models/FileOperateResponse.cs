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
    public partial struct FileOperateResponse 
    {


        public bool IsOK { get; set; }


        public string Message { get; set; }

        public byte[] Data { get; set; }
    }
}
