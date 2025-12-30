using MemoryPack;

namespace RemotelyOS.ProcessManager.Core
{
    /// <summary>
    /// 窗口信息
    /// </summary>
    [MemoryPackable]
    public partial struct WindowInformation
    {
        /// <summary>窗口句柄</summary>
        public int WindowHandle { get; set; }

        /// <summary>窗口标题</summary>
        public string WindowTitle { get; set; }

        /// <summary>窗口类名</summary>
        public string ClassName { get; set; }

        /// <summary>所属进程ID</summary>
        public int ProcessId { get; set; }

        /// <summary>所属进程名称</summary>
        public string ProcessName { get; set; }

        /// <summary>所属进程路径</summary>
        public string ProcessPath { get; set; }

        /// <summary>是否可见</summary>
        public bool IsVisible { get; set; }

        /// <summary>窗口位置 X</summary>
        public int X { get; set; }

        /// <summary>窗口位置 Y</summary>
        public int Y { get; set; }

        /// <summary>窗口宽度</summary>
        public int Width { get; set; }

        /// <summary>窗口高度</summary>
        public int Height { get; set; }

        /// <summary>窗口状态（0=正常, 1=最小化, 2=最大化）</summary>
        public int WindowState { get; set; }
    }
}
