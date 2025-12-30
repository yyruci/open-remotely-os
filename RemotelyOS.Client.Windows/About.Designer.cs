namespace RemotelyOS.Client
{
    partial class About
    {
        /// <summary>
        /// 必需的设计器变量。
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// 清理所有正在使用的资源。
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows 窗体设计器生成的代码

        /// <summary>
        /// 设计器支持所需的方法 - 不要修改
        /// 使用代码编辑器修改此方法的内容。
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(About));
            lblSubTitle = new Label();
            lnkGiteePage = new LinkLabel();
            lblLicense = new Label();
            rtxtContent = new RichTextBox();
            btnOkay = new Button();
            lblVersion = new Label();
            lblTitle = new Label();
            lnkGithubPage = new LinkLabel();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblSubTitle
            // 
            lblSubTitle.AutoSize = true;
            lblSubTitle.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblSubTitle.Location = new Point(58, 76);
            lblSubTitle.Margin = new Padding(4, 0, 4, 0);
            lblSubTitle.Name = "lblSubTitle";
            lblSubTitle.Size = new Size(267, 13);
            lblSubTitle.TabIndex = 10;
            lblSubTitle.Text = "一个开源、强大的跨平台远程控制管理系统。";
            // 
            // lnkGiteePage
            // 
            lnkGiteePage.AutoSize = true;
            lnkGiteePage.Location = new Point(495, 111);
            lnkGiteePage.Margin = new Padding(4, 0, 4, 0);
            lnkGiteePage.Name = "lnkGiteePage";
            lnkGiteePage.Size = new Size(66, 17);
            lnkGiteePage.TabIndex = 12;
            lnkGiteePage.TabStop = true;
            lnkGiteePage.Text = "Gitee.com";
            lnkGiteePage.LinkClicked += LnkGithubPage_LinkClicked;
            // 
            // lblLicense
            // 
            lblLicense.AutoSize = true;
            lblLicense.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblLicense.Location = new Point(58, 157);
            lblLicense.Margin = new Padding(4, 0, 4, 0);
            lblLicense.Name = "lblLicense";
            lblLicense.Size = new Size(46, 15);
            lblLicense.TabIndex = 14;
            lblLicense.Text = "License";
            // 
            // rtxtContent
            // 
            rtxtContent.Font = new Font("Segoe UI", 8.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            rtxtContent.Location = new Point(62, 183);
            rtxtContent.Margin = new Padding(4);
            rtxtContent.Name = "rtxtContent";
            rtxtContent.ReadOnly = true;
            rtxtContent.ScrollBars = RichTextBoxScrollBars.Vertical;
            rtxtContent.Size = new Size(580, 355);
            rtxtContent.TabIndex = 15;
            rtxtContent.Text = resources.GetString("rtxtContent.Text");
            // 
            // btnOkay
            // 
            btnOkay.DialogResult = DialogResult.Cancel;
            btnOkay.Location = new Point(555, 548);
            btnOkay.Margin = new Padding(4);
            btnOkay.Name = "btnOkay";
            btnOkay.Size = new Size(88, 33);
            btnOkay.TabIndex = 16;
            btnOkay.Text = "&Okay";
            btnOkay.UseVisualStyleBackColor = true;
            // 
            // lblVersion
            // 
            lblVersion.Font = new Font("Segoe UI", 8.25F, FontStyle.Italic, GraphicsUnit.Point, 0);
            lblVersion.Location = new Point(555, 82);
            lblVersion.Margin = new Padding(4, 0, 4, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new Size(88, 18);
            lblVersion.TabIndex = 11;
            lblVersion.Text = "%VERSION%";
            lblVersion.TextAlign = ContentAlignment.TopRight;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 15.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            lblTitle.Location = new Point(56, 34);
            lblTitle.Margin = new Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new Size(137, 30);
            lblTitle.TabIndex = 8;
            lblTitle.Text = "RemotelyOS7";
            // 
            // lnkGithubPage
            // 
            lnkGithubPage.AutoSize = true;
            lnkGithubPage.Location = new Point(569, 111);
            lnkGithubPage.Margin = new Padding(4, 0, 4, 0);
            lnkGithubPage.Name = "lnkGithubPage";
            lnkGithubPage.Size = new Size(74, 17);
            lnkGithubPage.TabIndex = 17;
            lnkGithubPage.TabStop = true;
            lnkGithubPage.Text = "Github.com";
            lnkGithubPage.LinkClicked += githublinkLabel_LinkClicked;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label1.Location = new Point(441, 113);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(46, 15);
            label1.TabIndex = 18;
            label1.Text = "出处：";
            // 
            // About
            // 
            AutoScaleDimensions = new SizeF(7F, 17F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(685, 602);
            Controls.Add(label1);
            Controls.Add(lnkGithubPage);
            Controls.Add(lblSubTitle);
            Controls.Add(lnkGiteePage);
            Controls.Add(lblLicense);
            Controls.Add(rtxtContent);
            Controls.Add(btnOkay);
            Controls.Add(lblVersion);
            Controls.Add(lblTitle);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "About";
            Padding = new Padding(10, 11, 10, 11);
            ShowIcon = false;
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "关于RemotelyOS7";
            Load += AboutForm_Load;
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.LinkLabel lnkGiteePage;
        private System.Windows.Forms.Label lblLicense;
        private System.Windows.Forms.RichTextBox rtxtContent;
        private System.Windows.Forms.Button btnOkay;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblTitle;
        private LinkLabel lnkGithubPage;
        private Label label1;
    }
}
