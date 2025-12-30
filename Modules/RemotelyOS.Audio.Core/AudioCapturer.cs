//using NAudio.Wave;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace RemotelyOS.Audio.Core
//{
//    public class AudioCapturer
//    {
//        private WaveInEvent Capturer { get; set; }
//        private Stopwatch SendTimer { get; set; }
//        private WaveFormat TargetFormat { get; set; } = new WaveFormat(16000, 8, 1);
//        private List<byte> TempBuffer { get; set; } = new List<byte>();

//        public event EventHandler<byte[]> OnDataAvailable;

//        public int DeviceNumber { get; set; }

//        public AudioCapturer(int device)
//        {
//            DeviceNumber = device;
//        }

//        public bool ToggleAudio(bool toggleOn)
//        {
//            if (toggleOn)
//            {
//                return Start();
//            }
//            else
//            {
//                return Stop();
//            }
//        }

//        private async void SendTempBuffer()
//        {
//            if (TempBuffer.Count == 0)
//            {
//                return;
//            }

//            //var data = TempBuffer.ToArray(); TempBuffer.Clear();
//            //OnDataAvailable?.Invoke(this, data);
//            using (var ms1 = new MemoryStream())
//            {
//                using (var wfw = new WaveFileWriter(ms1, Capturer.WaveFormat))
//                {
//                    wfw.Write(TempBuffer.ToArray(), 0, TempBuffer.Count);
//                }
//                TempBuffer.Clear();

//                // Resample to 16-bit so Firefox will play it.
//                using (var ms2 = new MemoryStream(ms1.ToArray()))
//                using (var wfr = new WaveFileReader(ms2))
//                using (var ms3 = new MemoryStream())
//                {
//                    using (var resampler = new MediaFoundationResampler(wfr, TargetFormat))
//                    {
//                        WaveFileWriter.WriteWavFileToStream(ms3, resampler);
//                    }
//                    OnDataAvailable?.Invoke(this, ms3.ToArray());
//                }
//            }
//        }

//        private bool Start()
//        {
//            try
//            {
//                Capturer = new WaveInEvent();
//                //Capturer.DeviceNumber = DeviceNumber;
//                SendTimer = Stopwatch.StartNew();
//                Capturer.DataAvailable += (aud, args) =>
//                {
//                    Console.WriteLine($"录音:{args.BytesRecorded}");
//                    try
//                    {
//                        if (args.BytesRecorded > 0)
//                        {
//                            lock (TempBuffer)
//                            {
//                                if (!SendTimer.IsRunning)
//                                {
//                                    SendTimer.Restart();
//                                }
//                                TempBuffer.AddRange(args.Buffer.Take(args.BytesRecorded));
//                                if (TempBuffer.Count > 200000)
//                                {
//                                    SendTimer.Reset();
//                                    SendTempBuffer();
//                                }
//                                else if (SendTimer.Elapsed.TotalMilliseconds > 1000)
//                                {
//                                    SendTimer.Reset();
//                                    SendTempBuffer();
//                                }
//                            }
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        Debug.WriteLine($"录音异常:{ex.ToString()}" );
//                    }
//                };
//                Capturer.StartRecording();
//                return true;
//            }
//            catch (Exception ex)
//            {
//                return false;
//            }
//        }
//        private bool Stop()
//        {
//            try
//            {
//                Capturer?.StopRecording();
//                SendTimer?.Reset();

//                return true;
//            }
//            catch (Exception ex)
//            {

//                return false;
//            }
//        }
//    }
//}
