using RemotelyOS.Basic;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Models;
using RemotelyOS.Desktop.Core.Screen;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Text;
using System.Threading;

namespace RemotelyOS.Desktop.Service
{
    public abstract class RDBasicServiceControllerBase : RemotelyOSPublishController, IRDVideoServiceController
    {

        /// <summary>
        /// 当前屏幕
        /// </summary>
        public ScreenUnitl.Screen CurrentScreen { get; set; }

        /// <summary>
        /// 指令控制控制器
        /// </summary>
        public abstract IRDCommandServiceController RDCommandServiceController { get; }



        public RDBasicServiceControllerBase(RDComponentPool componentPool)
        {
            _componentPool = componentPool;
        }

        private RDComponentPool _componentPool;


        protected override Task OnBegin()
        {
            _componentPool.OnClipboardTextChanged += _componentPool_OnClipboardTextChanged;
            _componentPool.OnAudioSample += _componentPool_OnAudioSample;
            _componentPool.OnCursorChange += _componentPool_OnCursorChange;
            RDCommandServiceController.OnClipboard += RDCommandServiceController_OnClipboard;
            RDCommandServiceController.OnSelectScreen += OnSelectScreen;
            RDCommandServiceController.OnSetQuality += OnSetQuality;
            RDCommandServiceController.OnReset += OnReset;


            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            _componentPool.OnClipboardTextChanged -= _componentPool_OnClipboardTextChanged;
            _componentPool.OnAudioSample -= _componentPool_OnAudioSample;
            _componentPool.OnCursorChange -= _componentPool_OnCursorChange;
            RDCommandServiceController.OnClipboard -= RDCommandServiceController_OnClipboard;
            RDCommandServiceController.OnSelectScreen -= OnSelectScreen;
            RDCommandServiceController.OnSetQuality -= OnSetQuality;
            RDCommandServiceController.OnReset -= OnReset;
            RDCommandServiceController.Disconnect();
            return base.OnEnd();
        }

        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<VideoCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case VideoCommand.GetBasicInfo:
                        {
                            response = Response.Ok(GetVideoBasicInfo());
                        }
                        break;
                    case VideoCommand.KeyFrame:
                        {
                            OnKeyFrame();
                        }
                        break;
                }
            }
            return Task.FromResult(response);
        }

        #region 资源事件
        private void _componentPool_OnAudioSample(object? sender, byte[] e)
        {
            RDCommandServiceController.SendAudioSample(e);
        }

        private void _componentPool_OnCursorChange(object? sender, CursorInfo e)
        {
            RDCommandServiceController.SendCursorIcon(e.ImageBytes, e.HotSpot, e.CssOverride);
        }

        private void _componentPool_OnClipboardTextChanged(object? sender, string e)
        {
            RDCommandServiceController.SendClipboard(e);
        }

        private void RDCommandServiceController_OnClipboard(object? sender, string e)
        {
            _componentPool.SetClipboard(e);
        }
        #endregion

        #region 主控操作
        protected abstract void OnKeyFrame();

        protected abstract void OnReset(object? sender, EventArgs e);

        protected abstract void OnSetQuality(object? sender, long bit);

        protected abstract void OnSelectScreen(object? sender, SelectScreen e);
        #endregion

        /// <summary>
        /// 获取视频基础信息
        /// </summary>
        /// <returns></returns>
        protected virtual VideoBasicInformation GetVideoBasicInfo()
        {
            var allScreens = ScreenUnitl.GetAllScreenInfo();
            var response = new VideoBasicInformation
            {
                Current = new ScreenMonitor
                {
                    X = CurrentScreen.X,
                    Y = CurrentScreen.Y,
                    DpiX = CurrentScreen.XDpi,
                    DpiY = CurrentScreen.YDpi,
                    Height = CurrentScreen.Height,
                    Width = CurrentScreen.Width,
                    IsPrimary = CurrentScreen.IsPrimary,
                    DeviceName = CurrentScreen.DeviceName
                },
                ScreenMonitors = allScreens.Select(c => new ScreenMonitor
                {
                    X = c.X,
                    Y = c.Y,
                    DpiX = c.XDpi,
                    DpiY = c.YDpi,
                    Height = c.Height,
                    Width = c.Width,
                    IsPrimary = c.IsPrimary,
                    DeviceName = c.DeviceName,
                }).ToList(),
                IsOK = true
            };
            return response;
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="screen"></param>
        /// <returns></returns>
        protected ScreenUnitl.Screen CalcScreen(ScreenUnitl.Screen screen)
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

            return new ScreenUnitl.Screen
            {
                Height = h,
                Width = w,
                XDpi = current.XDpi,
                YDpi = current.YDpi,
                IsPrimary = current.IsPrimary,
                DeviceName = current.DeviceName,
                X = current.X,
                Y = current.Y
            };
        }
    }
}
