using RemotelyOS.Basic;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Models;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Application
{
    public class RDCommandController : RemotelyOSSubscribeController, IRDCommandController
    {
        #region event
        public event EventHandler OnSessionChanged;
        public event EventHandler<string> OnClipboard;
        public event EventHandler<byte[]> OnAudioSample;
        public event EventHandler<ChangeCursor> OnCursorChanged;
        #endregion

        const int TimeOut = 20_000;

        public override string Name => "远程桌面指令控制";

        protected override Task OnDataHandle(IPacketReader reader)
        {
            if (CommandAnalyzer.CommandParse<ControlCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case ControlCommand.Clipboard:
                        {
                            Logger?.Debug($"SendClipboard data:{Encoding.UTF8.GetString(playload)}");
                            OnClipboard?.Invoke(this, Encoding.UTF8.GetString(playload));
                        }
                        break;
                    case ControlCommand.CursorIconUpdate:
                        {
                            Logger?.Debug($"SendCursorIcon data:{playload.Length}");
                            OnCursorChanged?.Invoke(this, SerializerUtils.Deserialize<ChangeCursor>(playload));
                        }
                        break;
                    case ControlCommand.AudioSample:
                        {
                            Logger?.Debug($"SendAudioSample data:{playload.Length}");
                            OnAudioSample?.Invoke(this, playload);
                        }
                        break;
                    case ControlCommand.SessionChanged:
                        {
                            Logger?.Debug($"SendSessionChanged");
                            OnSessionChanged?.Invoke(this, EventArgs.Empty);
                        }
                        break;
                    default:
                        break;
                }
            }

            return Task.CompletedTask;

        }

        public Task SendClipboard(string text)
        {
            return this.RequestAsync(ControlCommand.Clipboard, Encoding.UTF8.GetBytes(text), timeout: TimeOut);
        }

        public Task SelectMonitor(int x, int y, int height, int width)
        {
            return this.RequestAsync(ControlCommand.SelectMonitor, new SelectScreen
            {
                X = x,
                Y = y,
                Height = height,
                Width = width
            }, timeout: TimeOut);
        }

        public Task Reset()
        {
            return this.RequestAsync(ControlCommand.Reset, timeout: TimeOut);
        }

        public Task Active()
        {
            return this.RequestAsync(ControlCommand.Active, timeout: TimeOut);
        }

        public Task SendSAS()
        {
            return this.RequestAsync(ControlCommand.SAS, BitConverter.GetBytes(true), timeout: TimeOut);
        }

        public Task SetQuality(long level)
        {
            return this.RequestAsync(ControlCommand.SetQuality, BitConverter.GetBytes(level), timeout: TimeOut);

        }

        public Task SendMouse(MouseEventType eventType, int x, int y)
        {
            return this.RequestAsync(ControlCommand.Mouse, new MouseEvent
            {
                MouseEventType = eventType,
                X = x,
                Y = y,
            }, timeout: TimeOut);
        }

        public Task SendKeyborad(KeyboardType eventType, int virtualCode)
        {
            Logger?.Debug($"SendKeyborad {virtualCode}");
            return this.RequestAsync(ControlCommand.Keyborad, new KeyboardEvent
            {
                KeyboardType = eventType,
                VirtualCode = virtualCode
            }, timeout: TimeOut);
        }

        public Task Disconnect()
        {
            return Connection.StopAsync();
        }
    }
}
