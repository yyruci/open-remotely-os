using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace RemotelyOS.Slave.Launcher
{

    public static class TrayIcon
    {
        private const int WM_TRAYMESSAGE = 0x8000 + 1;
        private const int ID_TRAY_ICON = 1001;
        private const int ID_MENU_EXIT = 0x1001;
        private const int ID_MENU_ABOUT = 0x1002;

        private static NOTIFYICONDATA _nid;
        private static IntPtr _hwnd;
        private static IntPtr _hMenu;

        #region ---- Win32 P/Invoke ----
        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr CreateWindowEx(
            int exStyle, string className, string windowName, int style,
            int x, int y, int width, int height,
            IntPtr parent, IntPtr menu, IntPtr hInst, IntPtr param);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool DestroyWindow(IntPtr hwnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern ushort RegisterClass(ref WNDCLASS lpWndClass);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern IntPtr DefWindowProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);

        [DllImport("user32.dll")]
        private static extern IntPtr LoadIcon(IntPtr hInst, IntPtr iconId);

        [DllImport("shell32.dll", CharSet = CharSet.Auto)]
        private static extern bool Shell_NotifyIcon(int dwMessage, ref NOTIFYICONDATA pnid);

        [DllImport("user32.dll")]
        private static extern IntPtr CreatePopupMenu();

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern bool AppendMenu(IntPtr hMenu, int uFlags, uint uIDNewItem, string lpNewItem);

        [DllImport("user32.dll")]
        private static extern IntPtr TrackPopupMenuEx(IntPtr hMenu, uint fuFlags, int x, int y, IntPtr hwnd, IntPtr lptpm);

        [DllImport("user32.dll")]
        private static extern bool DestroyMenu(IntPtr hMenu);

        [DllImport("user32.dll")]
        private static extern bool SetForegroundWindow(IntPtr hWnd);

        [DllImport("user32.dll", CharSet = CharSet.Auto)]
        private static extern int MessageBoxW(IntPtr hWnd, string text, string caption, uint type);

        [DllImport("user32.dll")]
        private static extern bool PostQuitMessage(int exitCode);

        [DllImport("user32.dll")]
        private static extern bool GetCursorPos(out POINT lpPoint);

        private const int NIM_ADD = 0x00000000;
        private const int NIM_DELETE = 0x00000002;
        private const int NIF_MESSAGE = 0x00000001;
        private const int NIF_ICON = 0x00000002;
        private const int NIF_TIP = 0x00000004;
        private const int NIF_SHOWTIP = 0x00000080;

        private const int WM_CREATE = 0x0001;
        private const int WM_DESTROY = 0x0002;
        private const int WM_COMMAND = 0x0111;
        private const int WM_TRAYMSG = 0x8000;

        private const int TPM_LEFTALIGN = 0x0000;
        private const int TPM_RIGHTBUTTON = 0x0002;
        private const int TPM_RETURNCMD = 0x0100;

        private const int MB_OKCANCEL = 0x00000001;
        private const int MB_ICONEXCLAMATION = 0x00000030;
        private const int MB_ICONINFORMATION = 0x00000040;
        private const int IDOK = 1;

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct WNDCLASS
        {
            public uint style;
            public IntPtr lpfnWndProc;
            public int cbClsExtra;
            public int cbWndExtra;
            public IntPtr hInstance;
            public IntPtr hIcon;
            public IntPtr hCursor;
            public IntPtr hbrBackground;
            public string lpszMenuName;
            public string lpszClassName;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public IntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public POINT pt;
        }

        [StructLayout(LayoutKind.Sequential)]
        private struct POINT { public int x, y; }

        [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
        private struct NOTIFYICONDATA
        {
            public uint cbSize;
            public IntPtr hWnd;
            public uint uID;
            public uint uFlags;
            public uint uCallbackMessage;
            public IntPtr hIcon;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 128)]
            public string szTip;
            public uint dwState;
            public uint dwStateMask;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 256)]
            public string szInfo;
            public uint uTimeoutOrVersion;
            [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 64)]
            public string szInfoTitle;
            public uint dwInfoFlags;
        }
        #endregion

        public static void Create()
        {
            WNDCLASS wc = default;
            wc.lpfnWndProc = Marshal.GetFunctionPointerForDelegate<WndProcDelegate>(WndProc);
            wc.hInstance = Marshal.GetHINSTANCE(typeof(Program).Module);
            wc.lpszClassName = "RemotelyOSTrayNativeClass";
            RegisterClass(ref wc);

            _hwnd = CreateWindowEx(0, wc.lpszClassName, "RemotelyOSTrayMsgWnd", 0,
                                   0, 0, 0, 0, IntPtr.Zero, IntPtr.Zero, wc.hInstance, IntPtr.Zero);

            _nid = default;
            _nid.cbSize = (uint)Marshal.SizeOf<NOTIFYICONDATA>();
            _nid.hWnd = _hwnd;
            _nid.uID = ID_TRAY_ICON;
            _nid.uFlags = NIF_MESSAGE | NIF_ICON | NIF_TIP | NIF_SHOWTIP;
            _nid.uCallbackMessage = WM_TRAYMSG;
            _nid.hIcon = LoadIcon(IntPtr.Zero, (IntPtr)0x7F00);   // IDI_APPLICATION
            _nid.szTip = "RemotelyOS被控服务正在运行中...";

            Shell_NotifyIcon(NIM_ADD, ref _nid);

            _hMenu = CreatePopupMenu();
            AppendMenu(_hMenu, 0, ID_MENU_ABOUT, "关于服务");
            AppendMenu(_hMenu, 0, ID_MENU_EXIT, "退出服务");
        }

        public static void Destroy()
        {
            Shell_NotifyIcon(NIM_DELETE, ref _nid);
            if (_hMenu != IntPtr.Zero) DestroyMenu(_hMenu);
            if (_hwnd != IntPtr.Zero) DestroyWindow(_hwnd);
        }

        private delegate IntPtr WndProcDelegate(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
        private static IntPtr WndProc(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam)
        {
            switch (msg)
            {
                case WM_TRAYMSG:
                    if (lParam.ToInt32() == 0x0205)   // WM_RBUTTONUP
                    {
                        SetForegroundWindow(hWnd);
                        GetCursorPos(out POINT pt);
                        IntPtr ret = TrackPopupMenuEx(_hMenu,
                                                           TPM_LEFTALIGN | TPM_RIGHTBUTTON | TPM_RETURNCMD,
                                                           pt.x, pt.y,
                                                           hWnd, IntPtr.Zero);
                        Console.WriteLine($"TrackPopupMenuEx returned 0x{ret:X}");
                        if (ret != IntPtr.Zero)
                            PostMessage(hWnd, WM_COMMAND, ret, IntPtr.Zero);
                    }
                    break;

                case WM_COMMAND:
                    switch ((uint)wParam.ToInt32() & 0xFFFF)
                    {
                        case ID_MENU_ABOUT:
                            MessageBoxW(hWnd,
                                        "RemotelyOS远程管理是一款开源的跨平台远程控制系统，支持远程桌面、文件管理、远程语音、远程摄像头、远程注册表、远程shell等功能，您当前运行的是被控服务程序。",
                                        "关于程序", MB_ICONINFORMATION);
                            Process.Start("explorer.exe", "https://gitee.com/dWwwang/open-remotely-os");
                            break;

                        case ID_MENU_EXIT:
                            int ret = MessageBoxW(hWnd,
                                                  "确认退出服务吗?",
                                                  "提示",
                                                  MB_OKCANCEL | MB_ICONEXCLAMATION);
                            if (ret == IDOK)
                            {
                                var p = Process.GetCurrentProcess();
                                foreach (var screenCaster in Process.GetProcessesByName(p.ProcessName))
                                {
                                    if (screenCaster.Id != p.Id)
                                    {
                                        break;
                                    }
                                }
                                Environment.Exit(0);
                            }
                            break;
                    }
                    break;
            }
            return DefWindowProc(hWnd, msg, wParam, lParam);
        }

        #region ---- 气泡提示专用常量 ----
        private const int NIF_INFO = 0x00000010;
        private const int NIIF_INFO = 0x00000001;
        private const int NIIF_WARNING = 0x00000002;
        private const int NIIF_ERROR = 0x00000003;
        private const int NIM_MODIFY = 0x00000001;
        #endregion

        /// <summary>
        /// 显示托盘气泡提示（等价于 NotifyIcon.ShowBalloonTip）
        /// </summary>
        /// <param name="timeout">毫秒，系统限制 10-30 s（Win10 以后最大 30 s）</param>
        /// <param name="title">标题</param>
        /// <param name="message">正文</param>
        /// <param name="iconType">0=Info 1=Warning 2=Error</param>
        public static void ShowTip(int timeout, string title, string message, int iconType = NIIF_INFO)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {

                // 拷贝到结构体（复用成员，避免再 new）
                _nid.szInfoTitle = title ?? string.Empty;
                _nid.szInfo = message ?? string.Empty;
                _nid.uTimeoutOrVersion = (uint)timeout;
                _nid.dwInfoFlags = (uint)iconType;

                // 把 NIF_INFO 加进去，其余标志位保持原样
                _nid.uFlags |= NIF_INFO;

                Shell_NotifyIcon(NIM_MODIFY, ref _nid);

                // 如果还想多次复用，可以把 NIF_INFO 清掉，这里按需保留
            }
        }

        public static void ShowTip(string message)
        {
            ShowTip(5000, "RemotelyOS", message);
        }
        [DllImport("user32.dll")]
        private static extern bool PostMessage(IntPtr hWnd, uint msg, IntPtr wParam, IntPtr lParam);
    }
}
