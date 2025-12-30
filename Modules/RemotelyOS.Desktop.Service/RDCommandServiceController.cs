using RemotelyOS.Basic;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Models;
using RemotelyOS.Shared.Win32;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Service
{
    public class RDCommandServiceController : RemotelyOSPublishController, IRDCommandServiceController
    {
        public override string Name => "远程桌面指令控制服务";

        public event EventHandler OnReset;
        public event EventHandler<long> OnSetQuality;
        public event EventHandler<string> OnClipboard;
        public event EventHandler<SelectScreen> OnSelectScreen;
        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<ControlCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case ControlCommand.Mouse:
                        {
                            var mouseEvent = SerializerUtils.Deserialize<MouseEvent>(playload);
                            MouseEvent(mouseEvent.MouseEventType, mouseEvent.X, mouseEvent.Y);
                        }
                        break;
                    case ControlCommand.Keyborad:
                        {
                            var keyboardEvent = SerializerUtils.Deserialize<KeyboardEvent>(playload);
                            KeyboardEvent(keyboardEvent.KeyboardType, keyboardEvent.VirtualCode);
                        }
                        break;
                    case ControlCommand.Clipboard:
                        {
                            Logger?.Info($"SendClipboard {Encoding.UTF8.GetString(playload)}");
                            OnClipboard?.Invoke(this, Encoding.UTF8.GetString(playload));
                        }
                        break;
                    case ControlCommand.Reset:
                        {
                            KeyboardMouseReset();
                            OnReset?.Invoke(this, EventArgs.Empty);
                        }
                        break;
                    case ControlCommand.Active:
                        break;
                    case ControlCommand.SetQuality:
                        {
                            var level = BitConverter.ToInt64(playload);
                            OnSetQuality?.Invoke(this, level);
                        }
                        break;
                    case ControlCommand.SelectMonitor:
                        {
                            var input = SerializerUtils.Deserialize<SelectScreen>(playload);
                            OnSelectScreen?.Invoke(this, input);
                        }
                        break;
                    case ControlCommand.SAS:
                        {
                            Logger?.Info($"SendSAS  {playload.Length}");
                            File.WriteAllText("C:\\sas", BitConverter.ToBoolean(playload).ToString());
                            User32.SendSAS(false);
                        }
                        break;

                }
            }

            return Task.FromResult(response);
        }
        public Task SessionChanged()
        {
            return Publish(ControlCommand.SessionChanged, qoS: QoS.QoS1);

        }
        public Task SendClipboard(string text)
        {
            Logger?.Debug($"SendClipboard {text}");
            return Publish(ControlCommand.Clipboard, Encoding.UTF8.GetBytes(text), QoS.QoS1);

        }

        public Task SendCursorIcon(byte[] icon, Point point, string cssOverride)
        {
            Logger?.Debug($"SendCursorIcon {cssOverride}");
            return Publish(ControlCommand.CursorIconUpdate, new ChangeCursor
            {
                ImageBytes = icon,
                HotSpotX = point.X,
                HotSpotY = point.Y,
                CssOverride = cssOverride
            }, QoS.QoS1);
        }
        public Task SendAudioSample(byte[] data)
        {
            Logger?.Debug($"SendAudioSample {data.Length}");
            return Publish(ControlCommand.AudioSample, data, QoS.QoS0);
        }
        public Task Disconnect()
        {
            return Connection.StopAsync();
        }

        #region 鼠标
        public void KeyboardEvent(KeyboardType keyboardType, int virtualCode)
        {
            Win32Interop.SwitchToInputDesktop();
            switch (keyboardType)
            {
                case KeyboardType.Down:
                    keybd_event((byte)virtualCode, 0, 0, 0);
                    break;
                case KeyboardType.Up:
                    keybd_event((byte)virtualCode, 0, WM_KEYUP, 0);
                    break;
            }
        }

        public void MouseEvent(MouseEventType type, int x, int y)
        {
            Win32Interop.SwitchToInputDesktop();
            //Screen screen = Screen.PrimaryScreen;
            //int offsetX = CurrentScreen.X;
            //int offsetY = CurrentScreen.Y; //screen.Bounds.Y;

            int p1 = x;// + offsetX;
            int p2 = y;// + offsetY;

            switch (type)
            {
                case MouseEventType.Move:
                    SetCursorPos(p1, p2);
                    break;
                case MouseEventType.LeftDown:
                    SetCursorPos(p1, p2);
                    mouse_event(MOUSEEVENTF_LEFTDOWN, 0, 0, 0, 0);
                    break;
                case MouseEventType.RightDown:
                    SetCursorPos(p1, p2);
                    mouse_event(MOUSEEVENTF_RIGHTDOWN, 0, 0, 0, 0);
                    break;
                case MouseEventType.LeftUp:
                    SetCursorPos(p1, p2);
                    mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
                    break;
                case MouseEventType.RightUp:
                    SetCursorPos(p1, p2);
                    mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
                    break;
                case MouseEventType.Wheel:
                    mouse_event(MOUSEEVENTF_WHEEL, 0, 0, p2, 0);
                    break;
            }
        }

        public void KeyboardMouseReset()
        {
            mouse_event(MOUSEEVENTF_LEFTUP, 0, 0, 0, 0);
            mouse_event(MOUSEEVENTF_RIGHTUP, 0, 0, 0, 0);
            foreach (var key in Enum.GetValues<KeyCodes>())
            {
                keybd_event((byte)key, 0, WM_KEYUP, 0);
            }
        }


        [DllImport("User32.dll")]
        private static extern bool SetCursorPos(
            int x,
            int y);

        [DllImport("user32")]
        private static extern int mouse_event(int dwFlags,
            int dx,
            int dy,
            int cButtons,
            int dwExtraInfo);

        private const int WM_KEYUP = 0x0002;

        [DllImport("user32.dll", EntryPoint = "keybd_event", SetLastError = true)]
        private static extern void keybd_event(
            byte bVk,
            byte bScan,
            uint dwFlags,
            uint dwExtraInfo);


        private const int MOUSEEVENTF_LEFTDOWN = 0x0002; //left button down
        private const int MOUSEEVENTF_LEFTUP = 0x0004; //left button up
        private const int MOUSEEVENTF_RIGHTDOWN = 0x0008; //right button down
        private const int MOUSEEVENTF_RIGHTUP = 0x0010; //right button up
        private const int MOUSEEVENTF_WHEEL = 0x0800; //wheel button rolled



        #endregion
    }
}
