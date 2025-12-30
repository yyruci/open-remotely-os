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
    public partial struct MessageBoxCommandData 
    {

        public MessageIcon MessageIcon { get; set; }


        public string Title { get; set; }


        public string Body { get; set; }
    }

    public enum MessageIcon
    {
        /// <summary>
        /// 错误信息
        /// </summary>
        Error,

        /// <summary>
        /// 问号
        /// </summary>
        Question,

        /// <summary>
        /// 信息
        /// </summary>
        InforMation,

        /// <summary>
        /// 叹号
        /// </summary>
        Exclaim
    }
}
