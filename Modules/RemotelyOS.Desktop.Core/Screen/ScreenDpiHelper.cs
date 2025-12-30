using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core.Screen
{
    public class ScreenDpiHelper
    {
        [DllImport("user32.dll")]
        static extern nint GetDC(nint ptr);
        [DllImport("gdi32.dll")]
        static extern int GetDeviceCaps(
        nint hdc, // handle to DC  
                        int nIndex // index of capability  
                        );
        [DllImport("User32.dll")]
        private static extern int ReleaseDC(nint hWnd, nint hDC);

        const int HORZRES = 8;
        const int VERTRES = 10;
        const int LOGPIXELSX = 88;
        const int LOGPIXELSY = 90;
        const int DESKTOPVERTRES = 117;
        const int DESKTOPHORZRES = 118;

        public static float ScaleX(nint h)
        {
            {
                nint hdc = GetDC(nint.Zero);
                //float ScaleX = GetDeviceCaps(h, LOGPIXELSX);
                float ScaleX = GetDeviceCaps(hdc, DESKTOPHORZRES) / (float)GetDeviceCaps(hdc, HORZRES);
                ReleaseDC(nint.Zero, hdc);
                return ScaleX;
            }
        }

        public static float ScaleY(nint h)
        {
            //get
            {
                nint hdc = GetDC(nint.Zero);
                //float ScaleY = GetDeviceCaps(h, LOGPIXELSY);
                float ScaleY = GetDeviceCaps(hdc, DESKTOPVERTRES) / (float)GetDeviceCaps(hdc, VERTRES);
                ReleaseDC(nint.Zero, hdc);
                return ScaleY;
            }
        }
    }
}
