using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client.UserControls
{
    public partial class ScreenView : UserControl
    {
        public ScreenView(string desc)
        {
            InitializeComponent();
            label1.Text = desc;
        }

        public void SetImage(Bitmap bitmap)
        {
            this.Height = bitmap.Height;
            this.Width = bitmap.Width;
            viewBox.Image = bitmap;
        }
    }
}
