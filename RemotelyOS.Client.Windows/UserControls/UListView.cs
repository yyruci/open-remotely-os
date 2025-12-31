using RemotelyOS.Desktop.Service;
using RemotelyOS.Shared.Win32;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client.Simple.UserControls
{
    public class UListView : ListView
    {
        public bool UseWindowsThemStyle { get; set; } = true;

        private const uint WM_CHANGEUISTATE = 0x127;

        private const short UIS_SET = 1;
        private const short UISF_HIDEFOCUS = 0x1;
        private readonly nint _removeDots = new nint(UIS_SET << 16 | (int)UISF_HIDEFOCUS);

        private ListViewColumnSorter _sorter = new ListViewColumnSorter();
        public UListView()
        {
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
            ListViewItemSorter = _sorter;
            View = View.Details;
            FullRowSelect = true;
        }

        protected override void OnColumnClick(ColumnClickEventArgs e)
        {
            base.OnColumnClick(e);

            // Determine if clicked column is already the column that is being sorted.
            if (e.Column == _sorter.SortColumn)
            {
                // Reverse the current sort direction for this column.
                _sorter.Order = _sorter.Order == SortOrder.Ascending
                    ? SortOrder.Descending
                    : SortOrder.Ascending;
            }
            else
            {
                // Set the column number that is to be sorted; default to ascending.
                _sorter.SortColumn = e.Column;
                _sorter.Order = SortOrder.Ascending;
            }

            // Perform the sort with these new sort options.
            if (!VirtualMode)
                Sort();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            if (UseWindowsThemStyle)
            {
                //if (PlatformHelper.RunningOnMono) return;

                if (PlatformHelper.VistaOrHigher)
                {
                    // set window theme to explorer
                    User32.SetWindowTheme(Handle, "explorer", null);
                }

                if (PlatformHelper.XpOrHigher)
                {
                    // removes the ugly dotted line around focused item
                    User32.SendMessage(Handle, WM_CHANGEUISTATE, _removeDots, nint.Zero);
                }
            }
        }





        /// <summary>
        /// 进度条列索引
        /// </summary>
        private int? _progressColumnIndex = -1;
        public int? ProgressColumnIndex
        {
            get
            {
                return _progressColumnIndex;
            }
            set
            {
                _progressColumnIndex = value;
            }
        }

        /// <summary>
        /// 进度条最大值
        /// </summary>
        private int _progressMaximun = 100;
        public int ProgressMaximun
        {
            get
            {
                return _progressMaximun;
            }
        }

        protected override void OnDrawColumnHeader(DrawListViewColumnHeaderEventArgs e)
        {
            e.DrawDefault = true;
            base.OnDrawColumnHeader(e);
        }

        protected override void OnDrawSubItem(DrawListViewSubItemEventArgs e)
        {
            if (ProgressColumnIndex.HasValue && e.ColumnIndex == ProgressColumnIndex.Value)
            {
                var item = e.Item.SubItems[ProgressColumnIndex.Value];
                var rect = item.Bounds;

                //绘制进度条
                var g = e.Graphics;
                var progressRect = new Rectangle(rect.X + 1, rect.Y + 3, rect.Width - 2, rect.Height - 5);
                using var borderPen = new Pen(Color.Blue, 1);
                g.DrawRectangle(borderPen, progressRect);

                //绘制进度
                var progressMaxWidth = progressRect.Width - 1;
                var unit = progressMaxWidth * 1.0 / (_progressMaximun * 100);
                float.TryParse(item.Text, out float fValue);
                var percent = fValue * unit * 100;
                if (percent >= progressMaxWidth) percent = progressMaxWidth;
                using var fillBrush = new SolidBrush(Color.Blue);
                g.FillRectangle(fillBrush, new RectangleF(progressRect.X + 1, progressRect.Y + 1, (float)percent, progressRect.Height - 1));

                //绘制进度百分比
                percent = fValue;
                var percentText = $"{Math.Round(percent, 2)}% ...";
                if (fValue >= _progressMaximun) percentText = "已完成";
                var size = TextRenderer.MeasureText(percentText.ToString(), Font);
                var x = rect.X + (progressRect.Width - size.Width) / 2.0;
                var y = rect.Y + (progressRect.Height - size.Height) / 2.0 + 3;
                using var textBrush = new SolidBrush(Color.Black);
                g.DrawString(percentText, Font, textBrush, (float)x, (float)y);
            }
            else
            {
                e.DrawDefault = true;
            }
            base.OnDrawSubItem(e);
        }
    }
}
