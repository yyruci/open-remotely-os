namespace RemotelyOS.Client.RemoteFile
{
    partial class FileOperationMessageBox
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
            button1 = new Button();
            button2 = new Button();
            button3 = new Button();
            button4 = new Button();
            message = new Label();
            checkBox1 = new CheckBox();
            SuspendLayout();
            // 
            // button1
            // 
            button1.Location = new Point(14, 103);
            button1.Name = "button1";
            button1.Size = new Size(136, 43);
            button1.TabIndex = 0;
            button1.Text = "覆盖";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(156, 103);
            button2.Name = "button2";
            button2.Size = new Size(136, 43);
            button2.TabIndex = 1;
            button2.Text = "续传";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button3
            // 
            button3.Location = new Point(298, 103);
            button3.Name = "button3";
            button3.Size = new Size(136, 43);
            button3.TabIndex = 2;
            button3.Text = "跳过";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // button4
            // 
            button4.Location = new Point(440, 103);
            button4.Name = "button4";
            button4.Size = new Size(136, 43);
            button4.TabIndex = 3;
            button4.Text = "取消";
            button4.UseVisualStyleBackColor = true;
            button4.Click += button4_Click;
            // 
            // message
            // 
            message.AutoSize = true;
            message.Location = new Point(14, 34);
            message.Name = "message";
            message.Size = new Size(53, 20);
            message.TabIndex = 4;
            message.Text = "label1";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(14, 73);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(91, 24);
            checkBox1.TabIndex = 5;
            checkBox1.Text = "不再提示";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged;
            // 
            // FileOperationMessageBox
            // 
            AutoScaleDimensions = new SizeF(9F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(598, 158);
            Controls.Add(checkBox1);
            Controls.Add(message);
            Controls.Add(button4);
            Controls.Add(button3);
            Controls.Add(button2);
            Controls.Add(button1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "FileOperationMessageBox";
            StartPosition = FormStartPosition.CenterParent;
            Text = "文件已存在";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button button1;
        private Button button2;
        private Button button3;
        private Button button4;
        private Label message;
        private CheckBox checkBox1;
    }
}