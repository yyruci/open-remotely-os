using MemoryPack;

namespace RemotelyOS.ProcessManager.Core
{
    /// <summary>
    /// 获取窗口列表响应
    /// </summary>
    [MemoryPackable]
    public partial struct GetWindowsResponse
    {
        public bool IsOK {  get; set; }

        /// <summary>窗口列表</summary>
        public List<WindowInformation> Windows { get; set; }
    }
}
