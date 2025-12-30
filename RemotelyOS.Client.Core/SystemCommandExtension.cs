using RemotelyOS.Basic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace RemotelyOS.Client.Core
{
    public static class SystemCommandExtension
    {
        const int TimeOut = 10_000;

        public static Task<GetResourceListCommandData?> GetSlaveResourcesAsync(this IRemotelyOSCommandController app)
        {
            return app.RequestCommandDataAsync<SystemCommand, GetResourceListCommandData>(SystemCommand.GetResourceList, timeout: TimeOut);
        }

        public static async Task<bool> SetLenghtAsync(this IRemotelyOSCommandController app, string path, long length)
        {
            var res = await app.RequestAsync(SystemCommand.SetLenght, new SetLengthCommandData
            {

                Path = path,
                Length = length
            }, target: 0, timeout: TimeOut);

            if (res is { })
            {
                return res;
            }
            return false;
        }

        public static async Task<bool> WriteFileAsync(this IRemotelyOSCommandController app, string path, byte[] data, long offset)
        {
            var res = await app.RequestAsync(SystemCommand.WriteFile, new WriteFileCommandData
            {
                Path = path,
                Offset = offset,
                Data = data
            }, target: 0, timeout: TimeOut);

            if (res is { })
            {
                return res;
            }
            return false;
        }

        public static Task<FileInfoResultCommandData?> ReadFileInfoAsync(this IRemotelyOSCommandController app, string path)
        {
            return app.RequestCommandDataAsync<SystemCommand, FileInfoResultCommandData>(SystemCommand.ReadFileInfo, Encoding.UTF8.GetBytes(path), target: 0, timeout: TimeOut);
        }

        public static Task<ReadFileResultCommandData?> ReadFileAsync(this IRemotelyOSCommandController app, string path, long offset, long length)
        {
            return app.RequestCommandDataAsync<SystemCommand, ReadFileCommandData, ReadFileResultCommandData>(SystemCommand.ReadFile, new ReadFileCommandData
            {
                Path = path,
                Offset = offset,
                Length = length
            }, target: 0, timeout: TimeOut);
        }

    }
}
