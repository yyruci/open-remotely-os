using RemotelyOS.FileManagement.Application;
using RemotelyOS.FileManagement.Core;
using RemotelyOS.FileManagement.Core.Models;
using RemotelyOS.Client.RemoteFile;
using RemotelyOS.Client.Core;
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
using FileType = RemotelyOS.FileManagement.Core.Models.FileType;

namespace RemotelyOS.Client
{
    public partial class RemoteFileWindow : Form
    {
        private readonly RemoteFileController _application;

        private ImageList _imgList = new ImageList();
        private Hashtable _icoHash = new Hashtable();
        private FileIconUtil _iconUtil = new FileIconUtil();
        private FileStreamManagement _fileStreamManagement = new FileStreamManagement();
        private bool _initiativeClose;
        private const int TRANSFER_BLOCK_SIZE = 1024 * 1024;
        private readonly OS _platformType;
        
        public RemoteFileWindow(RemoteFileController application, OS platformType = OS.Windows)
        {
            InitializeComponent();
            this._application = application;
            this._platformType = platformType;
            this._application.AppReady += Application_ApplicationReady;
            this._application.AppClosed += Application_ApplicationClosed;
            _imgList.ColorDepth = ColorDepth.Depth32Bit;
            _imgList.ImageSize = new Size(32, 32);
            //this.remotelistView.View = View.Details;
            //_imgList.ImageSize = new Size(56, 56);
            this.locallistView.SmallImageList = _imgList;
            this.remotelistView.SmallImageList = _imgList;
            this.transferlistView.SmallImageList = _imgList;
            this.transferlistView.ProgressColumnIndex = 5;

            LocalGoToHome();
            RemoteGoToHome();
        }

        private void Application_ApplicationReady(object? sender, EventArgs e)
        {
            this.Invoke(new Action(() =>
            {
                LocalGoToHome();
                RemoteGoToHome();
            }));
        }

        private void button6_Click(object sender, EventArgs e)
        {
            RemoteGoToHome();
        }

        private void RemoteGoToHome()
        {
            if (this._application.BasicFileInfo is { } basicInfo)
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
                                {
                                    var bitmap = new Bitmap(ms);
                                    bitmap.MakeTransparent(Color.Black);
                                    _imgList.Images.Add(bitmap);
                                }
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

            {
                //MessageBox.Show("文件传输连接已断开!");
                this.UI(() =>
                {
                    this.Text = $"{DateTime.Now} 文件传输连接已断开!";
                });

            }
        }

        /// <summary>
        /// 获取远程平台的路径分隔符
        /// </summary>
        private string GetRemotePathSeparator()
        {
            return _platformType == OS.Linux ? "/" : "\\";
        }

        /// <summary>
        /// 组合远程路径
        /// </summary>
        private string CombineRemotePath(string basePath, string relativePath)
        {
            var separator = GetRemotePathSeparator();
            if (string.IsNullOrEmpty(basePath))
                return relativePath;
            
            // 确保基础路径以分隔符结尾
            if (!basePath.EndsWith(separator))
                basePath += separator;
            
            // 移除相对路径开头的分隔符
            if (relativePath.StartsWith("/") || relativePath.StartsWith("\\"))
                relativePath = relativePath.Substring(1);
            
            return basePath + relativePath;
        }

        /// <summary>
        /// 获取远程路径的父目录
        /// </summary>
        private string GetRemoteParentPath(string path)
        {
            if (string.IsNullOrEmpty(path))
                return string.Empty;
                
            var separator = GetRemotePathSeparator();
            
            // 处理根目录情况
            if (path == separator)
                return string.Empty;
                
            var lastSeparatorIndex = path.LastIndexOf(separator);
            
            if (lastSeparatorIndex < 0)
                return string.Empty;
                
            // 如果是根目录下的文件/文件夹，返回根目录
            if (lastSeparatorIndex == 0)
                return separator;
                
            return path.Substring(0, lastSeparatorIndex);
        }

        /// <summary>
        /// 获取远程路径的目录部分
        /// </summary>
        private string GetRemoteDirectoryName(string path)
        {
            return GetRemoteParentPath(path);
        }

        /// <summary>
        /// 安全地计算相对路径
        /// </summary>
        private string GetSafeRelativePath(string fullPath, string basePath, string separator)
        {
            if (string.IsNullOrEmpty(basePath))
                return fullPath;
                
            if (!fullPath.StartsWith(basePath))
                return fullPath;
                
            var startIndex = basePath.Length;
            if (startIndex < fullPath.Length && (fullPath[startIndex] == '/' || fullPath[startIndex] == '\\'))
                startIndex++;
                
            return startIndex < fullPath.Length ? fullPath.Substring(startIndex) : string.Empty;
        }

        /// <summary>
        /// 标准化路径分隔符
        /// </summary>
        private string NormalizePathSeparators(string path, string targetSeparator)
        {
            if (string.IsNullOrEmpty(path))
                return path;
                
            return path.Replace("/", targetSeparator).Replace("\\", targetSeparator);
        }

        private void UI(Action action)
        {
            if (!_initiativeClose)
                this.Invoke(action);
        }
        protected override void OnClosed(EventArgs e)
        {
            _initiativeClose = true;
            _application.Connection.StopAsync();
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
                string path = GetRemoteParentPath(remoteURL.Text);
                remoteURL.Text = path;
                if (string.IsNullOrEmpty(path))
                {
                    RemoteGoToHome();
                }
                else
                {
                    if (await this._application.GetFilesAsync(path) is { } response)
                    {
                        this.UI(() =>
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
            if (string.IsNullOrEmpty(remoteURL.Text))
                RemoteGoToHome();
            else
                RefreshRemote();
        }

        private async void RefreshRemote()
        {
            if (await this._application.GetFilesAsync(remoteURL.Text) is { } response)
            {
                this.UI(() =>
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
                    if (await this._application.GetFilesAsync(viewItem.FileInformation.FullName) is { } response)
                    {
                        this.UI(() =>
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
                if (await this._application.GetFilesAsync(file.FullName) is { } response)
                {
                    this.UI(() =>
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
                                if (await _application.ReadFileAsync(view.FileInformation.FullName, offset, TRANSFER_BLOCK_SIZE) is { } response)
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

                            //释放文件
                            _fileStreamManagement.Release(localFile);
                            await _application.ReleaseFileAsync(view.FileInformation.FullName);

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


                        if (await this._application.GetRemoteFolderFileAsync(remoteFolder) is { } response)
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

                                        // 计算相对路径并组合本地路径
                                        var remoteFolderParent = GetRemoteParentPath(remoteFolder);
                                        var relativePath = GetSafeRelativePath(item.FullName, remoteFolderParent, GetRemotePathSeparator());
                                        var normalizedPath = NormalizePathSeparators(relativePath, Path.DirectorySeparatorChar.ToString());
                                        var localFile = Path.Combine(localFolder, normalizedPath);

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
                                            if (await _application.ReadFileAsync(item.FullName, offset, TRANSFER_BLOCK_SIZE) is { } response)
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

                                        //释放文件
                                        _fileStreamManagement.Release(localFile);
                                        await _application.ReleaseFileAsync(item.FullName);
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
            UI(() => logTextBox.AppendText($"{DateTime.Now}:{message + Environment.NewLine}"));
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
                            var remotePath = CombineRemotePath(remoteFolder, view.FileInformation.As);
                            var isResume = false;
                            var operation = ExecutePolicy.Replace;

                            if (await this._application.GetFileInformation(remotePath) is not { } remoteFile)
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

                                if (await _application.WriteFileAsync(remotePath, block, offset) is { } response)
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
                            //释放文件
                            _fileStreamManagement.Release(path);
                            await _application.ReleaseFileAsync(remotePath);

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

                                    // 计算相对路径并组合远程路径
                                    var localFolderParent = Path.GetDirectoryName(localFolder);
                                    var relativePath = GetSafeRelativePath(item.FullName, localFolderParent, Path.DirectorySeparatorChar.ToString());
                                    // 将本地路径分隔符转换为远程路径分隔符
                                    var normalizedPath = NormalizePathSeparators(relativePath, GetRemotePathSeparator());
                                    var remoteFile = CombineRemotePath(remoteFolder, normalizedPath);
                                    var policy = ExecutePolicy.Replace;
                                    if (await this._application.GetFileInformation(remoteFile) is not { } remoteFileInfo)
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

                                        if (await _application.WriteFileAsync(remoteFile, block, offset) is { } response)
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

                                    //释放文件
                                    _fileStreamManagement.Release(item.FullName);
                                    await _application.ReleaseFileAsync(remoteFile);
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
            _application.AppClosed -= Application_ApplicationClosed;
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
                    var parentDir = GetRemoteDirectoryName(path);
                    var target = CombineRemotePath(parentDir, input.Content);
                    await this._application.FileMoveAsync(path, target);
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
                var target = CombineRemotePath(remoteURL.Text, input.Content);
                await this._application.CreateFolderAsync(target);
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
                await this._application.RemoteRun(path);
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
            await this._application.DeleteFileAsync(files.ToArray());
            RefreshRemote();
        }

        private async void toolStripMenuItem4_Click(object sender, EventArgs e)
        {
            foreach (FileViewItem viewItem in remotelistView.SelectedItems)
            {
                var path = viewItem.FileInformation.FullName;
                await this._application.RemoteRun(path, false);
            }
        }


        private List<string> _copyList = new();
        private void 复制ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _moveList.Clear();
            _copyList.Clear();
            foreach (FileViewItem item in remotelistView.SelectedItems)
            {
                if (item.FileInformation.FileType is FileType.Disk)
                {
                    MessageBox.Show("未支持的对象!");
                    return;
                }
                else
                {
                    _copyList.Add(item.FileInformation.FullName);
                }
            }
        }
        private List<string> _moveList = new();
        private void 剪切ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            _copyList.Clear();
            _moveList.Clear();
            foreach (FileViewItem item in remotelistView.SelectedItems)
            {
                if (item.FileInformation.FileType is FileType.Disk)
                {
                    MessageBox.Show("未支持的对象!");
                    return;
                }
                else
                {
                    _moveList.Add(item.FileInformation.FullName);
                }
            }
        }

        private async void 粘贴ToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(remoteURL.Text))
            {
                MessageBox.Show("不能在主页粘贴!");
                return;
            }
            var target = remoteURL.Text;
            if (_copyList.Count > 0 || _moveList.Count > 0)
            {
                var move = _moveList.Any();
                await this._application.RemoteCopy(_moveList.Union(_copyList).ToArray(), target, move);

                MessageBox.Show("粘贴指令已发送，请稍后刷新目录!");
            }
            else
            {
                MessageBox.Show("没有待粘贴的对象!");
            }
        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}