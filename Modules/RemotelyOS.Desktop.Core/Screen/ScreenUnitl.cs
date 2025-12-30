using MemoryPack;
using RemotelyOS.Desktop.Core.Models;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core.Screen
{
    public class ScreenUnitl
    {
        [StructLayout(LayoutKind.Sequential)]
        public struct Rect
        {
            public int left;
            public int top;
            public int right;
            public int bottom;
        }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        public struct MONITORINFOEX
        {
            public int cbSize;
            public Rect rcMonitor;
            public Rect rcWork;
            public uint dwFlags;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 32)]
            public string szDevice;
        }

        [DllImport("user32.dll")]
        private static extern bool EnumDisplayMonitors(nint hdc, nint lprcClip, MonitorEnumProc lpfnEnum, nint dwData);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool GetMonitorInfo(nint hMonitor, ref MONITORINFOEX lpmi);

        [DllImport("shcore.dll")]
        private static extern int GetDpiForMonitor(nint hMonitor, int dpiType, out uint dpiX, out uint dpiY);

        // 定义DpiType枚举
        private enum DpiType
        {
            Effective = 0,
            Angular = 1,
            Raw = 2
        }

        private delegate bool MonitorEnumProc(nint hDesktop, nint hdc, ref Rect pRect, int dwData);

        public static List<Screen> GetAllScreenInfo()
        {
            var list = new List<Screen>();
            MonitorEnumProc callback = (nint hDesktop, nint hdc, ref Rect prect, int d) =>
            {
                MONITORINFOEX monitorInfo = new MONITORINFOEX
                {
                    cbSize = Marshal.SizeOf(typeof(MONITORINFOEX))
                };
                if (GetMonitorInfo(hDesktop, ref monitorInfo))
                {
                    //uint dpiX, dpiY;
                    //int result = GetDpiForMonitor(hDesktop, (int)DpiType.Angular, out dpiX, out dpiY);
                    //if (result == 0)
                    {
                        list.Add(new Screen
                        {
                            //X = (int)(prect.left * ScreenDpiHelper.ScaleX(hDesktop)),
                            //Y = (int)(prect.top * ScreenDpiHelper.ScaleY(hDesktop)),
                            X = prect.left,
                            Y = prect.top,
                            XDpi = ScreenDpiHelper.ScaleX(hDesktop),
                            YDpi = ScreenDpiHelper.ScaleY(hDesktop),
                            //XDpi = dpiX,
                            //YDpi = dpiY,
                            Height = prect.bottom - prect.top,
                            Width = prect.right - prect.left,
                            DeviceName = monitorInfo.szDevice,
                            IsPrimary = monitorInfo.dwFlags == 1
                        });


                        //Console.WriteLine($"Monitor: {hMonitor.ToInt64()}, Effective DPI: {}x{dpiY}");
                    }


                    //Console.WriteLine($"Device Name: {monitorInfo.szDevice}");
                    //Console.WriteLine($"Bounds: Left={prect.left}, Top={prect.top}, Right={prect.right}, Bottom={prect.bottom}");
                    //Console.WriteLine($"Primary Screen: {monitorInfo.dwFlags == 1}"); // dwFlags = 1 表示主屏幕
                }
                // Console.WriteLine($"Monitor Bounds: Left={prect.left}, Top={prect.top}, Right={prect.right}, Bottom={prect.bottom}");

                return true;
            };

            EnumDisplayMonitors(nint.Zero, nint.Zero, callback, nint.Zero);
            return list;
        }
        public class Screen
        {
            public int X { get; set; }
            public int Y { get; set; }

            public double XDpi { get; set; }
            public double YDpi { get; set; }

            public int Height { get; set; }

            public int Width { get; set; }
            public string? DeviceName { get; set; }
            public bool IsPrimary { get; set; }
        }
    }
}
