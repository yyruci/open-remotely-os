using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client.RemoteFile
{
    public partial class FileOperationMessageBox : Form
    {
        public bool IsResume { get; set; }

        public ExecutePolicy Policy { get; set; } = ExecutePolicy.Cancel;

        public FileOperationMessageBox(string msg)
        {
            InitializeComponent();
            message.Text = msg;
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            IsResume = checkBox1.Checked;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Policy = ExecutePolicy.Replace;
            this.Close();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            Policy = ExecutePolicy.Continue;
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            Policy = ExecutePolicy.Skip;
            this.Close();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            Policy = ExecutePolicy.Cancel;
            this.Close();
        }
    }

    public enum ExecutePolicy
    {
        Replace,
        Continue,
        Skip,
        Cancel
    }
}
