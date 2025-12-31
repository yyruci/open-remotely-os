using Newtonsoft.Json;
using RemotelyOS.Audio.Application;
using RemotelyOS.Bash.Application;
using RemotelyOS.Basic;
using RemotelyOS.Basic.Enums;
using RemotelyOS.Basic.Utils;
using RemotelyOS.Client.Core;
using RemotelyOS.Client.RemoteAudio;
using RemotelyOS.Client.RemoteBash;
using RemotelyOS.Client.UserControls;
using RemotelyOS.Client.Windows;
using RemotelyOS.Desktop.Application;
using RemotelyOS.Desktop.Core;
using RemotelyOS.FileManagement.Application;
using RemotelyOS.Regedit.Application;
using RemotelyOS.RemoteMonitor.Application;
using RemotelyOS.ReverseProxy;
using RemotelyOS7.Core;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO.Pipes;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static RemotelyOS.Shared.Geo.LocationHelper;
using static System.Net.Mime.MediaTypeNames;

namespace RemotelyOS.Client
{
    public partial class MainWindow : Form
    {
        private ListViewColumnSorter _lvwColumnSorter;

        public MainWindow()
        {
            InitializeComponent();

            // 初始化列排序器
            _lvwColumnSorter = new ListViewColumnSorter();
            onlineListView.ListViewItemSorter = _lvwColumnSorter;

#if SIMPLE
            qun.Visible = false;
            this.Controls.Remove(this.menuStrip1);
            this.Controls.Remove(this.splitContainer);
            this.tabPage6.Controls.Remove(this.onlineListView);

            this.contextMenuStrip1.Items.Remove(this.打开关闭屏幕墙ToolStripMenuItem);
            this.contextMenuStrip1.Items.Remove(this.关闭屏幕墙ToolStripMenuItem);

            this.Controls.Add(this.onlineListView);
            this.Controls.Add(this.statusStrip1);
#endif
        }
        private RemotelyOSClientController _remotelyOSClientController;
        private IRemotelyOSBuilder _remotelyOSBuilder;

        private const string ScreenWallSettingPath = "./Settings/ScreenWallSetting.json";
        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            var path = SystemSetting.SettingPath;
            if (File.Exists(path))
            {
                if (JsonConvert.DeserializeObject<SystemSetting>(File.ReadAllText(path)) is { } setting)
                    systemSetting = setting;
            }
            path = ScreenWallSettingPath;
            if (File.Exists(path))
            {
                if (JsonConvert.DeserializeObject<Dictionary<string, bool>>(File.ReadAllText(path)) is { } setting)
                    _openScreenViewList = setting;
            }

            viewHTrackBar.Value = systemSetting.ScreenHeight;
            viewWTrackBar.Value = systemSetting.ScreenWidth;
            viewInterval.Value = Math.Max(200, systemSetting.ScreenInterval);
            timeLabel.Text = DateTime.Now.ToString();

            InitNetwork(systemSetting);
            ScreenWallLoop();
            ScreenCarouselLoop();
        }


        #region 网络

        private CancellationTokenSource _networkToken = new CancellationTokenSource();
        private Task InitNetwork(SystemSetting systemSetting)
        {
            _remotelyOSBuilder = new DefaultRemotelyOSBuilder(
               systemSetting.ServerSetting.ServerHost,
               systemSetting.ServerSetting.ServerPort,
               systemSetting.ServerSetting.Account,
               systemSetting.ServerSetting.Password,
               c =>
               {
                   c[nameof(Agent)] = Agent.Client.ToString();
               });

            _remotelyOSClientController = new RemotelyOSClientController();
            _remotelyOSClientController.OnStartEventHandler += _remotelyOSClientController_OnStartEventHandler;
            _remotelyOSClientController.OnStopEventHandler += _remotelyOSClientController_OnStopEventHandler;
            _remotelyOSClientController.ResourceUpdate += Application_ResourceStatusUpdate;
            return Task.Run(async () =>
            {
                while (!_networkToken.IsCancellationRequested)
                {
                    try
                    {
                        if (_remotelyOSClientController.Connection == null || !_remotelyOSClientController.Connection.IsConnected)
                        {
                            await _remotelyOSBuilder.CreateCommandChannel(_remotelyOSClientController,
                                headerHandle: c =>
                                {
                                    c[nameof(Origin)] = Origin.Command.ToString();
                                });
                        }
                    }
                    catch (Exception ex)
                    {
                        this.UI(() =>
                        {
                            LogText($"连接服务器失败：{ex.Message}");
                        });
                    }
                    finally
                    {
                        await Task.Delay(5000);
                    }
                }
            });
        }

        private void _remotelyOSClientController_OnStopEventHandler(object? sender, EventArgs e)
        {
            this.UI(() =>
            {
                ClearOnlineCollection();
                LogText($"连接已断开，系统正在重连....");
            });
        }

        private void _remotelyOSClientController_OnStartEventHandler(object? sender, EventArgs e)
        {
            Task.Run(async () =>
            {
                this.UI(() =>
                {
                    LogText($"服务器连接成功");
                });
                if (await _remotelyOSClientController.GetSlaveResourcesAsync() is { } list)
                {
                    this.UI(() =>
                    {
                        LogText($"获取在线资源:{list.Targets.Count}个");
                        ClearOnlineCollection();
                        foreach (var resource in list.Targets)
                        {
                            OnHandleResourceStatus(resource, OnlineStatus.Online);
                        }
                    });
                }
            });

        }

        #endregion

        #region 轮播
        private Task ScreenCarouselLoop()
        {
            return Task.Run(async () =>
            {
                while (true)
                {
                    var refresh = systemSetting.ScreenCarouselInterval;
                    var enable = systemSetting.ScreenCarousel;
                    if (enable)
                    {
                        var count = screenWall.Controls.Count;
                        if (count > 0)
                        {
                            var view = screenWall.Controls[count - 1];
                            try
                            {
                                this.UI(() =>
                                {
                                    screenWall.Controls.SetChildIndex(view, 0);
                                });

                            }
                            catch (Exception ex)
                            {

                                this.UI(() =>
                                {
                                    LogText($"轮播:{ex.Message + ex.StackTrace ?? string.Empty}");
                                });
                            }
                        }
                    }
                    if (refresh < 200)
                        refresh = 200;
                    if (refresh > 60_000)
                        refresh = 60_000;
                    await Task.Delay(refresh);
                }
            });

        }
        #endregion

        #region 屏幕墙
        private Task ScreenWallLoop()
        {
#if SIMPLE
            return Task.CompletedTask;
#endif
            return Task.Run(async () =>
            {
                while (true)
                {
                    var refresh = systemSetting.ScreenInterval;
                    var height = systemSetting.ScreenHeight;
                    var width = systemSetting.ScreenWidth;
                    try
                    {
                        var list = _onlineBlockCollection.ToList();
                        foreach (var item in list)
                        {
                            var task = Task.Run(async () =>
                            {
                                if (_openScreenViewList.TryGetValue(item.Info.MachineCode, out var b) && b)
                                {
                                    if (await _remotelyOSClientController.GetScreenAsync(item.Target, width, height) is { } bitmap)
                                    {
                                        this.UI(() => item.ScreenView.SetImage(bitmap));
                                    }
                                }
                            });
                        }
                    }
                    catch (Exception ex)
                    {
                        this.UI(() =>
                        {
                            LogText($"屏幕墙:{ex.Message + ex.StackTrace ?? string.Empty}");
                        });
                    }

                    if (refresh < 200)
                        refresh = 200;
                    if (refresh > 60_000)
                        refresh = 60_000;
                    await Task.Delay(refresh);
                }
            });

        }
        #endregion

        #region 活动状态
        //private async void UserActiveStatusTask()
        //{

        //    while (true)
        //    {
        //        var unActivetime = systemSetting.UnActiveTime;
        //        var list = _onlineBlockCollection.ToList();
        //        foreach (var item in list)
        //        {
        //            if (await application.GetUserActiveInfoAsync(item.MachineCode) is { } activeInfo)
        //            {
        //                this.UI(() =>
        //                {
        //                    item.SubItems[0].BackColor = activeInfo.UnActiveTime >= unActivetime ? Color.Green : Color.Transparent;
        //                    item.UpdateActiveWindowTitle(activeInfo.ActiveWindowTitle);
        //                    item.UpdateUnActiveTime(activeInfo.UnActiveTime.ToString());
        //                });
        //            }
        //        }
        //        await Task.Delay(5000);
        //    }

        //}
        #endregion

        SystemSetting systemSetting = new SystemSetting();

        private List<UserListViewItem> _onlineBlockCollection = new List<UserListViewItem>();
        private void ClearOnlineCollection()
        {
            foreach (var item in _onlineBlockCollection.ToList())
            {
                item.Dispose();
            }
        }

        private void Application_ResourceStatusUpdate(object? sender, ResourceUpdateCommandData e)
        {
            OnHandleResourceStatus(e.Target, e.Status);
        }

        private async void OnHandleResourceStatus(long id, OnlineStatus status)
        {
            if (status == OnlineStatus.Online)
            {
                if (await _remotelyOSClientController.RequestBasicInfoAsync(id) is { } basicInfo && basicInfo.IsOK)
                {
                    this.UI(() =>
                    {
                        if (!meunGroups.DropDownItems.Cast<ToolStripItem>().Any(c => c.Text == basicInfo.Group))
                            meunGroups.DropDownItems.Add(basicInfo.Group);

                        var item = new UserListViewItem(id, basicInfo, _onlineBlockCollection, onlineListView, screenWall);
                        item.Target = id;
                        item.IsVisble = true;
                        item.IsViewOpen = _openScreenViewList.TryGetValue(item.Info.MachineCode, out var b) && b;

                        LogText($"{item.Info.Machine}@{basicInfo.Describe} 上线!");
                    });
                }
                else
                {
                    this.UI(() =>
                    {
                        var item = new UserListViewItem(id, new ResourceBasicInfoCommandData
                        {
                            IPAddress = "NAN",
                            City = "NAN",
                            Country = "NAN",
                            OSName = "NAN",
                            UserName = "NAN",
                            Softwares = new Software[0],
                            Antivirus = "NAN",
                            CPUInfo = "NAN",
                            Describe = "NAN",
                            Group = "默认分组",
                            DiskInfo = "NAN",
                            NetworkInfo = "NAN",
                            IsOK = true
                        }, _onlineBlockCollection, onlineListView, screenWall);
                        item.Target = id;
                        item.IsVisble = true;
                        LogText($"{id} 获取主机上线信息超时!");
                    });
                }
            }
            else
            {

                this.UI(() =>
                {
                    if (_onlineBlockCollection.FirstOrDefault(c => c.Target == id) is { } item)
                    {
                        LogText($"{item.Info.Machine}@{item.Info.Describe} 离线!");
                        item.Dispose();
                    }
                });
            }
            this.UI(() =>
            {
                this.machine_number.Text = _onlineBlockCollection.Count.ToString();
            });
        }

        private void UI(Action action)
        {
            if (!_exit)
            {
                //if (this.InvokeRequired)
                {
                    this.Invoke(action);
                }
            }
        }
        private bool _exit = false;
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            _exit = true;
            base.OnFormClosing(e);
        }


        private void LogText(string msg)
        {
            logtextBox.AppendText($"{DateTime.Now}  {msg}{Environment.NewLine}");
        }

        private async void 远程桌面ToolStripMenuItem_Click(object sender, EventArgs e)
        {

           
        }
        private async void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            
        }

        private async Task AppKeepAliveChannel(RDBasicController app, Func<Task<CreateRDChannelCommandData?>> request, Action<CreateRDChannelCommandData> requestFailed, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                if (app.Connection == null || !app.Connection.IsConnected)
                {
                    if (await request() is { } createRDChannel)
                    {
                        if (createRDChannel.IsOK)
                        {
                            await _remotelyOSBuilder.CreateSubscribeChannel((RemotelyOSSubscribeController)app.RDCommandController, createRDChannel.CommandChannel,
                                headerHandle: c =>
                                {
                                    c[Header.Variable.BreakBind] = true.ToString();
                                });
                            await _remotelyOSBuilder.CreateSubscribeChannel((RemotelyOSSubscribeController)app, createRDChannel.VideoChannel,
                                headerHandle: c =>
                                {
                                    c[Header.Variable.BreakBind] = true.ToString();
                                });
                        }
                        else
                        {
                            requestFailed?.Invoke(createRDChannel);
                        }
                    }
                }
                await Task.Delay(1000);
            }

        }

        private async void toolStripMenuItem5_Click(object sender, EventArgs e)
        {
            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    try
                    {
                        var app = new RDRequestController();
                        var desktop = new RemoteDesktopWindow(app, $"远程桌面@[{item.Info.IPAddress}_{item.Info.Describe}]");
                        desktop.Show();

                        var machineCode = item.Info.MachineCode;
                        _ = AppKeepAliveChannel(app,
                            async () =>
                            {
                                if (_onlineBlockCollection.FirstOrDefault(c => c.Info.MachineCode == machineCode) is { } res)
                                {
                                    return await _remotelyOSClientController.RequestCreateRemoteDesktopAsync(res.Target, 2);
                                }
                                return null;
                            },
                            c =>
                            {
                                MessageBox.Show("请求超时！");
                            },
                            desktop.CancellationTokenSource.Token);

                    }
                    catch (Exception ex)
                    {
                        if (ex.Message.Contains("ERROR"))
                        {
                            MessageBox.Show($"{ex.Message}，如果多次尝试未能成功进入，请尝试 会话管理>重启进程 解决。");
                        }
                        else
                            MessageBox.Show($"{ex.Message}，原因:可能正在传输插件。");
                    }
                }
            }
        }

        private async void 文件管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    if (await _remotelyOSClientController.RequestCreateRemoteFileAsync(item.Target) is { } response)
                    {
                        if (response.IsOK)
                        {
                            try
                            {
                                RemoteFileController app = new RemoteFileController();
                                await _remotelyOSBuilder.CreateSubscribeChannel(app, response.Target,
                                    headerHandle: c =>
                                    {
                                        c[Header.Variable.BreakBind] = true.ToString();
                                    });
                                var desktop = new RemoteFileWindow(app, item.Info.OS);
                                desktop.Text = $"文件管理@[{item.Info.IPAddress}_{item.Info.Describe}]";
                                desktop.Show();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }


                        }

                    }
                    else
                    {
                        MessageBox.Show($"打开失败!");
                    }
                }
            }


        }

        private async void 反向代理ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    if (await _remotelyOSClientController.RequestCreateProxyAsync(item.Target) is { } response)
                    {
                        //MessageBox.Show($"是否允许:{response.IsOK}");
                        if (response.IsOK)
                        {


                            try
                            {
                                RemoteProxyController app = new RemoteProxyController();
                                await _remotelyOSBuilder.CreateSubscribeChannel(app, response.Target,
                                    headerHandle: c =>
                                    {
                                        c[Header.Variable.BreakBind] = true.ToString();
                                    });
                                var desktop = new ReverseProxyWindow(app);
                                desktop.Text = $"SOCKET代理@[{item.Info.IPAddress}_{item.Info.Describe}]";
                                desktop.Show();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }


                        }
                    }
                }
            }

        }

        private async void 进程管理ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    if (await _remotelyOSClientController.RequestCreateProcessManagerAsync(item.Target) is { } response)
                    {
                        //MessageBox.Show($"是否允许:{response.IsOK}");
                        if (response.IsOK)
                        {


                            try
                            {
                                RemoteProcessController app = new RemoteProcessController();
                                await _remotelyOSBuilder.CreateSubscribeChannel(app, response.Target,
                                    headerHandle: c =>
                                    {
                                        c[Header.Variable.BreakBind] = true.ToString();
                                    });
                                var desktop = new ProcessWindow(app, item.Info.OS);
                                desktop.Text = $"进程管理@[{item.Info.IPAddress}_{item.Info.Describe}]";
                                desktop.Show();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }


                        }
                    }
                }
            }

        }
        private async void toolStripMenuItem6_Click(object sender, EventArgs e)
        {
            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    if (await _remotelyOSClientController.RequestCreateRegedit(item.Target) is { } response)
                    {
                        if (response.IsOK)
                        {
                            try
                            {
                                RegeditController app = new RegeditController();
                                await _remotelyOSBuilder.CreateSubscribeChannel(app, response.Target,
                                    headerHandle: c =>
                                    {
                                        c[Header.Variable.BreakBind] = true.ToString();
                                    });
                                var desktop = new RegEditorWindow(app);
                                desktop.Text = $"编辑注册表@[{item.Info.IPAddress}_{item.Info.Describe}]";
                                desktop.Show();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }


                        }
                    }
                }
            }
        }
        private async void 键盘记录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            
        }

        private async void 发送消息ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var form = new RemotelyOS.MessageBoxWindow.MessageBoxWindow();
            if (form.ShowDialog() == DialogResult.OK)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                    await this._remotelyOSClientController.MessageBoxAsync(item.Target, form.MsgBoxIcon, form.MessageTitle, form.MessageBody);
            }
        }

        private async void 卸载被控端ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确认卸载吗", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    await this._remotelyOSClientController.SystemCommandAsync(item.Target, SessionCommand.Unstall);
                }
            }
        }

        private async void 关闭计算机ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确认关机吗", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    await this._remotelyOSClientController.SystemCommandAsync(item.Target, SessionCommand.Shutdown);
                }
            }
        }
        private async void 注销ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确认注销吗", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                    await this._remotelyOSClientController.SystemCommandAsync(item.Target, SessionCommand.LogOut);
            }
        }

        private async void 设置备注ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (UserListViewItem item in onlineListView.SelectedItems)
            {
                var input = new InputWindow(item.Info.Describe, "设置备注");
                input.ShowDialog();
                if (input.IsOK)
                {
                    item.Describe = input.Content;
                    await this._remotelyOSClientController.SetDescribeAsync(item.Target, input.Content);
                    break;
                }
            }

        }

        private async void 重启计算机ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确认重启吗", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                    await this._remotelyOSClientController.SystemCommandAsync(item.Target, SessionCommand.Reboot);
            }
        }
        private async void 重启进程ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("确认重启进程吗", "提示", MessageBoxButtons.OKCancel) == DialogResult.OK)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                    await this._remotelyOSClientController.SystemCommandAsync(item.Target, SessionCommand.Restart);
            }
        }
        private async void 设置分组ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (UserListViewItem item in onlineListView.SelectedItems)
            {
                var input = new InputWindow(item.Info.Group, "设置分组");
                input.ShowDialog();
                if (input.IsOK)
                {
                    item.Group = input.Content;
                    await this._remotelyOSClientController.SetGroupAsync(item.Target, input.Content);
                    break;
                }
            }
        }

        private void contextMenuStrip1_Opening(object sender, CancelEventArgs e)
        {
            this.contextMenuStrip1.Enabled = onlineListView.SelectedItems.Count > 0;
        }

        private void meunGroups_DropDownItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {
            foreach (var item in _onlineBlockCollection)
            {
                item.IsVisble = false;
            }
            foreach (var item in _onlineBlockCollection)
            {
                if (item.Info.Group == e.ClickedItem.Text)
                    item.IsVisble |= true;
            }
        }

        private async void 刷新在线列表ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            ClearOnlineCollection();
            if (await _remotelyOSClientController.GetSlaveResourcesAsync() is { } list)
            {
                this.UI(() =>
                {
                    LogText($"获取在线资源:{list.Targets.Count}个");
                });
                foreach (var resource in list.Targets)
                {
                    OnHandleResourceStatus(resource, OnlineStatus.Online);
                }

            }
        }

        private void 全部显示ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (var item in _onlineBlockCollection)
            {
                item.IsVisble = true;
            }
        }

        private Dictionary<string, bool> _openScreenViewList = new Dictionary<string, bool>();
        private void SetScreenStatus(string machineCode, bool status)
        {
            _openScreenViewList[machineCode] = status;
            var json = JsonConvert.SerializeObject(_openScreenViewList);
            File.WriteAllText(ScreenWallSettingPath, json);
        }
        private void 打开关闭屏幕墙ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (UserListViewItem item in onlineListView.SelectedItems)
            {
                SetScreenStatus(item.Info.MachineCode, true);
                item.IsViewOpen = true;
            }
        }

        private void 关闭屏幕墙ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (UserListViewItem item in onlineListView.SelectedItems)
            {
                SetScreenStatus(item.Info.MachineCode, false);
                item.IsViewOpen = false;
            }
        }

        private void 系统设置ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var window = new SystemSettingWindow(systemSetting);
            window.ShowDialog();
        }

        private void 创建客户端ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var create = new CreateClientWindow(systemSetting);
            create.ShowDialog();
        }

        private void linkLabel1_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            systemSetting.ScreenHeight = viewHTrackBar.Value;
            systemSetting.ScreenWidth = viewWTrackBar.Value;
            systemSetting.ScreenInterval = (int)viewInterval.Value;
            systemSetting.Save();
            MessageBox.Show("设置完成");
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            Process.GetCurrentProcess().Kill();
            base.OnFormClosed(e);
        }

        /// <summary>
        /// 远程终端
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void toolStripMenuItem1_Click_1(object sender, EventArgs e)
        {
            if (onlineListView.SelectedItems.Count > 0)
            {
                var win = new RemoteBashsWindow();
                win.Show();
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    if (await _remotelyOSClientController.RequestCreateBashAsync(item.Target) is { } response)
                    {
                        try
                        {
                            if (response.IsOK)
                            {
                                RemoteBashController app = new RemoteBashController();

                                win.AddBashTab($"{item.Info.Describe}({item.Info.Group})", app);

                                await _remotelyOSBuilder.CreateSubscribeChannel(app, response.Target,
                                       headerHandle: c =>
                                       {
                                           c[Header.Variable.BreakBind] = true.ToString();
                                       }); ;
                            }
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show(ex.Message);
                        }


                    }
                }

            }
        }
        private async void toolStripMenuItem7_Click(object sender, EventArgs e)
        {
            if (!File.Exists("./RemotelyOS.Bash/RemotelyOS.Bash.Console.exe"))
            {
                MessageBox.Show("RemotelyOS.Bash.Console.exe文件不存在!");
                return;
            }
            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    if (await _remotelyOSClientController.RequestCreateBashAsync(item.Target, 1) is { } response)
                    {
                        try
                        {
                            if (response.IsOK)
                            {
                                var source = new CancellationTokenSource();
                                RemotePtyBashController app = new RemotePtyBashController();

                                var isWin = item.Info.OS == OS.Windows;
                                var console = Process.Start(new ProcessStartInfo
                                {
                                    FileName = Path.Combine(Environment.CurrentDirectory, "RemotelyOS.Bash", "RemotelyOS.Bash.Console.exe"),
                                    Arguments = isWin.ToString(),
                                });

                                if (console is not { })
                                {
                                    MessageBox.Show("进程启动失败!");
                                    return;
                                }

                                var namedPipeClientStream = new NamedPipeClientStream(".", $"RemotelyOS_Bash_{console.Id}", PipeDirection.InOut, PipeOptions.Asynchronous | PipeOptions.WriteThrough);
                                namedPipeClientStream.Connect();

                                #region input
                                _ = Task.Run(async () =>
                                {
                                    while (!console.HasExited && !source.IsCancellationRequested)
                                    {
                                        var buffer = new byte[1024 * 1024];
                                        var len = await namedPipeClientStream.ReadAsync(buffer, source.Token);
                                        if (len > 0)
                                        {
                                            var data = new byte[len];
                                            Array.Copy(buffer, data, len);
                                            await app.Input(data);
                                        }
                                    }
                                    if (!console.HasExited)
                                        console.Kill();
                                    await app.Connection.StopAsync();
                                });
                                #endregion

                                app.BashStreamOut += (sender, data) =>
                                {
                                    Debug.WriteLine($"终端数据{data.Length}");
                                    try
                                    {
                                        if (namedPipeClientStream.IsConnected)
                                        {
                                            namedPipeClientStream.Write(data);
                                            namedPipeClientStream.Flush();
                                        }
                                    }
                                    catch (Exception)
                                    {
                                        //TODO
                                    }
                                };

                                app.AppClosed += (sender, e) =>
                                {
                                    try
                                    {
                                        source.Cancel();
                                        if (namedPipeClientStream.IsConnected)
                                        {
                                            namedPipeClientStream.Write(Encoding.UTF8.GetBytes("远程连接已断开!"));
                                            namedPipeClientStream.Flush();
                                        }
                                    }
                                    catch (Exception)
                                    {
                                        //TODO 
                                    }
                                };

                                await _remotelyOSBuilder.CreateSubscribeChannel(app, response.Target,
                                    headerHandle: c =>
                                    {
                                        c["ConsoleWidth"] = "120";
                                        c["ConsoleHeight"] = "30";
                                        c[Header.Variable.BreakBind] = true.ToString();
                                    });
                                await app.Input(Encoding.UTF8.GetBytes(Environment.NewLine));
                            }
                        }
                        catch (Exception ex)
                        {

                            MessageBox.Show(ex.Message);
                        }


                    }
                }

            }
        }

        /// <summary>
        /// 语音
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (UserListViewItem item in onlineListView.SelectedItems)
                {
                    if (await _remotelyOSClientController.RequestCreateAudioAsync(item.Target) is { } response)
                    {
                        if (response.IsOK)
                        {
                            try
                            {
                                RemoteAudioController app = new RemoteAudioController();
                                await _remotelyOSBuilder.CreateSubscribeChannel(app, response.Target,
                                    headerHandle: c =>
                                    {
                                        c[Header.Variable.BreakBind] = true.ToString();
                                    });
                                var desktop = new RemoteAudioWindow(app);
                                desktop.Text = $"远程语音@[{item.Info.IPAddress}_{item.Info.Describe}]";
                                desktop.Show();
                            }
                            catch (Exception ex)
                            {
                                MessageBox.Show(ex.Message);
                            }


                        }
                    }
                }
            }
        }

        private async void 发布更新文件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            UploadUpdateFile(OS.Windows);
        }
        private void toolStripMenuItem8_Click(object sender, EventArgs e)
        {
            UploadUpdateFile(OS.Linux);
        }

        private async void UploadUpdateFile(OS os)
        {
            var dialog = new OpenFileDialog();
            if (dialog.ShowDialog() == DialogResult.OK)
            {
                var progress = new ProgressWindow();
                progress.Text = "更新文件发布";
                progress.SetMessgae("正在准备上传文件!");
                progress.Show();
                progress.TopMost = true;
                using var fs = File.Open(dialog.FileName, FileMode.Open, FileAccess.Read, FileShare.Read);
                var f = GetUpdatePath(os);
                if (!(await _remotelyOSClientController.SetLenghtAsync(f, 0) is { } res && res))
                {
                    progress.SetMessgae("SetLenghtAsync faild!");
                    return;
                }

                int offset = 0;
                var buffer = new byte[1024 * 512];
                while (offset < fs.Length && !progress.CancellationTokenSource.IsCancellationRequested)
                {
                    var len = fs.Read(buffer);
                    if (len > 0)
                    {
                        var data = new byte[len];
                        Array.Copy(buffer, data, len);
                        if (!(await _remotelyOSClientController.WriteFileAsync(f, data, offset) is { } res1 && res))
                        {
                            break;
                        }
                        offset += len;
                        progress.SetMessgae($"上传进度{offset}/{fs.Length}");
                        progress.SetPrecent((int)((offset / (double)fs.Length) * 100f));
                    }
                }

                if (fs.Length == offset && !progress.CancellationTokenSource.IsCancellationRequested)
                {
                    progress.SetMessgae($"发布完成!");
                }
            }
        }

        private async void 发布更新命令ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (onlineListView.SelectedItems.Count > 0)
            {
                foreach (var os in onlineListView.SelectedItems.Cast<UserListViewItem>().GroupBy(c => c.Info.OS).Select(c => c.Key))
                {
                    var f = GetUpdatePath(os);
                    if (await _remotelyOSClientController.ReadFileInfoAsync(f) is { } file && string.IsNullOrEmpty(file.As))
                    {
                        MessageBox.Show($"{os.GetDescription()}更新文件未发布,请先发布更新文件!");
                        return;
                    }
                }


                if (MessageBox.Show("此操作是危险操作，请确认更新程序稳定可靠后谨慎操作。", "危险操作", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK)
                {
                    var reset = MessageBox.Show("是否重置上线数据!", "危险操作", MessageBoxButtons.OKCancel, MessageBoxIcon.Question) == DialogResult.OK;
                    foreach (UserListViewItem item in onlineListView.SelectedItems)
                    {
                        var f = GetUpdatePath(item.Info.OS);
                        if (await _remotelyOSClientController.SystemUpdateAsync(item.Target, f, reset))
                        {
                            this.UI(() =>
                            {
                                LogText($"{item.Describe}[{item.Group}] 已执行更新命令!");
                            });
                        }
                    }
                }


            }
        }

        private string GetUpdatePath(OS os) =>
            "update\\bin" + os switch
            {
                OS.Windows => ".win",
                OS.Linux => ".linux",
                _ => string.Empty
            };


        private void MainWindow_Load(object sender, EventArgs e)
        {

        }

        private void onlineListView_ColumnClick(object sender, ColumnClickEventArgs e)
        {
            // 确定点击的列是否已经是排序列
            if (e.Column == _lvwColumnSorter.SortColumn)
            {
                // 反转当前排序方向
                if (_lvwColumnSorter.Order == SortOrder.Ascending)
                {
                    _lvwColumnSorter.Order = SortOrder.Descending;
                }
                else
                {
                    _lvwColumnSorter.Order = SortOrder.Ascending;
                }
            }
            else
            {
                // 设置新的排序列，默认升序
                _lvwColumnSorter.SortColumn = e.Column;
                _lvwColumnSorter.Order = SortOrder.Ascending;
            }

            // 执行排序
            onlineListView.Sort();
        }

        private void 官网ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Process.Start("explorer.exe", "https://gitee.com/dWwwang/open-remotely-os");
        }

        private void 关于软件ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            var about = new About();
            about.ShowDialog();
        }
    }

    /// <summary>
    /// ListView列排序器
    /// </summary>
    public class ListViewColumnSorter : IComparer
    {
        private int _columnToSort;
        private SortOrder _orderOfSort;
        private CaseInsensitiveComparer _objectCompare;

        public ListViewColumnSorter()
        {
            _columnToSort = 0;
            _orderOfSort = SortOrder.None;
            _objectCompare = new CaseInsensitiveComparer();
        }

        public int Compare(object x, object y)
        {
            int compareResult;
            ListViewItem listviewX = (ListViewItem)x;
            ListViewItem listviewY = (ListViewItem)y;

            // 确保列索引有效
            if (_columnToSort >= listviewX.SubItems.Count || _columnToSort >= listviewY.SubItems.Count)
            {
                return 0;
            }

            string textX = listviewX.SubItems[_columnToSort].Text;
            string textY = listviewY.SubItems[_columnToSort].Text;

            // 尝试作为数字比较
            if (double.TryParse(textX, out double numX) && double.TryParse(textY, out double numY))
            {
                compareResult = numX.CompareTo(numY);
            }
            else
            {
                // 作为字符串比较
                compareResult = _objectCompare.Compare(textX, textY);
            }

            // 根据排序顺序返回结果
            if (_orderOfSort == SortOrder.Ascending)
            {
                return compareResult;
            }
            else if (_orderOfSort == SortOrder.Descending)
            {
                return -compareResult;
            }
            else
            {
                return 0;
            }
        }

        public int SortColumn
        {
            get { return _columnToSort; }
            set { _columnToSort = value; }
        }

        public SortOrder Order
        {
            get { return _orderOfSort; }
            set { _orderOfSort = value; }
        }
    }
}
