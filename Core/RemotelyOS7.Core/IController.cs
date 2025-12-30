using RemotelyOS7.Core.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public interface IController
    {
        public Store Store { get; internal set; }

        public ControlleRole Role { get; }

        public ILogger Logger { get; }

        public ISessionCollection AllSessions { get; internal set; }

        public IPacketReaderConnection Connection { get; internal set; }

        public event EventHandler OnStartEventHandler;

        public event EventHandler OnStopEventHandler;

        public Task OnStart();

        public Task OnStop();

        public Task OnPacketHandle(IPacketReader dataPacket);
    }
}
