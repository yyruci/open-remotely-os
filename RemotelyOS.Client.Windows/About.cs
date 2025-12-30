using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Windows.Forms;

namespace RemotelyOS.Client
{
    partial class About : Form
    {
        public About()
        {
            InitializeComponent();
        }
        private void okButton_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void LnkGithubPage_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer.exe", e.Link.LinkData.ToString());
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            this.lblVersion.Text = $"v{System.Windows.Forms.Application.ProductVersion}";
            this.lnkGiteePage.Links.Add(new LinkLabel.Link() { LinkData = "https://gitee.com/dWwwang/open-remotely-os" });
            this.lnkGithubPage.Links.Add(new LinkLabel.Link() { LinkData = "https://github.com/Wwangwang/Open-RemotelyOS" });
        }

        private void githublinkLabel_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            Process.Start("explorer.exe", e.Link.LinkData.ToString());
        }
    }
}
