using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core
{
    public class RDComponentPool
    {
        public static readonly RDComponentPool Default = new RDComponentPool();

        private RDComponentPool()
        {

        }

        public event EventHandler<byte[]>? OnAudioSample;

        public event EventHandler<CursorInfo>? OnCursorChange;

        public event EventHandler<string>? OnClipboardTextChanged;

        public event EventHandler<string>? OnSetClipboard;

        public void AudioSample(byte[] data)
        {
            OnAudioSample?.Invoke(this, data);
        }

        public void CursorChange(CursorInfo data)
        {
            OnCursorChange?.Invoke(this, data);
        }

        public void ClipboardTextChanged(string data)
        {
            OnClipboardTextChanged?.Invoke(this, data);
        }

        public void SetClipboard(string data)
        {
            OnSetClipboard?.Invoke(this, data);
        }
    }
}
