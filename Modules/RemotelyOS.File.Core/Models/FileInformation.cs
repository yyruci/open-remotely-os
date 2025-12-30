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
    public partial struct FileInformation 
    {

        public string As { get; set; }


        public string FullName { get; set; }


        public long Size { get; set; }

        public FileType FileType { get; set; }


        public DateTime Create { get; set; }

        public DateTime LastModify { get; set; }


        public DateTime Access { get; set; }


        public byte[] Icon { get; set; }

        public override string ToString()
        {
            return As;
        }
    }
    public enum FileType
    {
        File,
        Folder,
        Disk
    }
}



