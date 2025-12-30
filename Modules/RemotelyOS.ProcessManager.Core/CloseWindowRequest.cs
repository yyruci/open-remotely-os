using MemoryPack;

namespace RemotelyOS.ProcessManager.Core
{
    /// <summary>
    /// 关闭窗口请求
    /// </summary>
    [MemoryPackable]
    public partial struct CloseWindowRequest
    {
        /// <summary>窗口句柄数组</summary>
        public int[] WindowHandles { get; set; }
    }
}
