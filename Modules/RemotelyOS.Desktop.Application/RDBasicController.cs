using RemotelyOS.Basic;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Models;
using RemotelyOS7.Core;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Text;

namespace RemotelyOS.Desktop.Application
{
    public abstract class RDBasicController : RemotelyOSSubscribeController, IRemotelyOSLife, IRDVideoController
    {
        public abstract IRDCommandController RDCommandController { get; }

        public ScreenMonitor CurrentScreen { get; set; }

        public event EventHandler<Bitmap> Video;
        public event EventHandler AppReady;
        public event EventHandler AppClosed;

        protected override Task OnBegin()
        {
            RDCommandController.OnSessionChanged += OnSessionChanged;
            return base.OnBegin();
        }
        protected override Task OnEnd()
        {
            RDCommandController.OnSessionChanged -= OnSessionChanged;
            RDCommandController.Disconnect();

            return base.OnEnd();
        }

        protected abstract void OnSessionChanged(object? sender, EventArgs e);

        public abstract Task SetQuality(int level);

        public abstract Task<bool> Start();

        public abstract Task<bool> Stop();

        public Task BeiginStream()
        {
            return this.SendCommandAsync(VideoCommand.BeginStream);
        }

        public Task<Response?> GetKeyFrame()
        {
            return this.RequestAsync(VideoCommand.KeyFrame, timeout: 20_000);
        }

        public Task<VideoBasicInformation?> GetVideoBasicInformation()
        {
            return this.RequestCommandDataAsync<VideoCommand, VideoBasicInformation>(VideoCommand.GetBasicInfo, timeout: 20_000);
        }

        protected ScreenMonitor CalcScreen(ScreenMonitor screen)
        {
            var current = screen;
            var size = new Size(current.Width, current.Height);
            var w = size.Width % 4;
            var h = size.Height % 4;

            if (w > 0)
            {
                w = size.Width - w;
            }
            else
                w = size.Width;
            if (h > 0)
            {
                h = size.Height - h;
            }
            else
                h = size.Height;

            return new ScreenMonitor
            {
                Height = h,
                Width = w,
                DpiX = current.DpiX,
                DpiY = current.DpiY,
                IsPrimary = current.IsPrimary,
                DeviceName = current.DeviceName,
                X = current.X,
                Y = current.Y
            };
        }

        protected void OnVideo(Bitmap bitmap)
        {
            Video?.Invoke(this, bitmap);
        }

        protected void OnAppReady()
        {
            AppReady?.Invoke(this, EventArgs.Empty);
        }

        protected void OnAppClosed()
        {
            AppClosed?.Invoke(this, EventArgs.Empty);
        }
    }
}
