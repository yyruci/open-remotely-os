using RemotelyOS.Bash.Application;
using RemotelyOS.FileManagement.Application;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace RemotelyOS.Client.RemoteBash
{
    public partial class RemoteBashView : UserControl
    {
        private readonly RemoteBashController _application;
        private readonly Form _parent;

        public RemoteBashController Application { get { return _application; } }

        public RemoteBashView(RemoteBashController application, Form parent)
        {
            _parent = parent;
            _parent.FormClosing += _parent_FormClosing;
            _application = application;
            _application.BashStreamOut += _application_BashStreamOut;
            InitializeComponent();
        }

        private void _parent_FormClosing(object? sender, FormClosingEventArgs e)
        {
            _application?.Connection.StopAsync();
        }

        private void _application_BashStreamOut(object? sender, byte[] data)
        {
            var outputLine = Encoding.UTF8.GetString(data);
            lock (this.txtCommandLine)
            {
                this.Invoke(() =>
                {
                    if (this.txtCommandLine.TextLength <= 0)
                    {
                        outputLine = outputLine.Replace("\r\n", null);
                    }
                    if (this._lastLine != outputLine.Substring(2))
                    {
                        this.txtCommandLine.AppendText(outputLine + Environment.NewLine);
                    }
                });
            }
        }

        private string _lastLine = string.Empty;
        private void textBox_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Enter)
            {
                this._lastLine = this.txtCommandLine.Text.Substring(this.txtCommandLine.GetFirstCharIndexOfCurrentLine());
                var str = this._lastLine.Substring(this._lastLine.IndexOf('>') + 1);

                _ = this._application.Input(Encoding.UTF8.GetBytes(str));

                e.Handled = true;
            }
            else if (e.KeyChar == (char)Keys.Back)
            {
                var str = this.txtCommandLine.Text.Substring(this.txtCommandLine.GetFirstCharIndexOfCurrentLine());
                if (str.Length > 1)
                {
                    if (str.Substring(str.Length - 1) == ">")
                    {
                        e.Handled = true;
                    }
                }
            }
        }
    }
}
