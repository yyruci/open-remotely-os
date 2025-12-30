using RemotelyOS.Shared.Win32;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Desktop.Core.Services
{
    public class ClipboardService
    {
        public ClipboardService()
        {
        }

        public Func<bool> ContainsText { get; set; }

        public Func<string> GetText { get; set; }

        public Action<string> SetText { get; set; }

        public Action Clear { get; set; }


        public event EventHandler<string> ClipboardTextChanged;

        private string ClipboardText { get; set; }

        //private System.Timers.Timer ClipboardWatcher { get; set; }

        private CancellationTokenSource _workSource = new CancellationTokenSource();

        public void BeginWatching()
        {
            try
            {
                Win32Interop.SwitchToInputDesktop();
                //if (ClipboardWatcher?.Enabled == true)
                //{
                //    ClipboardWatcher.Stop();
                //}
                //if
                //if (ContainsText())
                //{
                //    ClipboardText = GetText();
                //    ClipboardTextChanged?.Invoke(this, ClipboardText);
                //}
                //ClipboardWatcher = new System.Timers.Timer(500);
                if (!_workSource.IsCancellationRequested)
                    Work();
            }
            catch
            {
                return;
            }
            //ClipboardWatcher.Elapsed += ClipboardWatcher_Elapsed;
            //ClipboardWatcher.Start();
        }

        private void Work()
        {
            var thread = new Thread(() =>
            {

                while (!_workSource.IsCancellationRequested)
                {
                    try
                    {
                        Win32Interop.SwitchToInputDesktop();
                        if (/*ContainsText() &&*/ GetText() is { } text && text != ClipboardText)
                        {
                            ClipboardText = text;
                            ClipboardTextChanged?.Invoke(this, text);
                        }

                    }
                    catch { }
                    Task.Delay(500).Wait();
                }


            });
            thread.SetApartmentState(ApartmentState.STA);
            thread.Start();
        }

        public void ClipboardSetText(string clipboardText)
        {
            try
            {
                var thread = new Thread(() =>
                {
                    try
                    {
                        Win32Interop.SwitchToInputDesktop();
                        if (string.IsNullOrWhiteSpace(clipboardText))
                        {
                            Clear();
                        }
                        else
                        {
                            SetText(clipboardText);
                        }
                    }
                    catch { }
                });
                thread.SetApartmentState(ApartmentState.STA);
                thread.Start();
            }
            catch (Exception ex)
            {

            }
        }
        public void StopWatching()
        {
            _workSource?.Cancel();
        }
    }
}
