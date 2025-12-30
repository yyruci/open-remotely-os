using RemotelyOS.Bash.Core;
using RemotelyOS.Basic;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Text;

namespace RemotelyOS.Bash.Application
{
    public class RemotePtyBashController : RemotelyOSSubscribeController, IRemotelyOSLife
    {
        public event EventHandler AppReady;
        public event EventHandler AppClosed;
        public event EventHandler<byte[]> BashStreamOut;

        private System.Timers.Timer _timeoutTimer = new System.Timers.Timer();
        private bool _isConnected;

        public override string Name => "超级终端";

        protected override Task OnBegin()
        {
            //_ = Input(Encoding.UTF8.GetBytes(Environment.NewLine));

            _timeoutTimer.Interval = 20_000;//20秒后还未收到初始化请求，说明未建立连接
            _timeoutTimer.Elapsed += (sender, e) =>
            {
                _timeoutTimer.Stop();
                if (!_isConnected)
                    _ = Connection.StopAsync();
            };
            _timeoutTimer.Start();

            AppReady?.Invoke(this, EventArgs.Empty);
            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            AppClosed?.Invoke(this, EventArgs.Empty);
            return base.OnEnd();
        }
        protected override Task OnDataHandle(IPacketReader reader)
        {
            if (CommandAnalyzer.CommandParse<BashCommand>(reader.Buffer, out var command, out var playload))
            {
                _isConnected = true;
                switch (command)
                {
                    case BashCommand.BashOut:
                        {
                            var input = SerializerUtils.Deserialize<BashStreamOut>(playload);
                            BashStreamOut.Invoke(this, input.Content);
                            break;
                        }
                }
            }
            return Task.CompletedTask;
        }


        public async Task Input(byte[] input)
        {
            await this.RequestAsync(BashCommand.BashInput, new BashStreamInput
            {
                Content = input
            });
        }
    }
}
