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
    public partial struct FileInformationResponse 
    {

        public bool IsOK { get; set; }


        public string Message { get; set; }


        public List<FileInformation> Files { get; set; }
    }
}
