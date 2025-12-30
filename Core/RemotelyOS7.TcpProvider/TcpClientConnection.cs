using RemotelyOS7.Core;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.TcpNetworkProvider
{
    public class TcpClientConnection : PropertyChangedBase, IConnection
    {
        private readonly TcpClient sock;
        private readonly NetworkStream stream;
        private bool isconnected = false;
        public TcpClientConnection(TcpClient socket)
        {
            IsConnected = true;
            this.sock = socket;
            this.stream = socket.GetStream();
            this.connectionId = (int)(DateTime.Now.Ticks & 0x00000000FFFFFFFF);
        }

        private int connectionId = 0;
        public int ConnectionId => connectionId;

        public bool IsConnected
        {
            get => isconnected;
            set => RaiseAndSetIfChanged(ref isconnected, value);
        }

        public Task Close()
        {
            try
            {
                IsConnected = false;
                stream.Close();
                sock.Close();
            }
            catch (Exception)
            { }
            return Task.CompletedTask;
        }

        public async Task<int> ReadAsync(byte[] data, int offset, int lenght)
        {
            try
            {
                var len = await stream.ReadAsync(data, offset, lenght);
                if (len <= 0)
                    IsConnected = false;

                return len;
            }
            catch (Exception)
            {
                IsConnected = false;
                return 0;
            }
        }

        public Task SetOption(int key, int val)
        {
            return Task.CompletedTask;
        }

        public async Task<int> WriteAsync(byte[] data, int offset, int lenght)
        {
            try
            {
                await stream.WriteAsync(data, offset, lenght);
                //Debug.WriteLine($"WriteAsync发布数据:{DateTime.Now}");
                return lenght;
            }
            catch (Exception ex)
            {
                IsConnected = false;
                return 0;
            }


        }
    }
}
