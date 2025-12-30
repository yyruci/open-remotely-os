using RemotelyOS.FileManagement.Application;
using RemotelyOS.Client.ProcessManager;
using RemotelyOS.ProcessManager.Core;
using RemotelyOS.Client.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.RemoteMonitor.Application
{
    public partial class ProcessWindow : Form
    {
        private readonly RemoteProcessController processApplication;
        private readonly CancellationTokenSource workerSource = new CancellationTokenSource();
        private Dictionary<string, ListViewGroup> _groups = new Dictionary<string, ListViewGroup>();
        private readonly OS _platformType;

        private int refreshInterval = 500;
        
        public ProcessWindow(RemoteProcessController processApplication, OS platformType = OS.Windows)
        {
            InitializeComponent();
            this.processApplication = processApplication;
            this._platformType = platformType;
            this.processApplication.AppClosed += ProcessApplication_ApplicationClosed;
            
            // Linux下隐藏窗口管理标签页
            if (_platformType == OS.Linux)
            {
                HideWindowManagementTab();
            }
        }

        private void ProcessApplication_ApplicationClosed(object? sender, EventArgs e)
        {
            this.UI(() =>
            {
                this.Text = $"连接已断开!";
            });

        }

        /// <summary>
        /// 隐藏窗口管理标签页（Linux下使用）
        /// </summary>
        private void HideWindowManagementTab()
        {
            // 查找窗口管理标签页并移除
            TabPage windowTab = null;
            foreach (TabPage tab in tabControl1.TabPages)
            {
                if (tab.Text == "窗口管理")
                {
                    windowTab = tab;
                    break;
                }
            }
            
            if (windowTab != null)
            {
                tabControl1.TabPages.Remove(windowTab);
            }
        }

        private void SystemManager_Load(object sender, EventArgs e)
        {
            //this.processListView.Columns.Add("PID", 150);
            //this.processListView.Columns.Add("映像名称", 150);
            //this.processListView.Columns.Add("窗口标题", 150);
            //this.processListView.Columns.Add("窗口句柄", 100);
            //this.processListView.Columns.Add("内存", 100);
            //this.processListView.Columns.Add("线程数量", 100);
            //this.processListView.Columns.Add("会话标识", 100);
            //this.processListView.Columns.Add("用户名称", 100);
            //this.processListView.Columns.Add("文件位置", 300);

            systemInfo_Click(this, EventArgs.Empty);
            networkButton1_Click(this, EventArgs.Empty);

            Task.Run(async () =>
            {
                while (!workerSource.IsCancellationRequested)
                {
                    if (await processApplication.GetProceseAsync() is { } response)
                    {
                        this.Invoke(() =>
                        {
                            UpdateProcessItems(response.List.ToList());
                        });

                        // 只在Windows下获取窗口信息
                        if (_platformType == OS.Windows)
                        {
                            if (await processApplication.GetWindowsAsync() is { } winItems)
                            {
                                this.Invoke(() =>
                                {
                                    UpdateWindowItems(winItems.Windows.ToList());
                                });
                            }
                        }
                    }
                    await Task.Delay(refreshInterval);
                }
            });
        }

        private void UpdateWindowItems(List<WindowInformation> windowItems)
        {
            // Linux下不支持窗口管理
            if (_platformType == OS.Linux)
                return;
                
            var listViews = windowListView.Items.Cast<WindowViewItem>().ToList();

            //待移除项
            var removeItems = new Queue<WindowViewItem>();
            for (int i = 0; i < listViews.Count; i++)
            {
                var item = listViews[i];
                var index = windowItems.FindIndex(c => c.WindowHandle == item.Information.WindowHandle);

                if (index >= 0)
                {
                    var win = windowItems[index];
                    windowItems.RemoveAt(index);
                    item.Update(win);
                }
                else
                    removeItems.Enqueue(item);
            }

            foreach (var item in windowItems)
            {
                if (listViews.FindIndex(c => c.Information.WindowHandle == item.WindowHandle) == -1)
                {
                    var processItem = new WindowViewItem(item);
                    windowListView.Items.Add(processItem);
                }
            }

            for (int i = 0; i < removeItems.Count; i++)
            {
                var item = removeItems.Dequeue();
                item.Remove();
            }
        }

        private void UpdateProcessItems(List<ProcessInformation> processItems)
        {
            var listViews = processListView.Items.Cast<ProcessViewItem>().ToArray();

            if (!string.IsNullOrWhiteSpace(_searchName))
            {
                processItems = processItems.Where(c => c.ProcessName.Contains(_searchName, StringComparison.OrdinalIgnoreCase)).ToList();
            }
            //待移除进程项
            //var removeItems = new Queue<ProcessViewItem>();
            for (int i = 0; i < listViews.Length; i++)
            {
                var item = listViews[i];
                var processIndex = processItems.FindIndex(c => c.ProcessId == item.Information.ProcessId);

                if (processIndex >= 0)
                {
                    var process = processItems[processIndex];

                    item.Update(process);

                    processItems.RemoveAt(processIndex);
                }
                else
                {
                    item.Remove();
                    //removeItems.Enqueue(item);
                }
            }

            foreach (var item in processItems)
            {

                //if (removeItems.Count > 0)
                //{
                //    var processItem = removeItems.Dequeue();
                //    processItem.Update(item);
                //}
                //else
                {
                    var processItem = new ProcessViewItem(item);
                    processListView.Items.Add(processItem);
                }
            }

            //for (int i = 0; i < removeItems.Count; i++)
            //{
            //    var item = removeItems.Dequeue();
            //    item.Remove();
            //}

            m_proNum.Text = processListView.Items.Count.ToString();
        }

        private void SystemManagerFom_FormClosing(object sender, FormClosingEventArgs e)
        {
            _isExit = true;
            this.processApplication.AppClosed -= ProcessApplication_ApplicationClosed;
            this.workerSource?.Cancel();
            this.processApplication?.Close();
        }
        private bool _isExit = false;
        private void UI(Action action)
        {
            if (!_isExit)
                this.Invoke(action);
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            ListView.SelectedListViewItemCollection SelectItem = processListView.SelectedItems;
            for (int i = 0; i < SelectItem.Count; i++)
                processListView.Items[SelectItem[i].Index].Checked = true;

            var ids = new List<int>();
            foreach (ProcessViewItem item in processListView.Items)
            {
                if (item.Checked == true)
                    ids.Add(item.Information.ProcessId);

                item.Checked = false;
            }

            if (!ids.Any())
            {
                MessageBox.Show("请选择需要结束的进程!");
                return;
            }

            if (MessageBox.Show("确认要结束选中的进程吗?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                return;

            await processApplication.KillProcess(ids);
        }

        private async void 立即刷新ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (await processApplication.GetProceseAsync() is { } response)
            {
                this.UI(() => UpdateProcessItems(response.List));
            }
        }

        private void 正常ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            refreshInterval = 500;
        }

        private void 高ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            refreshInterval = 100;
        }

        private void 低ToolStripMenuItem_Click(object sender, EventArgs e)
        {

            refreshInterval = 1500;
        }
        private void 关闭窗口ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private async void networkButton1_Click(object sender, EventArgs e)
        {
            await LoadNetworkItems();
        }

        private async Task LoadNetworkItems()
        {
            if (await processApplication.GetNetworkItems() is { } tcplist)
            {
                if (!tcplist.IsOK)
                    return;

                lstConnections.Items.Clear();

                foreach (var con in tcplist.TcpConnections)
                {
                    string state = con.State.ToString();

                    ListViewItem lvi = new ListViewItem(new[]
                    {
                    con.ProcessName,
                    con.LocalAddress,
                    con.LocalPort.ToString(),
                    con.RemoteAddress,
                    con.RemotePort.ToString(),
                    state
                });

                    if (!_groups.ContainsKey(state))
                    {
                        // create new group if not exists already
                        ListViewGroup g = new ListViewGroup(state, state);
                        lstConnections.Groups.Add(g);
                        _groups.Add(state, g);
                    }

                    lvi.Group = lstConnections.Groups[state];
                    lstConnections.Items.Add(lvi);
                }
            }
        }

        private async void button3_Click(object sender, EventArgs e)
        {
            List<KillTcpConnectionItem> kills = new List<KillTcpConnectionItem>();
            foreach (ListViewItem lvi in lstConnections.SelectedItems)
            {
                kills.Add(new KillTcpConnectionItem()
                {
                    LocalAddress = lvi.SubItems[1].Text,
                    LocalPort = lvi.SubItems[2].Text,
                    RemoteAddress = lvi.SubItems[3].Text,
                    RemotePort = lvi.SubItems[4].Text
                });
            }
            await processApplication.KillNetworkItem(new KillTcpConnection
            {
                Kills = kills.ToArray()
            });
            await LoadNetworkItems();
        }
        private async void button7_Click(object sender, EventArgs e)
        {
            if (_platformType == OS.Linux)
            {
                MessageBox.Show("Linux系统不支持窗口管理功能", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ListView.SelectedListViewItemCollection SelectItem = windowListView.SelectedItems;
            for (int i = 0; i < SelectItem.Count; i++)
                windowListView.Items[SelectItem[i].Index].Checked = true;

            var ids = new List<int>();
            foreach (WindowViewItem item in windowListView.Items)
            {
                if (item.Checked == true)
                    ids.Add(item.Information.WindowHandle);

                item.Checked = false;
            }

            if (!ids.Any())
            {
                MessageBox.Show("请选择要关闭的窗口!");
                return;
            }

            if (MessageBox.Show("确认要执行该操作吗?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                return;

            await processApplication.CloseWindow(ids.ToArray());
        }

        /// <summary>
        /// 最大化
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void button5_Click(object sender, EventArgs e)
        {
            if (_platformType == OS.Linux)
            {
                MessageBox.Show("Linux系统不支持窗口管理功能", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ListView.SelectedListViewItemCollection SelectItem = windowListView.SelectedItems;
            for (int i = 0; i < SelectItem.Count; i++)
                windowListView.Items[SelectItem[i].Index].Checked = true;

            var ids = new List<int>();
            foreach (WindowViewItem item in windowListView.Items)
            {
                if (item.Checked == true)
                    ids.Add(item.Information.WindowHandle);

                item.Checked = false;
            }

            if (!ids.Any())
            {
                MessageBox.Show("请选择需要最大化的窗口!");
                return;
            }

            if (MessageBox.Show("确认要执行该操作吗?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                return;

            await processApplication.SetWindowState(ids.ToArray(), 1);
        }

        /// <summary>
        /// 最小化
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void button4_Click(object sender, EventArgs e)
        {
            if (_platformType == OS.Linux)
            {
                MessageBox.Show("Linux系统不支持窗口管理功能", "提示", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            ListView.SelectedListViewItemCollection SelectItem = windowListView.SelectedItems;
            for (int i = 0; i < SelectItem.Count; i++)
                windowListView.Items[SelectItem[i].Index].Checked = true;

            var ids = new List<int>();
            foreach (WindowViewItem item in windowListView.Items)
            {
                if (item.Checked == true)
                    ids.Add(item.Information.WindowHandle);

                item.Checked = false;
            }

            if (!ids.Any())
            {
                MessageBox.Show("请选择需要最小化的窗口!");
                return;
            }

            if (MessageBox.Show("确认要执行该操作吗?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                return;

            await processApplication.SetWindowState(ids.ToArray(), 0);
        }

        /// <summary>
        /// 系统信息刷新
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void systemInfo_Click(object sender, EventArgs e)
        {
            if (await processApplication.GetSystemInfo() is { } systemInfo)
            {
                if (!systemInfo.IsOK)
                    return;

                systemInfoList.Items.Clear();
                foreach (var item in systemInfo.SystemInfoItems)
                {
                    var lv = new ListViewItem();
                    lv.Text = item.ItemName;
                    lv.SubItems.Add(item.Value);
                    systemInfoList.Items.Add(lv);
                }
            }
        }
        //private List<ProcessViewItem> _searchItem = new();
        private string _searchName = string.Empty;
        private void textBox1_TextChanged(object sender, EventArgs e)
        {
            _searchName = search.Text;
            //foreach (var item in processListView.Items.Cast<ProcessViewItem>())
            //{
            //    _searchItem.Add(item);
            //}
            //processListView.Items.Clear();

            //foreach (var item in _searchItem.Where(c => c.Information.ProcessName.Contains(_searchName, StringComparison.OrdinalIgnoreCase)))
            //{
            //    processListView.Items.Add(item);
            //}
        }


    }
}