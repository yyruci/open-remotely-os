using System;
using System.Collections;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public interface ISessionCollection : IReadOnlyDictionary<long, SessionContext>
    {

    }
    public class SessionCollection : ConcurrentDictionary<long, SessionContext>, ISessionCollection
    {

    }
    public class SessionContext
    {
        public Store Store { get; }

        public IController Controller { get; }

        public IPacketReaderConnection NetworkConnection { get; }

        public SessionContext(IController controller, IPacketReaderConnection networkConnection, Store store)
        {
            Store = store;
            Controller = controller;
            NetworkConnection = networkConnection;
        }
    }

    public class Store : Dictionary<string, string>
    {

    }
}
