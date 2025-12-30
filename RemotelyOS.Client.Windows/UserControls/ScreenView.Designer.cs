namespace RemotelyOS.Client.UserControls
{
    partial class ScreenView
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
            viewBox = new PictureBox();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)viewBox).BeginInit();
            SuspendLayout();
            // 
            // viewBox
            // 
            viewBox.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            viewBox.BackColor = Color.Black;
            viewBox.Location = new Point(0, 0);
            viewBox.Name = "viewBox";
            viewBox.Size = new Size(293, 151);
            viewBox.SizeMode = PictureBoxSizeMode.StretchImage;
            viewBox.TabIndex = 0;
            viewBox.TabStop = false;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            label1.AutoSize = true;
            label1.ForeColor = Color.Blue;
            label1.Location = new Point(3, 155);
            label1.Name = "label1";
            label1.Size = new Size(43, 17);
            label1.TabIndex = 1;
            label1.Text = "label1";
            // 
            // ScreenView
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label1);
            Controls.Add(viewBox);
            Name = "ScreenView";
            Size = new Size(293, 176);
            ((System.ComponentModel.ISupportInitialize)viewBox).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox viewBox;
        private Label label1;
    }
}
