using RemotelyOS.Basic.Utils;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Basic
{
    public abstract class RemotelyOSSubscribeController : RemoteSubscribeController
    {
        public abstract string Name { get; }

        protected CommandAnalyzer CommandAnalyzer { get; } = new CommandAnalyzer();

        public Task<int> SendCommandAsync<TCommand>(TCommand command) where TCommand : Enum
            => SendCommandAsync(command, Array.Empty<byte>());

        public Task<int> SendCommandAsync<TCommand, TData>(TCommand command, TData data)
            where TCommand : Enum
            where TData : struct
            => SendCommandAsync(command, SerializerUtils.Serialize(data));

        public Task<int> SendCommandAsync<TCommand>(TCommand command, byte[] data) where TCommand : Enum
        {
            if (Connection is not { })
                return Task.FromResult(0);

            if (!Connection.IsConnected)
                return Task.FromResult(0);


            var messageId = CommonUtils.GenerateId();
            var buff = CommandAnalyzer.CreateCommandData(command, data);

            var desc = command.GetDescription();

            Logger?.Trace($"{messageId} {desc} {this.GetType().FullName}->send");

            return Connection.SendAsync(messageId, buff, 0, switchs: Switch.Nores);
        }
        public Task<TCommandData?> RequestCommandDataAsync<TCommand, TCommandData>(TCommand command, int timeout = -1)
            where TCommand : Enum
            where TCommandData : struct
            => RequestCommandDataAsync<TCommand, TCommandData>(command, Array.Empty<byte>(), timeout: timeout);

        public Task<TCommandData?> RequestCommandDataAsync<TCommand, TData, TCommandData>(TCommand command, TData data, int timeout = -1)
            where TCommand : Enum
            where TCommandData : struct
            where TData : struct
            => RequestCommandDataAsync<TCommand, TCommandData>(command, SerializerUtils.Serialize(data), timeout: timeout);

        public async Task<TCommandData?> RequestCommandDataAsync<TCommand, TCommandData>(TCommand command, byte[] data, int timeout = -1)
            where TCommand : Enum
            where TCommandData : struct
        {
            var res = await RequestAsync(command, data, timeout: timeout);
            if (res is { })
            {
                return SerializerUtils.Deserialize<TCommandData>(res.Data);
            }
            return default;
        }

        public Task<Response?> RequestAsync<TCommand>(TCommand command, int timeout = -1) where TCommand : Enum
            => RequestAsync(command, Array.Empty<byte>(), timeout: timeout);

        public Task<Response?> RequestAsync<TCommand, TData>(TCommand command, TData data, int timeout = -1)
            where TCommand : Enum
            where TData : struct
            => RequestAsync(command, SerializerUtils.Serialize(data), timeout: timeout);

        public Task<Response?> RequestAsync<TCommand>(TCommand command, byte[] data, int timeout = -1) where TCommand : Enum
        {
            if (Connection is not { })
                return Task.FromResult(default(Response?));

            if (!Connection.IsConnected)
                return Task.FromResult(default(Response?));


            var messageId = CommonUtils.GenerateId();
            var buff = CommandAnalyzer.CreateCommandData(command, data);

            var desc = command.GetDescription();

            Logger?.Trace($"{messageId} {desc} {this.GetType().FullName}->request");

            return base.RequestAsync(messageId, buff, timeout: timeout);
        }
    }
}
