using MemoryPack;

namespace RemotelyOS.Client.Core
{
    [MemoryPackable]
    public partial struct SlaveConfig
    {
        public string Host { get; set; }

        public int Port { get; set; }

        public string User { get; set; }

        public string Password { get; set; }

        public string Describe { get; set; }

        public string Group { get; set; }

        public string[] Extends { get; set; }

        public string ServiceDisplay { get; set; }

        public string ServiceName { get; set; }

        public string ServiceDescribe { get; set; }

        public string FileRoot { get; set; }

        public bool OfflineRecord { get; set; }

        /// <summary>
        /// 快捷键发起连接
        /// </summary>
        public bool ShortcutRun { get; set; }

        //public int RemoteControlMode { get; set; }
    }
}
