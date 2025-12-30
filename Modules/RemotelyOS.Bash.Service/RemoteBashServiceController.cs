using RemotelyOS.Bash.Core;
using RemotelyOS.Basic;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace RemotelyOS.Bash.Service
{
    public class RemoteBashServiceController : RemotelyOSPublishController
    {

        private System.Timers.Timer _timeoutTimer = new System.Timers.Timer();
        private bool _isConnected;
        private Process _pipe;

        protected override Task OnBegin()
        {
            _pipe = CreateBash();

            _timeoutTimer.Interval = 20_000;//20秒后还未收到初始化请求，说明未建立连接
            _timeoutTimer.Elapsed += (sender, e) =>
            {
                _timeoutTimer.Stop();
                if (!_isConnected)
                    _ = Connection.StopAsync();
            };
            _timeoutTimer.Start();
            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            _pipe?.Kill();
            return base.OnEnd();
        }
        public override string Name => "远程终端";

        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<BashCommand>(reader.Buffer, out var command, out var playload))
            {
                _isConnected = true;
                switch (command)
                {
                    case BashCommand.BashInput:
                        {
                            var input = SerializerUtils.Deserialize<BashStreamInput>(playload);
                            if (_pipe is { })
                            {
                                try
                                {
                                    if (_pipe.HasExited)
                                    {
                                        _pipe = CreateBash();
                                    }
                                }
                                catch (Exception ex)
                                {
                                    _pipe = CreateBash();
                                }

                                Console.WriteLine($"CMD 输入:{input.Content}");

                                _pipe.StandardInput.WriteLine(Encoding.UTF8.GetString(input.Content));
                                _pipe.StandardInput.Flush();
                            }
                            break;
                        }
                }
            }


            return Task.FromResult(response);
        }

        private Process CreateBash()
        {
            Process p = null;
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                p = new Process
                {
                    StartInfo = new ProcessStartInfo("cmd")
                    {
                        WindowStyle = ProcessWindowStyle.Hidden,
                        CreateNoWindow = true,
                        UseShellExecute = false,
                        RedirectStandardError = true,
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        WorkingDirectory = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System)),
                        //Arguments = $"/K CHCP {_encoding.CodePage}"
                    }
                };
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                p = new Process
                {
                    StartInfo = new ProcessStartInfo("bash")
                    {
                        WindowStyle = ProcessWindowStyle.Hidden,
                        Verb = "RunAs",
                        UseShellExecute = false,
                        RedirectStandardError = true,
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true
                        //WindowStyle = ProcessWindowStyle.Hidden,
                        //WorkingDirectory = Path.GetPathRoot(Environment.GetFolderPath(Environment.SpecialFolder.System)),
                        //Arguments = $"/K CHCP {_encoding.CodePage}"
                    }
                };
            }
            p.OutputDataReceived += new DataReceivedEventHandler(OutputHandler); // 为异步获取订阅事件
            p.ErrorDataReceived += new DataReceivedEventHandler(OutputHandler);
            p.Start();

            p.BeginOutputReadLine();// 异步获取命令行内容
            p.BeginErrorReadLine();

            return p;
        }

        private void OutputHandler(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                this.Publish(BashCommand.BashOut, new BashStreamOut
                {
                    Content = Encoding.UTF8.GetBytes(e.Data)
                });
            }
        }

    }
}
