using RemotelyOS.Basic.Utils;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Models;
using RemotelyOS.Desktop.Core.Screen;
using RemotelyOS.Desktop.Service.Captuers;
using RemotelyOS.Shared.Win32;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace RemotelyOS.Desktop.Service.Block
{
    public class RDRequestServiceController : RDBasicServiceControllerBase
    {
        public override string Name => "差异扫描远程桌面服务";

        public override IRDCommandServiceController RDCommandServiceController { get; } = new RDCommandServiceController();


        public RDRequestServiceController(RDComponentPool componentPool)
            : base(componentPool)
        {

        }

        private ICapturer? _capturer = default;
        private object _lock = new object();

        protected override async Task OnBegin()
        {
            await Task.Delay(1000);

            if (InitEnvironment())
            {
                _ = RDCommandServiceController.SessionChanged();
            }

            await base.OnBegin();
        }

        protected override Task OnEnd()
        {
            Logger?.Debug($"DoExit");

            Dispose();

            return base.OnEnd();
        }

        private bool InitEnvironment()
        {
            if (!InitScreen())
            {
                Logger?.Error($"InitScreen err");
                return false;
            }
            if (!InitCapturer())
            {
                Logger?.Error($"InitCapturer err");
                return false;
            }

            return true;
        }

        protected async override void OnReset(object? sender, EventArgs e)
        {
            var success = false;
            lock (_lock)
            {
                if (!InitCapturer())
                {
                    Logger?.Error($"InitCapturer err");
                    return;
                }

                success = true;
            }

            if (success)
            {
                await RDCommandServiceController.SessionChanged();
            }
        }
        private volatile bool _key = false;
        protected override void OnKeyFrame()
        {
            _key = true;
        }
        protected override void OnSelectScreen(object? sender, SelectScreen e)
        {
            //TODO 该功能未实现
        }

        protected override void OnSetQuality(object? sender, long val)
        {
            _jpgCompression?.SetQuanlity(Math.Min(100, val));
        }

        #region 编码相关
        private bool InitScreen()
        {
            var allScreens = ScreenUnitl.GetAllScreenInfo();
            if (allScreens.Any())
            {
                CurrentScreen = allScreens.First(c => c.IsPrimary);
                return true;
            }

            return false;
        }

        private bool InitCapturer()
        {
            Win32Interop.SwitchToInputDesktop();

            var currentScreen = CalcScreen(CurrentScreen);
            var size = new Size((int)(currentScreen.Width * currentScreen.XDpi), (int)(currentScreen.Height * currentScreen.YDpi));

            try
            {
                _capturer?.Stop();
            }
            catch (Exception ex)
            {
                Logger?.Info($"capturer stop ex:{ex.Message + ex.StackTrace}");
            }

            try
            {
                _capturer = new GDIScreenCapturer(size.Width, size.Height);
                _capturer.CurrentScreen = CurrentScreen;
                _capturer.Start();

                Logger?.Info($"dxgi init ok");
                return true;
            }
            catch (Exception ex)
            {

                Logger?.Info($"gdi init ex:{ex.Message + ex.StackTrace}");
            }

            return false;
        }

        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        private Bitmap? CapturerGetBitmap()
        {
            lock (_lock)
            {
                try
                {
                    return _capturer?.GetBitmap();
                }
                catch (Exception)
                {

                    return null;
                }
                
            }
        }

        Bitmap? preveImage = null;
        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            if (CommandAnalyzer.CommandParse<VideoCommand>(reader.Buffer, out var command, out var playload))
            {
                if (command == VideoCommand.VideoPacket)
                {
                    Response response = Response.No();
                    if (CapturerGetBitmap() is { } bitmap)
                    {
                        if (_key)
                        {
                            preveImage?.Dispose();
                            preveImage = null;
                            _key = false;
                        }

                        preveImage ??= new Bitmap(bitmap.Width, bitmap.Height, _format);

                        var imageBlocks = DifferenceImage(bitmap, preveImage, _format);

                        response = Response.Ok(CompressTool.Compress(SerializerUtils.Serialize(imageBlocks)));

                        preveImage?.Dispose();
                        preveImage = bitmap;

                    }
                    return Task.FromResult(response);
                }
            }
            return base.OnDataHandle(reader);
        }

        private JpgCompression? _jpgCompression = new(30);
        private PixelFormat _format = PixelFormat.Format16bppRgb555;

        private ImageBlock[] DifferenceImage(Bitmap image, Bitmap preve, PixelFormat format)
        {
            var blocks = new List<ImageBlock>();
            try
            {
                var stopWatch = Stopwatch.StartNew();
                int row = 16, col = 16;
                int rowSetup = image.Height / row;
                int colSetup = image.Width / col;
                int rowDiff = image.Height % row;
                int colDiff = image.Width % col;

                int rowOffset = 0;
                for (int i = 0; i < row; i++)
                {
                    int colOffset = 0;
                    for (int j = 0; j < col; j++)
                    {

                        int sw = 0;
                        int sh = 0;

                        if ((i + 1) == row)
                            sh = rowDiff;


                        if ((j + 1) == col)
                            sw = colDiff;

                        int width = colSetup + sw;
                        int height = rowSetup + sh;


                        Bitmap src = image.Clone(
                            new Rectangle(colOffset, rowOffset, width, height),
                            format);

                        Bitmap dst = preve.Clone(
                            new Rectangle(colOffset, rowOffset, width, height),
                            format);

                        if (Comprae(src, dst))
                        {
                            blocks.Add(new ImageBlock()
                            {
                                X = colOffset,
                                Y = rowOffset,
                                Height = height,
                                Width = width,
                                Data = _jpgCompression.Compress(src)
                            });
                        }
                        src.Dispose();
                        dst.Dispose();

                        colOffset += colSetup;
                    }
                    rowOffset += rowSetup;
                }

                stopWatch.Stop();
                Logger?.Debug($"DifferenceImage time {stopWatch.Elapsed.TotalMilliseconds} {blocks.Count}");

                return blocks.ToArray();
            }
            catch (Exception ex)
            {
                Logger?.Error($"DifferenceImage ERROR {ex.Message + ex.StackTrace ?? string.Empty}");
                return blocks.ToArray();
            }
        }

        private bool Comprae(Bitmap m_new, Bitmap m_old)
        {
            bool isResult = false;

            BitmapData bdNewbmp = m_new.LockBits(
                new Rectangle(0, 0, m_new.Width, m_new.Height),
                ImageLockMode.ReadWrite,
                _format);

            BitmapData bdOldbmp = m_old.LockBits(
                new Rectangle(0, 0, m_old.Width, m_old.Height),
                ImageLockMode.ReadWrite,
                _format);

            int k = RtlCompareMemory(
                bdOldbmp.Scan0,
                bdNewbmp.Scan0,
                bdNewbmp.Stride * m_new.Height);

            m_new.UnlockBits(bdNewbmp);
            m_old.UnlockBits(bdOldbmp);

            if (k < bdNewbmp.Stride * m_new.Height)
            {
                isResult = true;
            }

            return isResult;
        }

        [DllImport("ntdll.dll")]
        private static extern int RtlCompareMemory(
            IntPtr Destination,
            IntPtr Source,
            int Length);
        #endregion

        public virtual void Dispose()
        {
            try
            {
                lock (_lock)
                {
                    _jpgCompression?.Dispose();
                    _capturer?.Stop();
                    _capturer = null;

                }
            }
            catch (Exception ex)
            {
                Logger?.Error($"Dispose ERROR {ex.Message + ex.StackTrace ?? string.Empty}");
            }
        }
    }
}
