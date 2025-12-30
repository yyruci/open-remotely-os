using RemotelyOS.FileManagement.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client
{
    public class FileViewItem : ListViewItem
    {

        public FileInformation FileInformation { get; set; }

        public FileViewItem(FileInformation information, int imageIndex)
        {

            this.Text = information.As;
            this.SubItems.Add(LengthToFileSize((double)information.Size));
            if (information.FileType == FileType.File)
            {
                var firx = Path.GetExtension(information.FullName).ToUpper().Replace(".", "");
                this.SubItems.Add(firx + "文件");
            }
            else if (information.FileType == FileType.Folder)
                this.SubItems.Add("文件夹");
            else if (information.FileType == FileType.Disk)
            {
                this.SubItems.Add("本地磁盘");
            }

            this.SubItems.Add(information.LastModify.ToString());
            this.ImageIndex = imageIndex;

            FileInformation = information;
        }

        private string LengthToFileSize(double len)
        {
            string[] sizes = { "B", "KB", "MB", "GB" };
            int order = 0;
            while (len >= 1024 && order + 1 < sizes.Length)
            {
                order++;
                len = len / 1024;
            }

            string filesize = String.Format("{0:0.##} {1}", len, sizes[order]);
            return filesize;
        }


    }
}
