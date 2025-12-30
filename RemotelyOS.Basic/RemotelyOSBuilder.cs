using MemoryPack;
using Microsoft.Extensions.DependencyInjection;
using RemotelyOS.Basic.Utils;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Enums;
using RemotelyOS7.Core.Utils;
using RemotelyOS7.TcpNetworkProvider;
using System;
using System.Runtime.InteropServices.JavaScript;
using System.Text.Json;

namespace RemotelyOS.Basic
{
    public interface IRemotelyOSBuilder
    {
        public Task<IPacketReaderConnection> CreateCommandChannel<T>(T app, PacketCreator? creator = null, Action<Header>? headerHandle = null) where T : RemotelyOSCommandController;

        public Task<IPacketReaderConnection> CreateSubscribeChannel<T>(T app, long id, PacketCreator? creator = null, Action<Header>? headerHandle = null) where T : RemotelyOSSubscribeController;

        public Task<IPacketReaderConnection> CreatePublishbeChannel<T>(T app, PacketCreator? creator = null, Action<Header>? headerHandle = null) where T : RemotelyOSPublishController;
    }

    public class DefaultRemotelyOSBuilder : IRemotelyOSBuilder
    {
        private readonly TcpClientProvider _clientProvider;
        private readonly ILoggerFactory _loggerFactory;
        private readonly string _user = "RemotelyOS";
        private readonly string _password = "123456";
        private readonly Action<Header>? _headerHandle;
        private readonly string _host = "127.0.0.1";
        private readonly int _port = 1523;
        private readonly ILogger? _logger;
        public DefaultRemotelyOSBuilder(string localHost, int port, string user, string password, Action<Header>? headerHandle = null)
        {
            _host = localHost;
            _port = port;
            _user = user;
            _password = password;
            _headerHandle = headerHandle;
            _loggerFactory = new DefaultLoggerFactory();
            _clientProvider = new TcpClientProvider();
            _logger = _loggerFactory.CreateLogger(nameof(DefaultRemotelyOSBuilder));
        }

        private Header CreateHeader(PacketControllerBase controllerBase)
        {
            var header = new Header()
                    {
                        { Header.Variable.Controller,controllerBase.Role.ToString() },
                        { "App",controllerBase.GetType().Name },
                        { "User", _user },
                        { "Password", _password }
                    };
            _headerHandle?.Invoke(header);
            return header;
        }

        public async Task<IPacketReaderConnection> CreateCommandChannel<T>(T app, PacketCreator? creator = null, Action<Header>? headerHandle = null) where T : RemotelyOSCommandController
        {
            var header = CreateHeader(app);
            headerHandle?.Invoke(header);

            var connection = await _clientProvider.CreateConnection(
                new NetworkClientContext()
                {
                    Header = header,
                    PacketCreator = creator ?? new DefaultCreator(),
                    Logger = _loggerFactory.CreateLogger(app.Name)
                },
                _host,
                _port,
                app);

            _logger?.Info($"app:{app.Name} {nameof(CreateCommandChannel)} id:{connection.ConnectionId} header:{JsonSerializer.Serialize(header)}");

            return connection;
        }

        public async Task<IPacketReaderConnection> CreatePublishbeChannel<T>(T app, PacketCreator? creator = null, Action<Header>? headerHandle = null) where T : RemotelyOSPublishController
        {
            var header = CreateHeader(app);
            headerHandle?.Invoke(header);

            var connection = await _clientProvider.CreateConnection(
                new NetworkClientContext()
                {
                    Header = header,
                    PacketCreator = creator ?? new DefaultCreator(),
                    Logger = _loggerFactory.CreateLogger(app.Name)
                },
                _host,
                _port,
                app);

            _logger?.Info($"app:{app.Name} {nameof(CreatePublishbeChannel)} id:{connection.ConnectionId} header:{JsonSerializer.Serialize(header)}");

            return connection;
        }

        public async Task<IPacketReaderConnection> CreateSubscribeChannel<T>(T app, long id, PacketCreator? creator = null, Action<Header>? headerHandle = null) where T : RemotelyOSSubscribeController
        {
            var header = CreateHeader(app);
            headerHandle?.Invoke(header);
            header[Header.Variable.PublishId] = id.ToString();

            var connection = await _clientProvider.CreateConnection(
                new NetworkClientContext()
                {
                    Header = header,
                    PacketCreator = creator ?? new DefaultCreator(),
                    Logger = _loggerFactory.CreateLogger(app.Name)
                },
                _host,
                _port,
                app);

            _logger?.Info($"app:{app.Name} {nameof(CreateSubscribeChannel)} id:{connection.ConnectionId} sub:{id} header:{JsonSerializer.Serialize(header)}");

            return connection;
        }
    }
}
