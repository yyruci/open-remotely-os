namespace RemotelyOS.Client
{
    partial class MainWindow
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainWindow));
            contextMenuStrip1 = new ContextMenuStrip(components);
            toolStripMenuItem5 = new ToolStripMenuItem();
            文件管理ToolStripMenuItem = new ToolStripMenuItem();
            反向代理ToolStripMenuItem = new ToolStripMenuItem();
            进程管理ToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem6 = new ToolStripMenuItem();
            键盘记录ToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            发布更新文件ToolStripMenuItem = new ToolStripMenuItem();
            toolStripMenuItem8 = new ToolStripMenuItem();
            发布更新命令ToolStripMenuItem = new ToolStripMenuItem();
            会话管理ToolStripMenuItem = new ToolStripMenuItem();
            卸载被控端ToolStripMenuItem = new ToolStripMenuItem();
            关闭计算机ToolStripMenuItem = new ToolStripMenuItem();
            重启计算机ToolStripMenuItem = new ToolStripMenuItem();
            注销ToolStripMenuItem = new ToolStripMenuItem();
            重启进程ToolStripMenuItem = new ToolStripMenuItem();
            设置备注ToolStripMenuItem = new ToolStripMenuItem();
            设置分组ToolStripMenuItem = new ToolStripMenuItem();
            发送消息ToolStripMenuItem = new ToolStripMenuItem();
            打开关闭屏幕墙ToolStripMenuItem = new ToolStripMenuItem();
            关闭屏幕墙ToolStripMenuItem = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            选择全部ToolStripMenuItem = new ToolStripMenuItem();
            打开屏幕墙ToolStripMenuItem = new ToolStripMenuItem();
            取消选择ToolStripMenuItem = new ToolStripMenuItem();
            screenWall = new FlowLayoutPanel();
            logtextBox = new TextBox();
            statusStrip1 = new StatusStrip();
            qun = new ToolStripStatusLabel();
            toolStripStatusLabel2 = new ToolStripStatusLabel();
            timeLabel = new ToolStripStatusLabel();
            meunGroups = new ToolStripDropDownButton();
            全部显示ToolStripMenuItem = new ToolStripMenuItem();
            toolStripDropDownButton1 = new ToolStripDropDownButton();
            刷新在线列表ToolStripMenuItem = new ToolStripMenuItem();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            machine_number = new ToolStripStatusLabel();
            splitContainer = new SplitContainer();
            panel1 = new Panel();
            viewInterval = new NumericUpDown();
            label3 = new Label();
            label2 = new Label();
            viewHTrackBar = new TrackBar();
            label1 = new Label();
            viewWTrackBar = new TrackBar();
            linkLabel1 = new LinkLabel();
            tabControl2 = new TabControl();
            tabPage6 = new TabPage();
            onlineListView = new ListView();
            columnHeader0 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            columnHeader12 = new ColumnHeader();
            columnHeader1 = new ColumnHeader();
            tabPage7 = new TabPage();
            menuStrip1 = new MenuStrip();
            系统设置ToolStripMenuItem = new ToolStripMenuItem();
            创建客户端ToolStripMenuItem = new ToolStripMenuItem();
            关于软件ToolStripMenuItem = new ToolStripMenuItem();
            官网ToolStripMenuItem = new ToolStripMenuItem();
            contextMenuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer).BeginInit();
            splitContainer.Panel1.SuspendLayout();
            splitContainer.Panel2.SuspendLayout();
            splitContainer.SuspendLayout();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)viewInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewHTrackBar).BeginInit();
            ((System.ComponentModel.ISupportInitialize)viewWTrackBar).BeginInit();
            tabControl2.SuspendLayout();
            tabPage6.SuspendLayout();
            tabPage7.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem5, 文件管理ToolStripMenuItem, 反向代理ToolStripMenuItem, 进程管理ToolStripMenuItem, toolStripMenuItem1, toolStripMenuItem2, toolStripMenuItem6, 键盘记录ToolStripMenuItem, toolStripMenuItem3, 会话管理ToolStripMenuItem, 设置备注ToolStripMenuItem, 设置分组ToolStripMenuItem, 发送消息ToolStripMenuItem, 打开关闭屏幕墙ToolStripMenuItem, 关闭屏幕墙ToolStripMenuItem, toolStripSeparator1, 选择全部ToolStripMenuItem, 打开屏幕墙ToolStripMenuItem, 取消选择ToolStripMenuItem });
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(137, 406);
            contextMenuStrip1.Opening += contextMenuStrip1_Opening;
            // 
            // toolStripMenuItem5
            // 
            toolStripMenuItem5.Name = "toolStripMenuItem5";
            toolStripMenuItem5.Size = new Size(136, 22);
            toolStripMenuItem5.Text = "远程桌面";
            toolStripMenuItem5.Click += toolStripMenuItem5_Click;
            // 
            // 文件管理ToolStripMenuItem
            // 
            文件管理ToolStripMenuItem.Name = "文件管理ToolStripMenuItem";
            文件管理ToolStripMenuItem.Size = new Size(136, 22);
            文件管理ToolStripMenuItem.Text = "文件管理";
            文件管理ToolStripMenuItem.Click += 文件管理ToolStripMenuItem_Click;
            // 
            // 反向代理ToolStripMenuItem
            // 
            反向代理ToolStripMenuItem.Name = "反向代理ToolStripMenuItem";
            反向代理ToolStripMenuItem.Size = new Size(136, 22);
            反向代理ToolStripMenuItem.Text = "反向代理";
            反向代理ToolStripMenuItem.Click += 反向代理ToolStripMenuItem_Click;
            // 
            // 进程管理ToolStripMenuItem
            // 
            进程管理ToolStripMenuItem.Name = "进程管理ToolStripMenuItem";
            进程管理ToolStripMenuItem.Size = new Size(136, 22);
            进程管理ToolStripMenuItem.Text = "进程管理";
            进程管理ToolStripMenuItem.Click += 进程管理ToolStripMenuItem_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(136, 22);
            toolStripMenuItem1.Text = "远程终端";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click_1;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(136, 22);
            toolStripMenuItem2.Text = "远程语音";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // toolStripMenuItem6
            // 
            toolStripMenuItem6.Name = "toolStripMenuItem6";
            toolStripMenuItem6.Size = new Size(136, 22);
            toolStripMenuItem6.Text = "注册表";
            toolStripMenuItem6.Click += toolStripMenuItem6_Click;
            // 
            // 键盘记录ToolStripMenuItem
            // 
            键盘记录ToolStripMenuItem.Name = "键盘记录ToolStripMenuItem";
            键盘记录ToolStripMenuItem.Size = new Size(136, 22);
            键盘记录ToolStripMenuItem.Text = "键盘记录";
            键盘记录ToolStripMenuItem.Visible = false;
            键盘记录ToolStripMenuItem.Click += 键盘记录ToolStripMenuItem_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.DropDownItems.AddRange(new ToolStripItem[] { 发布更新文件ToolStripMenuItem, toolStripMenuItem8, 发布更新命令ToolStripMenuItem });
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(136, 22);
            toolStripMenuItem3.Text = "远程更新";
            // 
            // 发布更新文件ToolStripMenuItem
            // 
            发布更新文件ToolStripMenuItem.Name = "发布更新文件ToolStripMenuItem";
            发布更新文件ToolStripMenuItem.Size = new Size(185, 22);
            发布更新文件ToolStripMenuItem.Text = "发布更新文件(Win)";
            发布更新文件ToolStripMenuItem.Click += 发布更新文件ToolStripMenuItem_Click;
            // 
            // toolStripMenuItem8
            // 
            toolStripMenuItem8.Name = "toolStripMenuItem8";
            toolStripMenuItem8.Size = new Size(185, 22);
            toolStripMenuItem8.Text = "发布更新文件(Linux)";
            toolStripMenuItem8.Click += toolStripMenuItem8_Click;
            // 
            // 发布更新命令ToolStripMenuItem
            // 
            发布更新命令ToolStripMenuItem.Name = "发布更新命令ToolStripMenuItem";
            发布更新命令ToolStripMenuItem.Size = new Size(185, 22);
            发布更新命令ToolStripMenuItem.Text = "发布更新命令";
            发布更新命令ToolStripMenuItem.Click += 发布更新命令ToolStripMenuItem_Click;
            // 
            // 会话管理ToolStripMenuItem
            // 
            会话管理ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 卸载被控端ToolStripMenuItem, 关闭计算机ToolStripMenuItem, 重启计算机ToolStripMenuItem, 注销ToolStripMenuItem, 重启进程ToolStripMenuItem });
            会话管理ToolStripMenuItem.Name = "会话管理ToolStripMenuItem";
            会话管理ToolStripMenuItem.Size = new Size(136, 22);
            会话管理ToolStripMenuItem.Text = "会话管理";
            // 
            // 卸载被控端ToolStripMenuItem
            // 
            卸载被控端ToolStripMenuItem.Name = "卸载被控端ToolStripMenuItem";
            卸载被控端ToolStripMenuItem.Size = new Size(136, 22);
            卸载被控端ToolStripMenuItem.Text = "卸载被控端";
            卸载被控端ToolStripMenuItem.Click += 卸载被控端ToolStripMenuItem_Click;
            // 
            // 关闭计算机ToolStripMenuItem
            // 
            关闭计算机ToolStripMenuItem.Name = "关闭计算机ToolStripMenuItem";
            关闭计算机ToolStripMenuItem.Size = new Size(136, 22);
            关闭计算机ToolStripMenuItem.Text = "关闭计算机";
            关闭计算机ToolStripMenuItem.Click += 关闭计算机ToolStripMenuItem_Click;
            // 
            // 重启计算机ToolStripMenuItem
            // 
            重启计算机ToolStripMenuItem.Name = "重启计算机ToolStripMenuItem";
            重启计算机ToolStripMenuItem.Size = new Size(136, 22);
            重启计算机ToolStripMenuItem.Text = "重启计算机";
            重启计算机ToolStripMenuItem.Click += 重启计算机ToolStripMenuItem_Click;
            // 
            // 注销ToolStripMenuItem
            // 
            注销ToolStripMenuItem.Name = "注销ToolStripMenuItem";
            注销ToolStripMenuItem.Size = new Size(136, 22);
            注销ToolStripMenuItem.Text = "注销";
            注销ToolStripMenuItem.Click += 注销ToolStripMenuItem_Click;
            // 
            // 重启进程ToolStripMenuItem
            // 
            重启进程ToolStripMenuItem.Name = "重启进程ToolStripMenuItem";
            重启进程ToolStripMenuItem.Size = new Size(136, 22);
            重启进程ToolStripMenuItem.Text = "重启进程";
            重启进程ToolStripMenuItem.Click += 重启进程ToolStripMenuItem_Click;
            // 
            // 设置备注ToolStripMenuItem
            // 
            设置备注ToolStripMenuItem.Name = "设置备注ToolStripMenuItem";
            设置备注ToolStripMenuItem.Size = new Size(136, 22);
            设置备注ToolStripMenuItem.Text = "设置备注";
            设置备注ToolStripMenuItem.Click += 设置备注ToolStripMenuItem_Click;
            // 
            // 设置分组ToolStripMenuItem
            // 
            设置分组ToolStripMenuItem.Name = "设置分组ToolStripMenuItem";
            设置分组ToolStripMenuItem.Size = new Size(136, 22);
            设置分组ToolStripMenuItem.Text = "设置分组";
            设置分组ToolStripMenuItem.Click += 设置分组ToolStripMenuItem_Click;
            // 
            // 发送消息ToolStripMenuItem
            // 
            发送消息ToolStripMenuItem.Name = "发送消息ToolStripMenuItem";
            发送消息ToolStripMenuItem.Size = new Size(136, 22);
            发送消息ToolStripMenuItem.Text = "发送消息";
            发送消息ToolStripMenuItem.Click += 发送消息ToolStripMenuItem_Click;
            // 
            // 打开关闭屏幕墙ToolStripMenuItem
            // 
            打开关闭屏幕墙ToolStripMenuItem.Name = "打开关闭屏幕墙ToolStripMenuItem";
            打开关闭屏幕墙ToolStripMenuItem.Size = new Size(136, 22);
            打开关闭屏幕墙ToolStripMenuItem.Text = "打开屏幕墙";
            打开关闭屏幕墙ToolStripMenuItem.Click += 打开关闭屏幕墙ToolStripMenuItem_Click;
            // 
            // 关闭屏幕墙ToolStripMenuItem
            // 
            关闭屏幕墙ToolStripMenuItem.Name = "关闭屏幕墙ToolStripMenuItem";
            关闭屏幕墙ToolStripMenuItem.Size = new Size(136, 22);
            关闭屏幕墙ToolStripMenuItem.Text = "关闭屏幕墙";
            关闭屏幕墙ToolStripMenuItem.Click += 关闭屏幕墙ToolStripMenuItem_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(133, 6);
            // 
            // 选择全部ToolStripMenuItem
            // 
            选择全部ToolStripMenuItem.Name = "选择全部ToolStripMenuItem";
            选择全部ToolStripMenuItem.Size = new Size(136, 22);
            选择全部ToolStripMenuItem.Text = "选择全部";
            // 
            // 打开屏幕墙ToolStripMenuItem
            // 
            打开屏幕墙ToolStripMenuItem.Name = "打开屏幕墙ToolStripMenuItem";
            打开屏幕墙ToolStripMenuItem.Size = new Size(136, 22);
            打开屏幕墙ToolStripMenuItem.Text = "打开屏幕墙";
            // 
            // 取消选择ToolStripMenuItem
            // 
            取消选择ToolStripMenuItem.Name = "取消选择ToolStripMenuItem";
            取消选择ToolStripMenuItem.Size = new Size(136, 22);
            取消选择ToolStripMenuItem.Text = "取消选择";
            // 
            // screenWall
            // 
            screenWall.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            screenWall.AutoScroll = true;
            screenWall.BackColor = Color.White;
            screenWall.Location = new Point(0, 0);
            screenWall.Name = "screenWall";
            screenWall.Size = new Size(1105, 371);
            screenWall.TabIndex = 0;
            // 
            // logtextBox
            // 
            logtextBox.Dock = DockStyle.Fill;
            logtextBox.Location = new Point(3, 3);
            logtextBox.Multiline = true;
            logtextBox.Name = "logtextBox";
            logtextBox.Size = new Size(1091, 221);
            logtextBox.TabIndex = 0;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { qun, toolStripStatusLabel2, timeLabel, meunGroups, toolStripDropDownButton1, toolStripStatusLabel1, machine_number });
            statusStrip1.Location = new Point(0, 689);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 11, 0);
            statusStrip1.Size = new Size(1105, 23);
            statusStrip1.TabIndex = 1;
            statusStrip1.Text = "statusStrip1";
            // 
            // qun
            // 
            qun.Name = "qun";
            qun.Size = new Size(106, 18);
            qun.Text = "QQ群:893167225";
            // 
            // toolStripStatusLabel2
            // 
            toolStripStatusLabel2.Name = "toolStripStatusLabel2";
            toolStripStatusLabel2.Size = new Size(59, 18);
            toolStripStatusLabel2.Text = "启动时间:";
            // 
            // timeLabel
            // 
            timeLabel.Name = "timeLabel";
            timeLabel.Size = new Size(85, 18);
            timeLabel.Text = "2024 1月11日";
            // 
            // meunGroups
            // 
            meunGroups.DisplayStyle = ToolStripItemDisplayStyle.Text;
            meunGroups.DropDownItems.AddRange(new ToolStripItem[] { 全部显示ToolStripMenuItem });
            meunGroups.Image = (Image)resources.GetObject("meunGroups.Image");
            meunGroups.ImageTransparentColor = Color.Magenta;
            meunGroups.Name = "meunGroups";
            meunGroups.Size = new Size(45, 21);
            meunGroups.Text = "分组";
            meunGroups.DropDownItemClicked += meunGroups_DropDownItemClicked;
            // 
            // 全部显示ToolStripMenuItem
            // 
            全部显示ToolStripMenuItem.Name = "全部显示ToolStripMenuItem";
            全部显示ToolStripMenuItem.Size = new Size(124, 22);
            全部显示ToolStripMenuItem.Text = "全部显示";
            全部显示ToolStripMenuItem.Click += 全部显示ToolStripMenuItem_Click;
            // 
            // toolStripDropDownButton1
            // 
            toolStripDropDownButton1.DisplayStyle = ToolStripItemDisplayStyle.Text;
            toolStripDropDownButton1.DropDownItems.AddRange(new ToolStripItem[] { 刷新在线列表ToolStripMenuItem });
            toolStripDropDownButton1.Image = (Image)resources.GetObject("toolStripDropDownButton1.Image");
            toolStripDropDownButton1.ImageTransparentColor = Color.Magenta;
            toolStripDropDownButton1.Name = "toolStripDropDownButton1";
            toolStripDropDownButton1.Size = new Size(69, 21);
            toolStripDropDownButton1.Text = "其他操作";
            // 
            // 刷新在线列表ToolStripMenuItem
            // 
            刷新在线列表ToolStripMenuItem.Name = "刷新在线列表ToolStripMenuItem";
            刷新在线列表ToolStripMenuItem.Size = new Size(148, 22);
            刷新在线列表ToolStripMenuItem.Text = "刷新在线列表";
            刷新在线列表ToolStripMenuItem.Click += 刷新在线列表ToolStripMenuItem_Click;
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(59, 18);
            toolStripStatusLabel1.Text = "主机数量:";
            // 
            // machine_number
            // 
            machine_number.Name = "machine_number";
            machine_number.Size = new Size(15, 18);
            machine_number.Text = "0";
            // 
            // splitContainer
            // 
            splitContainer.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            splitContainer.Location = new Point(0, 28);
            splitContainer.Name = "splitContainer";
            splitContainer.Orientation = Orientation.Horizontal;
            // 
            // splitContainer.Panel1
            // 
            splitContainer.Panel1.Controls.Add(panel1);
            splitContainer.Panel1.Controls.Add(screenWall);
            // 
            // splitContainer.Panel2
            // 
            splitContainer.Panel2.Controls.Add(tabControl2);
            splitContainer.Size = new Size(1105, 658);
            splitContainer.SplitterDistance = 397;
            splitContainer.TabIndex = 2;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = Color.White;
            panel1.Controls.Add(viewInterval);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(viewHTrackBar);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(viewWTrackBar);
            panel1.Controls.Add(linkLabel1);
            panel1.Location = new Point(0, 371);
            panel1.Name = "panel1";
            panel1.Size = new Size(1105, 25);
            panel1.TabIndex = 1;
            // 
            // viewInterval
            // 
            viewInterval.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            viewInterval.Location = new Point(709, 1);
            viewInterval.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            viewInterval.Minimum = new decimal(new int[] { 200, 0, 0, 0 });
            viewInterval.Name = "viewInterval";
            viewInterval.Size = new Size(75, 23);
            viewInterval.TabIndex = 6;
            viewInterval.Value = new decimal(new int[] { 1500, 0, 0, 0 });
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Location = new Point(659, 3);
            label3.Name = "label3";
            label3.Size = new Size(44, 17);
            label3.TabIndex = 5;
            label3.Text = "刷新：";
            // 
            // label2
            // 
            label2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label2.AutoSize = true;
            label2.Location = new Point(797, 4);
            label2.Name = "label2";
            label2.Size = new Size(32, 17);
            label2.TabIndex = 4;
            label2.Text = "高：";
            // 
            // viewHTrackBar
            // 
            viewHTrackBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            viewHTrackBar.AutoSize = false;
            viewHTrackBar.Location = new Point(823, 3);
            viewHTrackBar.Maximum = 1000;
            viewHTrackBar.Name = "viewHTrackBar";
            viewHTrackBar.Size = new Size(104, 19);
            viewHTrackBar.TabIndex = 3;
            viewHTrackBar.TickFrequency = 100;
            viewHTrackBar.TickStyle = TickStyle.None;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Location = new Point(933, 4);
            label1.Name = "label1";
            label1.Size = new Size(32, 17);
            label1.TabIndex = 2;
            label1.Text = "宽：";
            // 
            // viewWTrackBar
            // 
            viewWTrackBar.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            viewWTrackBar.AutoSize = false;
            viewWTrackBar.Location = new Point(959, 3);
            viewWTrackBar.Maximum = 1000;
            viewWTrackBar.Name = "viewWTrackBar";
            viewWTrackBar.Size = new Size(104, 19);
            viewWTrackBar.TabIndex = 1;
            viewWTrackBar.TickFrequency = 100;
            viewWTrackBar.TickStyle = TickStyle.None;
            // 
            // linkLabel1
            // 
            linkLabel1.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            linkLabel1.AutoSize = true;
            linkLabel1.Location = new Point(1069, 4);
            linkLabel1.Name = "linkLabel1";
            linkLabel1.Size = new Size(32, 17);
            linkLabel1.TabIndex = 0;
            linkLabel1.TabStop = true;
            linkLabel1.Text = "设置";
            linkLabel1.LinkClicked += linkLabel1_LinkClicked;
            // 
            // tabControl2
            // 
            tabControl2.Alignment = TabAlignment.Bottom;
            tabControl2.Controls.Add(tabPage6);
            tabControl2.Controls.Add(tabPage7);
            tabControl2.Dock = DockStyle.Fill;
            tabControl2.Location = new Point(0, 0);
            tabControl2.Name = "tabControl2";
            tabControl2.SelectedIndex = 0;
            tabControl2.Size = new Size(1105, 257);
            tabControl2.TabIndex = 3;
            // 
            // tabPage6
            // 
            tabPage6.Controls.Add(onlineListView);
            tabPage6.Location = new Point(4, 4);
            tabPage6.Name = "tabPage6";
            tabPage6.Padding = new Padding(3);
            tabPage6.Size = new Size(1097, 227);
            tabPage6.TabIndex = 0;
            tabPage6.Text = "在线列表";
            tabPage6.UseVisualStyleBackColor = true;
            // 
            // onlineListView
            // 
            onlineListView.Columns.AddRange(new ColumnHeader[] { columnHeader0, columnHeader2, columnHeader8, columnHeader3, columnHeader4, columnHeader5, columnHeader6, columnHeader7, columnHeader9, columnHeader12, columnHeader1 });
            onlineListView.ContextMenuStrip = contextMenuStrip1;
            onlineListView.Dock = DockStyle.Fill;
            onlineListView.FullRowSelect = true;
            onlineListView.Location = new Point(3, 3);
            onlineListView.Margin = new Padding(2, 3, 2, 3);
            onlineListView.Name = "onlineListView";
            onlineListView.Size = new Size(1091, 221);
            onlineListView.TabIndex = 2;
            onlineListView.UseCompatibleStateImageBehavior = false;
            onlineListView.View = View.Details;
            onlineListView.ColumnClick += onlineListView_ColumnClick;
            // 
            // columnHeader0
            // 
            columnHeader0.Text = "地理";
            columnHeader0.Width = 100;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "IP";
            columnHeader2.Width = 100;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "计算机";
            columnHeader8.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "用户名";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "安装版本";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "系统版本";
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "连接时间";
            columnHeader6.Width = 100;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "备注";
            columnHeader7.Width = 100;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "分组";
            columnHeader9.Width = 100;
            // 
            // columnHeader12
            // 
            columnHeader12.Text = "屏幕视图";
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "运行应用";
            columnHeader1.Width = 100;
            // 
            // tabPage7
            // 
            tabPage7.Controls.Add(logtextBox);
            tabPage7.Location = new Point(4, 4);
            tabPage7.Name = "tabPage7";
            tabPage7.Padding = new Padding(3);
            tabPage7.Size = new Size(1097, 227);
            tabPage7.TabIndex = 1;
            tabPage7.Text = "运行日志";
            tabPage7.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { 系统设置ToolStripMenuItem, 创建客户端ToolStripMenuItem, 关于软件ToolStripMenuItem, 官网ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1105, 25);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // 系统设置ToolStripMenuItem
            // 
            系统设置ToolStripMenuItem.Name = "系统设置ToolStripMenuItem";
            系统设置ToolStripMenuItem.Size = new Size(68, 21);
            系统设置ToolStripMenuItem.Text = "系统设置";
            系统设置ToolStripMenuItem.Click += 系统设置ToolStripMenuItem_Click;
            // 
            // 创建客户端ToolStripMenuItem
            // 
            创建客户端ToolStripMenuItem.Name = "创建客户端ToolStripMenuItem";
            创建客户端ToolStripMenuItem.Size = new Size(80, 21);
            创建客户端ToolStripMenuItem.Text = "创建客户端";
            创建客户端ToolStripMenuItem.Click += 创建客户端ToolStripMenuItem_Click;
            // 
            // 关于软件ToolStripMenuItem
            // 
            关于软件ToolStripMenuItem.Name = "关于软件ToolStripMenuItem";
            关于软件ToolStripMenuItem.Size = new Size(68, 21);
            关于软件ToolStripMenuItem.Text = "关于软件";
            关于软件ToolStripMenuItem.Click += 关于软件ToolStripMenuItem_Click;
            // 
            // 官网ToolStripMenuItem
            // 
            官网ToolStripMenuItem.Name = "官网ToolStripMenuItem";
            官网ToolStripMenuItem.Size = new Size(115, 21);
            官网ToolStripMenuItem.Text = "RemotelyOS官网";
            官网ToolStripMenuItem.Click += 官网ToolStripMenuItem_Click;
            // 
            // MainWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1105, 712);
            Controls.Add(splitContainer);
            Controls.Add(statusStrip1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2, 3, 2, 3);
            Name = "MainWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "RemotelyOS企业计算机管理系统 1.0";
            Load += MainWindow_Load;
            contextMenuStrip1.ResumeLayout(false);
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            splitContainer.Panel1.ResumeLayout(false);
            splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer).EndInit();
            splitContainer.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)viewInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewHTrackBar).EndInit();
            ((System.ComponentModel.ISupportInitialize)viewWTrackBar).EndInit();
            tabControl2.ResumeLayout(false);
            tabPage6.ResumeLayout(false);
            tabPage7.ResumeLayout(false);
            tabPage7.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private StatusStrip statusStrip1;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem 文件管理ToolStripMenuItem;
        private ToolStripMenuItem 反向代理ToolStripMenuItem;
        private ToolStripMenuItem 进程管理ToolStripMenuItem;
        private ToolStripMenuItem 键盘记录ToolStripMenuItem;
        private TextBox logtextBox;
        private TextBox textBox4;
        private Label label12;
        private NumericUpDown numericUpDown2;
        private Button button4;
        private ToolStripMenuItem 会话管理ToolStripMenuItem;
        private ToolStripMenuItem 卸载被控端ToolStripMenuItem;
        private ToolStripMenuItem 关闭计算机ToolStripMenuItem;
        private ToolStripMenuItem 重启计算机ToolStripMenuItem;
        private ToolStripMenuItem 注销ToolStripMenuItem;
        private ToolStripMenuItem 设置备注ToolStripMenuItem;
        private ToolStripMenuItem 设置分组ToolStripMenuItem;
        private ToolStripMenuItem 发送消息ToolStripMenuItem;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripMenuItem 选择全部ToolStripMenuItem;
        private ToolStripMenuItem 取消选择ToolStripMenuItem;
        private ToolStripStatusLabel toolStripStatusLabel1;
        private ToolStripStatusLabel machine_number;
        private ToolStripDropDownButton meunGroups;
        private ToolStripDropDownButton toolStripDropDownButton1;
        private ToolStripMenuItem 刷新在线列表ToolStripMenuItem;
        private ToolStripStatusLabel timeLabel;
        private ToolStripStatusLabel toolStripStatusLabel2;
        private ToolStripMenuItem 全部显示ToolStripMenuItem;
        private FlowLayoutPanel screenWall;
        private ToolStripMenuItem 打开关闭屏幕墙ToolStripMenuItem;
        private ToolStripMenuItem 关闭屏幕墙ToolStripMenuItem;
        private SplitContainer splitContainer;
        private TabControl tabControl2;
        private TabPage tabPage6;
        private TabPage tabPage7;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem 系统设置ToolStripMenuItem;
        private ToolStripMenuItem 创建客户端ToolStripMenuItem;
        private ToolStripMenuItem 关于软件ToolStripMenuItem;
        private Panel panel1;
        private TrackBar viewWTrackBar;
        private LinkLabel linkLabel1;
        private Label label2;
        private TrackBar viewHTrackBar;
        private Label label1;
        private Label label3;
        private NumericUpDown viewInterval;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem 发布更新文件ToolStripMenuItem;
        private ToolStripMenuItem 发布更新命令ToolStripMenuItem;
        private ToolStripMenuItem 重启进程ToolStripMenuItem;
        private ListView onlineListView;
        private ColumnHeader columnHeader0;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader12;
        private ColumnHeader columnHeader1;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem 打开屏幕墙ToolStripMenuItem;
        private ToolStripMenuItem toolStripMenuItem8;
        private ToolStripMenuItem 官网ToolStripMenuItem;
        private ToolStripStatusLabel qun;
    }
}