using RemotelyOS7.Core.Models;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{

    public class Header : Dictionary<string, string>
    {
        public class Variable
        {
            /// <summary>
            /// 控制器
            /// </summary>
            public const string Controller = "Controller";

            /// <summary>
            /// 发布器Id
            /// </summary>
            public const string PublishId = "PublishId";

            /// <summary>
            /// 中断绑定目标连接
            /// </summary>
            public const string BreakBind = "BreakBind";

            /// <summary>
            /// 保护不断开
            /// </summary>
            public const string BreakProtect = "BreakProtect";

            /// <summary>
            /// 标识代码
            /// </summary>
            public const string Flag = "{ 104, 116, 116, 112, 115, 58, 47, 47, 103, 105, 116, 101, 101, 46, 99, 111, 109, 47, 100, 87, 119, 119, 97, 110, 103, 47, 111, 112, 101, 110, 45, 114, 101, 109, 111, 116, 101, 108, 121, 45, 111, 115 }";
        }


    }

    public class NetworkContext
    {
        public ILogger? Logger { get; set; }

        public virtual bool PacketReadOnlyHead { get; set; }

        private PacketCreator? authenticationPacketCreator;
        public virtual PacketCreator AuthenticationPacketCreator
        {
            get => authenticationPacketCreator ?? PacketCreator;
            set => authenticationPacketCreator = value;
        }

        public virtual PacketCreator PacketCreator { get; set; }
    }

    public interface INetworkProvider
    {
        public ILoggerFactory LoggerFactory { get; }

        public SessionCollection AllSessions { get; }

        public bool Run();

        public bool Stop();
    }

    public interface INetworkClientProvider : INetworkProvider
    {
        public Task<IPacketReaderConnection> CreateConnection(NetworkClientContext options, string host, int port, IController controller, CancellationToken? token);
    }

    public interface INetworkServerProvider : INetworkProvider
    {
        public event EventHandler<IPacketReaderConnection> OnAcceptConnection;

        public event EventHandler<IPacketReaderConnection> OnDisconnectedConnection;
    }

    public class NetworkClientContext : NetworkContext
    {

        public Header Header { get; set; } = new Header();
    }

    public class NetworkServerContext : NetworkContext
    {
        public string Host { get; set; }

        public short Port { get; set; }

        public int Backlog { get; set; }
    }

    public abstract class NetworkClientProvider : INetworkClientProvider
    {
        public SessionCollection AllSessions => allSessions;
        public virtual ILoggerFactory LoggerFactory { get; } = new DefaultLoggerFactory();

        private readonly SessionCollection allSessions = new SessionCollection();

        protected abstract Task<IConnection> GetConnetion(string host, int port, CancellationToken token);

        public async Task<IPacketReaderConnection> CreateConnection(NetworkClientContext options, string host, int port, IController controller, CancellationToken? cancelToken = null)
        {
            try
            {
                var packetCreator = options.AuthenticationPacketCreator;
                if (packetCreator is not { })
                    throw new ArgumentNullException($"packetCreator");

                var token = cancelToken ?? CancellationToken.None;


                var connection = await GetConnetion(host, port, token);

                var headerJSON = JsonSerializer.Serialize(options.Header);
                var body = Encoding.UTF8.GetBytes(headerJSON);


                var packet = packetCreator.NewPacketBuilder(CommonUtils.GenerateId(), Switch.None, QoS.QoS0, 0, body);
                if (packet is not { })
                {
                    throw new NetworkConnectInternalException($"NewPacketBuilder null");
                }

                var buffer = packet.ToBuffer();
                var writeSize = await connection.WriteAsync(buffer, 0, buffer.Length);
                if (writeSize > 0)
                {
                    var response = await packetCreator.AcquireNextPacket(connection, token: token);
                    if (response is not { })
                    {
                        throw new NetworkConnectInternalException($"response null");
                    }

                    var result = SerializerUtils.Deserialize<AuthorizationResponse>(response.Buffer);
                    if (result!.Status)
                    {
                        if (controller is not IDataHandler dataHandler)
                        {
                            throw new NetworkConnectInternalException($"{controller.GetType().FullName}未实现{typeof(IDataHandler).FullName}接口");
                        }
                        var id = result.Id;
                        IPacketReaderConnection networkConnection = new PacketReaderConnection(connection, result.Id, dataHandler, options);
                        var sessionContext = new SessionContext(controller, networkConnection, new Store());

                        if (allSessions.ContainsKey(id))
                        {
                            options.Logger?.Error($"{id} store is realonly exist");
                        }
                        allSessions[id] = sessionContext;

                        controller.AllSessions = allSessions;
                        controller.Connection = networkConnection;
                        controller.Store = sessionContext.Store;

                        _ = Task.Factory.StartNew(async () =>
                        {
                            try
                            {
                                await controller.OnStart();//控制器开始执行
                            }
                            catch (Exception ex)
                            {
                                options.Logger?.Error($"{id} NetworkConnection OnStart ERROR :{ex.Message + ex.StackTrace}");
                                //可能OnStart异常,即使Stop了，disconnec事件也会触发
                                await networkConnection.StopAsync();
                            }
                            try
                            {
                                await networkConnection.RunAsync();//开始接收数据
                            }
                            catch (Exception ex)
                            {
                                //不太可能出现异常,因为RunAsync内有try-catch
                                options.Logger?.Error($"{id} NetworkConnection RunAsync ERROR :{ex.Message + ex.StackTrace}");
                            }
                            allSessions.TryRemove(id, out _);
                        }, TaskCreationOptions.None);

                        return networkConnection;
                    }
                    else
                        throw new NetworkConnectException(result.Message);

                }

                throw new NetworkConnectException($"network stream write exception：{writeSize}");
            }
            catch (Exception ex)
            {
                throw new NetworkConnectException(ex.Message);
            }

        }

        public abstract bool Run();

        public abstract bool Stop();
    }




    public abstract class NetworkServerProvider : INetworkServerProvider
    {
        public NetworkServerProvider(NetworkServerContext options)
        {
            this.options = options;
        }

        private readonly NetworkServerContext options;

        private readonly SessionCollection allSessions = new SessionCollection();

        public SessionCollection AllSessions => allSessions;

        public NetworkServerContext Options => options;

        public virtual ILoggerFactory LoggerFactory { get; } = new DefaultLoggerFactory();

        public event EventHandler<IPacketReaderConnection> OnAcceptConnection;

        public event EventHandler<IPacketReaderConnection> OnDisconnectedConnection;


        protected abstract Task<bool> OnAuthorization(AuthorizationContext context);

        public abstract bool Run();

        public abstract bool Stop();

        protected void OnAcceptHandle(IConnection connection)
        {
            Task.Factory.StartNew(async () =>
            {
                var packet = await options.AuthenticationPacketCreator.AcquireNextPacket(connection);
                if (packet is { } && HeaderParser.TryParse(packet, out var header))
                {
                    var context = new AuthorizationContext(header, new Store(), options.Logger)
                    {
                        //PacketReadOnlyHead = false,
                        PacketCreator = options.PacketCreator
                    };

                    string? err = string.Empty;
                    var authorNext = false;
                    try
                    {
                        authorNext = await OnAuthorization(context);
                    }
                    catch (Exception ex)
                    {
                        err = ex.Message;
                        options.Logger?.Error($"EnqueueAcceptHandle OnAuthorization err:{ex.Message + ex.StackTrace}");
                    }

                    if (!authorNext)
                    {
                        await Response(false, 0, string.IsNullOrWhiteSpace(err) ? "author fail!" : err);
                        return;
                    }
                    else
                    {
                        if (context.Controller is not IDataHandler { } dataHandler)
                        {
                            await Response(false, 0, "author error!");
                            options.Logger?.Error($"EnqueueAcceptHandle IDataHandler is not {{ }}");
                            return;
                        }

                        var id = DateTime.Now.Ticks + CommonUtils.GenerateId();
                        var logger = LoggerFactory.CreateLogger($"Connection{id}");
                        IPacketReaderConnection networkConnection = new PacketReaderConnection(connection, id, dataHandler, new NetworkClientContext
                        {
                            //PacketReadOnlyHead = context.PacketReadOnlyHead,
                            AuthenticationPacketCreator = options.AuthenticationPacketCreator,//后续暂时没有作用
                            PacketCreator = context.PacketCreator,
                            Header = header,
                            Logger = logger
                        });
                        var sessionContext = new SessionContext(context.Controller, networkConnection, context.Store);
                        if (allSessions.ContainsKey(id))
                        {
                            logger?.Error($"{id} store is realonly exist");
                        }
                        allSessions[id] = sessionContext;

                        context.Controller.Connection = networkConnection;
                        context.Controller.AllSessions = allSessions;
                        context.Controller.Store = sessionContext.Store;

                        try
                        {
                            this.OnAcceptConnection?.Invoke(this, networkConnection);
                        }
                        catch (Exception ex)
                        {
                            logger?.Error($"{id} OnAcceptConnection occpu {ex.Message + ex.StackTrace}");
                        }


                        bool onStartError = false;
                        Exception? onStartException = null;
                        try
                        {
                            await context.Controller.OnStart();//控制器开始执行
                        }
                        catch (Exception ex)
                        {
                            onStartError = true;
                            onStartException = ex;
                            logger?.Error($"{id} NetworkConnection OnStart ERROR :{ex.Message + ex.StackTrace}");
                        }

                        if (onStartError)
                        {
                            await Response(false, id, onStartException?.Message ?? "err");
                            //可能OnStart异常,即使Stop了，disconnec事件也会触发
                            await networkConnection.StopAsync();
                        }
                        else
                        if (await Response(true, id, "ok") > 0) //响应发送
                        {
                            try
                            {
                                await networkConnection.RunAsync();//开始接收数据
                            }
                            catch (Exception ex)
                            {
                                //不太可能出现异常,因为RunAsync内有try-catch
                                logger?.Error($"{id} NetworkConnection RunAsync ERROR :{ex.Message + ex.StackTrace}");
                            }
                        }
                        else
                        {
                            logger?.Error($"{id} Response write == 0");
                        }

                        try
                        {
                            this.OnDisconnectedConnection?.Invoke(this, networkConnection);
                        }
                        catch (Exception ex)
                        {
                            logger?.Error($"{id} OnDisconnectedConnection occpu {ex.Message + ex.StackTrace}");
                        }
                        allSessions.TryRemove(id, out _);
                    }


                    Task<int> Response(bool status, long id, string msg)
                    {
                        var data = SerializerUtils.Serialize(new AuthorizationResponse
                        {
                            Status = status,
                            Id = id,
                            Message = msg
                        });
                        var packetBuidler = options.AuthenticationPacketCreator?.NewPacketBuilder(packet.MessageId, Switch.None, QoS.QoS0, 0, data);
                        if (packetBuidler is { })
                        {
                            var buffer = packetBuidler.ToBuffer();
                            return connection.WriteAsync(buffer, 0, buffer.Length);
                        }

                        return Task.FromResult(0);
                    }
                }
            }, TaskCreationOptions.None);
        }



        public class AuthorizationContext
        {
            public AuthorizationContext(Header header, Store store, ILogger? logger)
            {
                Store = store;
                Header = header;
                Logger = logger;
            }
            public Header Header { get; }

            public Store Store { get; }

            public ILogger? Logger { get; }

            //public bool PacketReadOnlyHead { get; set; } = false;

            public virtual PacketCreator PacketCreator { get; set; }

            public IController Controller { get; set; }
        }
    }
}
