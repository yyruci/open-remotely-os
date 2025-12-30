using Microsoft.VisualBasic.ApplicationServices;
using RemotelyOS.ProcessManager.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.ProcessManager
{
    public class ProcessViewItem : ListViewItem
    {
        public ProcessViewItem(ProcessInformation information)
        {
            Information = information;

            this.Text = information.ProcessId.ToString();
            this.SubItems.Add(information.ProcessName);
            this.SubItems.Add(information.WindowName);
            this.SubItems.Add(information.WindowHandler.ToString());
            this.SubItems.Add(((double)information.WorkingSet64 / 1024 / 1024).ToString("0.00") + " MB");
            this.SubItems.Add(information.Threads.ToString());
            this.SubItems.Add(information.SessionId.ToString());
            this.SubItems.Add(information.User);
            this.SubItems.Add(information.LocalPath);
        }

        public void Update(ProcessInformation information)
        {
            Information = information;

            this.Text = information.ProcessId.ToString();
            this.SubItems[1].Text = (information.ProcessName);
            this.SubItems[2].Text = (information.WindowName);
            this.SubItems[3].Text = (information.WindowHandler.ToString());
            this.SubItems[4].Text = (((double)information.WorkingSet64 / 1024 / 1024).ToString("0.0000") + " MB");
            this.SubItems[5].Text = (information.Threads.ToString());
            this.SubItems[6].Text = (information.SessionId.ToString());
            this.SubItems[7].Text = (information.User);
            this.SubItems[8].Text = (information.LocalPath);
            
        }



        public ProcessInformation Information { get; private set; }
    }
}
