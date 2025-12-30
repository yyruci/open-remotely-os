using Microsoft.AspNetCore.Mvc;
using RemotelyOS.Basic;
using RemotelyOS.Basic.Enums;
using RemotelyOS.Basic.Utils;
using RemotelyOS.Client.Core;
using RemotelyOS.FileManagement.Core;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Enums;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using FileType = RemotelyOS.Client.Core.FileType;

namespace RemotelyOS.Service.Launcher.Controller
{
    public abstract class CommonController : RemotelyOSServerCommandController
    {
        static CommonController()
        {
            _rootCacheFolder = Path.Combine(Environment.CurrentDirectory, "FileRoot");
            if (!Directory.Exists(_rootCacheFolder))
                Directory.CreateDirectory(_rootCacheFolder);

        }

        private static readonly FileStreamManagement _fstream = new FileStreamManagement();
        private static readonly string _rootCacheFolder;

        protected override Task<Response> OnDataHandle(byte[] data, int lenght)
        {
            var response = Response.Ok();
            if (CommandAnalyzer.CommandParse(data, out SystemCommand command, out var playload))
            {
                switch (command)
                {
                    case SystemCommand.GetResourceList:
                        {
                            var allSession = ((IController)this).AllSessions;
                            var slaves = allSession.Select(c => c.Value).Where(s =>
                            {
                                var val = string.Empty;
                                var header = s.NetworkConnection.Header;
                                if (header.TryGetValue(Header.Variable.Controller, out val) &&
                                    Enum.TryParse<ControlleRole>(val, out var controller) &&
                                    controller == ControlleRole.Command)
                                {
                                    if (header.TryGetValue(nameof(Agent), out val) &&
                                         Enum.TryParse<Agent>(val, out var agent) &&
                                         agent == Agent.Slave)
                                    {
                                        return true;
                                    }
                                }

                                return false;
                            }).ToList();

                            response = Response.Ok(new GetResourceListCommandData
                            {
                                Targets = slaves.Select(s => s.NetworkConnection.ConnectionId).ToList()
                            });
                        }
                        break;
                    case SystemCommand.ReadFileInfo:
                        {
                            var input = Encoding.UTF8.GetString(playload);
                            input = Path.Combine(_rootCacheFolder, input);
                            var info = new FileInfoResultCommandData();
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
                    case SystemCommand.WriteFile:
                        {
                            var input = SerializerUtils.Deserialize<WriteFileCommandData>(playload);
                            try
                            {
                                var name = Path.Combine(_rootCacheFolder, input.Path);
                                var fdata = input.Data;
                                response = _fstream.WriteFile(name, fdata, input.Offset) ? Response.Ok() : Response.No();

                            }
                            catch (Exception ex)
                            {
                                response = Response.No();
                            }
                        }
                        break;
                    case SystemCommand.ReadFile:
                        {
                            var res = new ReadFileResultCommandData();
                            var input = SerializerUtils.Deserialize<ReadFileCommandData>(playload);
                            try
                            {
                                var name = Path.Combine(_rootCacheFolder, input.Path);
                                var fdata = _fstream.ReadFile(name, input.Offset, input.Length);
                                res.Data = fdata;
                                res.IsOK = true;
                                response = Response.Ok(res);
                            }
                            catch (Exception ex)
                            {
                                response = Response.No();
                            }
                        }
                        break;
                    case SystemCommand.SetLenght:
                        {
                            var input = SerializerUtils.Deserialize<SetLengthCommandData>(playload);
                            try
                            {
                                var name = Path.Combine(_rootCacheFolder, input.Path);
                                response = _fstream.SetLenght(name, input.Length) ? Response.Ok() : Response.No();
                            }
                            catch (Exception ex)
                            {
                                response = Response.No();
                            }
                        }
                        break;

                }
            }
            return Task.FromResult(response);
        }

        //private bool IsGroupSame(IPacketReaderConnection main, IPacketReaderConnection c)
        //{
        //    var store = main.ClientContext.Store;
        //    if (!store.TryGetValue("group", out var group))
        //    {
        //        return false;
        //    }

        //    var target = c.ChannelContext.Store;
        //    if (!target.TryGetValue("group", out var targetGroup))
        //    {
        //        return false;
        //    }

        //    return group.Split(",", StringSplitOptions.RemoveEmptyEntries).Contains(targetGroup);
        //}
    }
}
