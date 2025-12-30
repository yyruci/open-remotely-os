using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Timers;
using NAudio.Wave;

namespace RemotelyOS.Desktop.Core.Services
{
    public class WinAudioCapturer
    {
        private readonly SemaphoreSlim _sendLock = new(1, 1);
        private WasapiLoopbackCapture? _capturer;
        private WaveFormat? _targetFormat;
        public WinAudioCapturer()
        {

        }

        public event EventHandler<byte[]>? AudioSampleReady;

        public void ToggleAudio(bool toggleOn)
        {
            if (toggleOn)
            {
                Start();
            }
            else
            {
                Stop();
            }
        }

        private async void Capturer_DataAvailable(object? sender, WaveInEventArgs args)
        {
            if (args.Buffer.All(x => x == 0))
            {
                return;
            }

            try
            {
                await _sendLock.WaitAsync();

                if (args.BytesRecorded > 0)
                {
                    await SendTempBuffer(args.Buffer);
                }
            }
            catch { }
            finally
            {
                _sendLock.Release();
            }
        }

        private async Task SendTempBuffer(byte[] buffer)
        {
            if (_capturer is null)
            {
                Console.WriteLine("Audio capturer is unexpectedly null.");
                return;
            }

            using var ms1 = new MemoryStream();
            using (var wfw = new WaveFileWriter(ms1, _capturer.WaveFormat))
            {
                await wfw.WriteAsync(buffer);
            }

            // Resample to 16-bit.
            using var ms2 = new MemoryStream(ms1.ToArray());
            using var wfr = new WaveFileReader(ms2);
            using var ms3 = new MemoryStream();
            using (var resampler = new MediaFoundationResampler(wfr, _targetFormat))
            {
                WaveFileWriter.WriteWavFileToStream(ms3, resampler);
            }
            AudioSampleReady?.Invoke(this, buffer);
        }

        private void Start()
        {
            try
            {
                _capturer?.Dispose();
                _capturer = new WasapiLoopbackCapture();
                _targetFormat ??= new WaveFormat(16000, 8, 1);
                _capturer.DataAvailable += Capturer_DataAvailable;

                _capturer.StartRecording();
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error while creating audio capturer.  Make sure a sound device is installed and working.");
            }
        }

        private void Stop()
        {
            _capturer?.StopRecording();
        }
    }
}
