using RemotelyOS.Desktop.Application;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using RemotelyOS.Desktop.Core.Models;
using NAudio.Wave;
using RemotelyOS.Client.RemoteDesktop.Services;
using RemotelyOS.Desktop.Core.Services;
using RemotelyOS.Client.RemoteDesktop;
using System.Runtime.InteropServices;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Basic;

namespace RemotelyOS.Client
{
    public partial class RemoteDesktopWindow : Form
    {
        private RemoteDesktopControl _control;
        private IRDVideoController _rdController;
        private readonly string _title;

        public CancellationTokenSource CancellationTokenSource { get; set; } = new();
        public RemoteDesktopWindow(IRDVideoController rdController, string title)
        {
            InitializeComponent();
            _rdController = rdController;
            _control = new RemoteDesktopControl(rdController);
            if (_rdController is IRemotelyOSLife { } life)
            {
                life.AppReady += _desktopApplication_ApplicationReady;
                life.AppClosed += DesktopApplication_Exit;
            }
            Text = _title = title;
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            _control.OnKeyDown(e);
            base.OnKeyDown(e);
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            _control.OnKeyUp(e);
            base.OnKeyUp(e);
        }
        private void _desktopApplication_ApplicationReady(object? sender, EventArgs e)
        {
            UI(() =>
            {
                this.Text = _title;
            });
        }

        private void DesktopApplication_Exit(object? sender, EventArgs e)
        {
            UI(() =>
            {
                this.Text = $"{DateTime.Now} 连接已断开!";
            });

        }

        protected override async void OnLoad(EventArgs e)
        {
            IntPtr sysMenuHandle = GetSystemMenu(this.Handle, false);
            var index = 7;
            InsertMenu(sysMenuHandle, index++, MF_SEPARATOR, 0, null);
            InsertMenu(sysMenuHandle, index++, MF_BYPOSITION, IDM_SHOW, "远程控制选项");
            //InsertMenu(sysMenuHandle, index++, MF_BYPOSITION, IDM_RECORD_START, "开始录制");
            //InsertMenu(sysMenuHandle, index++, MF_BYPOSITION, IDM_RECORD_END, "停止录制");

            _control.Focus();
            _control.TabStop = true;
            _control.Dock = DockStyle.Fill;
            this.Controls.Add(_control);
            base.OnLoad(e);
        }

        protected override void WndProc(ref Message m)
        {
            if (m.Msg == WM_SYSCOMMAND)
            {
                IntPtr sysMenuHandle = GetSystemMenu(m.HWnd, false);
                switch (m.WParam.ToInt32())
                {
                    case IDM_SHOW:
                        _control.IsVisblePanel = true;
                        break;
                    case IDM_RECORD_START:

                        var root = Path.Combine(Environment.CurrentDirectory, "DesktopVideo");
                        if (!Directory.Exists(root))
                            Directory.CreateDirectory(root);

                        var now = DateTime.Now;
                        var f = Path.Combine(root, $"远程桌面_{now.ToString("yyyyMMdd_HH_mm_ss")}.mp4");
                        _control.RecordStart(f);
                        break;
                    case IDM_RECORD_END:
                        _control.RecordStop();
                        break;
                }
            }
            base.WndProc(ref m);
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            CancellationTokenSource.Cancel();
            if (_rdController is IRemotelyOSLife { } life)
            {
                life.AppReady -= _desktopApplication_ApplicationReady;
                life.AppClosed -= DesktopApplication_Exit;
            }
            _control.Dispose();
            this.Controls.Remove(_control);
            base.OnFormClosing(e);
        }

        private void UI(Action action)
        {
            if (!CancellationTokenSource.IsCancellationRequested)
                this.Invoke(action);
        }

        #region 系统菜单API
        private const Int32 IDM_SHOW = 1000;
        private const Int32 IDM_RECORD_START = 1001;
        private const Int32 IDM_RECORD_END = 1002;

        public const int WM_SYSCOMMAND = 0x112;

        public const Int32 MF_SEPARATOR = 0x800;
        public const Int32 MF_BYPOSITION = 0x400;
        public const Int32 MF_STRING = 0x0;
        public const Int32 MF_REMOVE = 0x1000;

        [DllImport("user32.dll")]
        public static extern IntPtr GetSystemMenu(IntPtr hWnd, bool bRevert);//获取窗体系统菜单

        [DllImport("user32.dll")]
        public static extern bool InsertMenu(IntPtr hMenu, Int32 wPosition, Int32 wFlags, Int32 wIDNewItem, string lpNewItem);//插入菜单
        #endregion
    }
}