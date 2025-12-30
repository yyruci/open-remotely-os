
using RemotelyOS.Client.Simple.UserControls;

namespace RemotelyOS.Client
{
    partial class RemoteFileWindow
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
            label1 = new Label();
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            locallistView = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader9 = new ColumnHeader();
            localContextMenuStrip = new ContextMenuStrip(components);
            运行ToolStripMenuItem = new ToolStripMenuItem();
            发送ToolStripMenuItem = new ToolStripMenuItem();
            删除ToolStripMenuItem = new ToolStripMenuItem();
            重命名ToolStripMenuItem = new ToolStripMenuItem();
            新建目录ToolStripMenuItem = new ToolStripMenuItem();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            transferlistView = new UListView();
            columnHeader8 = new ColumnHeader();
            columnHeader10 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            columnHeader12 = new ColumnHeader();
            columnHeader13 = new ColumnHeader();
            columnHeader14 = new ColumnHeader();
            columnHeader15 = new ColumnHeader();
            transferContextMenuStrip = new ContextMenuStrip(components);
            取消传输ToolStripMenuItem = new ToolStripMenuItem();
            tabPage2 = new TabPage();
            logTextBox = new TextBox();
            remotelistView = new ListView();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            columnHeader7 = new ColumnHeader();
            remoteContextMenuStrip = new ContextMenuStrip(components);
            运行ToolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem4 = new ToolStripMenuItem();
            toolStripMenuItem1 = new ToolStripMenuItem();
            toolStripMenuItem2 = new ToolStripMenuItem();
            toolStripMenuItem3 = new ToolStripMenuItem();
            新建目录ToolStripMenuItem1 = new ToolStripMenuItem();
            复制ToolStripMenuItem = new ToolStripMenuItem();
            剪切ToolStripMenuItem = new ToolStripMenuItem();
            粘贴ToolStripMenuItem = new ToolStripMenuItem();
            button4 = new Button();
            button5 = new Button();
            button6 = new Button();
            label2 = new Label();
            localMessage = new Label();
            remoteMessage = new Label();
            localURL = new ComboBox();
            remoteURL = new ComboBox();
            panel1 = new Panel();
            panel2 = new Panel();
            splitContainer1 = new SplitContainer();
            splitContainer2 = new SplitContainer();
            localContextMenuStrip.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            transferContextMenuStrip.SuspendLayout();
            tabPage2.SuspendLayout();
            remoteContextMenuStrip.SuspendLayout();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer1).BeginInit();
            splitContainer1.Panel1.SuspendLayout();
            splitContainer1.Panel2.SuspendLayout();
            splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)splitContainer2).BeginInit();
            splitContainer2.Panel1.SuspendLayout();
            splitContainer2.Panel2.SuspendLayout();
            splitContainer2.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(16, 13);
            label1.Margin = new Padding(2, 0, 2, 0);
            label1.Name = "label1";
            label1.Size = new Size(68, 17);
            label1.TabIndex = 0;
            label1.Text = "本地计算机";
            // 
            // button1
            // 
            button1.Location = new Point(16, 38);
            button1.Margin = new Padding(2, 3, 2, 3);
            button1.Name = "button1";
            button1.Size = new Size(54, 26);
            button1.TabIndex = 1;
            button1.Text = "首页";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(75, 38);
            button2.Margin = new Padding(2, 3, 2, 3);
            button2.Name = "button2";
            button2.Size = new Size(54, 26);
            button2.TabIndex = 2;
            button2.Text = "上一级";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button3.Location = new Point(459, 39);
            button3.Margin = new Padding(2, 3, 2, 3);
            button3.Name = "button3";
            button3.Size = new Size(54, 26);
            button3.TabIndex = 4;
            button3.Text = "刷新";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button_Click;
            // 
            // locallistView
            // 
            locallistView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            locallistView.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader9 });
            locallistView.ContextMenuStrip = localContextMenuStrip;
            locallistView.FullRowSelect = true;
            locallistView.Location = new Point(16, 70);
            locallistView.Margin = new Padding(2, 3, 2, 3);
            locallistView.Name = "locallistView";
            locallistView.Size = new Size(497, 387);
            locallistView.TabIndex = 5;
            locallistView.UseCompatibleStateImageBehavior = false;
            locallistView.View = View.Details;
            locallistView.SelectedIndexChanged += locallistView_SelectedIndexChanged;
            locallistView.DoubleClick += locallistView_DoubleClick;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "名称";
            columnHeader1.Width = 150;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "大小";
            columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "类型";
            columnHeader3.Width = 100;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "已修改";
            columnHeader9.Width = 150;
            // 
            // localContextMenuStrip
            // 
            localContextMenuStrip.ImageScalingSize = new Size(20, 20);
            localContextMenuStrip.Items.AddRange(new ToolStripItem[] { 运行ToolStripMenuItem, 发送ToolStripMenuItem, 删除ToolStripMenuItem, 重命名ToolStripMenuItem, 新建目录ToolStripMenuItem });
            localContextMenuStrip.Name = "localContextMenuStrip";
            localContextMenuStrip.Size = new Size(125, 114);
            // 
            // 运行ToolStripMenuItem
            // 
            运行ToolStripMenuItem.Name = "运行ToolStripMenuItem";
            运行ToolStripMenuItem.Size = new Size(124, 22);
            运行ToolStripMenuItem.Text = "运行";
            运行ToolStripMenuItem.Click += 运行ToolStripMenuItem_Click;
            // 
            // 发送ToolStripMenuItem
            // 
            发送ToolStripMenuItem.Name = "发送ToolStripMenuItem";
            发送ToolStripMenuItem.Size = new Size(124, 22);
            发送ToolStripMenuItem.Text = "发送";
            发送ToolStripMenuItem.Click += 发送ToolStripMenuItem_Click;
            // 
            // 删除ToolStripMenuItem
            // 
            删除ToolStripMenuItem.Name = "删除ToolStripMenuItem";
            删除ToolStripMenuItem.Size = new Size(124, 22);
            删除ToolStripMenuItem.Text = "删除";
            删除ToolStripMenuItem.Click += 删除ToolStripMenuItem_Click;
            // 
            // 重命名ToolStripMenuItem
            // 
            重命名ToolStripMenuItem.Name = "重命名ToolStripMenuItem";
            重命名ToolStripMenuItem.Size = new Size(124, 22);
            重命名ToolStripMenuItem.Text = "重命名";
            重命名ToolStripMenuItem.Click += 重命名ToolStripMenuItem_Click;
            // 
            // 新建目录ToolStripMenuItem
            // 
            新建目录ToolStripMenuItem.Name = "新建目录ToolStripMenuItem";
            新建目录ToolStripMenuItem.Size = new Size(124, 22);
            新建目录ToolStripMenuItem.Text = "新建目录";
            新建目录ToolStripMenuItem.Click += 新建目录ToolStripMenuItem_Click;
            // 
            // tabControl1
            // 
            tabControl1.Alignment = TabAlignment.Bottom;
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Margin = new Padding(2, 3, 2, 3);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1085, 218);
            tabControl1.TabIndex = 6;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(transferlistView);
            tabPage1.Location = new Point(4, 4);
            tabPage1.Margin = new Padding(2, 3, 2, 3);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(2, 3, 2, 3);
            tabPage1.Size = new Size(1077, 188);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "传输列表";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // transferlistView
            // 
            transferlistView.BorderStyle = BorderStyle.None;
            transferlistView.Columns.AddRange(new ColumnHeader[] { columnHeader8, columnHeader10, columnHeader11, columnHeader12, columnHeader13, columnHeader14, columnHeader15 });
            transferlistView.ContextMenuStrip = transferContextMenuStrip;
            transferlistView.Dock = DockStyle.Fill;
            transferlistView.FullRowSelect = true;
            transferlistView.Location = new Point(2, 3);
            transferlistView.Margin = new Padding(2, 3, 2, 3);
            transferlistView.Name = "transferlistView";
            transferlistView.OwnerDraw = true;
            transferlistView.ProgressColumnIndex = -1;
            transferlistView.Size = new Size(1073, 182);
            transferlistView.TabIndex = 17;
            transferlistView.UseCompatibleStateImageBehavior = false;
            transferlistView.UseWindowsThemStyle = true;
            transferlistView.View = View.Details;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "名称";
            columnHeader8.Width = 300;
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "大小";
            columnHeader10.Width = 100;
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "已传输";
            columnHeader11.Width = 100;
            // 
            // columnHeader12
            // 
            columnHeader12.Text = "已耗时";
            columnHeader12.Width = 150;
            // 
            // columnHeader13
            // 
            columnHeader13.Text = "速度";
            columnHeader13.Width = 100;
            // 
            // columnHeader14
            // 
            columnHeader14.Text = "进度";
            columnHeader14.Width = 200;
            // 
            // columnHeader15
            // 
            columnHeader15.Text = "状态";
            columnHeader15.Width = 100;
            // 
            // transferContextMenuStrip
            // 
            transferContextMenuStrip.ImageScalingSize = new Size(20, 20);
            transferContextMenuStrip.Items.AddRange(new ToolStripItem[] { 取消传输ToolStripMenuItem });
            transferContextMenuStrip.Name = "transferContextMenuStrip";
            transferContextMenuStrip.Size = new Size(125, 26);
            // 
            // 取消传输ToolStripMenuItem
            // 
            取消传输ToolStripMenuItem.Name = "取消传输ToolStripMenuItem";
            取消传输ToolStripMenuItem.Size = new Size(124, 22);
            取消传输ToolStripMenuItem.Text = "取消传输";
            取消传输ToolStripMenuItem.Click += 取消传输ToolStripMenuItem_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(logTextBox);
            tabPage2.Location = new Point(4, 4);
            tabPage2.Margin = new Padding(2, 3, 2, 3);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(2, 3, 2, 3);
            tabPage2.Size = new Size(1077, 188);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "传输日志";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // logTextBox
            // 
            logTextBox.Dock = DockStyle.Fill;
            logTextBox.Location = new Point(2, 3);
            logTextBox.Margin = new Padding(2, 3, 2, 3);
            logTextBox.Multiline = true;
            logTextBox.Name = "logTextBox";
            logTextBox.Size = new Size(1073, 182);
            logTextBox.TabIndex = 0;
            // 
            // remotelistView
            // 
            remotelistView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            remotelistView.Columns.AddRange(new ColumnHeader[] { columnHeader4, columnHeader5, columnHeader6, columnHeader7 });
            remotelistView.ContextMenuStrip = remoteContextMenuStrip;
            remotelistView.FullRowSelect = true;
            remotelistView.Location = new Point(14, 70);
            remotelistView.Margin = new Padding(2, 3, 2, 3);
            remotelistView.Name = "remotelistView";
            remotelistView.Size = new Size(527, 387);
            remotelistView.TabIndex = 12;
            remotelistView.UseCompatibleStateImageBehavior = false;
            remotelistView.View = View.Details;
            remotelistView.SelectedIndexChanged += remotelistView_SelectedIndexChanged;
            remotelistView.DoubleClick += remotelistView_DoubleClick;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "名称";
            columnHeader4.Width = 150;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "大小";
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "类型";
            columnHeader6.Width = 100;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "已修改";
            columnHeader7.Width = 150;
            // 
            // remoteContextMenuStrip
            // 
            remoteContextMenuStrip.ImageScalingSize = new Size(20, 20);
            remoteContextMenuStrip.Items.AddRange(new ToolStripItem[] { 运行ToolStripMenuItem1, toolStripMenuItem4, toolStripMenuItem1, toolStripMenuItem2, toolStripMenuItem3, 新建目录ToolStripMenuItem1, 复制ToolStripMenuItem, 剪切ToolStripMenuItem, 粘贴ToolStripMenuItem });
            remoteContextMenuStrip.Name = "localContextMenuStrip";
            remoteContextMenuStrip.Size = new Size(125, 202);
            // 
            // 运行ToolStripMenuItem1
            // 
            运行ToolStripMenuItem1.Name = "运行ToolStripMenuItem1";
            运行ToolStripMenuItem1.Size = new Size(124, 22);
            运行ToolStripMenuItem1.Text = "运行";
            运行ToolStripMenuItem1.Click += 运行ToolStripMenuItem1_Click;
            // 
            // toolStripMenuItem4
            // 
            toolStripMenuItem4.Name = "toolStripMenuItem4";
            toolStripMenuItem4.Size = new Size(124, 22);
            toolStripMenuItem4.Text = "后台运行";
            toolStripMenuItem4.Click += toolStripMenuItem4_Click;
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(124, 22);
            toolStripMenuItem1.Text = "发送";
            toolStripMenuItem1.Click += toolStripMenuItem1_Click;
            // 
            // toolStripMenuItem2
            // 
            toolStripMenuItem2.Name = "toolStripMenuItem2";
            toolStripMenuItem2.Size = new Size(124, 22);
            toolStripMenuItem2.Text = "删除";
            toolStripMenuItem2.Click += toolStripMenuItem2_Click;
            // 
            // toolStripMenuItem3
            // 
            toolStripMenuItem3.Name = "toolStripMenuItem3";
            toolStripMenuItem3.Size = new Size(124, 22);
            toolStripMenuItem3.Text = "重命名";
            toolStripMenuItem3.Click += toolStripMenuItem3_Click;
            // 
            // 新建目录ToolStripMenuItem1
            // 
            新建目录ToolStripMenuItem1.Name = "新建目录ToolStripMenuItem1";
            新建目录ToolStripMenuItem1.Size = new Size(124, 22);
            新建目录ToolStripMenuItem1.Text = "新建目录";
            新建目录ToolStripMenuItem1.Click += 新建目录ToolStripMenuItem1_Click;
            // 
            // 复制ToolStripMenuItem
            // 
            复制ToolStripMenuItem.Name = "复制ToolStripMenuItem";
            复制ToolStripMenuItem.Size = new Size(124, 22);
            复制ToolStripMenuItem.Text = "复制";
            复制ToolStripMenuItem.Click += 复制ToolStripMenuItem_Click;
            // 
            // 剪切ToolStripMenuItem
            // 
            剪切ToolStripMenuItem.Name = "剪切ToolStripMenuItem";
            剪切ToolStripMenuItem.Size = new Size(124, 22);
            剪切ToolStripMenuItem.Text = "剪切";
            剪切ToolStripMenuItem.Click += 剪切ToolStripMenuItem_Click;
            // 
            // 粘贴ToolStripMenuItem
            // 
            粘贴ToolStripMenuItem.Name = "粘贴ToolStripMenuItem";
            粘贴ToolStripMenuItem.Size = new Size(124, 22);
            粘贴ToolStripMenuItem.Text = "粘贴";
            粘贴ToolStripMenuItem.Click += 粘贴ToolStripMenuItem_Click;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            button4.Location = new Point(487, 38);
            button4.Margin = new Padding(2, 3, 2, 3);
            button4.Name = "button4";
            button4.Size = new Size(54, 26);
            button4.TabIndex = 11;
            button4.Text = "刷新";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // button5
            // 
            button5.Location = new Point(72, 38);
            button5.Margin = new Padding(2, 3, 2, 3);
            button5.Name = "button5";
            button5.Size = new Size(54, 26);
            button5.TabIndex = 9;
            button5.Text = "上一级";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button6
            // 
            button6.Location = new Point(14, 38);
            button6.Margin = new Padding(2, 3, 2, 3);
            button6.Name = "button6";
            button6.Size = new Size(54, 26);
            button6.TabIndex = 8;
            button6.Text = "首页";
            button6.UseVisualStyleBackColor = true;
            button6.Click += button6_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(14, 13);
            label2.Margin = new Padding(2, 0, 2, 0);
            label2.Name = "label2";
            label2.Size = new Size(68, 17);
            label2.TabIndex = 7;
            label2.Text = "远端计算机";
            // 
            // localMessage
            // 
            localMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            localMessage.AutoSize = true;
            localMessage.Location = new Point(16, 463);
            localMessage.Margin = new Padding(2, 0, 2, 0);
            localMessage.Name = "localMessage";
            localMessage.Size = new Size(87, 17);
            localMessage.TabIndex = 13;
            localMessage.Text = "0个文件被选定";
            // 
            // remoteMessage
            // 
            remoteMessage.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            remoteMessage.AutoSize = true;
            remoteMessage.Location = new Point(14, 463);
            remoteMessage.Margin = new Padding(2, 0, 2, 0);
            remoteMessage.Name = "remoteMessage";
            remoteMessage.Size = new Size(87, 17);
            remoteMessage.TabIndex = 14;
            remoteMessage.Text = "0个文件被选定";
            // 
            // localURL
            // 
            localURL.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            localURL.FormattingEnabled = true;
            localURL.Location = new Point(135, 39);
            localURL.Margin = new Padding(2, 3, 2, 3);
            localURL.Name = "localURL";
            localURL.Size = new Size(320, 25);
            localURL.TabIndex = 15;
            localURL.SelectedIndexChanged += localURL_SelectedIndexChanged;
            // 
            // remoteURL
            // 
            remoteURL.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            remoteURL.FormattingEnabled = true;
            remoteURL.Location = new Point(130, 39);
            remoteURL.Margin = new Padding(2, 3, 2, 3);
            remoteURL.Name = "remoteURL";
            remoteURL.Size = new Size(353, 25);
            remoteURL.TabIndex = 16;
            remoteURL.SelectedIndexChanged += remoteURL_SelectedIndexChanged;
            // 
            // panel1
            // 
            panel1.Controls.Add(label1);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(button3);
            panel1.Controls.Add(locallistView);
            panel1.Controls.Add(localURL);
            panel1.Controls.Add(localMessage);
            panel1.Dock = DockStyle.Fill;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(525, 487);
            panel1.TabIndex = 0;
            // 
            // panel2
            // 
            panel2.Controls.Add(label2);
            panel2.Controls.Add(button6);
            panel2.Controls.Add(button5);
            panel2.Controls.Add(button4);
            panel2.Controls.Add(remoteURL);
            panel2.Controls.Add(remotelistView);
            panel2.Controls.Add(remoteMessage);
            panel2.Dock = DockStyle.Fill;
            panel2.Location = new Point(0, 0);
            panel2.Name = "panel2";
            panel2.Size = new Size(556, 487);
            panel2.TabIndex = 1;
            // 
            // splitContainer1
            // 
            splitContainer1.Dock = DockStyle.Fill;
            splitContainer1.Location = new Point(0, 0);
            splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            splitContainer1.Panel1.Controls.Add(panel1);
            // 
            // splitContainer1.Panel2
            // 
            splitContainer1.Panel2.Controls.Add(panel2);
            splitContainer1.Size = new Size(1085, 487);
            splitContainer1.SplitterDistance = 525;
            splitContainer1.TabIndex = 7;
            // 
            // splitContainer2
            // 
            splitContainer2.Dock = DockStyle.Fill;
            splitContainer2.Location = new Point(0, 0);
            splitContainer2.Name = "splitContainer2";
            splitContainer2.Orientation = Orientation.Horizontal;
            // 
            // splitContainer2.Panel1
            // 
            splitContainer2.Panel1.Controls.Add(splitContainer1);
            // 
            // splitContainer2.Panel2
            // 
            splitContainer2.Panel2.Controls.Add(tabControl1);
            splitContainer2.Size = new Size(1085, 709);
            splitContainer2.SplitterDistance = 487;
            splitContainer2.TabIndex = 8;
            // 
            // RemoteFileWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1085, 709);
            Controls.Add(splitContainer2);
            Margin = new Padding(2, 3, 2, 3);
            Name = "RemoteFileWindow";
            Text = "文件传输";
            localContextMenuStrip.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            transferContextMenuStrip.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            remoteContextMenuStrip.ResumeLayout(false);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            splitContainer1.Panel1.ResumeLayout(false);
            splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer1).EndInit();
            splitContainer1.ResumeLayout(false);
            splitContainer2.Panel1.ResumeLayout(false);
            splitContainer2.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)splitContainer2).EndInit();
            splitContainer2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Button button1;
        private Button button2;
        private Button button3;
        private ListView locallistView;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader9;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private ListView remotelistView;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private ColumnHeader columnHeader7;
        private Button button4;
        private Button button5;
        private Button button6;
        private Label label2;
        private Label localMessage;
        private Label remoteMessage;
        private ComboBox localURL;
        private ComboBox remoteURL;
        private UListView transferlistView;
        private ColumnHeader columnHeader8;
        private ColumnHeader columnHeader10;
        private ColumnHeader columnHeader11;
        private ColumnHeader columnHeader12;
        private ColumnHeader columnHeader13;
        private ColumnHeader columnHeader14;
        private TextBox logTextBox;
        private ContextMenuStrip localContextMenuStrip;
        private ToolStripMenuItem 发送ToolStripMenuItem;
        private ToolStripMenuItem 删除ToolStripMenuItem;
        private ToolStripMenuItem 重命名ToolStripMenuItem;
        private ContextMenuStrip remoteContextMenuStrip;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem 新建目录ToolStripMenuItem;
        private ToolStripMenuItem 新建目录ToolStripMenuItem1;
        private ColumnHeader columnHeader15;
        private ContextMenuStrip transferContextMenuStrip;
        private ToolStripMenuItem 取消传输ToolStripMenuItem;
        private ToolStripMenuItem 运行ToolStripMenuItem;
        private ToolStripMenuItem 运行ToolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem 复制ToolStripMenuItem;
        private ToolStripMenuItem 剪切ToolStripMenuItem;
        private ToolStripMenuItem 粘贴ToolStripMenuItem;
        private Panel panel1;
        private Panel panel2;
        private SplitContainer splitContainer1;
        private SplitContainer splitContainer2;
    }
}