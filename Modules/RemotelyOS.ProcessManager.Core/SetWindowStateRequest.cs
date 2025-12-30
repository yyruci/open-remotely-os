using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.ProcessManager.Core
{
    [MemoryPackable]
    public partial struct SetWindowStateRequest 
    {        /// <summary>
             /// 窗体状态
             /// </summary>
        public int State { get; set; }

        /// <summary>
        /// 窗口句柄
        /// </summary>
        public int[] Handlers { get; set; }
    }
}
