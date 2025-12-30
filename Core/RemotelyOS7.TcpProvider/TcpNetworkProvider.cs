using RemotelyOS7.Core;
using RemotelyOS7.Core.Models;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.TcpNetworkProvider
{
    public class TcpClientProvider : NetworkClientProvider
    {
        protected override async Task<IConnection> GetConnetion(string host, int port, CancellationToken token)
        {
            var client = new TcpClient();
            client.NoDelay = true;
            //client.SendBufferSize = 512;
            //client.ReceiveBufferSize = 512;
            //client.SendTimeout = 0;
            //client.ReceiveBufferSize = 512;
            client.Client.SetKeepAlive(1, 5000, 5000);

            await client.ConnectAsync(host, port, token);
            var connection = new TcpClientConnection(client);
            return connection;
        }

        public override bool Run()
        {
            return true;
        }

        public override bool Stop()
        {
            return true;
        }

    }


    public class TcpServerProvider : NetworkServerProvider
    {
        public TcpServerProvider(NetworkServerContext options)
            : base(options)
        {
        }

        private TcpListener tcpListener;
        private readonly CancellationTokenSource tokenSource = new CancellationTokenSource();

        protected override Task<bool> OnAuthorization(AuthorizationContext context)
        {
            throw new NotImplementedException();
        }

        public override bool Run()
        {
            ArgumentNullException.ThrowIfNull(Options.PacketCreator, "PacketCreator is null!");
            ArgumentNullException.ThrowIfNull(Options.Host, "Host is null");

            tcpListener = new TcpListener(IPAddress.Parse(Options.Host), Options.Port);
            tcpListener.Start(Options.Backlog);
            Task.Factory.StartNew(async () =>
            {
                while (!tokenSource.IsCancellationRequested)
                {
                    var client = await tcpListener.AcceptTcpClientAsync();
                    client.NoDelay = true;
                    client.Client.SetKeepAlive(1, 5000, 5000);
                    //client.NoDelay = true;
                    //client.ReceiveBufferSize = 512;
                    //client.SendBufferSize = 512;
                    //client.SendTimeout = 0;
                    OnAcceptHandle(new TcpClientConnection(client));
                }
            }, TaskCreationOptions.LongRunning);

            return true;
        }

        public override bool Stop()
        {
            tokenSource.Cancel();
            tcpListener.Stop();
            tcpListener.Dispose();
            return true;
        }
    }

    public static class TcpUtils
    {
        public static void SetKeepAlive(this Socket sock, byte op, int interval, int spantime)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                uint dummy = 0;
                byte[] inOptionValues = new byte[Marshal.SizeOf(dummy) * 3];
                BitConverter.GetBytes((uint)op).CopyTo(inOptionValues, 0);//开启keepalive
                BitConverter.GetBytes((uint)interval).CopyTo(inOptionValues, Marshal.SizeOf(dummy));//多长时间开始第一次探测
                BitConverter.GetBytes((uint)spantime).CopyTo(inOptionValues, Marshal.SizeOf(dummy) * 2);//探测时间间隔
                sock.IOControl(IOControlCode.KeepAliveValues, inOptionValues, null);
            }
            else
            {
                sock.SetSocketOption(SocketOptionLevel.Socket, SocketOptionName.KeepAlive, true);
                sock.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveTime,
                    interval);
                sock.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveInterval,
                    interval);
                sock.SetSocketOption(SocketOptionLevel.Tcp, SocketOptionName.TcpKeepAliveRetryCount, 5);
            }
        }
    }
}
