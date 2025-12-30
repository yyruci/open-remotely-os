using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Basic.Enums
{
    /// <summary>
    /// 终端类型
    /// </summary>
    public enum Agent
    {
        /// <summary>
        /// 客户端
        /// </summary>
        Client,

        /// <summary>
        /// 被控
        /// </summary>
        Slave
    }

    /// <summary>
    /// 通道类型
    /// </summary>
    public enum Origin
    {
        /// <summary>
        /// 指令连接
        /// </summary>
        Command,

        /// <summary>
        /// 数据连接
        /// </summary>
        Data
    }
}
