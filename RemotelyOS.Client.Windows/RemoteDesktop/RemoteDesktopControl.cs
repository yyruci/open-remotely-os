using NAudio.Wave;
using RemotelyOS.Basic;
using RemotelyOS.Desktop.Application;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Models;
using RemotelyOS.Desktop.Core.Services;
using RemotelyOS.Client.RemoteDesktop.Services;
using SharpDX;
using SharpDX.Direct2D1;
using SharpDX.Mathematics.Interop;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Bitmap = System.Drawing.Bitmap;

namespace RemotelyOS.Client.RemoteDesktop
{
    public partial class RemoteDesktopControl : UserControl, IDisposable
    {
        private new Point MousePosition { get; set; }


        public RemoteDesktopControl(IRDVideoController controller)
        {
            InitializeComponent();
            this.rdController = controller;
        }

        #region audio
        private BufferedWaveProvider waveProvider;
        private WaveOut waveOut1;
        #endregion

        private ClipboardService _clipboardService;
        private readonly IRDVideoController rdController;
        private System.Timers.Timer mouseMove_timer = new System.Timers.Timer();
        private bool _initCompleted = false;
        protected async override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (_initCompleted)
                return;
            _initCompleted = true;

            if (rdController is not IRemotelyOSLife { } life)
                return;

            #region 剪切板
            var clipboard = _clipboardService = new ClipboardService()
            {
                Clear = System.Windows.Forms.Clipboard.Clear,
                SetText = System.Windows.Forms.Clipboard.SetText,
                ContainsText = System.Windows.Forms.Clipboard.ContainsText,
                GetText = System.Windows.Forms.Clipboard.GetText
            };
#if !DEBUG
            clipboard.BeginWatching();
#endif
            clipboard.ClipboardTextChanged += (sender, text) =>
            {
                if (mouseCheckBox.Checked)
                    rdController.RDCommandController.SendClipboard(text);
            };

            rdController.RDCommandController.OnClipboard += (sender, text) =>
            {
                if (mouseCheckBox.Checked)
                    clipboard.ClipboardSetText(text);
            };

            #endregion

            #region cursor
            rdController.RDCommandController.OnCursorChanged += (sender, cursor) =>
            {
                if (mouseCheckBox.Checked)
                {
                    Cursor? curr = null;
                    if (cursor.ImageBytes.Length > 0)
                    {
                        using (var ms = new MemoryStream(cursor.ImageBytes))
                        {
                            using var bitmap = (Bitmap)Bitmap.FromStream(ms);
                            curr = CursorGenerator.CreateCursor(bitmap, cursor.HotSpotX, cursor.HotSpotY);
                        }
                    }
                    else if (cursor.CssOverride == "text")
                    {
                        curr = Cursors.IBeam;
                    }

                    if (curr != null)
                    {
                        //Cursor = curr;
                        this.Invoke(() => Cursor = curr);

                    }

                    if (curr != null && cursor.CssOverride != "text")
                    {
                        var b = CursorGenerator.DestroyIcon(curr.Handle);

                    }
                }
            };
            #endregion

            #region audio

            try
            {
                var reader = waveProvider = new BufferedWaveProvider(new WaveFormat(16000, 8, 1));
                var waveOut = waveOut1 = new WaveOut();
                waveOut.Volume = 1;
                waveOut.Init(reader);
                //waveOut.Play();

                rdController.RDCommandController.OnAudioSample += (sender, data) =>
                {
                    if (audioCheck.Checked)
                        reader.AddSamples(data, 0, data.Length);
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

            #endregion

            #region mouse

            mouseMove_timer = new System.Timers.Timer();
            mouseMove_timer.Interval = 100;
            mouseMove_timer.Elapsed += (sender, e) =>
            {
                if (mouseCheckBox.Checked)
                {
                    var p = MousePosition;// this.Invoke(() => PointToClient(MousePosition));
                    _ = RdMouse(MouseEventType.Move, p.X, p.Y);
                }
            };
            mouseMove_timer.Start();

            this.pictureBox1.MouseDown += (o, e) =>
            {
                if (mouseCheckBox.Checked)
                {
                    if (e.Button == MouseButtons.Left)
                    {

                        _ = RdMouse(MouseEventType.LeftDown, e.X, e.Y);
                    }

                    if (e.Button == MouseButtons.Right)
                    {
                        _ = RdMouse(MouseEventType.RightDown, e.X, e.Y);
                    }
                }
            };
            this.pictureBox1.MouseUp += (o, e) =>
            {
                if (mouseCheckBox.Checked)
                {
                    if (e.Button == MouseButtons.Left)
                    {
                        _ = RdMouse(MouseEventType.LeftUp, e.X, e.Y);
                    }

                    if (e.Button == MouseButtons.Right)
                    {
                        _ = RdMouse(MouseEventType.RightUp, e.X, e.Y);
                    }
                }
            };
            this.pictureBox1.MouseWheel += (o, e) =>
            {
                if (mouseCheckBox.Checked)
                {
                    _ = RdMouse(MouseEventType.Wheel, 0, e.Delta);

                }
            };
            #endregion

            #region video

            rdController.Video += (sender, data) =>
            {
                try
                {

                    this.Invoke(() =>
                    {
                        this.pictureBox1.Image = data;
                    });
                }
                catch (Exception)
                {
                }

            };

            #endregion

            #region appReady
            life.AppReady += async (sender, e) =>
            {
                //if (!await rdController.Start())
                //{
                //    MessageBox.Show("远程桌面初始化失败!");
                //    return;
                //}

                if (await rdController.GetVideoBasicInformation() is { } res && res.ScreenMonitors is { } list)
                {
                    if (list.Any())
                    {
                        this.Invoke(() =>
                        {
                            monitors.Items.Clear();
                            foreach (var item in res.ScreenMonitors)
                            {
                                monitors.Items.Add(item);
                            }
                            monitors.SelectedItem = res.ScreenMonitors.First(c => c.IsPrimary);
                        });

                    }
                }
            };
            #endregion
        }

        private int _lastXLocation;
        private int _lastYLocation;
        public async Task RdMouse(MouseEventType eventType, int x, int y)
        {
            var screen = rdController.CurrentScreen;
            var viewHeight = this.pictureBox1.Height;
            var viewWidth = this.pictureBox1.Width;
            x = (int)(x / ((float)viewWidth / (float)(screen.Width)));
            y = (int)(y / ((float)viewHeight / (float)(screen.Height)));

            //x = (int)(x * screen.DpiX);
            //y = (int)(y * screen.DpiY);

            x += screen.X;
            y += screen.Y;

            if (_lastXLocation != x || _lastYLocation != y || eventType != MouseEventType.Move)
            {
                Debug.WriteLine($"{eventType} {x} {y}");
                await rdController.RDCommandController.SendMouse(eventType, x, y);
                _lastXLocation = x; _lastYLocation = y;
            }
        }

        public new void OnKeyDown(KeyEventArgs e)
        {
            if (mouseCheckBox.Checked)
                _ = rdController.RDCommandController.SendKeyborad(KeyboardType.Down, e.KeyValue);
        }

        public new void OnKeyUp(KeyEventArgs e)
        {
            if (mouseCheckBox.Checked)
                _ = rdController.RDCommandController.SendKeyborad(KeyboardType.Up, e.KeyValue);
        }

        /// <summary>
        /// 发送SAS
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button1_Click(object sender, EventArgs e)
        {
            rdController.RDCommandController.SendSAS();
        }

        /// <summary>
        /// 重置
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void button2_Click(object sender, EventArgs e)
        {
            await rdController.RDCommandController.Reset();
            //await desktopApplication.RDCommandController.SendKeyFrame();
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            MousePosition = new Point(e.X, e.Y);
            //Debug.WriteLine($"{e.X},{e.Y}");
        }



        public bool IsVisblePanel
        {
            get => this.panel1.Visible;
            set
            {
                this.panel1.Enabled = value;
                this.panel1.Visible = value;
            }
        }

        #region 视频录制


        public bool RecordStart(string file)
        {
            return true;
        }

        public bool RecordStop()
        {
            return true;
        }

        #endregion

        /// <summary>
        /// 面板收起
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void button4_Click(object sender, EventArgs e)
        {
            this.panel1.Visible = false;
            this.panel1.Enabled = false;
        }

        /// <summary>
        /// 播放语音
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void audioCheck_CheckedChanged(object sender, EventArgs e)
        {
            if (audioCheck.Checked)
                waveOut1.Play();
            else
                waveOut1.Stop();
        }

        /// <summary>
        /// 设置画面质量
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void comboBox1_SelectedIndexChanged(object sender, EventArgs e)
        {
            await rdController.SetQuality(qosBox.SelectedIndex);
        }

        /// <summary>
        /// 选择屏幕
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void monitors_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (monitors.SelectedItem is ScreenMonitor { } screen)
            {
                if (screen.Height > 0 || screen.Width > 0)
                {
                    await rdController.RDCommandController.SelectMonitor(screen.X, screen.Y, screen.Height, screen.Width);
                }
            }
        }

        public void Dispose()
        {
            
            try
            {
                rdController.Stop();
            }
            catch (Exception)
            {
            }
            try
            {
                waveOut1.Stop();
                waveProvider?.ClearBuffer();
            }
            catch (Exception)
            {
            }

            try
            {
                _clipboardService?.StopWatching();
            }
            catch (Exception)
            {
            }
            finally
            {
                mouseMove_timer.Stop();
            }
        }
    }
}