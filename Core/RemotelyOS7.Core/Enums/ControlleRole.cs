using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core.Enums
{
    public enum ControlleRole
    {
        None = 0,
        /// <summary>
        /// 指令控制器
        /// </summary>
        Command = 1,

        /// <summary>
        /// 发布控制器
        /// </summary>
        Publish = 2,

        /// <summary>
        /// 订阅控制器
        /// </summary>
        Subscribe = 3,
    }
}
