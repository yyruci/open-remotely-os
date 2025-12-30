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
    public abstract class RemotelyOSCommandController : RemoteCommandController, IRemotelyOSCommandController
    {
        public abstract string Name { get; }

        public CommandAnalyzer CommandAnalyzer { get; } = new CommandAnalyzer();
    }

    public abstract class RemotelyOSServerCommandController : CommandController, IRemotelyOSCommandController
    {
        public abstract string Name { get; }

        public CommandAnalyzer CommandAnalyzer { get; } = new CommandAnalyzer();
    }

    public interface IRemotelyOSCommandController : IController
    {
        public string Name { get; }

        public CommandAnalyzer CommandAnalyzer { get; }
    }

    public static class CommandControllerExtension
    {
        public static Task<TCommandData?> RequestCommandDataAsync<TCommand, TCommandData>(this IRemotelyOSCommandController controller, TCommand command, long target = 0, int timeout = -1)
            where TCommand : Enum
            where TCommandData : struct
            => RequestCommandDataAsync<TCommand, TCommandData>(controller, command, Array.Empty<byte>(), target: target, timeout: timeout);

        public static Task<TCommandData?> RequestCommandDataAsync<TCommand, TData, TCommandData>(this IRemotelyOSCommandController controller, TCommand command, TData data, long target = 0, int timeout = -1)
            where TCommand : Enum
            where TCommandData : struct
            where TData : struct
            => RequestCommandDataAsync<TCommand, TCommandData>(controller, command, SerializerUtils.Serialize(data), target: target, timeout: timeout);

        public async static Task<TCommandData?> RequestCommandDataAsync<TCommand, TCommandData>(this IRemotelyOSCommandController controller, TCommand command, byte[] data, long target = 0, int timeout = -1)
            where TCommand : Enum
            where TCommandData : struct
        {
            var res = await RequestAsync(controller, command, data, target: target, timeout: timeout);
            if (res is { })
            {
                return res.GetData<TCommandData>();
            }
            return default;
        }


        public static Task<Response?> RequestAsync<TCommand>(this IRemotelyOSCommandController controller, TCommand command, long target = 0, int timeout = -1) where TCommand : Enum
            => RequestAsync(controller, command, Array.Empty<byte>(), target: target, timeout: timeout);

        public static Task<Response?> RequestAsync<TCommand, TData>(this IRemotelyOSCommandController controller, TCommand command, TData data, long target = 0, int timeout = -1)
            where TCommand : Enum
            where TData : struct
            => RequestAsync(controller, command, SerializerUtils.Serialize(data), target: target, timeout: timeout);

        public static Task<Response?> RequestAsync<TCommand>(this IRemotelyOSCommandController controller, TCommand command, byte[] data, long target = 0, int timeout = -1) where TCommand : Enum
        {
            if (controller.Connection is not { })
                return Task.FromResult(default(Response?));

            if (!controller.Connection.IsConnected)
                return Task.FromResult(default(Response?));

            var messageId = CommonUtils.GenerateId();
            var buff = controller.CommandAnalyzer.CreateCommandData(command, data);

            var desc = command.GetDescription();

            controller.Logger?.Trace($"{messageId} {desc}->request>{target}");

            return controller.Connection.RequestAsync(messageId, buff, target: target, timeout: timeout);
        }
    }
}
