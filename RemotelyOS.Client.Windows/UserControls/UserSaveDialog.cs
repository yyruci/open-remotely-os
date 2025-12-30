using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Windows.Forms;

public class UserSaveDialog : Form
{
    public string SelectedFilePath { get; private set; } = string.Empty;
    private string _presetName = string.Empty;
    public string DefaultFileName
    {
        get => _presetName;
        set => _presetName = value ?? string.Empty;
    }

    #region 控件
    private TableLayoutPanel _mainLayout;
    private ToolStrip _toolStrip;
    private ToolStripLabel _tbAddressLable;
    private ToolStripTextBox _tbAddress;
    private ToolStripButton _btnUp;

    private SplitContainer _split;
    private TreeView _tree;
    private ListView _list;
    private ImageList _smallIcons;

    private TextBox _txtFileName;
    private Button _btnSave, _btnCancel;

    private string _currentFolder = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
    #endregion

    public UserSaveDialog()
    {
        Text = "另存为";
        //FormBorderStyle = FormBorderStyle.FixedDialog;
        //MinimizeBox = MaximizeBox = false;
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(800, 500);

        BuildMainLayout();
        BuildToolbar();
        BuildExplorer();
        BuildBottomPanel();

        Navigate(_currentFolder);


    }

    protected override void OnShown(EventArgs e)
    {
        base.OnShown(e);

        _txtFileName.Text = _presetName;
    }

    #region 1. 骨架：左侧 200，右侧剩余全部给文件列表
    private void BuildMainLayout()
    {
        _mainLayout = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 1,
            RowCount = 3,
            BackColor = Color.White
        };
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 28));   // 工具栏
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));   // 浏览器
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));   // 按钮区
        Controls.Add(_mainLayout);
    }
    #endregion

    #region 2. 工具栏：地址栏横向占满
    private void BuildToolbar()
    {
        _toolStrip = new ToolStrip { GripStyle = ToolStripGripStyle.Hidden, RenderMode = ToolStripRenderMode.System };
        _btnUp = new ToolStripButton("↑", null, (_, _) =>
        {
            var parent = Directory.GetParent(_currentFolder);
            if (parent != null) Navigate(parent.FullName);
        });
        _tbAddressLable = new ToolStripLabel
        {
            Text = "地址："
        };
        _tbAddress = new ToolStripTextBox
        {
            Name = "地址",
            TextBox = {
                Width = 600,
                Anchor = AnchorStyles.Left | AnchorStyles.Right
            }   // 关键
        };
        _tbAddress.KeyDown += (s, e) =>
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                var path = _tbAddress.Text.Trim('"');
                if (Directory.Exists(path)) Navigate(path);
            }
        };
        // 关键：横向占满
        _tbAddress.TextBox.AutoSize = false;
        _tbAddress.Dock = DockStyle.Fill;
        _toolStrip.Items.AddRange(new ToolStripItem[] { _btnUp, new ToolStripSeparator(), _tbAddressLable, _tbAddress });
        _mainLayout.Controls.Add(_toolStrip, 0, 0);
    }
    #endregion

    #region 3. 浏览器：左侧 200 px 固定，右侧列表占剩余
    private void BuildExplorer()
    {
        _split = new SplitContainer
        {
            Dock = DockStyle.Fill,
            FixedPanel = FixedPanel.Panel1,
            SplitterDistance = 300,
            BackColor = Color.White
        };

        _tree = new TreeView { Dock = DockStyle.Fill, ShowLines = true, HideSelection = false, ImageList = _smallIcons = new ImageList { ImageSize = new Size(16, 16) } };
        BuildQuickTree();
        _split.Panel1.Controls.Add(_tree);

        _list = new ListView { Dock = DockStyle.Fill, View = View.Details, FullRowSelect = true, GridLines = true, SmallImageList = _smallIcons, MultiSelect = false };
        _list.Columns.Add("名称", 250);
        _list.Columns.Add("修改日期", 140);
        _list.Columns.Add("类型", 120);
        _list.Columns.Add("大小 (KB)", 80, HorizontalAlignment.Right);
        // 点击文件 → 同步文件名
        _list.SelectedIndexChanged += (s, e) =>
        {
            if (_list.SelectedItems.Count > 0 && _list.SelectedItems[0].Tag is string file && File.Exists(file))
                _txtFileName.Text = Path.GetFileName(file);
        };
        _split.Panel2.Controls.Add(_list);

        _tree.AfterSelect += (s, e) => { if (e.Node?.Tag is string p && Directory.Exists(p)) Navigate(p); };
        _list.DoubleClick += (s, e) => { if (_list.SelectedItems.Count > 0 && _list.SelectedItems[0].Tag is string fp && Directory.Exists(fp)) Navigate(fp); };

        _mainLayout.Controls.Add(_split, 0, 1);
    }

    private void BuildQuickTree()
    {
        var root = _tree.Nodes.Add("此电脑");
        // 此电脑图标
        root.ImageKey = root.SelectedImageKey = GetIconKey("::{20D04FE0-3AEA-1069-A2D8-08002B30309D}", true);

        // 桌面
        var deskPath = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
        var desk = root.Nodes.Add("桌面");
        desk.Tag = deskPath;
        desk.ImageKey = desk.SelectedImageKey = GetIconKey(deskPath, true);

        // 文档
        var docsPath = Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);
        var docs = root.Nodes.Add("文档");
        docs.Tag = docsPath;
        docs.ImageKey = docs.SelectedImageKey = GetIconKey(docsPath, true);

        // 所有磁盘
        foreach (var d in DriveInfo.GetDrives().Where(di => di.IsReady))
        {
            var nd = root.Nodes.Add($"{d.Name} ({d.VolumeLabel})");
            nd.Tag = d.RootDirectory.FullName;
            nd.ImageKey = nd.SelectedImageKey = GetIconKey(d.RootDirectory.FullName, true);
        }
        root.Expand();
    }
    #endregion

    #region 4. 底部按钮区（锁死高度，按钮完整可见）
    private void BuildBottomPanel()
    {
        var bottom = new TableLayoutPanel
        {
            Dock = DockStyle.Fill,
            ColumnCount = 3,
            RowCount = 2,
            Padding = new Padding(9, 3, 9, 3),   // ←上下 3
            BackColor = Color.White,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            MaximumSize = new Size(0, 90)   // ←加这里，限制最高 40 px
        };
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        bottom.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        bottom.Controls.Add(new Label { Text = "文件名(&N):", Anchor = AnchorStyles.Left, TextAlign = ContentAlignment.MiddleLeft }, 0, 0);
        _txtFileName = new TextBox { Anchor = AnchorStyles.Left | AnchorStyles.Right };
        bottom.Controls.Add(_txtFileName, 1, 0);
        bottom.SetColumnSpan(_txtFileName, 2);

        var btnPanel = new FlowLayoutPanel { FlowDirection = FlowDirection.RightToLeft };
        _btnSave = new Button { Text = "保存(&S)", Height = 30, Width = 80 };
        _btnCancel = new Button { Text = "取消", Height = 30, Width = 80 };
        btnPanel.Controls.AddRange(new Control[] { _btnCancel, _btnSave });
        bottom.Controls.Add(btnPanel, 2, 1);

        _btnSave.Click += (_, _) =>
        {
            if (string.IsNullOrWhiteSpace(_txtFileName.Text))
            {
                MessageBox.Show("请输入文件名");
                return;
            }

            string name = _txtFileName.Text;

            SelectedFilePath = Path.Combine(_currentFolder, name);
            DialogResult = DialogResult.OK;
        };
        _btnCancel.Click += (_, _) =>
        {
            DialogResult = DialogResult.Cancel;
            this.Close();
        };
        _mainLayout.Controls.Add(bottom, 0, 2);
    }
    #endregion

    #region 5. 导航 & 图标（磁盘 vs 文件夹 vs 快捷方式真实图标）
    private void Navigate(string path)
    {
        _currentFolder = path;
        _tbAddress.Text = path;
        _list.Items.Clear();

        try
        {
            foreach (var dir in Directory.GetDirectories(path).OrderBy(d => d))
            {
                var di = new DirectoryInfo(dir);
                var lvi = _list.Items.Add(di.Name);
                lvi.ImageKey = GetIconKey(dir, true);
                lvi.SubItems.Add(di.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                lvi.SubItems.Add("文件夹");
                lvi.SubItems.Add("");
                lvi.Tag = dir;
            }
            foreach (var file in Directory.GetFiles(path).OrderBy(f => f))
            {
                var fi = new FileInfo(file);
                var lvi = _list.Items.Add(fi.Name);
                lvi.ImageKey = GetIconKey(file, false);
                lvi.SubItems.Add(fi.LastWriteTime.ToString("yyyy-MM-dd HH:mm"));
                lvi.SubItems.Add(GetTypeName(file));
                lvi.SubItems.Add((fi.Length / 1024.0).ToString("0.##"));
                lvi.Tag = file;
            }
            SyncTreeSelection(path);
        }
        catch (Exception ex)
        {
            MessageBox.Show("无法访问目录：" + ex.Message);
        }
    }

    private void SyncTreeSelection(string path)
    {
        void Walk(TreeNode n)
        {
            if (n.Tag is string p && string.Equals(p, path, StringComparison.OrdinalIgnoreCase))
            {
                _tree.AfterSelect -= dummy;
                _tree.SelectedNode = n;
                _tree.AfterSelect += dummy;
                n.Expand();
                return;
            }
            foreach (TreeNode c in n.Nodes) Walk(c);
        }
        void dummy(object s, TreeViewEventArgs e) { }
        foreach (TreeNode n in _tree.Nodes) Walk(n);
    }
    private readonly Dictionary<string, string> _iconCache = new();
    private string GetIconKey(string path, bool isFolder)
    {
        var cacheKey = $"{path.ToLowerInvariant()}|{isFolder}";
        if (_iconCache.TryGetValue(cacheKey, out var k)) return k;

        Icon? icon = null;
        if (isFolder)
            icon = NativeShell.GetFolderIcon(path);
        else
            icon = NativeShell.GetFileIcon(path);

        if (icon != null)
        {
            var key = Guid.NewGuid().ToString("N");
            _smallIcons.Images.Add(key, icon);
            _iconCache[cacheKey] = key;
            return key;
        }
        return "";
    }
    //============== 3. 完全替换 GetTypeName ===============
    private static string GetTypeName(string file)
    {
        return NativeShell.GetTypeName(file) ?? (Path.GetExtension(file).ToLower() + " 文件");
    }
}


internal static class NativeShell
{
    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Auto)]
    private struct SHFILEINFO
    {
        public IntPtr hIcon;
        public int iIcon;
        public uint dwAttributes;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szDisplayName;
        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
        public string szTypeName;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Auto)]
    private static extern IntPtr SHGetFileInfo(string pszPath, uint dwFileAttributes, ref SHFILEINFO psfi, uint cbFileInfo, uint uFlags);

    private const uint SHGFI_ICON = 0x100, SHGFI_SMALLICON = 0x1, SHGFI_TYPENAME = 0x400;

    public static Icon? GetFileIcon(string path)
    {
        var info = new SHFILEINFO();
        // 不含 USEFILEATTRIBUTES，Shell 会解析真实目标（含快捷方式）
        var flags = SHGFI_ICON | SHGFI_SMALLICON;
        var res = SHGetFileInfo(path, 0, ref info, (uint)Marshal.SizeOf(info), flags);
        if (res == IntPtr.Zero) return null;
        var icon = Icon.FromHandle(info.hIcon);
        var ret = (Icon)icon.Clone();
        DestroyIcon(info.hIcon);
        return ret;
    }
    public static Icon? GetFolderIcon(string? path = null)
    {
        var info = new SHFILEINFO();
        var flags = SHGFI_ICON | SHGFI_SMALLICON;
        // 如果 path 为 null 就退回到旧逻辑取“C:\”
        var res = SHGetFileInfo(path ?? @"C:\", 0, ref info, (uint)Marshal.SizeOf(info), flags);
        if (res == IntPtr.Zero) return null;
        var icon = Icon.FromHandle(info.hIcon);
        var ret = (Icon)icon.Clone();
        DestroyIcon(info.hIcon);
        return ret;
    }

    public static string? GetTypeName(string path)
    {
        var info = new SHFILEINFO();
        var flags = SHGFI_TYPENAME;
        var res = SHGetFileInfo(path, 0, ref info, (uint)Marshal.SizeOf(info), flags);
        return res == IntPtr.Zero ? null : info.szTypeName;
    }

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);


}
    #endregion