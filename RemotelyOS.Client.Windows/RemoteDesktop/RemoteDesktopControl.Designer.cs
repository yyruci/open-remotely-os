namespace RemotelyOS.Client.RemoteDesktop
{
    partial class RemoteDesktopControl
    {
        /// <summary> 
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// 清理所有正在使用的资源。
        /// </summary>
        /// <param name="disposing">如果应释放托管资源，为 true；否则为 false。</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region 组件设计器生成的代码

        /// <summary> 
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            mouseCheckBox = new CheckBox();
            audioCheck = new CheckBox();
            button1 = new Button();
            button2 = new Button();
            pictureBox1 = new PictureBox();
            panel1 = new Panel();
            label2 = new Label();
            monitors = new ComboBox();
            label1 = new Label();
            qosBox = new ComboBox();
            button4 = new Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // mouseCheckBox
            // 
            mouseCheckBox.AutoSize = true;
            mouseCheckBox.Location = new Point(498, 9);
            mouseCheckBox.Margin = new Padding(2, 3, 2, 3);
            mouseCheckBox.Name = "mouseCheckBox";
            mouseCheckBox.Size = new Size(75, 21);
            mouseCheckBox.TabIndex = 6;
            mouseCheckBox.Text = "鼠标键盘";
            mouseCheckBox.UseVisualStyleBackColor = true;
            // 
            // audioCheck
            // 
            audioCheck.AutoSize = true;
            audioCheck.Location = new Point(577, 9);
            audioCheck.Margin = new Padding(2, 3, 2, 3);
            audioCheck.Name = "audioCheck";
            audioCheck.Size = new Size(75, 21);
            audioCheck.TabIndex = 7;
            audioCheck.Text = "远程声音";
            audioCheck.UseVisualStyleBackColor = true;
            audioCheck.CheckedChanged += audioCheck_CheckedChanged;
            // 
            // button1
            // 
            button1.Location = new Point(421, 7);
            button1.Margin = new Padding(2, 3, 2, 3);
            button1.Name = "button1";
            button1.Size = new Size(73, 25);
            button1.TabIndex = 8;
            button1.Text = "SAS";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(343, 7);
            button2.Margin = new Padding(2, 3, 2, 3);
            button2.Name = "button2";
            button2.Size = new Size(73, 25);
            button2.TabIndex = 9;
            button2.Text = "REST";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.Black;
            pictureBox1.Dock = DockStyle.Fill;
            pictureBox1.Location = new Point(0, 0);
            pictureBox1.Margin = new Padding(2, 3, 2, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(815, 551);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 5;
            pictureBox1.TabStop = false;
            pictureBox1.MouseMove += pictureBox1_MouseMove;
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(monitors);
            panel1.Controls.Add(label1);
            panel1.Controls.Add(qosBox);
            panel1.Controls.Add(button4);
            panel1.Controls.Add(button2);
            panel1.Controls.Add(mouseCheckBox);
            panel1.Controls.Add(button1);
            panel1.Controls.Add(audioCheck);
            panel1.Location = new Point(51, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(764, 37);
            panel1.TabIndex = 11;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(16, 11);
            label2.Name = "label2";
            label2.Size = new Size(35, 17);
            label2.TabIndex = 15;
            label2.Text = "屏幕:";
            // 
            // monitors
            // 
            monitors.DropDownStyle = ComboBoxStyle.DropDownList;
            monitors.FlatStyle = FlatStyle.System;
            monitors.FormattingEnabled = true;
            monitors.Location = new Point(57, 7);
            monitors.Name = "monitors";
            monitors.Size = new Size(156, 25);
            monitors.TabIndex = 14;
            monitors.SelectedIndexChanged += monitors_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(216, 11);
            label1.Name = "label1";
            label1.Size = new Size(35, 17);
            label1.TabIndex = 13;
            label1.Text = "质量:";
            // 
            // qosBox
            // 
            qosBox.DropDownStyle = ComboBoxStyle.DropDownList;
            qosBox.FlatStyle = FlatStyle.System;
            qosBox.FormattingEnabled = true;
            qosBox.Items.AddRange(new object[] { "低质量", "一般质量", "高质量" });
            qosBox.Location = new Point(257, 7);
            qosBox.Name = "qosBox";
            qosBox.Size = new Size(81, 25);
            qosBox.TabIndex = 12;
            qosBox.SelectedIndexChanged += comboBox1_SelectedIndexChanged;
            // 
            // button4
            // 
            button4.Location = new Point(689, 7);
            button4.Margin = new Padding(2, 3, 2, 3);
            button4.Name = "button4";
            button4.Size = new Size(73, 25);
            button4.TabIndex = 11;
            button4.Text = "收起";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // RemoteDesktopControl
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(pictureBox1);
            Margin = new Padding(2, 3, 2, 3);
            Name = "RemoteDesktopControl";
            Size = new Size(815, 551);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private CheckBox mouseCheckBox;
        private CheckBox audioCheck;
        private Button button1;
        private Button button2;
        private PictureBox pictureBox1;
        private Panel panel1;
        private Button button4;
        private Label label1;
        private ComboBox qosBox;
        private Label label2;
        private ComboBox monitors;
    }
}
