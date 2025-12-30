using RemotelyOS.Client;
using RemotelyOS.Client.Simple.UserControls;

namespace RemotelyOS.RemoteMonitor.Application
{
    partial class ProcessWindow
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
            tabControl1 = new TabControl();
            tabPage2 = new TabPage();
            button6 = new Button();
            systemInfoList = new UListView();
            columnHeader7 = new ColumnHeader();
            columnHeader8 = new ColumnHeader();
            tabPage1 = new TabPage();
            search = new TextBox();
            label1 = new Label();
            button2 = new Button();
            processListView = new UListView();
            columnHeader9 = new ColumnHeader();
            columnHeader10 = new ColumnHeader();
            columnHeader11 = new ColumnHeader();
            columnHeader12 = new ColumnHeader();
            columnHeader13 = new ColumnHeader();
            columnHeader14 = new ColumnHeader();
            columnHeader15 = new ColumnHeader();
            columnHeader16 = new ColumnHeader();
            columnHeader17 = new ColumnHeader();
            tabPage3 = new TabPage();
            windowListView = new UListView();
            columnHeader18 = new ColumnHeader();
            columnHeader19 = new ColumnHeader();
            columnHeader20 = new ColumnHeader();
            button5 = new Button();
            button4 = new Button();
            tabPage4 = new TabPage();
            button3 = new Button();
            button1 = new Button();
            lstConnections = new UListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            columnHeader6 = new ColumnHeader();
            menuStrip1 = new MenuStrip();
            文件ToolStripMenuItem = new ToolStripMenuItem();
            关闭窗口ToolStripMenuItem = new ToolStripMenuItem();
            刷新信息ToolStripMenuItem = new ToolStripMenuItem();
            立即刷新ToolStripMenuItem = new ToolStripMenuItem();
            更新速度ToolStripMenuItem = new ToolStripMenuItem();
            高ToolStripMenuItem = new ToolStripMenuItem();
            正常ToolStripMenuItem = new ToolStripMenuItem();
            低ToolStripMenuItem = new ToolStripMenuItem();
            statusStrip1 = new StatusStrip();
            toolStripStatusLabel1 = new ToolStripStatusLabel();
            m_proNum = new ToolStripStatusLabel();
            button7 = new Button();
            tabControl1.SuspendLayout();
            tabPage2.SuspendLayout();
            tabPage1.SuspendLayout();
            tabPage3.SuspendLayout();
            tabPage4.SuspendLayout();
            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage3);
            tabControl1.Controls.Add(tabPage4);
            tabControl1.Location = new Point(8, 41);
            tabControl1.Margin = new Padding(3, 4, 3, 4);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(719, 609);
            tabControl1.TabIndex = 0;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(button6);
            tabPage2.Controls.Add(systemInfoList);
            tabPage2.Location = new Point(4, 26);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(711, 579);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "系统信息";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // button6
            // 
            button6.Location = new Point(586, 522);
            button6.Name = "button6";
            button6.Size = new Size(108, 37);
            button6.TabIndex = 14;
            button6.Text = "刷新信息";
            button6.UseVisualStyleBackColor = true;
            button6.Click += systemInfo_Click;
            // 
            // systemInfoList
            // 
            systemInfoList.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            systemInfoList.BackColor = SystemColors.ControlLightLight;
            systemInfoList.Columns.AddRange(new ColumnHeader[] { columnHeader7, columnHeader8 });
            systemInfoList.FullRowSelect = true;
            systemInfoList.Location = new Point(16, 19);
            systemInfoList.Margin = new Padding(3, 4, 3, 4);
            systemInfoList.Name = "systemInfoList";
            systemInfoList.ProgressColumnIndex = -1;
            systemInfoList.Size = new Size(678, 496);
            systemInfoList.TabIndex = 13;
            systemInfoList.UseCompatibleStateImageBehavior = false;
            systemInfoList.UseWindowsThemStyle = true;
            systemInfoList.View = View.Details;
            // 
            // columnHeader7
            // 
            columnHeader7.Text = "信息项";
            columnHeader7.Width = 170;
            // 
            // columnHeader8
            // 
            columnHeader8.Text = "内容";
            columnHeader8.Width = 500;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = SystemColors.ControlLightLight;
            tabPage1.Controls.Add(search);
            tabPage1.Controls.Add(label1);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(processListView);
            tabPage1.Location = new Point(4, 26);
            tabPage1.Margin = new Padding(3, 4, 3, 4);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 4, 3, 4);
            tabPage1.Size = new Size(711, 579);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "进程管理";
            // 
            // search
            // 
            search.Location = new Point(441, 530);
            search.Name = "search";
            search.Size = new Size(144, 23);
            search.TabIndex = 14;
            search.TextChanged += textBox1_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(367, 533);
            label1.Name = "label1";
            label1.Size = new Size(68, 17);
            label1.TabIndex = 13;
            label1.Text = "进程搜索：";
            // 
            // button2
            // 
            button2.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button2.Location = new Point(591, 524);
            button2.Margin = new Padding(3, 4, 3, 4);
            button2.Name = "button2";
            button2.Size = new Size(103, 34);
            button2.TabIndex = 12;
            button2.Text = "结束进程";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // processListView
            // 
            processListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            processListView.BackColor = SystemColors.ControlLightLight;
            processListView.CheckBoxes = true;
            processListView.Columns.AddRange(new ColumnHeader[] { columnHeader9, columnHeader10, columnHeader11, columnHeader12, columnHeader13, columnHeader14, columnHeader15, columnHeader16, columnHeader17 });
            processListView.FullRowSelect = true;
            processListView.Location = new Point(15, 20);
            processListView.Margin = new Padding(3, 4, 3, 4);
            processListView.Name = "processListView";
            processListView.ProgressColumnIndex = -1;
            processListView.Size = new Size(678, 496);
            processListView.TabIndex = 11;
            processListView.UseCompatibleStateImageBehavior = false;
            processListView.UseWindowsThemStyle = true;
            processListView.View = View.Details;
            // 
            // columnHeader9
            // 
            columnHeader9.Text = "PID";
            // 
            // columnHeader10
            // 
            columnHeader10.Text = "映像名称";
            columnHeader10.Width = 100;
            // 
            // columnHeader11
            // 
            columnHeader11.Text = "窗口标题";
            columnHeader11.Width = 100;
            // 
            // columnHeader12
            // 
            columnHeader12.Text = "窗口句柄";
            columnHeader12.Width = 100;
            // 
            // columnHeader13
            // 
            columnHeader13.Text = "内存";
            columnHeader13.Width = 100;
            // 
            // columnHeader14
            // 
            columnHeader14.Text = "线程数量";
            columnHeader14.Width = 100;
            // 
            // columnHeader15
            // 
            columnHeader15.Text = "会话标识";
            columnHeader15.Width = 100;
            // 
            // columnHeader16
            // 
            columnHeader16.Text = "用户名称";
            columnHeader16.Width = 100;
            // 
            // columnHeader17
            // 
            columnHeader17.Text = "文件位置";
            columnHeader17.Width = 100;
            // 
            // tabPage3
            // 
            tabPage3.BackColor = SystemColors.ControlLightLight;
            tabPage3.Controls.Add(button7);
            tabPage3.Controls.Add(windowListView);
            tabPage3.Controls.Add(button5);
            tabPage3.Controls.Add(button4);
            tabPage3.Location = new Point(4, 26);
            tabPage3.Name = "tabPage3";
            tabPage3.Padding = new Padding(3);
            tabPage3.Size = new Size(711, 579);
            tabPage3.TabIndex = 4;
            tabPage3.Text = "窗口管理";
            // 
            // windowListView
            // 
            windowListView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            windowListView.BackColor = SystemColors.ControlLightLight;
            windowListView.Columns.AddRange(new ColumnHeader[] { columnHeader18, columnHeader19, columnHeader20 });
            windowListView.FullRowSelect = true;
            windowListView.Location = new Point(15, 20);
            windowListView.Margin = new Padding(3, 4, 3, 4);
            windowListView.Name = "windowListView";
            windowListView.ProgressColumnIndex = -1;
            windowListView.Size = new Size(678, 496);
            windowListView.TabIndex = 17;
            windowListView.UseCompatibleStateImageBehavior = false;
            windowListView.UseWindowsThemStyle = true;
            windowListView.View = View.Details;
            // 
            // columnHeader18
            // 
            columnHeader18.Text = "PID";
            // 
            // columnHeader19
            // 
            columnHeader19.Text = "进程名称";
            columnHeader19.Width = 100;
            // 
            // columnHeader20
            // 
            columnHeader20.Text = "窗口标题";
            columnHeader20.Width = 300;
            // 
            // button5
            // 
            button5.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button5.Location = new Point(481, 524);
            button5.Margin = new Padding(3, 4, 3, 4);
            button5.Name = "button5";
            button5.Size = new Size(103, 34);
            button5.TabIndex = 16;
            button5.Text = "最大化窗口";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button4.Location = new Point(590, 524);
            button4.Margin = new Padding(3, 4, 3, 4);
            button4.Name = "button4";
            button4.Size = new Size(103, 34);
            button4.TabIndex = 15;
            button4.Text = "最小化窗口";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // tabPage4
            // 
            tabPage4.Controls.Add(button3);
            tabPage4.Controls.Add(button1);
            tabPage4.Controls.Add(lstConnections);
            tabPage4.Location = new Point(4, 26);
            tabPage4.Name = "tabPage4";
            tabPage4.Padding = new Padding(3);
            tabPage4.Size = new Size(711, 579);
            tabPage4.TabIndex = 3;
            tabPage4.Text = "网络管理";
            tabPage4.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            button3.Location = new Point(450, 522);
            button3.Name = "button3";
            button3.Size = new Size(119, 37);
            button3.TabIndex = 14;
            button3.Text = "断开网络";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button1
            // 
            button1.Location = new Point(575, 522);
            button1.Name = "button1";
            button1.Size = new Size(119, 37);
            button1.TabIndex = 13;
            button1.Text = "刷新网络";
            button1.UseVisualStyleBackColor = true;
            button1.Click += networkButton1_Click;
            // 
            // lstConnections
            // 
            lstConnections.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstConnections.BackColor = SystemColors.ControlLightLight;
            lstConnections.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5, columnHeader6 });
            lstConnections.FullRowSelect = true;
            lstConnections.Location = new Point(16, 19);
            lstConnections.Margin = new Padding(3, 4, 3, 4);
            lstConnections.Name = "lstConnections";
            lstConnections.ProgressColumnIndex = -1;
            lstConnections.Size = new Size(678, 496);
            lstConnections.TabIndex = 12;
            lstConnections.UseCompatibleStateImageBehavior = false;
            lstConnections.UseWindowsThemStyle = true;
            lstConnections.View = View.Details;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "进程";
            columnHeader1.Width = 170;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "本地地址";
            columnHeader2.Width = 100;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "本地端口";
            columnHeader3.Width = 100;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "远程地址";
            columnHeader4.Width = 100;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "远程端口";
            columnHeader5.Width = 100;
            // 
            // columnHeader6
            // 
            columnHeader6.Text = "状态";
            columnHeader6.Width = 100;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { 文件ToolStripMenuItem, 刷新信息ToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 3, 0, 3);
            menuStrip1.Size = new Size(734, 27);
            menuStrip1.TabIndex = 1;
            menuStrip1.Text = "menuStrip1";
            // 
            // 文件ToolStripMenuItem
            // 
            文件ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 关闭窗口ToolStripMenuItem });
            文件ToolStripMenuItem.Name = "文件ToolStripMenuItem";
            文件ToolStripMenuItem.Size = new Size(44, 21);
            文件ToolStripMenuItem.Text = "文件";
            // 
            // 关闭窗口ToolStripMenuItem
            // 
            关闭窗口ToolStripMenuItem.Name = "关闭窗口ToolStripMenuItem";
            关闭窗口ToolStripMenuItem.Size = new Size(124, 22);
            关闭窗口ToolStripMenuItem.Text = "关闭窗口";
            关闭窗口ToolStripMenuItem.Click += 关闭窗口ToolStripMenuItem_Click;
            // 
            // 刷新信息ToolStripMenuItem
            // 
            刷新信息ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 立即刷新ToolStripMenuItem, 更新速度ToolStripMenuItem });
            刷新信息ToolStripMenuItem.Name = "刷新信息ToolStripMenuItem";
            刷新信息ToolStripMenuItem.Size = new Size(44, 21);
            刷新信息ToolStripMenuItem.Text = "选项";
            // 
            // 立即刷新ToolStripMenuItem
            // 
            立即刷新ToolStripMenuItem.Name = "立即刷新ToolStripMenuItem";
            立即刷新ToolStripMenuItem.Size = new Size(124, 22);
            立即刷新ToolStripMenuItem.Text = "立即刷新";
            立即刷新ToolStripMenuItem.Click += 立即刷新ToolStripMenuItem_Click;
            // 
            // 更新速度ToolStripMenuItem
            // 
            更新速度ToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { 高ToolStripMenuItem, 正常ToolStripMenuItem, 低ToolStripMenuItem });
            更新速度ToolStripMenuItem.Name = "更新速度ToolStripMenuItem";
            更新速度ToolStripMenuItem.Size = new Size(124, 22);
            更新速度ToolStripMenuItem.Text = "更新速度";
            // 
            // 高ToolStripMenuItem
            // 
            高ToolStripMenuItem.Name = "高ToolStripMenuItem";
            高ToolStripMenuItem.Size = new Size(100, 22);
            高ToolStripMenuItem.Text = "高";
            高ToolStripMenuItem.Click += 高ToolStripMenuItem_Click;
            // 
            // 正常ToolStripMenuItem
            // 
            正常ToolStripMenuItem.Checked = true;
            正常ToolStripMenuItem.CheckState = CheckState.Checked;
            正常ToolStripMenuItem.Name = "正常ToolStripMenuItem";
            正常ToolStripMenuItem.Size = new Size(100, 22);
            正常ToolStripMenuItem.Text = "正常";
            正常ToolStripMenuItem.Click += 正常ToolStripMenuItem_Click;
            // 
            // 低ToolStripMenuItem
            // 
            低ToolStripMenuItem.Name = "低ToolStripMenuItem";
            低ToolStripMenuItem.Size = new Size(100, 22);
            低ToolStripMenuItem.Text = "低";
            低ToolStripMenuItem.Click += 低ToolStripMenuItem_Click;
            // 
            // statusStrip1
            // 
            statusStrip1.ImageScalingSize = new Size(20, 20);
            statusStrip1.Items.AddRange(new ToolStripItem[] { toolStripStatusLabel1, m_proNum });
            statusStrip1.Location = new Point(0, 663);
            statusStrip1.Name = "statusStrip1";
            statusStrip1.Padding = new Padding(1, 0, 16, 0);
            statusStrip1.RenderMode = ToolStripRenderMode.ManagerRenderMode;
            statusStrip1.Size = new Size(734, 26);
            statusStrip1.TabIndex = 2;
            statusStrip1.Text = "statusStrip1";
            // 
            // toolStripStatusLabel1
            // 
            toolStripStatusLabel1.Name = "toolStripStatusLabel1";
            toolStripStatusLabel1.Size = new Size(47, 21);
            toolStripStatusLabel1.Text = "进程数:";
            // 
            // m_proNum
            // 
            m_proNum.BorderSides = ToolStripStatusLabelBorderSides.Right;
            m_proNum.Name = "m_proNum";
            m_proNum.Size = new Size(19, 21);
            m_proNum.Text = "0";
            // 
            // button7
            // 
            button7.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            button7.Location = new Point(372, 524);
            button7.Margin = new Padding(3, 4, 3, 4);
            button7.Name = "button7";
            button7.Size = new Size(103, 34);
            button7.TabIndex = 18;
            button7.Text = "关闭窗口";
            button7.UseVisualStyleBackColor = true;
            button7.Click += button7_Click;
            // 
            // ProcessWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(734, 689);
            Controls.Add(statusStrip1);
            Controls.Add(tabControl1);
            Controls.Add(menuStrip1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 4, 3, 4);
            Name = "ProcessWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "SystemManager";
            FormClosing += SystemManagerFom_FormClosing;
            Load += SystemManager_Load;
            tabControl1.ResumeLayout(false);
            tabPage2.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            tabPage3.ResumeLayout(false);
            tabPage4.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.TabControl tabControl1;
        private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.Button button2;
        private UListView processListView;
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem 刷新信息ToolStripMenuItem;
        private System.Windows.Forms.StatusStrip statusStrip1;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel1;
        private System.Windows.Forms.ToolStripStatusLabel m_proNum;
        private System.Windows.Forms.ToolStripMenuItem 文件ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 关闭窗口ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 立即刷新ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 更新速度ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 高ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 正常ToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem 低ToolStripMenuItem;
        private TabPage tabPage2;
        private TabPage tabPage4;
        private UListView lstConnections;
        private Button button1;
        private ColumnHeader columnHeader1;
        private ColumnHeader columnHeader2;
        private ColumnHeader columnHeader3;
        private ColumnHeader columnHeader4;
        private ColumnHeader columnHeader5;
        private ColumnHeader columnHeader6;
        private Button button3;
        private Button button6;
        private UListView systemInfoList;
        private ColumnHeader columnHeader7;
        private ColumnHeader columnHeader8;
        private TabPage tabPage3;
        private ColumnHeader columnHeader9;
        private ColumnHeader columnHeader10;
        private ColumnHeader columnHeader11;
        private ColumnHeader columnHeader12;
        private ColumnHeader columnHeader13;
        private ColumnHeader columnHeader14;
        private ColumnHeader columnHeader15;
        private ColumnHeader columnHeader16;
        private ColumnHeader columnHeader17;
        private Button button5;
        private Button button4;
        private UListView windowListView;
        private ColumnHeader columnHeader18;
        private ColumnHeader columnHeader19;
        private ColumnHeader columnHeader20;
        private TextBox search;
        private Label label1;
        private Button button7;
    }
}