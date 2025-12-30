using RemotelyOS.Desktop.Core.Models;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core
{
    public interface IRDCommandController
    {
        public event EventHandler OnSessionChanged;
        public event EventHandler<string> OnClipboard;
        public event EventHandler<byte[]> OnAudioSample;
        public event EventHandler<ChangeCursor> OnCursorChanged;

        public Task SendClipboard(string text);

        public Task SelectMonitor(int x, int y, int height, int width);

        public Task Reset();

        public Task Active();

        public Task SendSAS();

        public Task SetQuality(long level);

        public Task SendMouse(MouseEventType eventType, int x, int y);

        public Task SendKeyborad(KeyboardType eventType, int virtualCode);

        public Task Disconnect();

    }
    public interface IRDCommandServiceController
    {
        /// <summary>
        /// 远端剪切板数据
        /// </summary>
        public event EventHandler<string> OnClipboard;

        /// <summary>
        /// 选择屏幕
        /// </summary>
        public event EventHandler<SelectScreen> OnSelectScreen;

        /// <summary>
        /// 设置画质
        /// </summary>
        public event EventHandler<long> OnSetQuality;

        /// <summary>
        /// 重置
        /// </summary>
        public event EventHandler OnReset;

        /// <summary>
        /// 系统会话改变
        /// </summary>
        /// <returns></returns>
        public Task SessionChanged();

        /// <summary>
        /// 发送剪切板内容
        /// </summary>
        /// <param name="text"></param>
        /// <returns></returns>
        public Task SendClipboard(string text);

        /// <summary>
        /// 发送语音数据
        /// </summary>
        /// <param name="data"></param>
        /// <returns></returns>
        public Task SendAudioSample(byte[] data);

        /// <summary>
        /// 鼠标事件
        /// </summary>
        /// <param name="type"></param>
        /// <param name="x"></param>
        /// <param name="y"></param>
        public void MouseEvent(MouseEventType type, int x, int y);

        /// <summary>
        /// 重置鼠键
        /// </summary>
        public void KeyboardMouseReset();

        /// <summary>
        /// 键盘事件
        /// </summary>
        /// <param name="keyboardType"></param>
        /// <param name="virtualCode"></param>
        public void KeyboardEvent(KeyboardType keyboardType, int virtualCode);

        /// <summary>
        /// 鼠标指针
        /// </summary>
        /// <param name="icon"></param>
        /// <param name="point"></param>
        /// <param name="cssOverride"></param>
        /// <returns></returns>
        public Task SendCursorIcon(byte[] icon, Point point, string cssOverride);

        public Task Disconnect();
    }
}
