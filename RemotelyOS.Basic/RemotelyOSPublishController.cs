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
    public abstract class RemotelyOSPublishController : RemotePublishController
    {
        public abstract string Name { get; }

        protected CommandAnalyzer CommandAnalyzer { get; } = new CommandAnalyzer();

        public Task Publish<TCommand>(TCommand command, QoS qoS = QoS.QoS1, int timeout = -1) where TCommand : Enum
            => Publish(command, Array.Empty<byte>(), qoS: qoS, timeout: timeout);

        public Task Publish<TCommand, TData>(TCommand command, TData data, QoS qoS = QoS.QoS1, int timeout = -1)
            where TCommand : Enum
            where TData : struct
            => Publish(command, SerializerUtils.Serialize(data), qoS: qoS, timeout: timeout);

        public Task Publish<TCommand>(TCommand command, byte[] data, QoS qoS = QoS.QoS1, int timeout = -1) where TCommand : Enum
        {
            if(Connection is not { })
                return Task.FromResult(0);

            if (!Connection.IsConnected)
                return Task.FromResult(0);

            var messageId = CommonUtils.GenerateId();
            var buff = CommandAnalyzer.CreateCommandData(command, data);

#if !DEBUG
            var desc = command.GetDescription();

            Logger?.Trace($"{messageId} {desc} {this.GetType().FullName}->public");
#endif
            return base.Publish(messageId, buff, qoS);
        }
    }
}
