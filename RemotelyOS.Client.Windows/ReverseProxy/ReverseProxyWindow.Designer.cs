
namespace RemotelyOS.Client
{
    partial class ReverseProxyWindow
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(ReverseProxyWindow));
            btnStart = new Button();
            lblLocalServerPort = new Label();
            nudServerPort = new NumericUpDown();
            tabCtrl = new TabControl();
            tabPage1 = new TabPage();
            lstConnections = new ListView();
            columnHeader1 = new ColumnHeader();
            columnHeader2 = new ColumnHeader();
            columnHeader3 = new ColumnHeader();
            columnHeader4 = new ColumnHeader();
            columnHeader5 = new ColumnHeader();
            contextMenuStrip = new ContextMenuStrip(components);
            killConnectionToolStripMenuItem = new ToolStripMenuItem();
            btnStop = new Button();
            lblProxyInfo = new Label();
            label1 = new Label();
            lblLoadBalance = new Label();
            ((System.ComponentModel.ISupportInitialize)nudServerPort).BeginInit();
            tabCtrl.SuspendLayout();
            tabPage1.SuspendLayout();
            contextMenuStrip.SuspendLayout();
            SuspendLayout();
            // 
            // btnStart
            // 
            btnStart.Location = new Point(265, 12);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(114, 29);
            btnStart.TabIndex = 0;
            btnStart.Text = "Start Listening";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // lblLocalServerPort
            // 
            lblLocalServerPort.AutoSize = true;
            lblLocalServerPort.Location = new Point(22, 17);
            lblLocalServerPort.Name = "lblLocalServerPort";
            lblLocalServerPort.Size = new Size(111, 19);
            lblLocalServerPort.TabIndex = 1;
            lblLocalServerPort.Text = "Local Server Port";
            // 
            // nudServerPort
            // 
            nudServerPort.Location = new Point(139, 15);
            nudServerPort.Maximum = new decimal(new int[] { 65534, 0, 0, 0 });
            nudServerPort.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudServerPort.Name = "nudServerPort";
            nudServerPort.Size = new Size(120, 26);
            nudServerPort.TabIndex = 2;
            nudServerPort.TextAlign = HorizontalAlignment.Center;
            nudServerPort.Value = new decimal(new int[] { 3128, 0, 0, 0 });
            nudServerPort.ValueChanged += nudServerPort_ValueChanged;
            // 
            // tabCtrl
            // 
            tabCtrl.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            tabCtrl.Controls.Add(tabPage1);
            tabCtrl.Location = new Point(26, 115);
            tabCtrl.Name = "tabCtrl";
            tabCtrl.SelectedIndex = 0;
            tabCtrl.Size = new Size(736, 274);
            tabCtrl.TabIndex = 3;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(lstConnections);
            tabPage1.Location = new Point(4, 28);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(728, 242);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Open Connections";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // lstConnections
            // 
            lstConnections.Columns.AddRange(new ColumnHeader[] { columnHeader1, columnHeader2, columnHeader3, columnHeader4, columnHeader5 });
            lstConnections.ContextMenuStrip = contextMenuStrip;
            lstConnections.Dock = DockStyle.Fill;
            lstConnections.FullRowSelect = true;
            lstConnections.GridLines = true;
            lstConnections.Location = new Point(3, 3);
            lstConnections.Name = "lstConnections";
            lstConnections.Size = new Size(722, 236);
            lstConnections.TabIndex = 0;
            lstConnections.UseCompatibleStateImageBehavior = false;
            lstConnections.View = View.Details;
            lstConnections.VirtualMode = true;
            lstConnections.RetrieveVirtualItem += LvConnections_RetrieveVirtualItem;
            // 
            // columnHeader1
            // 
            columnHeader1.Text = "Target Server";
            columnHeader1.Width = 135;
            // 
            // columnHeader2
            // 
            columnHeader2.Text = "Target Port";
            columnHeader2.Width = 68;
            // 
            // columnHeader3
            // 
            columnHeader3.Text = "Total Received";
            columnHeader3.Width = 105;
            // 
            // columnHeader4
            // 
            columnHeader4.Text = "Total Sent";
            columnHeader4.Width = 95;
            // 
            // columnHeader5
            // 
            columnHeader5.Text = "Proxy Type";
            columnHeader5.Width = 90;
            // 
            // contextMenuStrip
            // 
            contextMenuStrip.ImageScalingSize = new Size(20, 20);
            contextMenuStrip.Items.AddRange(new ToolStripItem[] { killConnectionToolStripMenuItem });
            contextMenuStrip.Name = "contextMenuStrip1";
            contextMenuStrip.Size = new Size(189, 28);
            // 
            // killConnectionToolStripMenuItem
            // 
            killConnectionToolStripMenuItem.Name = "killConnectionToolStripMenuItem";
            killConnectionToolStripMenuItem.Size = new Size(188, 24);
            killConnectionToolStripMenuItem.Text = "Kill Connection";
            killConnectionToolStripMenuItem.Click += killConnectionToolStripMenuItem_Click;
            // 
            // btnStop
            // 
            btnStop.Enabled = false;
            btnStop.Location = new Point(385, 12);
            btnStop.Name = "btnStop";
            btnStop.Size = new Size(114, 29);
            btnStop.TabIndex = 4;
            btnStop.Text = "Stop Listening";
            btnStop.UseVisualStyleBackColor = true;
            btnStop.Click += btnStop_Click;
            // 
            // lblProxyInfo
            // 
            lblProxyInfo.AutoSize = true;
            lblProxyInfo.Location = new Point(23, 51);
            lblProxyInfo.Name = "lblProxyInfo";
            lblProxyInfo.Size = new Size(384, 19);
            lblProxyInfo.TabIndex = 5;
            lblProxyInfo.Text = "Connect to this SOCKS5 Proxy: 127.0.0.1:3128 (no user/pass)";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(23, 67);
            label1.Name = "label1";
            label1.Size = new Size(485, 19);
            label1.TabIndex = 6;
            label1.Text = "All the DNS Queries will be executed at the remote client to reduce DNS Leaks";
            // 
            // lblLoadBalance
            // 
            lblLoadBalance.AutoSize = true;
            lblLoadBalance.Location = new Point(23, 84);
            lblLoadBalance.Name = "lblLoadBalance";
            lblLoadBalance.Size = new Size(125, 19);
            lblLoadBalance.TabIndex = 7;
            lblLoadBalance.Text = "[Load Balance Info]";
            // 
            // ReverseProxyWindow
            // 
            AutoScaleDimensions = new SizeF(120F, 120F);
            AutoScaleMode = AutoScaleMode.Dpi;
            ClientSize = new Size(777, 402);
            Controls.Add(lblLoadBalance);
            Controls.Add(label1);
            Controls.Add(lblProxyInfo);
            Controls.Add(btnStop);
            Controls.Add(tabCtrl);
            Controls.Add(nudServerPort);
            Controls.Add(lblLocalServerPort);
            Controls.Add(btnStart);
            Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Icon = (Icon)resources.GetObject("$this.Icon");
            Name = "ReverseProxyWindow";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Reverse Proxy";
            FormClosing += FrmReverseProxy_FormClosing;
            Load += FrmReverseProxy_Load;
            ((System.ComponentModel.ISupportInitialize)nudServerPort).EndInit();
            tabCtrl.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            contextMenuStrip.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnStart;
        private System.Windows.Forms.Label lblLocalServerPort;
        private System.Windows.Forms.NumericUpDown nudServerPort;
        private System.Windows.Forms.TabControl tabCtrl;
        private System.Windows.Forms.TabPage tabPage1;
        private ListView lstConnections;
        private System.Windows.Forms.ColumnHeader columnHeader1;
        private System.Windows.Forms.ColumnHeader columnHeader2;
        private System.Windows.Forms.ColumnHeader columnHeader3;
        private System.Windows.Forms.ColumnHeader columnHeader4;
        private System.Windows.Forms.ColumnHeader columnHeader5;
        private System.Windows.Forms.Button btnStop;
        private System.Windows.Forms.Label lblProxyInfo;
        private System.Windows.Forms.ContextMenuStrip contextMenuStrip;
        private System.Windows.Forms.ToolStripMenuItem killConnectionToolStripMenuItem;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label lblLoadBalance;
    }
}