using MemoryPack;
using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core.Models
{
    [MemoryPackable]
    public partial struct VideoBasicInformation
    {
        public ScreenMonitor Current { get; set; }

        public List<ScreenMonitor> ScreenMonitors { get; set; }

        public bool IsOK { get; set; }
    }

    [MemoryPackable]
    public partial struct ScreenMonitor
    {
        public int X { get; set; }
        public int Y { get; set; }

        public double DpiX { get; set; }

        public double DpiY { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }

        public string? DeviceName { get; set; }
        public bool IsPrimary { get; set; }

        public override string ToString()
        {
            return IsPrimary ? $"{DeviceName}(主屏幕)" : DeviceName;
        }
    }

    [MemoryPackable]
    public partial struct SelectScreen
    {
        public int X { get; set; }
        public int Y { get; set; }
        public int Height { get; set; }
        public int Width { get; set; }
    }
}