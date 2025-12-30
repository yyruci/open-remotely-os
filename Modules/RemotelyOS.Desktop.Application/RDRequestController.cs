using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Models;
using RemotelyOS.Desktop.Service;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Timers;
using Timer = System.Timers.Timer;
using System.Collections.Concurrent;
using static System.Net.Mime.MediaTypeNames;
using Image = System.Drawing.Image;
using RemotelyOS.Basic;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using RemotelyOS.Basic.Utils;
using System.Reflection;

namespace RemotelyOS.Desktop.Application
{
    public class RDRequestController : RDBasicController
    {
        public override string Name => "Request远程桌面";

        public override IRDCommandController RDCommandController { get; } = new RDCommandController();

        private object _lock = new object();
        private bool _isInit;

        private Bitmap? _image;
        private Graphics? _imageGraphics;
        private CancellationTokenSource _cancellationToken = new CancellationTokenSource();
        protected override Task OnBegin()
        {
            OnAppReady();
            return base.OnBegin();
        }

        private void OnLoopTask()
        {
            Task.Factory.StartNew(async () =>
            {
                while (!_cancellationToken.IsCancellationRequested)
                {
                    if (await GetVideoPacket() is { } response)
                    {
                        try
                        {
                            lock (_lock)
                            {
                                if (_isInit)
                                {
                                    var stopwatch = new Stopwatch();
                                    stopwatch.Start();

                                    var imageBlocks = SerializerUtils.Deserialize<List<ImageBlock>>(CompressTool.Decompress(response.Data));
                                    foreach (var block in imageBlocks)
                                    {
                                        using (MemoryStream ms = new MemoryStream(block.Data))
                                        {
                                            var rect = new Rectangle(block.X, block.Y, block.Width, block.Height);
                                            var blockImage = Image.FromStream(ms);
                                            _imageGraphics?.DrawImage(blockImage, rect);
                                            blockImage.Dispose();

                                        }
                                    }
                                    OnVideo(_image);

                                    stopwatch.Stop();
                                    //Console.WriteLine($"decode data:{playload.Length} end {stopwatch.Elapsed.TotalMilliseconds}");
                                }
                            }
                        }
                        catch (Exception ex)
                        {
                            Logger?.Error($"{this.GetType().Name} VideoPacket err :{ex.Message + ex.StackTrace ?? string.Empty}");
                        }
                    }
                }
            }, TaskCreationOptions.LongRunning);
        }

        public Task<Response?> GetVideoPacket()
        {
            return this.RequestAsync(VideoCommand.VideoPacket, timeout: 20_000);
        }

        protected override Task OnEnd()
        {
            OnAppClosed();
            return base.OnEnd();
        }

        protected override Task OnDataHandle(IPacketReader reader)
        {
            return Task.CompletedTask;
        }

        protected override async void OnSessionChanged(object? sender, EventArgs e)
        {
            _isInit = false;

            await Start();
            await Task.Delay(1000);
            await GetKeyFrame();
        }
        public override Task SetQuality(int level)
        {
            long bit = 0;
            switch (level)
            {
                case 0:
                    bit = 30;
                    break;
                case 1:
                    bit = 60;
                    break;
                case 2:
                    bit = 100;
                    break;
            }
            return this.RDCommandController.SetQuality(bit);
        }

        private bool InitCanvas()
        {
            if (CurrentScreen is { Height: > 0, Width: > 0 })
            {
                var size = new Size((int)(CurrentScreen.Width * CurrentScreen.DpiX), (int)(CurrentScreen.Height * CurrentScreen.DpiY));
                _image?.Dispose();
                _imageGraphics?.Dispose();

                _image = new Bitmap(size.Width, size.Height);
                _imageGraphics = Graphics.FromImage(_image);
                return true;
            }
            else
            {
                return false;
            }
        }

        private bool taskRuning = false;
        public override async Task<bool> Start()
        {
            if (await GetVideoBasicInformation() is { } basicInfo)
            {
                if (basicInfo.IsOK)
                {
                    if (basicInfo.ScreenMonitors.Any())
                    {
                        CurrentScreen = basicInfo.Current;
                        lock (_lock)
                        {
                            if (InitCanvas())
                            {
                                _isInit = true;
                            }
                        }

                        if (!taskRuning)//整个过程只启动一次
                        {
                            taskRuning = true;
                            OnLoopTask();
                        }

                        return _isInit;
                    }

                }
            }

            return false;
        }

        public override Task<bool> Stop()
        {
            {

                Logger?.Debug($"Close");
                Connection?.StopAsync();
                //lock (_lock)
                {
                    _isInit = false;
                    _cancellationToken.Cancel();
                    //Task.Delay(1000).Wait();//确保不会再接收处理数据
                    //_image?.Dispose();
                    _imageGraphics?.Dispose();
                    _image = null;
                    _imageGraphics = null;
                }

            }
            return Task.FromResult(true);
        }


    }
}
