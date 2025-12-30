using RemotelyOS.FileManagement.Core.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.RemoteFile
{
    public class TransferViewItem : ListViewItem
    {
        private FileInformation fileInformation;
        private Func<TransferViewItem, Task> execute;

        private ListViewSubItem sizeSubItem;
        private ListViewSubItem sendSubItem;
        private ListViewSubItem timeSubItem;
        private ListViewSubItem speedSubItem;
        private ListViewSubItem progressSubItem;
        private ListViewSubItem stateSubItem;

        public event Func<string, bool> ItemChanged;

        public FileInformation FileInformation => fileInformation;

        public long TotalSize { get; }

        public long TransferSize { get; set; }

        public bool IsCompeleted { get; set; }

        public CancellationTokenSource Cancellation { get; set; } = new CancellationTokenSource();

        public TransferViewItem(string fileName, long size, int imageIndex, FileInformation fileInformation, Func<TransferViewItem, Task> execute)
        {
            sizeSubItem = new ListViewSubItem(this, Math.Round(size / 1024 / 1024d, 2) + "MB");
            sendSubItem = new ListViewSubItem(this, "--");
            timeSubItem = new ListViewSubItem(this, "--");
            speedSubItem = new ListViewSubItem(this, "--");
            progressSubItem = new ListViewSubItem(this, "0");
            stateSubItem = new ListViewSubItem(this, "等待中");

            this.Text = fileName;
            this.SubItems.Add(sizeSubItem);
            this.SubItems.Add(sendSubItem);
            this.SubItems.Add(timeSubItem);
            this.SubItems.Add(speedSubItem);
            this.SubItems.Add(progressSubItem);
            this.SubItems.Add(stateSubItem);
            this.ImageIndex = imageIndex;
            this.fileInformation = fileInformation;
            this.execute = execute;
            this.last = size;

        }

        public void SetTime(long second)
        {
            ListView?.Invoke(() =>
            {
                this.timeSubItem.Text = second < 60 ? second + "秒" : $"{Math.Round(second / 60d)}分:{Math.Round(second % 60d)}秒";
            });

        }

        public void SetSpeed(double speed)
        {
            //ListView?.Invoke(() => { });

            ListView?.Invoke(() =>
            {
                this.speedSubItem.Text = Math.Round(speed / 1024, 2) + "KB/s";
            });

        }

        public void SetProgress(double progress)
        {
            ListView?.Invoke(() =>
            {
                this.progressSubItem.Text = Math.Round(progress, 2).ToString();
                this.sendSubItem.Text = Math.Round(TransferSize / 1024d / 1024d, 2) + "MB";
            });

        }


        public void SetState(string state)
        {
            ListView?.Invoke(() =>
            {
                this.stateSubItem.Text = state;
            });

        }

        public void Start()
        {
            var timer = new System.Timers.Timer();
            timer.Interval = 1000;
            timer.Elapsed += Timer_Elapsed;
            timer.Enabled = true;

            this.execute?.Invoke(this);
        }

        private long totalSecond = 0;
        private long last;
        private void Timer_Elapsed(object? sender, System.Timers.ElapsedEventArgs e)
        {
            var diff = TransferSize - last;

            SetSpeed(diff);

            last = TransferSize;

            totalSecond++;

            SetTime(totalSecond);

            if (Cancellation.Token.IsCancellationRequested || IsCompeleted)
            {
                SetSpeed(0);
                (sender as System.Timers.Timer)?.Stop();
            }
        }

    }
}
