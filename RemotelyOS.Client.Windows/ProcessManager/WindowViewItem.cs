using Microsoft.VisualBasic.ApplicationServices;
using RemotelyOS.ProcessManager.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.ProcessManager
{
    public class WindowViewItem : ListViewItem
    {
        public WindowViewItem(WindowInformation information)
        {
            Information = information;

            this.Text = information.WindowHandle.ToString();
            this.SubItems.Add(information.ProcessName);
            this.SubItems.Add(information.WindowTitle);
        }

        public void Update(WindowInformation information)
        {
            Information = information;

            this.Text = information.WindowHandle.ToString();
            this.SubItems[1].Text = (information.ProcessName);
            this.SubItems[2].Text = (information.WindowTitle);
        }

        public WindowInformation Information { get; private set; }
    }
}
