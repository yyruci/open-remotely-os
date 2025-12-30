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
    public partial struct BasicInfoResponse 
    {
        public bool IsOK { get; set; }
    }
    [MemoryPackable]
    public partial struct TcpConnectionItemResult 
    {
        public TcpConnectionItem[] TcpConnections { get; set; }

        public bool IsOK { get; set; }
    }

    [MemoryPackable]
    public partial struct TcpConnectionItem
    {
        public string ProcessName { get; set; }
        public string LocalAddress { get; set; }
        public string LocalPort { get; set; }
        public string RemoteAddress { get; set; }
        public string RemotePort { get; set; }
        public TcpConnectionState State { get; set; }
        public string Inode { get; set; }
    }

    public enum TcpConnectionState : byte
    {
        Closed = 1,
        Listening = 2,
        SYN_Sent = 3,
        Syn_Recieved = 4,
        Established = 5,
        Finish_Wait_1 = 6,
        Finish_Wait_2 = 7,
        Closed_Wait = 8,
        Closing = 9,
        Last_ACK = 10,
        Time_Wait = 11,
        Delete_TCB = 12
    }

    [MemoryPackable]
    public partial struct KillTcpConnection 
    {
        public KillTcpConnectionItem[] Kills { get; set; }
    }

    [MemoryPackable]
    public partial struct KillTcpConnectionItem
    {
        public string LocalAddress { get; set; }

        public string LocalPort { get; set; }

        public string RemoteAddress { get; set; }

        public string RemotePort { get; set; }
    }
}
