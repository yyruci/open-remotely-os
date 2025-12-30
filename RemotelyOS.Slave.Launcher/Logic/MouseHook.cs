using RemotelyOS.Slave.Launcher;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Slave.Launcher.Helpers
{
    public class MouseEventArgs : EventArgs
    {
        private readonly MouseButtons button;

        private readonly int clicks;

        private readonly int x;

        private readonly int y;

        private readonly int delta;

        public MouseButtons Button => button;

        public int Clicks => clicks;

        public int X => x;

        public int Y => y;

        public int Delta => delta;

        public Point Location => new Point(x, y);

        public MouseEventArgs(MouseButtons button, int clicks, int x, int y, int delta)
        {
            this.button = button;
            this.clicks = clicks;
            this.x = x;
            this.y = y;
            this.delta = delta;
        }
    }

    public enum MouseButtons
    {
        Left = 0x100000,
        None = 0,
        Right = 0x200000,
        Middle = 0x400000,
        XButton1 = 0x800000,
        XButton2 = 0x1000000
    }

    public delegate void MouseEventHandler(object sender, MouseEventArgs e);
    /// <summary>
    /// 鼠标全局钩子
    /// </summary>
    public class MouseHook
    {
        private const int WM_MOUSEMOVE = 0x200;
        private const int WM_LBUTTONDOWN = 0x201;
        private const int WM_RBUTTONDOWN = 0x204;
        private const int WM_MBUTTONDOWN = 0x207;
        private const int WM_LBUTTONUP = 0x202;
        private const int WM_RBUTTONUP = 0x205;
        private const int WM_MBUTTONUP = 0x208;
        private const int WM_LBUTTONDBLCLK = 0x203;
        private const int WM_RBUTTONDBLCLK = 0x206;
        private const int WM_MBUTTONDBLCLK = 0x209;

        /// <summary>
        /// 点
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class POINT
        {
            public int x;
            public int y;
        }

        /// <summary>
        /// 钩子结构体
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class MouseHookStruct
        {
            public POINT pt;
            public int hWnd;
            public int wHitTestCode;
            public int dwExtraInfo;
        }

        public const int WH_MOUSE_LL = 14; // mouse hook constant

        // 装置钩子的函数
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern int SetWindowsHookEx(int idHook, HookProc lpfn, nint hInstance, int threadId);

        // 卸下钩子的函数
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern bool UnhookWindowsHookEx(int idHook);

        // 下一个钩挂的函数
        [DllImport("user32.dll", CharSet = CharSet.Auto, CallingConvention = CallingConvention.StdCall)]
        public static extern int CallNextHookEx(int idHook, int nCode, int wParam, nint lParam);

        // 全局的鼠标事件
        public event MouseEventHandler OnMouseActivity;

        // 钩子回调函数
        public delegate int HookProc(int nCode, int wParam, nint lParam);

        public Action MessageLoopRun { get; set; }

        // 声明鼠标钩子事件类型
        private static HookProc _mouseHookProcedure;
        private static int _hMouseHook = 0; // 鼠标钩子句柄

        /// <summary>
        /// 构造函数
        /// </summary>
        public MouseHook()
        {

        }

        /// <summary>
        /// 析构函数
        /// </summary>
        ~MouseHook()
        {
            Stop();
        }

        /// <summary>
        /// 启动全局钩子
        /// </summary>
        public void Start()
        {
            // 安装鼠标钩子
            if (_hMouseHook == 0)
            {
                // 生成一个HookProc的实例.
                new Thread(() =>
                {
                    _mouseHookProcedure = new HookProc(MouseHookProc);
                    _hMouseHook = SetWindowsHookEx(WH_MOUSE_LL, _mouseHookProcedure, nint.Zero, 0);

                    //假设装置失败停止钩子
                    if (_hMouseHook == 0)
                    {
                        Stop();
                        throw new Exception("SetWindowsHookEx failed.");
                    }
                    MessageLoopRun?.Invoke();
                }).Start();

            }
        }

        /// <summary>
        /// 停止全局钩子
        /// </summary>
        public void Stop()
        {
            bool retMouse = true;

            if (_hMouseHook != 0)
            {
                retMouse = UnhookWindowsHookEx(_hMouseHook);
                _hMouseHook = 0;
            }

            // 假设卸下钩子失败
            //if (!(retMouse))
            //    throw new Exception("UnhookWindowsHookEx failed.");
        }

        /// <summary>
        /// 鼠标钩子回调函数
        /// </summary>
        private int MouseHookProc(int nCode, int wParam, nint lParam)
        {
            // 假设正常执行而且用户要监听鼠标的消息
            if (nCode >= 0 && OnMouseActivity != null)
            {
                MouseButtons button = MouseButtons.None;
                int clickCount = 0;

                //switch (wParam)
                //{
                //    case WM_LBUTTONDOWN:
                //        button = MouseButtons.Left;
                //        clickCount = 1;
                //        break;
                //    case WM_LBUTTONUP:
                //        button = MouseButtons.Left;
                //        clickCount = 1;
                //        break;
                //    case WM_LBUTTONDBLCLK:
                //        button = MouseButtons.Left;
                //        clickCount = 2;
                //        break;
                //    case WM_RBUTTONDOWN:
                //        button = MouseButtons.Right;
                //        clickCount = 1;
                //        break;
                //    case WM_RBUTTONUP:
                //        button = MouseButtons.Right;
                //        clickCount = 1;
                //        break;
                //    case WM_RBUTTONDBLCLK:
                //        button = MouseButtons.Right;
                //        clickCount = 2;
                //        break;
                //    default:
                //        return CallNextHookEx(_hMouseHook, nCode, wParam, lParam);
                //}

                // 从回调函数中得到鼠标的信息
                MouseHookStruct MyMouseHookStruct = (MouseHookStruct)Marshal.PtrToStructure(lParam, typeof(MouseHookStruct));
                MouseEventArgs e = new MouseEventArgs(button, clickCount, MyMouseHookStruct.pt.x, MyMouseHookStruct.pt.y, 0);

                OnMouseActivity(this, e);
            }
            var resu = CallNextHookEx(_hMouseHook, nCode, wParam, lParam);
            // 启动下一次钩子
            return resu;
        }
    }
}
