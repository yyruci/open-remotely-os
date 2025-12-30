namespace RemotelyOS.Client
{
    partial class CreateClientWindow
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
            groupBox3 = new GroupBox();
            createlogTextBox = new TextBox();
            groupBox2 = new GroupBox();
            installServiceAs = new TextBox();
            label11 = new Label();
            installServiceDisplay = new TextBox();
            label13 = new Label();
            installServiceDescribe = new TextBox();
            label14 = new Label();
            groupBox1 = new GroupBox();
            offlineRecord = new CheckBox();
            enable_root = new CheckBox();
            passwd = new TextBox();
            label1 = new Label();
            user = new TextBox();
            label2 = new Label();
            compressCheckBox = new CheckBox();
            fileRoot = new TextBox();
            label9 = new Label();
            installHideSelf = new CheckBox();
            installMode = new ComboBox();
            button5 = new Button();
            label10 = new Label();
            installGroup = new TextBox();
            label5 = new Label();
            installHost = new TextBox();
            label8 = new Label();
            label6 = new Label();
            installDescribe = new TextBox();
            installPort = new NumericUpDown();
            label7 = new Label();
            groupBox4 = new GroupBox();
            linux = new RadioButton();
            windows = new RadioButton();
            groupBox3.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)installPort).BeginInit();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(createlogTextBox);
            groupBox3.Location = new Point(33, 534);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(458, 194);
            groupBox3.TabIndex = 20;
            groupBox3.TabStop = false;
            groupBox3.Text = "配置日志";
            // 
            // createlogTextBox
            // 
            createlogTextBox.BackColor = Color.Black;
            createlogTextBox.ForeColor = Color.White;
            createlogTextBox.Location = new Point(14, 22);
            createlogTextBox.Multiline = true;
            createlogTextBox.Name = "createlogTextBox";
            createlogTextBox.Size = new Size(414, 156);
            createlogTextBox.TabIndex = 11;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(installServiceAs);
            groupBox2.Controls.Add(label11);
            groupBox2.Controls.Add(installServiceDisplay);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(installServiceDescribe);
            groupBox2.Controls.Add(label14);
            groupBox2.Location = new Point(33, 344);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(458, 184);
            groupBox2.TabIndex = 19;
            groupBox2.TabStop = false;
            groupBox2.Text = "服务安装配置";
            // 
            // installServiceAs
            // 
            installServiceAs.Location = new Point(308, 27);
            installServiceAs.Name = "installServiceAs";
            installServiceAs.Size = new Size(120, 23);
            installServiceAs.TabIndex = 15;
            installServiceAs.Text = "RemotelyOS7Client";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(14, 30);
            label11.Name = "label11";
            label11.Size = new Size(59, 17);
            label11.TabIndex = 4;
            label11.Text = "服务名称:";
            // 
            // installServiceDisplay
            // 
            installServiceDisplay.Location = new Point(91, 27);
            installServiceDisplay.Name = "installServiceDisplay";
            installServiceDisplay.Size = new Size(120, 23);
            installServiceDisplay.TabIndex = 5;
            installServiceDisplay.Text = "RemotelyOS7被控端";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(243, 30);
            label13.Name = "label13";
            label13.Size = new Size(59, 17);
            label13.TabIndex = 6;
            label13.Text = "服务别名:";
            // 
            // installServiceDescribe
            // 
            installServiceDescribe.Location = new Point(91, 56);
            installServiceDescribe.Multiline = true;
            installServiceDescribe.Name = "installServiceDescribe";
            installServiceDescribe.Size = new Size(337, 122);
            installServiceDescribe.TabIndex = 11;
            installServiceDescribe.Text = "RemotelyOS7被控端";
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(14, 59);
            label14.Name = "label14";
            label14.Size = new Size(59, 17);
            label14.TabIndex = 10;
            label14.Text = "服务描述:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(offlineRecord);
            groupBox1.Controls.Add(enable_root);
            groupBox1.Controls.Add(passwd);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(user);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(compressCheckBox);
            groupBox1.Controls.Add(fileRoot);
            groupBox1.Controls.Add(label9);
            groupBox1.Controls.Add(installHideSelf);
            groupBox1.Controls.Add(installMode);
            groupBox1.Controls.Add(button5);
            groupBox1.Controls.Add(label10);
            groupBox1.Controls.Add(installGroup);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(installHost);
            groupBox1.Controls.Add(label8);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(installDescribe);
            groupBox1.Controls.Add(installPort);
            groupBox1.Controls.Add(label7);
            groupBox1.Location = new Point(33, 24);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(458, 251);
            groupBox1.TabIndex = 18;
            groupBox1.TabStop = false;
            groupBox1.Text = "基本配置";
            // 
            // offlineRecord
            // 
            offlineRecord.AutoSize = true;
            offlineRecord.Location = new Point(100, 202);
            offlineRecord.Name = "offlineRecord";
            offlineRecord.Size = new Size(75, 21);
            offlineRecord.TabIndex = 27;
            offlineRecord.Text = "离线记录";
            offlineRecord.UseVisualStyleBackColor = true;
            // 
            // enable_root
            // 
            enable_root.AutoSize = true;
            enable_root.Location = new Point(370, 150);
            enable_root.Name = "enable_root";
            enable_root.Size = new Size(51, 21);
            enable_root.TabIndex = 26;
            enable_root.Text = "启用";
            enable_root.UseVisualStyleBackColor = true;
            enable_root.CheckedChanged += enable_root_CheckedChanged;
            // 
            // passwd
            // 
            passwd.Location = new Point(325, 88);
            passwd.Name = "passwd";
            passwd.Size = new Size(120, 23);
            passwd.TabIndex = 25;
            passwd.Text = "123456";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(284, 91);
            label1.Name = "label1";
            label1.Size = new Size(35, 17);
            label1.TabIndex = 24;
            label1.Text = "密码:";
            // 
            // user
            // 
            user.Location = new Point(325, 59);
            user.Name = "user";
            user.Size = new Size(120, 23);
            user.TabIndex = 23;
            user.Text = "client";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(284, 62);
            label2.Name = "label2";
            label2.Size = new Size(35, 17);
            label2.TabIndex = 22;
            label2.Text = "用户:";
            // 
            // compressCheckBox
            // 
            compressCheckBox.AutoSize = true;
            compressCheckBox.Location = new Point(181, 202);
            compressCheckBox.Name = "compressCheckBox";
            compressCheckBox.Size = new Size(75, 21);
            compressCheckBox.TabIndex = 21;
            compressCheckBox.Text = "压缩文件";
            compressCheckBox.UseVisualStyleBackColor = true;
            // 
            // fileRoot
            // 
            fileRoot.Enabled = false;
            fileRoot.Location = new Point(91, 147);
            fileRoot.Name = "fileRoot";
            fileRoot.Size = new Size(273, 23);
            fileRoot.TabIndex = 20;
            fileRoot.Text = "C:\\ProgramData\\OS";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(26, 150);
            label9.Name = "label9";
            label9.Size = new Size(59, 17);
            label9.TabIndex = 19;
            label9.Text = "安装位置:";
            // 
            // installHideSelf
            // 
            installHideSelf.AutoSize = true;
            installHideSelf.Location = new Point(19, 202);
            installHideSelf.Name = "installHideSelf";
            installHideSelf.Size = new Size(75, 21);
            installHideSelf.TabIndex = 17;
            installHideSelf.Text = "隐藏文件";
            installHideSelf.UseVisualStyleBackColor = true;
            // 
            // installMode
            // 
            installMode.DropDownStyle = ComboBoxStyle.DropDownList;
            installMode.FlatStyle = FlatStyle.System;
            installMode.FormattingEnabled = true;
            installMode.Items.AddRange(new object[] { "绿色安装", "服务安装", "注册安装" });
            installMode.Location = new Point(91, 114);
            installMode.Name = "installMode";
            installMode.Size = new Size(121, 25);
            installMode.TabIndex = 16;
            // 
            // button5
            // 
            button5.Location = new Point(316, 187);
            button5.Name = "button5";
            button5.Size = new Size(129, 48);
            button5.TabIndex = 18;
            button5.Text = "创建客户端";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(26, 117);
            label10.Name = "label10";
            label10.Size = new Size(59, 17);
            label10.TabIndex = 15;
            label10.Text = "安装方式:";
            // 
            // installGroup
            // 
            installGroup.Location = new Point(91, 85);
            installGroup.Name = "installGroup";
            installGroup.Size = new Size(120, 23);
            installGroup.TabIndex = 13;
            installGroup.Text = "默认分组";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 30);
            label5.Name = "label5";
            label5.Size = new Size(71, 17);
            label5.TabIndex = 4;
            label5.Text = "服务器地址:";
            // 
            // installHost
            // 
            installHost.Location = new Point(91, 27);
            installHost.Name = "installHost";
            installHost.Size = new Size(120, 23);
            installHost.TabIndex = 5;
            installHost.Text = "127.0.0.1";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(50, 88);
            label8.Name = "label8";
            label8.Size = new Size(35, 17);
            label8.TabIndex = 12;
            label8.Text = "分组:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(248, 33);
            label6.Name = "label6";
            label6.Size = new Size(71, 17);
            label6.TabIndex = 6;
            label6.Text = "服务器端口:";
            // 
            // installDescribe
            // 
            installDescribe.Location = new Point(91, 56);
            installDescribe.Name = "installDescribe";
            installDescribe.Size = new Size(120, 23);
            installDescribe.TabIndex = 11;
            installDescribe.Text = "远程被控端";
            // 
            // installPort
            // 
            installPort.Location = new Point(325, 30);
            installPort.Maximum = new decimal(new int[] { 32767, 0, 0, 0 });
            installPort.Name = "installPort";
            installPort.Size = new Size(120, 23);
            installPort.TabIndex = 7;
            installPort.Value = new decimal(new int[] { 1523, 0, 0, 0 });
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(50, 59);
            label7.Name = "label7";
            label7.Size = new Size(35, 17);
            label7.TabIndex = 10;
            label7.Text = "备注:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(linux);
            groupBox4.Controls.Add(windows);
            groupBox4.Location = new Point(34, 280);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(457, 58);
            groupBox4.TabIndex = 21;
            groupBox4.TabStop = false;
            groupBox4.Text = "系统类型";
            // 
            // linux
            // 
            linux.AutoSize = true;
            linux.Location = new Point(99, 22);
            linux.Name = "linux";
            linux.Size = new Size(55, 21);
            linux.TabIndex = 1;
            linux.Text = "Linux";
            linux.UseVisualStyleBackColor = true;
            // 
            // windows
            // 
            windows.AutoSize = true;
            windows.Checked = true;
            windows.Location = new Point(13, 23);
            windows.Name = "windows";
            windows.Size = new Size(79, 21);
            windows.TabIndex = 0;
            windows.TabStop = true;
            windows.Text = "Windows";
            windows.UseVisualStyleBackColor = true;
            // 
            // CreateClientWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(528, 731);
            Controls.Add(groupBox4);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "CreateClientWindow";
            StartPosition = FormStartPosition.CenterParent;
            Text = "创建客户端";
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)installPort).EndInit();
            groupBox4.ResumeLayout(false);
            groupBox4.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox3;
        private TextBox createlogTextBox;
        private GroupBox groupBox2;
        private TextBox installServiceAs;
        private Label label11;
        private TextBox installServiceDisplay;
        private Label label13;
        private TextBox installServiceDescribe;
        private Label label14;
        private GroupBox groupBox1;
        private CheckBox compressCheckBox;
        private TextBox fileRoot;
        private Label label9;
        private CheckBox installHideSelf;
        private ComboBox installMode;
        private Button button5;
        private Label label10;
        private TextBox installGroup;
        private Label label5;
        private TextBox installHost;
        private Label label8;
        private Label label6;
        private TextBox installDescribe;
        private NumericUpDown installPort;
        private Label label7;
        private TextBox passwd;
        private Label label1;
        private TextBox user;
        private Label label2;
        private CheckBox enable_root;
        private CheckBox offlineRecord;
        private GroupBox groupBox4;
        private RadioButton linux;
        private RadioButton windows;
    }
}