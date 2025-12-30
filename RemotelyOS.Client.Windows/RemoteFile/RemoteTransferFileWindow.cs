using RemotelyOS.FileManagement.Application;
using RemotelyOS.FileManagement.Core;
using RemotelyOS.FileManagement.Core.Models;
using RemotelyOS.Client.RemoteFile;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static RemotelyOS.Shared.Win32.User32;

namespace RemotelyOS.Client
{
    public partial class RemoteTransferFileWindow : Form
    {
        private readonly RemoteFileController application;

        private ImageList _imgList = new ImageList();
        private Hashtable _icoHash = new Hashtable();
        private FileIconUtil _iconUtil = new FileIconUtil();
        private FileStreamManagement _fileStreamManagement = new FileStreamManagement();
        private bool _initiativeClose;
        private const int TRANSFER_BLOCK_SIZE = 1024 * 1024;
        public RemoteTransferFileWindow(RemoteFileController application)
        {
            InitializeComponent();
            this.application = application;
            //this.application.ApplicationReady += Application_ApplicationReady;
            this.application.AppClosed += Application_ApplicationClosed;
            _imgList.ColorDepth = ColorDepth.Depth16Bit;
            this.locallistView.SmallImageList = _imgList;
            this.remotelistView.SmallImageList = _imgList;
            this.transferlistView.SmallImageList = _imgList;
            this.transferlistView.ProgressColumnIndex = 5;

            RemoteGoToHome();
            LocalGoToHome();
        }

        //private void Application_ApplicationReady(object? sender, EventArgs e)
        //{
        //    this.Invoke(new Action(() =>
        //    {

        //    }));

        //}

        private void button6_Click(object sender, EventArgs e)
        {
            RemoteGoToHome();
        }

        private void RemoteGoToHome()
        {
            if (this.application.BasicFileInfo is { } basicInfo)
            {

                remoteURL.Items.Clear();
                foreach (var item in basicInfo.Files)
                {
                    remoteURL.Items.Add(item);
                }
                LoadFileToView(remotelistView, basicInfo.Files);
            }
        }

        private void LocalGoToHome()
        {

            var home = FileCommon.GetDrivelist();
            home.AddRange(FileCommon.GetSpecialFolder());

            localURL.Items.Clear();
            home.ForEach(c => localURL.Items.Add(c));
            LoadFileToView(locallistView, home);
        }

        private FileViewItem CreateItem(FileInformation file)
        {
            switch (file.FileType)
            {
                case FileType.File:
                    {
                        if (file.Icon == null)
                        {

                            string extension = Path.GetExtension(file.FullName);
                            if (extension == "")
                                extension = ".xxxxx";
                            return new FileViewItem(file, IcoIndex(extension, true));
                        }
                        else
                        {
                            if (!this._icoHash.ContainsKey(file.FullName))
                            {
                                using (var ms = new MemoryStream(file.Icon))
                                    _imgList.Images.Add(new Icon(ms));
                                _icoHash.Add(file.FullName, _imgList.Images.Count - 1);
                            }

                            var index = (int)_icoHash[file.FullName];

                            return new FileViewItem(file, index);
                        }
                    }
                case FileType.Folder:
                    return new FileViewItem(file, IcoIndex("DIR", false));
                case FileType.Disk:
                    return new FileViewItem(file, IcoIndex("", true));
            }
            throw new Exception();
        }
        private int IcoIndex(string extension, bool isFile)
        {
            if (this._icoHash.ContainsKey(extension))
            {
                return (int)_icoHash[extension];
            }
            else
            {
                if (isFile)
                {
                    _imgList.Images.Add(this._iconUtil.GetIcon(extension, false).ToBitmap());
                    _icoHash.Add(extension, _imgList.Images.Count - 1);
                    return (int)_icoHash[extension];
                }
                else
                {
                    _imgList.Images.Add(_iconUtil.GetDirectoryIcon(false).ToBitmap());
                    _icoHash.Add(extension, _imgList.Images.Count - 1);
                    return (int)_icoHash[extension];
                }
            }
        }

        private void Application_ApplicationClosed(object? sender, EventArgs e)
        {
            if (!_initiativeClose)
            {
                MessageBox.Show("文件传输连接已断开!");
            }
        }
        protected override void OnClosed(EventArgs e)
        {
            _initiativeClose = true;
            application.Connection.StopAsync();
            base.OnClosed(e);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            LocalGoToHome();
        }

        private async void button5_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.GetDirectoryName(remoteURL.Text);
                remoteURL.Text = path;
                if (string.IsNullOrEmpty(path))
                {
                    RemoteGoToHome();
                }
                else
                {
                    if (await this.application.GetFilesAsync(path) is { } response)
                    {
                        this.Invoke(() =>
                        {
                            if (response.IsOK)
                                LoadFileToView(remotelistView, response.Files);
                            else
                                MessageBox.Show(response.Message);
                        });
                    }
                }
            }
            catch (Exception)
            {
                RemoteGoToHome();
            }
        }

        private void LoadFileToView(ListView listView, List<FileInformation> files)
        {
            if (files is { })
            {
                listView.Items.Clear();
                foreach (var item in files)
                {
                    listView.Items.Add(CreateItem(item));
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            RefreshRemote();
        }

        private async void RefreshRemote()
        {
            if (await this.application.GetFilesAsync(remoteURL.Text) is { } response)
            {
                this.Invoke(() =>
                {
                    if (response.IsOK)
                        LoadFileToView(remotelistView, response.Files);
                    else
                        MessageBox.Show(response.Message);
                });
            }
        }

        private void button_Click(object sender, EventArgs e)
        {
            RefreshLocal();
        }

        private void RefreshLocal()
        {
            if (GetLocalFiles(localURL.Text) is { } files)
            {
                LoadFileToView(locallistView, files);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Path.GetDirectoryName(localURL.Text);
                localURL.Text = path;
                if (string.IsNullOrEmpty(path))
                {
                    LocalGoToHome();
                }
                else
                {
                    LoadFileToView(locallistView, GetLocalFiles(path));
                }
            }
            catch (Exception)
            {
                LocalGoToHome();
            }
        }

        private List<FileInformation> GetLocalFiles(string folder)
        {
            try
            {
                var files = new List<FileInformation>();
                files.AddRange(Directory.GetDirectories(folder).Select(c =>
                {
                    var info = new DirectoryInfo(c);
                    return new FileInformation
                    {
                        As = Path.GetFileName(c),
                        FullName = c,
                        Size = 0,
                        Access = info.LastAccessTime,
                        Create = info.CreationTime,
                        FileType = FileType.Folder,
                        LastModify = info.LastWriteTime
                    };
                }));
                files.AddRange(Directory.GetFiles(folder).Select(c =>
                {
                    var info = new FileInfo(c);
                    return new FileInformation
                    {
                        As = Path.GetFileName(c),
                        FullName = c,
                        Size = info.Length,
                        Access = info.LastAccessTime,
                        Create = info.CreationTime,
                        FileType = FileType.File,
                        LastModify = info.LastWriteTime
                    };
                }));
                return files;
            }
            catch (Exception)
            {
                return new List<FileInformation>();
            }


        }

        private void locallistView_DoubleClick(object sender, EventArgs e)
        {
            if (locallistView.SelectedItems.Count > 0)
            {
                var viewItem = locallistView.SelectedItems[0] as FileViewItem;
                if (viewItem != null && viewItem.FileInformation.FileType is FileType.Folder or FileType.Disk)
                {
                    localURL.Text = viewItem.FileInformation.FullName;
                    LoadFileToView(locallistView, GetLocalFiles(viewItem.FileInformation.FullName));
                }
            }
        }

        private async void remotelistView_DoubleClick(object sender, EventArgs e)
        {
            if (remotelistView.SelectedItems.Count > 0)
            {
                var viewItem = remotelistView.SelectedItems[0] as FileViewItem;
                if (viewItem != null && viewItem.FileInformation.FileType is FileType.Folder or FileType.Disk)
                {
                    remoteURL.Text = viewItem.FileInformation.FullName;
                    if (await this.application.GetFilesAsync(viewItem.FileInformation.FullName) is { } response)
                    {
                        this.Invoke(() =>
                        {
                            if (response.IsOK)
                                LoadFileToView(remotelistView, response.Files);
                            else
                                MessageBox.Show(response.Message);
                        });
                    }
                }
            }
        }

        private async void remoteURL_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (remoteURL.SelectedItem is FileInformation { } file)
            {
                if (await this.application.GetFilesAsync(file.FullName) is { } response)
                {
                    this.Invoke(() =>
                    {
                        remoteURL.Text = file.FullName;
                        if (response.IsOK)
                            LoadFileToView(remotelistView, response.Files);
                        else
                            MessageBox.Show(response.Message);
                    });
                }
            }
        }

        private async void localURL_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (localURL.SelectedItem is FileInformation { } file)
            {
                if (GetLocalFiles(localURL.Text) is { } files)
                {
                    localURL.Text = file.FullName;
                    LoadFileToView(locallistView, files);

                }
            }
        }

        private async void toolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (remotelistView.SelectedItems.Count > 0)
            {
                var localFolder = localURL.Text;

                foreach (FileViewItem item in remotelistView.SelectedItems)
                {
                    if (item.FileInformation.FileType is FileType.Disk)
                    {
                        MessageBox.Show("未支持的传输对象!");
                        return;
                    }
                }
                if (!Directory.Exists(localFolder))
                {
                    MessageBox.Show("请选择本地目录!");
                    return;
                }

                var globalIsResume = false;
                var globalOperation = ExecutePolicy.Replace;
                foreach (FileViewItem viewItem in remotelistView.SelectedItems)
                {
                    var path = viewItem.FileInformation.FullName;
                    if (viewItem.FileInformation.FileType == FileType.File)
                    {
                        string extension = Path.GetExtension(viewItem.FileInformation.FullName);
                        if (extension == "")
                            extension = ".xxxxx";

                        var transferViewItem = new TransferViewItem(viewItem.FileInformation.As, viewItem.FileInformation.Size, IcoIndex(extension, true), viewItem.FileInformation, async view =>
                        {
                            var offset = 0L;
                            var totalSize = view.FileInformation.Size;
                            var localFile = Path.Combine(localFolder, view.FileInformation.As);


                            if (File.Exists(localFile))
                            {
                                if (!globalIsResume)
                                {
                                    var dialog = new FileOperationMessageBox(viewItem.FileInformation.As);
                                    dialog.ShowDialog();
                                    globalIsResume = dialog.IsResume;
                                    globalOperation = dialog.Policy;
                                }
                            }

                            if (globalOperation is ExecutePolicy.Cancel or ExecutePolicy.Skip)
                            {
                                view.SetState("已取消");
                                return;
                            }

                            if (globalOperation == ExecutePolicy.Replace)
                                offset = 0;

                            if (globalOperation == ExecutePolicy.Continue)
                                offset = new FileInfo(localFile).Length;


                            view.TransferSize = offset;


                            while (offset < totalSize)
                            {
                                if (view.Cancellation.IsCancellationRequested)
                                {
                                    view.SetState($"已取消");
                                    break;
                                }
                                if (await application.ReadFileAsync(view.FileInformation.FullName, offset, TRANSFER_BLOCK_SIZE) is { } response)
                                {
                                    if (response.IsOK)
                                    {
                                        if (_fileStreamManagement.WriteFile(localFile, response.Data, offset))
                                            offset += response.Data.Length;
                                        else
                                        {
                                            log($"本地写入失败!");
                                            view.SetState($"本地写入失败!");
                                            break;
                                        }
                                    }
                                    else
                                    {
                                        log($"远程读取失败:{response.Message}");
                                        view.SetState($"远程读取失败:{response.Message}");
                                        break;
                                    }

                                }
                                view.TransferSize = offset;
                                view.SetProgress(offset / (float)totalSize * 100f);
                                view.SetState($"正在传输");
                            }

                            if (offset == totalSize)
                            {
                                view.SetProgress(100);
                                view.SetState("传输完成");
                            }
                            view.IsCompeleted = true;
                        });
                        transferlistView.Items.Add(transferViewItem);
                        transferViewItem.Start();


                    }
                    else if (viewItem.FileInformation.FileType == FileType.Folder)
                    {
                        var remoteFolder = viewItem.FileInformation.FullName;

                        log($"{remoteFolder}开始传输");


                        if (await this.application.GetRemoteFolderFileAsync(remoteFolder) is { } response)
                        {
                            if (response.IsOK)
                            {
                                log($"远程{remoteFolder}查找到{response.Files.Count}个文件");

                                var folderTotalSize = response.Files.Sum(c => c.Size);
                                var folderTransferOffset = 0L;

                                var transferViewItem = new TransferViewItem(viewItem.FileInformation.As, folderTotalSize, IcoIndex("DIR", false), viewItem.FileInformation, async view =>
                                {
                                    foreach (var item in response.Files)
                                    {
                                        if (view.Cancellation.IsCancellationRequested)
                                        {
                                            view.SetState($"已取消");
                                            break;
                                        }

                                        var offset = 0L;
                                        var totalSize = item.Size;
                                        //var localFile = Path.Combine(localFolder, item.FullName.Substring(Path.GetDirectoryName(remoteFolder).Length)); //有BUG

                                        var localFile = localFolder + (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "\\" : "/") + item.FullName.Substring(Path.GetDirectoryName(remoteFolder).Length);

                                        var newFolder = Path.GetDirectoryName(localFile);
                                        if (!Directory.Exists(newFolder))
                                            Directory.CreateDirectory(newFolder);

                                        var policy = ExecutePolicy.Replace;
                                        if (File.Exists(localFile))
                                        {
                                            if (!globalIsResume)
                                            {
                                                var dialog = new FileOperationMessageBox(item.As);
                                                dialog.ShowDialog();
                                                globalIsResume = dialog.IsResume;
                                                policy = dialog.Policy;

                                                if (globalIsResume)
                                                    globalOperation = policy;

                                            }
                                        }

                                        if (globalIsResume)
                                            policy = globalOperation;


                                        if (policy is ExecutePolicy.Cancel)
                                        {
                                            view.SetState("已取消");
                                            return;
                                        }

                                        if (policy is ExecutePolicy.Skip)
                                        {
                                            view.SetState("已取消");
                                            folderTotalSize -= totalSize;
                                            continue;
                                        }

                                        Debug.WriteLine(item.FullName);


                                        if (policy == ExecutePolicy.Replace)
                                            offset = 0;

                                        if (policy == ExecutePolicy.Continue)
                                        {
                                            if (!File.Exists(localFile))
                                                offset = 0;
                                            else
                                                offset = new FileInfo(localFile).Length;
                                        }

                                        folderTransferOffset += offset;
                                        view.TransferSize = folderTransferOffset;

                                        while (offset < totalSize)
                                        {
                                            if (view.Cancellation.IsCancellationRequested)
                                            {
                                                view.SetState($"已取消");
                                                break;
                                            }
                                            if (await application.ReadFileAsync(item.FullName, offset, TRANSFER_BLOCK_SIZE) is { } response)
                                            {
                                                if (response.IsOK)
                                                {
                                                    if (_fileStreamManagement.WriteFile(localFile, response.Data, offset))
                                                    {
                                                        offset += response.Data.Length;
                                                        folderTransferOffset += response.Data.Length;
                                                    }
                                                    else
                                                    {
                                                        log($"{localFile}本地写入失败!");
                                                        view.SetState($"本地写入失败!");
                                                        break;
                                                    }
                                                }
                                                else
                                                {
                                                    log($"远程读取失败:{response.Message}");
                                                    view.SetState($"远程读取失败:{response.Message}");
                                                    break;
                                                }

                                            }
                                            view.TransferSize = folderTransferOffset;
                                            view.SetProgress(folderTransferOffset / (float)folderTotalSize * 100f);
                                            view.SetState($"正在传输");
                                        }
                                    }
                                    //if (folderTotalSize == folderTransferOffset)
                                    //{
                                    //    view.SetProgress(100);
                                    //    view.SetState("传输完成");
                                    //}

                                    view.SetState("传输结束");

                                    view.IsCompeleted = true;
                                });
                                transferlistView.Items.Add(transferViewItem);
                                transferViewItem.Start();
                            }
                            else
                            {
                                log($"{remoteFolder}读取失败:{response.Message}");
                            }
                        }
                    }
                    //if (await this.application.GetFilesAsync(viewItem.FileInformation.FullName) is { } response)
                    //{
                    //    this.Invoke(() =>
                    //    {
                    //        if (response.IsOK)
                    //            LoadFileToView(remotelistView, response.Files);
                    //        else
                    //            MessageBox.Show(response.Message);
                    //    });
                    //}
                }


            }
        }

        private void log(string message)
        {
            Invoke(() => logTextBox.AppendText($"{DateTime.Now}:{message + Environment.NewLine}"));
        }

        private void 发送ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (locallistView.SelectedItems.Count > 0)
            {
                var remoteFolder = remoteURL.Text;

                foreach (FileViewItem item in remotelistView.SelectedItems)
                {
                    if (item.FileInformation.FileType is FileType.Disk)
                    {
                        MessageBox.Show("未支持的传输对象!");
                        return;
                    }
                }
                if (string.IsNullOrEmpty(remoteFolder))
                {
                    MessageBox.Show("请选择远程目录!");
                    return;
                }

                var globalIsResume = false;
                var globalOperation = ExecutePolicy.Replace;
                foreach (FileViewItem viewItem in locallistView.SelectedItems)
                {
                    var path = viewItem.FileInformation.FullName;
                    if (viewItem.FileInformation.FileType == FileType.File)
                    {
                        string extension = Path.GetExtension(viewItem.FileInformation.FullName);
                        if (extension == "")
                            extension = ".xxxxx";

                        var transferViewItem = new TransferViewItem(viewItem.FileInformation.As, viewItem.FileInformation.Size, IcoIndex(extension, true), viewItem.FileInformation, async view =>
                        {
                            var offset = 0L;
                            var totalSize = view.FileInformation.Size;
                            var remotePath = Path.Combine(remoteFolder, view.FileInformation.As);
                            var isResume = false;
                            var operation = ExecutePolicy.Replace;

                            if (await this.application.GetFileInformation(remotePath) is not { } remoteFile)
                            {
                                log("读取远程文件信息失败!");
                                view.SetState("读取远程文件信息失败!");
                                return;
                            }

                            if (!string.IsNullOrEmpty(remoteFile.FullName))
                            {
                                var dialog = new FileOperationMessageBox(remoteFile.As);
                                dialog.ShowDialog();
                                isResume = dialog.IsResume;
                                operation = dialog.Policy;
                            }

                            if (operation is ExecutePolicy.Cancel or ExecutePolicy.Skip)
                            {
                                view.SetState("已取消");
                                return;
                            }

                            if (operation == ExecutePolicy.Replace)
                                offset = 0;

                            if (operation == ExecutePolicy.Continue)
                                offset = remoteFile.Size;


                            view.TransferSize = offset;
                            while (offset < totalSize)
                            {
                                if (view.Cancellation.IsCancellationRequested)
                                {
                                    view.SetState($"已取消");
                                    break;
                                }

                                byte[] block;
                                try
                                {
                                    block = _fileStreamManagement.ReadFile(path, offset, TRANSFER_BLOCK_SIZE);
                                }
                                catch (Exception ex)
                                {
                                    log($"本地读取失败:{ex.Message}");
                                    view.SetState($"本地读取失败:{ex.Message}");
                                    break;
                                }

                                if (await application.WriteFileAsync(remotePath, block, offset) is { } response)
                                {
                                    if (response.IsOK)
                                        offset += block.Length;
                                    else
                                    {
                                        log($"远程写入失败:{response.Message}");
                                        view.SetState($"远程写入失败:{response.Message}");
                                        break;
                                    }

                                }
                                else
                                {
                                    log($"远程写入未响应!");
                                    view.SetState($"远程写入未响应!");
                                    break;
                                }
                                view.TransferSize = offset;
                                view.SetProgress(offset / (float)totalSize * 100f);
                                view.SetState($"正在传输");
                            }

                            if (offset == totalSize)
                            {
                                view.SetProgress(100);
                                view.SetState("传输完成");
                            }
                            view.IsCompeleted = true;
                        });
                        transferlistView.Items.Add(transferViewItem);
                        transferViewItem.Start();

                    }
                    else if (viewItem.FileInformation.FileType == FileType.Folder)
                    {
                        var localFolder = viewItem.FileInformation.FullName;

                        log($"{localFolder}开始传输");


                        if (GetLocalFolderFiles(localFolder) is { } files)
                        {
                            log($"本地{localFolder}查找到{files.Count}个文件");

                            var folderTotalSize = files.Sum(c => c.Size);
                            var folderTransferOffset = 0L;

                            var transferViewItem = new TransferViewItem(viewItem.FileInformation.As, folderTotalSize, IcoIndex("DIR", false), viewItem.FileInformation, async view =>
                            {
                                foreach (var item in files)
                                {
                                    if (view.Cancellation.IsCancellationRequested)
                                    {
                                        view.SetState($"已取消");
                                        break;
                                    }

                                    var offset = 0L;
                                    var totalSize = item.Size;
                                    //var localFile = Path.Combine(localFolder, item.FullName.Substring(Path.GetDirectoryName(remoteFolder).Length)); //有BUG

                                    var remoteFile = remoteFolder + (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? "\\" : "/") + item.FullName.Substring(Path.GetDirectoryName(localFolder).Length);
                                    remoteFile = remoteFile.Replace(@"\\", "\\");
                                    var policy = ExecutePolicy.Replace;
                                    if (await this.application.GetFileInformation(remoteFile) is not { } remoteFileInfo)
                                    {
                                        log("读取远程文件信息失败!");
                                        view.SetState("读取远程文件信息失败!");
                                        return;
                                    }

                                    if (!string.IsNullOrEmpty(remoteFileInfo.FullName))//文件存在
                                    {
                                        if (!globalIsResume)
                                        {
                                            var dialog = new FileOperationMessageBox(remoteFileInfo.As);
                                            dialog.ShowDialog();
                                            globalIsResume = dialog.IsResume;
                                            policy = dialog.Policy;

                                            if (globalIsResume)
                                                globalOperation = policy;

                                        }
                                    }

                                    if (globalIsResume)
                                        policy = globalOperation;


                                    if (policy is ExecutePolicy.Cancel)
                                    {
                                        view.SetState("已取消");
                                        return;
                                    }

                                    if (policy is ExecutePolicy.Skip)
                                    {
                                        view.SetState("已取消");
                                        folderTotalSize -= totalSize;
                                        continue;
                                    }

                                    Debug.WriteLine(item.FullName);


                                    if (policy == ExecutePolicy.Replace)
                                        offset = 0;

                                    if (policy == ExecutePolicy.Continue)
                                    {
                                        if (!string.IsNullOrEmpty(remoteFileInfo.FullName))
                                            offset = remoteFileInfo.Size;
                                    }

                                    folderTransferOffset += offset;
                                    view.TransferSize = folderTransferOffset;

                                    while (offset < totalSize)
                                    {
                                        if (view.Cancellation.IsCancellationRequested)
                                        {
                                            view.SetState($"已取消");
                                            break;
                                        }

                                        byte[] block;
                                        try
                                        {
                                            block = _fileStreamManagement.ReadFile(item.FullName, offset, TRANSFER_BLOCK_SIZE);
                                        }
                                        catch (Exception ex)
                                        {
                                            log($"本地读取失败:{ex.Message}");
                                            view.SetState($"本地读取失败:{ex.Message}");
                                            break;
                                        }

                                        if (await application.WriteFileAsync(remoteFile, block, offset) is { } response)
                                        {
                                            if (response.IsOK)
                                            {
                                                offset += block.Length;
                                                folderTransferOffset += block.Length;
                                            }
                                            else
                                            {
                                                log($"远程写入失败:{response.Message}");
                                                view.SetState($"远程写入失败:{response.Message}");
                                                break;
                                            }

                                        }
                                        else
                                        {
                                            log($"远程写入未响应!");
                                            view.SetState($"远程写入未响应!");
                                            break;
                                        }

                                        view.TransferSize = folderTransferOffset;
                                        view.SetProgress(folderTransferOffset / (float)folderTotalSize * 100f);
                                        view.SetState($"正在传输");
                                    }
                                }
                                //if (folderTotalSize == folderTransferOffset)
                                //{
                                //    view.SetProgress(100);
                                //    view.SetState("传输完成");
                                //}

                                view.SetState("传输结束");

                                view.IsCompeleted = true;
                            });
                            transferlistView.Items.Add(transferViewItem);
                            transferViewItem.Start();
                        }
                    }
                    //if (await this.application.GetFilesAsync(viewItem.FileInformation.FullName) is { } response)
                    //{
                    //    this.Invoke(() =>
                    //    {
                    //        if (response.IsOK)
                    //            LoadFileToView(remotelistView, response.Files);
                    //        else
                    //            MessageBox.Show(response.Message);
                    //    });
                    //}
                }
            }
        }

        private List<FileInformation> GetLocalFolderFiles(string input)
        {
            var files = new List<FileInformation>();
            var folders = new List<string>();
            if (Directory.Exists(input))
            {
                folders.Add(input);
                while (folders.Count > 0)
                {
                    foreach (var folder in folders)
                    {
                        files.AddRange(Directory.GetFiles(folder).Select(c =>
                        {
                            var info = new FileInfo(c);
                            return new FileInformation
                            {
                                As = Path.GetFileName(c),
                                FullName = c,
                                Size = info.Length,
                                Access = info.LastAccessTime,
                                Create = info.CreationTime,
                                FileType = FileType.File,
                                LastModify = info.LastWriteTime
                            };
                        }));
                    }

                    var tmp = new List<string>();
                    foreach (var folder in folders)
                    {
                        tmp.AddRange(Directory.GetDirectories(folder));
                    }

                    folders.Clear();

                    folders.AddRange(tmp);
                }
            }
            return files;
        }

        private void 取消传输ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (transferlistView.SelectedItems.Count > 0)
            {
                foreach (TransferViewItem item in transferlistView.SelectedItems)
                {
                    item.Cancellation.Cancel();
                }
            }
        }

        private void remotelistView_SelectedIndexChanged(object sender, EventArgs e)
        {
            remoteMessage.Text = $"{remotelistView.SelectedItems.Count}个文件被选定";
        }

        private void locallistView_SelectedIndexChanged(object sender, EventArgs e)
        {
            localMessage.Text = $"{locallistView.SelectedItems.Count}个文件被选定";
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            foreach (TransferViewItem item in transferlistView.Items)
            {
                item.Cancellation.Cancel();
            }
            _fileStreamManagement.Dispose();
            base.OnFormClosed(e);
        }

        private void 删除ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (FileViewItem viewItem in locallistView.SelectedItems)
            {
                var path = viewItem.FileInformation.FullName;
                if (File.Exists(path))
                    File.Delete(path);
                else if (Directory.Exists(path))
                    Directory.Delete(path, true);
            }
            RefreshLocal();
        }

        private async void 重命名ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(localURL.Text))
            {
                MessageBox.Show("主目录文件不能被重命名!");
                return;
            }
            foreach (FileViewItem viewItem in locallistView.SelectedItems)
            {
                if (viewItem.FileInformation.FileType == FileType.Disk)
                {
                    MessageBox.Show("磁盘不能被重命名!");
                    return;
                }
                var path = viewItem.FileInformation.FullName;
                var input = new InputWindow(viewItem.FileInformation.As, "重命名");
                input.ShowDialog();
                if (input.IsOK)
                {
                    var target = Path.Combine(Path.GetDirectoryName(path), input.Content);
                    if (File.Exists(path))
                        File.Move(path, target);
                    else if (Directory.Exists(path))
                        Directory.Move(path, target);

                    viewItem.Text = input.Content;
                }
            }
        }

        private void 新建目录ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(localURL.Text))
            {
                MessageBox.Show("主目录文件不能被重命名!");
                return;
            }

            var input = new InputWindow("新建文件夹", "新建目录");
            input.ShowDialog();
            if (input.IsOK)
            {
                var target = Path.Combine(localURL.Text, input.Content);
                if (!Directory.Exists(target))
                    Directory.CreateDirectory(target);
                else
                {
                    MessageBox.Show("目录已存在!");
                }
            }

        }

        private async void toolStripMenuItem3_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(remoteURL.Text))
            {
                MessageBox.Show("主目录文件不能被重命名!");
                return;
            }
            foreach (FileViewItem viewItem in remotelistView.SelectedItems)
            {
                if (viewItem.FileInformation.FileType == FileType.Disk)
                {
                    MessageBox.Show("磁盘不能被重命名!");
                    return;
                }
                var path = viewItem.FileInformation.FullName;
                var input = new InputWindow(viewItem.FileInformation.As, "重命名");
                input.ShowDialog();
                if (input.IsOK)
                {
                    var target = Path.Combine(Path.GetDirectoryName(path), input.Content);
                    await this.application.FileMoveAsync(path, target);
                    viewItem.Text = input.Content;
                }
            }
        }

        private async void 新建目录ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(remoteURL.Text))
            {
                MessageBox.Show("主目录文件不能被重命名!");
                return;
            }

            var input = new InputWindow("新建文件夹", "新建目录");
            input.ShowDialog();
            if (input.IsOK)
            {
                var target = Path.Combine(remoteURL.Text, input.Content);
                await this.application.CreateFolderAsync(target);
            }
        }

        private void 运行ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            foreach (FileViewItem viewItem in locallistView.SelectedItems)
            {
                var path = viewItem.FileInformation.FullName;
                Process.Start("explorer.exe", path);
            }
        }

        private async void 运行ToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            foreach (FileViewItem viewItem in remotelistView.SelectedItems)
            {
                var path = viewItem.FileInformation.FullName;
                await this.application.RemoteRun(path);
            }
        }

        private async void toolStripMenuItem2_Click(object sender, EventArgs e)
        {
            var files = new List<string>();
            foreach (FileViewItem viewItem in remotelistView.SelectedItems)
            {
                var path = viewItem.FileInformation.FullName;
                files.Add(path);
            }
            await this.application.DeleteFileAsync(files.ToArray());
            RefreshRemote();
        }
    }
}