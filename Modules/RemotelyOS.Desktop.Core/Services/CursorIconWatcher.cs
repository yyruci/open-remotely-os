using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using System.Windows.Forms;
using RemotelyOS.Shared.Win32;
using static RemotelyOS.Shared.Win32.User32;
using Timer = System.Timers.Timer;

namespace RemotelyOS
{
    /// <summary>
    /// A class that can be used to watch for cursor icon changes.
    /// </summary>
    public class CursorIconWatcher
    {
        //private readonly SemaphoreSlim _cursorLock = new(1, 1);
        private readonly Timer _changeTimer;
        private const int IBeamHandle = 65541;
        private User32.CursorInfo _cursorInfo;
        private int _previousCursorHandle;
        private CancellationTokenSource _workSource = new CancellationTokenSource();
        public CursorIconWatcher()
        {
            //_changeTimer = new Timer(25);
            //_changeTimer.Elapsed += ChangeTimer_Elapsed;
            //_changeTimer.Start();
        }

        // TODO: Emit through IMessenger.
        public event EventHandler<CursorInfo>? OnChange;


        public void Start()
        {
            Task.Factory.StartNew(DoWork, TaskCreationOptions.LongRunning);
        }
        public void Stop()
        {
            _workSource.Cancel();
        }
        public CursorInfo GetCurrentCursor()
        {
            try
            {
                var ci = new User32.CursorInfo();
                ci.cbSize = Marshal.SizeOf(ci);
                User32.GetCursorInfo(out ci);
                if (ci.flags == User32.CURSOR_SHOWING)
                {
                    if (ci.hCursor.ToInt32() == IBeamHandle)
                    {
                        return new CursorInfo(Array.Empty<byte>(), Point.Empty, "text");
                    }

                    var hotspot = Point.Empty;

                    if (User32.GetIconInfo(ci.hCursor, out var iconInfo))
                    {
                        hotspot = new Point(iconInfo.xHotspot, iconInfo.yHotspot);
                    }

                    using var icon = Icon.FromHandle(ci.hCursor);
                    using var ms = new MemoryStream();
                    icon.ToBitmap().Save(ms, ImageFormat.Png);
                    return new CursorInfo(ms.ToArray(), hotspot);
                }
                else
                {
                    return new CursorInfo(Array.Empty<byte>(), Point.Empty, "default");
                }
            }
            catch
            {
                return new CursorInfo(Array.Empty<byte>(), Point.Empty, "default");
            }
        }

        private async void DoWork()
        {
            while (!_workSource.IsCancellationRequested)
            {
                try
                {
                    _cursorInfo = new User32.CursorInfo();
                    _cursorInfo.cbSize = Marshal.SizeOf(_cursorInfo);
                    User32.GetCursorInfo(out _cursorInfo);
                    if (_cursorInfo.flags == User32.CURSOR_SHOWING)
                    {
                        var currentCursor = _cursorInfo.hCursor.ToInt32();
                        if (currentCursor != _previousCursorHandle)
                        {
                            if (currentCursor == IBeamHandle)
                            {
                                OnChange?.Invoke(this, new CursorInfo(Array.Empty<byte>(), Point.Empty, "text"));
                            }
                            else
                            {
                                using var icon = Icon.FromHandle(_cursorInfo.hCursor);
                                using var ms = new MemoryStream();
                                var hotspot = Point.Empty;

                                if (User32.GetIconInfo(_cursorInfo.hCursor, out var iconInfo))
                                {
                                    hotspot = new Point(iconInfo.xHotspot, iconInfo.yHotspot);
                                }
                                icon.ToBitmap().Save(ms, ImageFormat.Png);
                                OnChange?.Invoke(this, new CursorInfo(ms.ToArray(), hotspot));
                            }
                            _previousCursorHandle = currentCursor;
                        }
                    }
                    else if (_previousCursorHandle != 0)
                    {
                        _previousCursorHandle = 0;
                        OnChange?.Invoke(this, new CursorInfo(Array.Empty<byte>(), Point.Empty, "default"));
                    }
                }
                catch
                {
                    OnChange?.Invoke(this, new CursorInfo(Array.Empty<byte>(), Point.Empty, "default"));
                }
                finally
                {

                }
                await Task.Delay(25);
            }
        }
    }

    public class CursorInfo
    {
        public CursorInfo()
        {

        }
        public CursorInfo(byte[] imageBytes, Point hotspot, string cssOverride = null)
        {
            ImageBytes = imageBytes;
            HotSpot = hotspot;
            CssOverride = cssOverride;
        }

        public byte[] ImageBytes { get; set; }

        public Point HotSpot { get; set; }

        public string CssOverride { get; set; }
    }
}
