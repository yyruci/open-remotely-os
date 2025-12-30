//using NAudio.Wave;
//using System;
//using System.Collections.Generic;
//using System.Diagnostics;
//using System.Linq;
//using System.Text;
//using System.Threading.Tasks;

//namespace RemotelyOS.Audio.Core
//{
//    public class AudioPlaySound : IDisposable
//    {
//        private BufferedWaveProvider provider;
//        private WaveOutEvent waveOutEvent;
//        public AudioPlaySound()
//        {
//            provider = new BufferedWaveProvider(new WaveFormat(16000, 8, 1));
//            var waveOut = waveOutEvent = new WaveOutEvent();
//            waveOut.Volume = 1;
//            waveOut.Init(provider);
//            waveOut.Play();
//        }


//        public void Write(byte[] data)
//        {
//            Debug.WriteLine(waveOutEvent.PlaybackState);
//            provider.AddSamples(data, 0, data.Length);
//        }

//        public void Dispose()
//        {
//            waveOutEvent.Stop();
//            provider.ClearBuffer();
//        }

//    }
//}
