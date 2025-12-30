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
    public partial struct SetLengthCommandData 
    {
        public string Path { get; set; }

        public long Length { get; set; }
    }

    [MemoryPackable]
    public partial struct WriteFileCommandData 
    {
        public string Path { get; set; }

        public long Offset { get; set; }

        public byte[] Data { get; set; }
    }

    [MemoryPackable]
    public partial struct ReadFileCommandData 
    {
        public string Path { get; set; }

        public long Offset { get; set; }

        public long Length { get; set; }
    }

    [MemoryPackable]
    public partial struct ReadFileResultCommandData 
    {
        public bool IsOK { get; set; }

        public string Message { get; set; }

        public byte[] Data { get; set; }
    }

    [MemoryPackable]
    public partial struct FileInfoResultCommandData 
    {
        /// <summary>
        /// 文件名，不完全名称
        /// </summary>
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
