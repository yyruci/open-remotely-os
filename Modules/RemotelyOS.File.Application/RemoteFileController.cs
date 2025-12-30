using RemotelyOS.Basic;
using RemotelyOS.Basic.Utils;
using RemotelyOS.FileManagement.Core;
using RemotelyOS.FileManagement.Core.Models;
using RemotelyOS7.Core;
using System.Text;

namespace RemotelyOS.FileManagement.Application
{
    public class RemoteFileController : RemotelyOSSubscribeController, IRemotelyOSLife
    {
        private FileInformationResponse? _basicFileInfo;

        public FileInformationResponse? BasicFileInfo => _basicFileInfo;
        public event EventHandler AppReady;
        public event EventHandler AppClosed;
        public override string Name => "远程文件";

        const int TimeOut = 60_000;
        protected override Task OnBegin()
        {
            Task.Run(async () =>
            {
                if (await this.RequestCommandDataAsync<FileCommand, FileInformationResponse>(FileCommand.GetBasicInfo, TimeOut) is { } info)
                {
                    _basicFileInfo = info;
                    AppReady?.Invoke(this, EventArgs.Empty);

                }
                else
                {
                    await Connection.StopAsync();
                    throw new Exception("找不到目标通道,连接已关闭!");
                }
            });
            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            AppClosed?.Invoke(this, EventArgs.Empty);
            return base.OnEnd();
        }

        protected override Task OnDataHandle(IPacketReader reader)
        {
            return Task.CompletedTask;
        }

        public async Task RemoteRun(string path, bool normal = true)
        {
            await this.RequestAsync(FileCommand.Run, new RunRequest
            {
                Url = path,
                NormalStart = normal
            }, timeout: TimeOut);
        }

        public async Task RemoteCopy(string[] dest, string target, bool move = false)
        {
            await this.RequestAsync(FileCommand.Copy, new CopyRequest
            {
                Dest = dest,
                Target = target,
                IsMove = move
            }, timeout: TimeOut);

        }

        public Task<FileInformationResponse?> GetFilesAsync(string folder)
        {
            return this.RequestCommandDataAsync<FileCommand, GetFilesRequest, FileInformationResponse>(FileCommand.GetFiles, new GetFilesRequest
            {
                Folder = folder
            }, timeout: TimeOut);
        }


        public Task<FileInformation?> GetFileInformation(string path)
        {
            return this.RequestCommandDataAsync<FileCommand, FileInformation>(FileCommand.GetFileBasicInfo, Encoding.UTF8.GetBytes(path), timeout: TimeOut);
        }

        public async Task<FileOperateResponse?> ReadFileAsync(string path, long offset, long size)
        {
            var response = await this.RequestCommandDataAsync<FileCommand, ReadFileRequest, FileOperateResponse>(FileCommand.ReadFile, new ReadFileRequest
            {
                FileName = path,
                Offset = offset,
                Size = size
            }, timeout: TimeOut);
            if (response is { } res && res.Data is { Length: > 0 })
            {
                res.Data = CompressTool.Decompress(res.Data);
                return res;
            }
            return default;
        }

        public Task<FileOperateResponse?> WriteFileAsync(string path, byte[] data, long offset)
        {
            return this.RequestCommandDataAsync<FileCommand, WriteFileRequest, FileOperateResponse>(FileCommand.WriteFile, new WriteFileRequest
            {
                FileName = path,
                Offset = offset,
                Data = CompressTool.Compress(data)
            }, timeout: TimeOut);
        }

        public Task<FileOperateResponse?> ReleaseFileAsync(string path)
        {
            return this.RequestCommandDataAsync<FileCommand, FileOperateResponse>(FileCommand.ReleaseFile, Encoding.UTF8.GetBytes(path), timeout: TimeOut);
        }

        public Task<FileInformationResponse?> GetRemoteFolderFileAsync(string path)
        {
            return this.RequestCommandDataAsync<FileCommand, FileInformationResponse>(FileCommand.GetFolderFile, Encoding.UTF8.GetBytes(path), timeout: TimeOut);
        }

        public Task<FileOperateResponse?> DeleteFileAsync(string[] paths)
        {
            return this.RequestCommandDataAsync<FileCommand, DeleteFileRequest, FileOperateResponse>(FileCommand.DeleteFile, new DeleteFileRequest
            {
                Files = paths
            }, timeout: TimeOut);
        }

        public Task<FileOperateResponse?> FileMoveAsync(string source, string dest)
        {
            return this.RequestCommandDataAsync<FileCommand, FileMoveRequest, FileOperateResponse>(FileCommand.FileMove, new FileMoveRequest
            {
                Source = source,
                Destination = dest
            }, timeout: TimeOut);
        }

        public Task<FileOperateResponse?> CreateFolderAsync(string path)
        {
            return this.RequestCommandDataAsync<FileCommand, FileOperateResponse>(FileCommand.CreateFolder, Encoding.UTF8.GetBytes(path), timeout: TimeOut);
        }
    }
}
