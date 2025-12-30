using RemotelyOS.Desktop.Core.Screen;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Service.Captuers
{
    public class GDIScreenCapturer : ICapturer
    {
        private int _width;
        private int _height;

        public ScreenUnitl.Screen CurrentScreen { get; set; }

        public GDIScreenCapturer(int width, int height)
        {
            _width = width;
            _height = height;
        }

        public Bitmap GetBitmap()
        {
            return GetScreenCapture();
        }

        private Bitmap GetScreenCapture()
        {
            // 检查CurrentScreen是否为空
            if (CurrentScreen == null)
            {
                throw new InvalidOperationException("CurrentScreen未设置，无法进行屏幕捕获");
            }

            IntPtr hDesk = IntPtr.Zero;
            IntPtr hSrce = IntPtr.Zero;
            IntPtr hDest = IntPtr.Zero;
            IntPtr hBmp = IntPtr.Zero;
            IntPtr hOldBmp = IntPtr.Zero;

            try
            {
                Size sz = new Size(_width, _height);
                hDesk = GetDesktopWindow();
                hSrce = GetWindowDC(hDesk);
                hDest = CreateCompatibleDC(hSrce);
                hBmp = CreateCompatibleBitmap(hSrce, sz.Width, sz.Height);
                hOldBmp = SelectObject(hDest, hBmp);

                // 计算DPI缩放后的坐标和尺寸
                int destWidth = (int)(sz.Width * CurrentScreen.XDpi);
                int destHeight = (int)(sz.Height * CurrentScreen.YDpi);
                int srcX = (int)(CurrentScreen.X * CurrentScreen.XDpi);
                int srcY = (int)(CurrentScreen.Y * CurrentScreen.YDpi);

                // 执行屏幕捕获
                bool success = BitBlt(hDest, 0, 0, destWidth, destHeight, hSrce, srcX, srcY, CopyPixelOperation.SourceCopy | CopyPixelOperation.CaptureBlt);
                
                if (!success)
                {
                    throw new Exception($"BitBlt失败，错误代码: {Marshal.GetLastWin32Error()}");
                }

                var bitmap = Bitmap.FromHbitmap(hBmp);
                return bitmap;
            }
            catch (Exception ex)
            {
                throw new Exception($"GDI屏幕捕获失败: {ex.Message}", ex);
            }
            finally
            {
                // 清理资源
                if (hOldBmp != IntPtr.Zero)
                    SelectObject(hDest, hOldBmp);
                if (hBmp != IntPtr.Zero)
                    DeleteObject(hBmp);
                if (hDest != IntPtr.Zero)
                    DeleteDC(hDest);
                if (hSrce != IntPtr.Zero)
                    ReleaseDC(hDesk, hSrce);
            }
        }

        public void Start()
        {
            // GDI捕获器不需要特殊的启动逻辑
        }

        public void Stop()
        {
            // GDI捕获器不需要特殊的停止逻辑
        }

        // P/Invoke declarations
        [DllImport("gdi32.dll")]
        static extern bool BitBlt(IntPtr hdcDest, int xDest, int yDest, int wDest, int hDest, IntPtr hdcSource, int xSrc, int ySrc, CopyPixelOperation rop);
        
        [DllImport("gdi32.dll")]
        static extern IntPtr DeleteDC(IntPtr hDc);
        
        [DllImport("gdi32.dll")]
        static extern IntPtr DeleteObject(IntPtr hDc);
        
        [DllImport("gdi32.dll")]
        static extern IntPtr CreateCompatibleBitmap(IntPtr hdc, int nWidth, int nHeight);
        
        [DllImport("gdi32.dll")]
        static extern IntPtr CreateCompatibleDC(IntPtr hdc);
        
        [DllImport("gdi32.dll")]
        static extern IntPtr SelectObject(IntPtr hdc, IntPtr bmp);
        
        [DllImport("user32.dll")]
        public static extern IntPtr GetDesktopWindow();
        
        [DllImport("user32.dll")]
        public static extern IntPtr GetWindowDC(IntPtr ptr);
        
        [DllImport("User32.dll")]
        private static extern int ReleaseDC(IntPtr hWnd, IntPtr hDC);
    }
}
