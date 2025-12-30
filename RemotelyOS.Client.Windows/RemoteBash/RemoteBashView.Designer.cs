namespace RemotelyOS.Client.RemoteBash
{
    partial class RemoteBashView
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
            txtCommandLine = new TextBox();
            SuspendLayout();
            // 
            // txtCommandLine
            // 
            txtCommandLine.BackColor = Color.Black;
            txtCommandLine.Dock = DockStyle.Fill;
            txtCommandLine.ForeColor = Color.White;
            txtCommandLine.Location = new Point(0, 0);
            txtCommandLine.Multiline = true;
            txtCommandLine.Name = "txtCommandLine";
            txtCommandLine.ScrollBars = ScrollBars.Vertical;
            txtCommandLine.Size = new Size(734, 444);
            txtCommandLine.TabIndex = 0;
            txtCommandLine.KeyPress += textBox_KeyPress;
            // 
            // RemoteBashView
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Black;
            Controls.Add(txtCommandLine);
            Name = "RemoteBashView";
            Size = new Size(734, 444);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtCommandLine;
    }
}
