using SharpDX.Direct3D11;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client
{
    public partial class ProgressWindow : Form
    {
        public ProgressWindow()
        {
            InitializeComponent();
        }


        public CancellationTokenSource CancellationTokenSource { get; set; } = new CancellationTokenSource();

        public void SetMessgae(string message)
        {
            if (CancellationTokenSource.IsCancellationRequested)
            {
                return;
            }
            if (SynchronizationContext.Current == null)
            {
                this.Invoke(() =>
                {
                    messageBox.Text = message;
                });
            }
            else
            {
                messageBox.Text = message;
            }
        }
        public void SetPrecent(int percent)
        {
            if (CancellationTokenSource.IsCancellationRequested)
            {
                return;
            }
            if (SynchronizationContext.Current == null)
            {
                this.Invoke(() =>
                {
                    progressBar1.Value = percent;
                });
            }
            else
            {
                progressBar1.Value = percent;
            }

        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            CancellationTokenSource.Cancel();
            base.OnFormClosing(e);
        }
    }
}
