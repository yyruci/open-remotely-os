using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static RemotelyOS.Desktop.Core.Screen.ScreenUnitl;

namespace RemotelyOS.Desktop.Service.Captuers
{
    public interface ICapturer
    {
        public Screen CurrentScreen { get; set; }

        public void Start();

        public Bitmap GetBitmap();

        public void Stop();
    }
}
