using Microsoft.Win32;
using RemotelyOS.Basic;
using RemotelyOS.Basic.Utils;
using RemotelyOS.FileManagement.Core;
using RemotelyOS.FileManagement.Core.Models;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using File = System.IO.File;

namespace RemotelyOS.FileManagement.Service
{
    public class RemoteFileServiceController : RemotelyOSPublishController
    {
        public override string Name => "文件管理服务指令";

        protected override Task OnBegin()
        {
            _timeoutTimer.Interval = 20_000;//20秒后还未收到初始化请求，说明未建立连接
            _timeoutTimer.Elapsed += (sender, e) =>
            {
                _timeoutTimer.Stop();
                if (!_isConnected)
                    _ = Connection.StopAsync();
            };
            _timeoutTimer.Start();

            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            _streamManagement.Dispose();
            return base.OnEnd();
        }

        private readonly FileStreamManagement _streamManagement = new FileStreamManagement();
        private System.Timers.Timer _timeoutTimer = new System.Timers.Timer();
        private bool _isConnected;

        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<FileCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case FileCommand.GetBasicInfo:
                        {
                            _isConnected = true;
                            var home = FileCommon.GetDrivelist();
                            home.AddRange(FileCommon.GetSpecialFolder());
                            response = Response.Ok(new FileInformationResponse()
                            {
                                IsOK = true,
                                Files = home
                            });
                        }
                        break;
                    case FileCommand.GetFiles:
                        {
                            var request = SerializerUtils.Deserialize<GetFilesRequest>(playload);
                            response = Response.Ok(GetLocalFiles(request.Folder));
                        }
                        break;
                    case FileCommand.GetFileBasicInfo:
                        {
                            var input = Encoding.UTF8.GetString(playload);
                            var info = new FileInformation();
                            info.FileType = FileType.File;
                            if (File.Exists(input))
                            {
                                var detail = new FileInfo(input);
                                info.As = Path.GetFileName(input);
                                info.FullName = input;
                                info.Size = detail.Length;
                                info.LastModify = detail.LastWriteTime;
                                info.Access = detail.LastAccessTime;
                                info.Create = detail.CreationTime;
                            }
                            response = Response.Ok(info);
                        }
                        break;
                    case FileCommand.WriteFile:
                        {
                            var res = new FileOperateResponse();
                            var input = SerializerUtils.Deserialize<WriteFileRequest>(playload);
                            try
                            {
                                var data = CompressTool.Decompress(input.Data);
                                _streamManagement.WriteFile(input.FileName, data, input.Offset);
                                res.IsOK = true;
                            }
                            catch (Exception ex)
                            {
                                res.IsOK = false;
                                res.Message = ex.Message;
                            }
                            response = Response.Ok(res);
                        }
                        break;
                    case FileCommand.ReadFile:
                        {
                            var res = new FileOperateResponse();
                            var input = SerializerUtils.Deserialize<ReadFileRequest>(playload);
                            try
                            {
                                var data = _streamManagement.ReadFile(input.FileName, input.Offset, input.Size);
                                res.Data = CompressTool.Compress(data);
                                res.IsOK = true;
                            }
                            catch (Exception ex)
                            {
                                res.IsOK = false;
                                res.Message = ex.Message;
                            }
                            response = Response.Ok(res);
                        }
                        break;
                    case FileCommand.GetFolderFile:
                        {
                            var input = Encoding.UTF8.GetString(playload);
                            var res = new FileInformationResponse();
                            try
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
                                res.Files = files;
                                res.IsOK = true;
                            }
                            catch (Exception ex)
                            {
                                res.IsOK = false;
                                res.Message = ex.Message;
                            }
                            response = Response.Ok(res);
                        }
                        break;
                    case FileCommand.DeleteFile:
                        {
                            var input = SerializerUtils.Deserialize<DeleteFileRequest>(playload);
                            var res = new FileOperateResponse();
                            res.IsOK = true;
                            var errs = string.Empty;
                            foreach (var file in input.Files)
                            {
                                try
                                {
                                    if (File.Exists(file))
                                        File.Delete(file);
                                    else if (Directory.Exists(file))
                                        Directory.Delete(file, true);
                                    else
                                        break;
                                }
                                catch (Exception ex)
                                {
                                    errs += $"{file}:{ex.Message}{Environment.NewLine}";
                                }
                            }
                            res.Message = errs;
                            response = Response.Ok(res);
                        }
                        break;
                    case FileCommand.CreateFolder:
                        {
                            var res = new FileOperateResponse();
                            var input = Encoding.UTF8.GetString(playload);
                            try
                            {
                                Directory.CreateDirectory(input);
                                res.IsOK = true;
                            }
                            catch (Exception ex)
                            {
                                res.IsOK = false;
                                res.Message = ex.Message;
                            }
                            response = Response.Ok(res);
                        }
                        break;
                    case FileCommand.FileMove:
                        {
                            var res = new FileOperateResponse();
                            var input = SerializerUtils.Deserialize<FileMoveRequest>(playload);
                            try
                            {
                                if (File.Exists(input.Source))
                                    File.Move(input.Source, input.Destination);
                                else if (Directory.Exists(input.Source))
                                    Directory.Move(input.Source, input.Destination);
                                res.IsOK = true;
                            }
                            catch (Exception ex)
                            {
                                res.IsOK = false;
                                res.Message = ex.Message;
                            }
                            response = Response.Ok(res);
                        }
                        break;
                    case FileCommand.Run:
                        {
                            var input = SerializerUtils.Deserialize<RunRequest>(playload);
                            if (input.NormalStart)
                            {
                                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                                {
                                    Process.Start("explorer.exe", input.Url);
                                }
                                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                                {
                                    // Linux使用xdg-open打开文件/文件夹
                                    Process.Start("xdg-open", input.Url);
                                }
                            }
                            else
                            {
                                Process proc = new Process();
                                proc.StartInfo.CreateNoWindow = true;
                                proc.StartInfo.WindowStyle = ProcessWindowStyle.Hidden;
                                proc.StartInfo.FileName = input.Url;
                                proc.StartInfo.RedirectStandardError = false;
                                proc.StartInfo.RedirectStandardOutput = false;
                                proc.Start();
                            }
                        }
                        break;
                    case FileCommand.ReleaseFile:
                        {
                            var input = Encoding.UTF8.GetString(playload);
                            var res = _streamManagement.Release(input);
                            Console.WriteLine($"文件释放:{input}{res}");
                            response = Response.Ok(new FileOperateResponse()
                            {
                                IsOK = res
                            });
                        }
                        break;
                    case FileCommand.Copy:
                        {
                            var input = SerializerUtils.Deserialize<CopyRequest>(playload);

                            _ = Task.Run(() =>
                            {
                                foreach (var item in input.Dest)
                                {
                                    var dest = item;
                                    if (File.Exists(dest))
                                    {
                                        var target = Path.Combine(input.Target, Path.GetFileName(dest));
                                        if (!input.IsMove)
                                            File.Copy(dest, target);
                                        else
                                            File.Move(dest, target, true);
                                    }
                                    if (Directory.Exists(dest))
                                    {
                                        var target = Path.Combine(input.Target, Path.GetFileName(dest));
                                        if (!input.IsMove)
                                        {
                                            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                                            {
                                                Process.Start("xcopy", $"\"{dest}\" \"{target}\" /E /I /Q /Y");
                                            }
                                            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                                            {
                                                Process.Start("cp", $"-r \"{dest}\" \"{target}\"");
                                            }
                                        }
                                        else
                                        {
                                            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                                            {
                                                Process.Start("robocopy", $"\"{dest}\" \"{target}\" /E /MOVE /R:0 /W:0 /NFL /NDL /NJH /NJS");
                                            }
                                            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                                            {
                                                Process.Start("mv", $"\"{dest}\" \"{target}\"");
                                            }
                                        }
                                    }
                                }
                            });

                            break;
                        }
                }
            }

            return Task.FromResult(response);
        }

        private FileInformationResponse GetLocalFiles(string folder)
        {
            FileInformationResponse response = new FileInformationResponse();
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
                    byte[] b = null;
                    try
                    {
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            //var icons = FileIcon.GetFileIcons(c);

                            var icon = Icon.ExtractAssociatedIcon(c);//IconUtilities.ExtractIcon(c, IconSize.Jumbo);  //icons.Any() ? icons.MaxBy(c => c.Size.Height * c.Size.Width) : Icon.ExtractAssociatedIcon(c);
                            using (var ms = new MemoryStream())
                            {
                                icon.ToBitmap().Save(ms, ImageFormat.Png);
                                b = ms.ToArray();
                                //File.WriteAllBytes($"{Path.Combine("D:\\11", Path.GetFileName(c) + ".bmp")}", b);
                            }
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            // Linux下暂时不提供图标，可以后续扩展
                            b = null;
                        }
                    }
                    catch (Exception)
                    {
                        //TODO
                    }

                    var info = new FileInfo(c);
                    return new FileInformation
                    {
                        As = Path.GetFileName(c),
                        FullName = c,
                        Size = info.Length,
                        Access = info.LastAccessTime,
                        Create = info.CreationTime,
                        FileType = FileType.File,
                        LastModify = info.LastWriteTime,
                        Icon = b
                    };
                }));



                response.IsOK = true;
                response.Files = files;
            }
            catch (Exception ex)
            {
                response.IsOK = false;
                response.Message = ex.Message + ex.StackTrace ?? string.Empty;
            }
            return response;
        }
    }
}
