using RemotelyOS.Bash.Application;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client.RemoteBash
{
    public partial class RemoteBashsWindow : Form
    {
        public RemoteBashsWindow()
        {
            InitializeComponent();
        }

        private readonly List<RemoteBashView> remoteBashViews = new List<RemoteBashView>();

        public void AddBashTab(string text, RemoteBashController bashApplication)
        {
            RemoteBashView view = new RemoteBashView(bashApplication, this)
            {
                Dock = DockStyle.Fill,
            };

            var tab = new TabPage();
            tab.Text = text;
            tab.Controls.Add(view);
            tabControl.TabPages.Add(tab);

            remoteBashViews.Add(view);
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                foreach (var item in remoteBashViews)
                {
                    _ = item.Application.Input(Encoding.UTF8.GetBytes(textBox.Text));
                }
                textBox.Text = string.Empty;
                e.Handled = true;
            }
        }
    }
}
