using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public interface IConnection : INotifyPropertyChanged
    {
        public int ConnectionId { get; }

        public bool IsConnected { get; }

        public Task SetOption(int key, int val);

        public Task<int> ReadAsync(byte[] data, int offset, int lenght);

        public Task<int> WriteAsync(byte[] data, int offset, int lenght);

        public Task Close();
    }
}
