// See https://aka.ms/new-console-template for more information

using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.FileProviders;
using Newtonsoft.Json;
using RemotelyOS.Basic;
using RemotelyOS.Basic.Enums;
using RemotelyOS.Client.Core;
using RemotelyOS.Service.Launcher;
using RemotelyOS.Service.Launcher.Authorization;
using RemotelyOS.Service.Launcher.Controller;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Enums;

ThreadPool.GetMinThreads(out var workerThreads, out var completionPortThreads);
ThreadPool.SetMinThreads(50, 50);

var remotelyOSServer = new RemotelyOSServer(new NetworkServerContext
{
    PacketCreator = new DefaultCreator(),
    Backlog = 0,
    Host = "0.0.0.0",
    Port = 1523,
});
remotelyOSServer.OnlineEvent();

if (remotelyOSServer.Run())
    Console.WriteLine($"{remotelyOSServer.Options.Port} runing...");
else
{
    Console.WriteLine($"{remotelyOSServer.Options.Port} run err...");
}

var root = Path.Combine(Environment.CurrentDirectory, "wwwroot");
if(!Directory.Exists(root))
    Directory.CreateDirectory(root);

var app = WebApplication.Create();
app.UseStaticFiles(new StaticFileOptions
{
    FileProvider = new PhysicalFileProvider(root),
    RequestPath = new Microsoft.AspNetCore.Http.PathString("/Files")
});
app.UseFileServer(true);
app.UseStaticFiles(new StaticFileOptions
{
    ServeUnknownFileTypes = true  //设置不限制content-type
});
app.MapGet("api/getOnlineChannel", () =>
{
    var list = new List<object>();
    foreach (var channel in remotelyOSServer.AllSessions.Values)
    {
        list.Add(new
        {
            ConnectionID = channel.NetworkConnection.ConnectionId,
            Header = channel.NetworkConnection.Header,
            Store = channel.Store
        });
    }

    return JsonConvert.SerializeObject(list);
});

app.Run("http://0.0.0.0:5222");

