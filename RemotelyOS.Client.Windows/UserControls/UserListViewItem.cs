using RemotelyOS.Client.Core;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.UserControls
{
    public class UserListViewItem : ListViewItem
    {
        private readonly List<UserListViewItem> collection;
        private readonly ListView listView;
        private readonly FlowLayoutPanel screenWall;

        public long Target { get; set; }
        public ResourceBasicInfoCommandData Info { get; }

        public UserListViewItem(long target, ResourceBasicInfoCommandData info, List<UserListViewItem> collection, ListView listView, FlowLayoutPanel screenWall)
        {
            ScreenView = new ScreenView($"{info.Machine}@{info.Describe}");
            Info = info;
            Target = target;
            Text = $"{info.Country}/{info.City}";
            //this.SubItems.Add(info.NetworkInfo);
            this.SubItems.Add(info.IPAddress);
            this.SubItems.Add(info.Machine);
            this.SubItems.Add(info.UserName);
            this.SubItems.Add(info.Version.ToString());
            this.SubItems.Add(info.OSName);
            this.SubItems.Add(info.Time.ToString());
            //this.SubItems.Add(info.Antivirus);
            this.SubItems.Add(info.Describe);
            this.SubItems.Add(info.Group);
            //this.SubItems.Add(info.IsAdministrator ? "是" : "否");
            //this.SubItems.Add(string.Empty);
            this.SubItems.Add("关闭");
            this.SubItems.Add(info.TaskProcess);
            //this.SubItems.Add("0");
            this.collection = collection;
            this.listView = listView;
            this.screenWall = screenWall;

            this.collection.Add(this);
        }

        private bool _isViewOpen;
        public bool IsViewOpen
        {
            get => _isViewOpen;
            set
            {
                if (value)
                {
                    if (!_isViewOpen)
                    {
                        _isViewOpen = true;
                        screenWall.Controls.Add(ScreenView);
                        UpdateScreenText("打开");
                    }
                }
                else
                {
                    if (_isViewOpen)
                    {
                        _isViewOpen = false;
                        screenWall.Controls.Remove(ScreenView);
                        UpdateScreenText("关闭");
                    }
                }
            }
        }


        private bool _isShow;
        public bool IsVisble
        {
            get => _isShow;
            set
            {

                if (value)
                {
                    if (!_isShow)
                    {
                        _isShow = true;
                        listView.Items.Add(this);

                    }
                }
                else
                {
                    if (_isShow)
                    {
                        _isShow = false;
                        this.Remove();

                    }
                }
            }
        }

        public ScreenView ScreenView { get; }

        public void UpdateScreenText(string title)
        {
            this.SubItems[this.SubItems.Count - 2].Text = title;
        }

        public void UpdateActiveWindowTitle(string title)
        {
            //this.SubItems[this.SubItems.Count - 3].Text = title;
        }
        public void UpdateUnActiveTime(string title)
        {
            //this.SubItems[this.SubItems.Count - 1].Text = title;
        }
        public string Describe
        {
            get
            {
                return this.SubItems[this.SubItems.Count - 4].Text;
            }
            set
            {
                //this.Info.Describe = value;
                this.SubItems[this.SubItems.Count - 4].Text = value;
            }
        }

        public new string Group
        {
            get
            {
                return this.SubItems[this.SubItems.Count - 3].Text;
            }
            set
            {
                //this.Info.Group = value;
                this.SubItems[this.SubItems.Count - 3].Text = value;
            }
        }

        public void Dispose()
        {
            IsViewOpen = false;
            IsVisble = false;
            this.collection.Remove(this);
        }
    }
}
