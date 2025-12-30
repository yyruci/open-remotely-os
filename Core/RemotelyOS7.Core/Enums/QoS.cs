using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    /// <summary>
    /// 消息传送质量
    /// </summary>
    public enum QoS : byte
    {
        /// <summary> 当网络发生阻塞时，执行消息丢弃策略 </summary>
        QoS0,

        /// <summary> 执行排队策略 </summary>
        QoS1,

        /// <summary> 执行消息优先排队策略 </summary>
        QoS2
    }

    [Flags]
    public enum Switch : byte
    {
        None = 0b_0000_0000,

        OK = 0b_0000_0001,


        No = 0b_0000_0010,


        /// <summary>
        /// 无返回值
        /// </summary>
        Nores = 0b_0010_0100,

        /// <summary>
        /// 发生异常
        /// </summary>
        Exception = 0b_0100_0100,

        /// <summary>
        /// 服务器拒绝
        /// </summary>
        ServRejected = 0b_1000_0000
    }
}
