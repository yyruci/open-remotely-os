using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection.Metadata;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client
{
    public partial class InputWindow : Form
    {
        public InputWindow(string msg, string title)
        {
            InitializeComponent();
            textBox.Text = msg;
            Text = title;
        }

        public bool IsOK { get; private set; }

        public string Content { get; private set; }

        private void button2_Click(object sender, EventArgs e)
        {
            IsOK = true;
            Content = textBox.Text;
            this.Close();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            IsOK = false;
            this.Close();
        }
    }
}
