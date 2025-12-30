using RemotelyOS.Desktop.Core.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core
{
    public interface IRDVideoController
    {
        public IRDCommandController RDCommandController { get; }

        public event EventHandler<Bitmap> Video;

        public ScreenMonitor CurrentScreen { get; }
        public Task<bool> Start();
        public Task<bool> Stop();
        public Task BeiginStream();
        public Task SetQuality(int level);
        public Task<VideoBasicInformation?> GetVideoBasicInformation();


    }

    public interface IRDVideoServiceController
    {
        public IRDCommandServiceController RDCommandServiceController { get; }
    }
}
