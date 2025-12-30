namespace RemotelyOS.Client
{
    partial class SystemSettingWindow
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
            screenInterval = new NumericUpDown();
            label18 = new Label();
            screenHeight = new NumericUpDown();
            label17 = new Label();
            screenWidth = new NumericUpDown();
            label16 = new Label();
            unActiveTime = new NumericUpDown();
            label15 = new Label();
            button2 = new Button();
            password = new TextBox();
            label4 = new Label();
            account = new TextBox();
            label3 = new Label();
            serverHost = new TextBox();
            label2 = new Label();
            serverPort = new NumericUpDown();
            label1 = new Label();
            carouselChk = new CheckBox();
            label5 = new Label();
            carouselInterval = new NumericUpDown();
            label6 = new Label();
            ((System.ComponentModel.ISupportInitialize)screenInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)screenHeight).BeginInit();
            ((System.ComponentModel.ISupportInitialize)screenWidth).BeginInit();
            ((System.ComponentModel.ISupportInitialize)unActiveTime).BeginInit();
            ((System.ComponentModel.ISupportInitialize)serverPort).BeginInit();
            ((System.ComponentModel.ISupportInitialize)carouselInterval).BeginInit();
            SuspendLayout();
            // 
            // screenInterval
            // 
            screenInterval.Location = new Point(229, 253);
            screenInterval.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            screenInterval.Name = "screenInterval";
            screenInterval.Size = new Size(120, 23);
            screenInterval.TabIndex = 33;
            screenInterval.Value = new decimal(new int[] { 15, 0, 0, 65536 });
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Location = new Point(188, 255);
            label18.Name = "label18";
            label18.Size = new Size(35, 17);
            label18.TabIndex = 32;
            label18.Text = "刷新:";
            // 
            // screenHeight
            // 
            screenHeight.Location = new Point(229, 224);
            screenHeight.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            screenHeight.Name = "screenHeight";
            screenHeight.Size = new Size(120, 23);
            screenHeight.TabIndex = 31;
            screenHeight.Value = new decimal(new int[] { 150, 0, 0, 0 });
            // 
            // label17
            // 
            label17.AutoSize = true;
            label17.Location = new Point(176, 226);
            label17.Name = "label17";
            label17.Size = new Size(47, 17);
            label17.TabIndex = 30;
            label17.Text = "视图高:";
            // 
            // screenWidth
            // 
            screenWidth.Location = new Point(229, 195);
            screenWidth.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            screenWidth.Name = "screenWidth";
            screenWidth.Size = new Size(120, 23);
            screenWidth.TabIndex = 29;
            screenWidth.Value = new decimal(new int[] { 200, 0, 0, 0 });
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Location = new Point(176, 197);
            label16.Name = "label16";
            label16.Size = new Size(47, 17);
            label16.TabIndex = 28;
            label16.Text = "视图宽:";
            // 
            // unActiveTime
            // 
            unActiveTime.Location = new Point(229, 166);
            unActiveTime.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            unActiveTime.Name = "unActiveTime";
            unActiveTime.Size = new Size(120, 23);
            unActiveTime.TabIndex = 27;
            unActiveTime.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(152, 168);
            label15.Name = "label15";
            label15.Size = new Size(71, 17);
            label15.TabIndex = 26;
            label15.Text = "未活跃时长:";
            // 
            // button2
            // 
            button2.Location = new Point(409, 305);
            button2.Name = "button2";
            button2.Size = new Size(85, 46);
            button2.TabIndex = 25;
            button2.Text = "保存设置";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // password
            // 
            password.Location = new Point(229, 137);
            password.Name = "password";
            password.Size = new Size(120, 23);
            password.TabIndex = 24;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(188, 140);
            label4.Name = "label4";
            label4.Size = new Size(35, 17);
            label4.TabIndex = 23;
            label4.Text = "密码:";
            // 
            // account
            // 
            account.Location = new Point(229, 108);
            account.Name = "account";
            account.Size = new Size(120, 23);
            account.TabIndex = 22;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(188, 111);
            label3.Name = "label3";
            label3.Size = new Size(35, 17);
            label3.TabIndex = 21;
            label3.Text = "账户:";
            // 
            // serverHost
            // 
            serverHost.Location = new Point(229, 79);
            serverHost.Name = "serverHost";
            serverHost.Size = new Size(120, 23);
            serverHost.TabIndex = 20;
            serverHost.Text = "127.0.0.1";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(152, 82);
            label2.Name = "label2";
            label2.Size = new Size(71, 17);
            label2.TabIndex = 19;
            label2.Text = "服务器地址:";
            // 
            // serverPort
            // 
            serverPort.Location = new Point(229, 51);
            serverPort.Maximum = new decimal(new int[] { 30000, 0, 0, 0 });
            serverPort.Name = "serverPort";
            serverPort.Size = new Size(120, 23);
            serverPort.TabIndex = 18;
            serverPort.Value = new decimal(new int[] { 1523, 0, 0, 0 });
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(152, 53);
            label1.Name = "label1";
            label1.Size = new Size(71, 17);
            label1.TabIndex = 17;
            label1.Text = "服务器端口:";
            // 
            // carouselChk
            // 
            carouselChk.AutoSize = true;
            carouselChk.Location = new Point(229, 311);
            carouselChk.Name = "carouselChk";
            carouselChk.Size = new Size(15, 14);
            carouselChk.TabIndex = 34;
            carouselChk.UseVisualStyleBackColor = true;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(188, 309);
            label5.Name = "label5";
            label5.Size = new Size(35, 17);
            label5.TabIndex = 35;
            label5.Text = "轮播:";
            // 
            // carouselInterval
            // 
            carouselInterval.Location = new Point(229, 282);
            carouselInterval.Maximum = new decimal(new int[] { 60000, 0, 0, 0 });
            carouselInterval.Name = "carouselInterval";
            carouselInterval.Size = new Size(120, 23);
            carouselInterval.TabIndex = 37;
            carouselInterval.Value = new decimal(new int[] { 2000, 0, 0, 0 });
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(164, 284);
            label6.Name = "label6";
            label6.Size = new Size(59, 17);
            label6.TabIndex = 36;
            label6.Text = "轮播刷新:";
            // 
            // SystemSettingWindow
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(527, 367);
            Controls.Add(carouselInterval);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(carouselChk);
            Controls.Add(screenInterval);
            Controls.Add(label18);
            Controls.Add(screenHeight);
            Controls.Add(label17);
            Controls.Add(screenWidth);
            Controls.Add(label16);
            Controls.Add(unActiveTime);
            Controls.Add(label15);
            Controls.Add(button2);
            Controls.Add(password);
            Controls.Add(label4);
            Controls.Add(account);
            Controls.Add(label3);
            Controls.Add(serverHost);
            Controls.Add(label2);
            Controls.Add(serverPort);
            Controls.Add(label1);
            Name = "SystemSettingWindow";
            StartPosition = FormStartPosition.CenterParent;
            Text = "系统设置";
            ((System.ComponentModel.ISupportInitialize)screenInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)screenHeight).EndInit();
            ((System.ComponentModel.ISupportInitialize)screenWidth).EndInit();
            ((System.ComponentModel.ISupportInitialize)unActiveTime).EndInit();
            ((System.ComponentModel.ISupportInitialize)serverPort).EndInit();
            ((System.ComponentModel.ISupportInitialize)carouselInterval).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NumericUpDown screenInterval;
        private Label label18;
        private NumericUpDown screenHeight;
        private Label label17;
        private NumericUpDown screenWidth;
        private Label label16;
        private NumericUpDown unActiveTime;
        private Label label15;
        private Button button2;
        private TextBox password;
        private Label label4;
        private TextBox account;
        private Label label3;
        private TextBox serverHost;
        private Label label2;
        private NumericUpDown serverPort;
        private Label label1;
        private CheckBox carouselChk;
        private Label label5;
        private NumericUpDown carouselInterval;
        private Label label6;
    }
}