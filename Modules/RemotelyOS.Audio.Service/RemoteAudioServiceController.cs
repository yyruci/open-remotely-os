using AudioSwitcher.Audio;
using AudioSwitcher.Audio.Interop;
using AudioSwitcher.Interop;
using NAudio.CoreAudioApi;
using RemotelyOS.Audio.Core;
using RemotelyOS.Audio.Core.Command;
using RemotelyOS.Basic;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;

namespace RemotelyOS.Audio.Service
{
    public class RemoteAudioServiceController : RemotelyOSPublishController
    {

        private System.Timers.Timer _timeoutTimer;
        private bool _isConnected;
        //private AudioCapturer? _capturer;
        //private AudioPlaySound? _playSound;

        private short _samplesPerSecond = 8000;
        private short _bitsPerSample = 16;
        private short _channels = 1;
        private int _dataBufferSize = 1280;
        private int _soundBufferCount = 8;

        private WinSoundRecord? _recorder;
        private WinSoundPlayer? _player;

        public override string Name => "远程语音";


        protected override Task OnBegin()
        {
            _timeoutTimer = new System.Timers.Timer();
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
            _player?.Close();
            _recorder?.Stop();
            return base.OnEnd();
        }
        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<AudioCommand>(reader.Buffer, out var command, out var playload))
            {
                _isConnected = true;
                switch (command)
                {
                    case AudioCommand.GetDeviceInfo:
                        {
                            var res = new GetDeviceListResponse();
                            res.IsOK = true;
                            res.MicroDevices = GetMicroDevices();
                            res.PlaySoundDevices = GetPlayDevices();
                            response = Response.Ok(res);
                        }
                        break;
                    case AudioCommand.CloseDevice:
                        {
                            var input = SerializerUtils.Deserialize<CloseAudioDeviceRequest>(playload);
                            if (input.Type == 0)
                            {
                                if (_recorder is { } capturer)
                                {
                                    capturer.DataRecorded -= _recorder_DataRecorded;
                                    capturer.Stop();
                                    _recorder = null;
                                }
                            }
                            else
                            {
                                _player?.Close();
                                _player = null;
                            }
                            break;
                        }
                    case AudioCommand.OpenCaptuerDevice:
                        {
                            try
                            {
                                var input = SerializerUtils.Deserialize<OpenAudioCaptuerRequest>(playload);
                                if (_recorder is { } capturer)
                                {
                                    capturer.Stop();
                                    capturer.DataRecorded -= _recorder_DataRecorded;
                                }
                                _recorder = new WinSoundRecord();
                                _recorder.DataRecorded += _recorder_DataRecorded;
                                var res = _recorder.Open(input.Device, input.SamplesPerSecond, input.BitsPerSample, input.Channels, _dataBufferSize, _soundBufferCount);

                                try
                                {
                                    SetDefaultDevice(input.Device, DataFlow.Capture, DeviceState.All);
                                }
                                catch (Exception ex)
                                {
                                    Logger?.Error($"OpenCaptuerDevice->SetDefaultDevice {input.Device} {DataFlow.Capture} {DeviceState.All}");
                                }
                                
                                response = Response.Ok(new DeviceOperationResponse
                                {
                                    IsOK = res,
                                    Data = Array.Empty<byte>()
                                });
                            }
                            catch (Exception ex)
                            {
                                response = Response.Ok(new DeviceOperationResponse
                                {
                                    IsOK = false,
                                    Data = Encoding.UTF8.GetBytes(ex.Message)
                                });
                            }
                        }
                        break;
                    case AudioCommand.OpenPlaySoundDevice:
                        {
                            try
                            {
                                var input = SerializerUtils.Deserialize<OpenAudioPlayRequest>(playload);
                                if (_player is { } capturer)
                                {
                                    capturer.Close();
                                }

                                _player = new WinSoundPlayer();
                                var res = _player.Open(input.Device, input.SamplesPerSecond, input.BitsPerSample, input.Channels, _dataBufferSize, _soundBufferCount);

                                //var enumer = new MMDeviceEnumerator();
                                //enumer.GetDefaultAudioEndpoint(DataFlow.Render, Role.Console).AudioSessionManager.AudioSessionControl.S;

                                try
                                {
                                    SetDefaultDevice(input.Device, DataFlow.Render, DeviceState.All);
                                }
                                catch (Exception ex)
                                {
                                    Logger?.Error($"OpenPlaySoundDevice->SetDefaultDevice {input.Device} {DataFlow.Capture} {DeviceState.All}");
                                }
                                
                                //var devices = _manager.GetAudioDevices(AudioDeviceKind.All, AudioDeviceState.All);
                                //foreach (var device in devices)
                                //{
                                //    if (device.TryGetFriendlyName(out var name) && name.StartsWith(input.Device, StringComparison.OrdinalIgnoreCase))
                                //    {
                                //        _manager.SetDefaultAudioDevice(device, AudioDeviceRole.Multimedia);
                                //    }
                                //}

                                response = Response.Ok(new DeviceOperationResponse
                                {
                                    IsOK = res,
                                    Data = Array.Empty<byte>()
                                });
                            }
                            catch (Exception ex)
                            {
                                response = Response.Ok(new DeviceOperationResponse
                                {
                                    IsOK = false,
                                    Data = Encoding.UTF8.GetBytes(ex.Message)
                                });
                            }
                        }
                        break;
                    case AudioCommand.AudioData:
                        {
                            var input = SerializerUtils.Deserialize<AudioData>(playload);
                            Console.WriteLine($"接受播放数据:{input.Data.Length}");
                            _player?.PlayData(input.Data);
                            break;
                        }
                }
            }

            return Task.FromResult(response);
        }

        private void SetDefaultDevice(string deviceName, DataFlow dataFlow, DeviceState state)
        {
            var deviceEnumerator = new NAudio.CoreAudioApi.MMDeviceEnumerator();
            foreach (var device in deviceEnumerator.EnumerateAudioEndPoints(dataFlow, state))
            {
                try
                {
                    if (!string.IsNullOrEmpty(device.FriendlyName) && device.FriendlyName.StartsWith(deviceName, StringComparison.OrdinalIgnoreCase))
                    {
                        SetDefaultAudioVisibility(device, true);
                        SetDefaultAudioDevice(device, AudioDeviceRole.Multimedia);
                        SetDefaultAudioDevice(device, AudioDeviceRole.Communications);
                        SetDefaultAudioDevice(device, AudioDeviceRole.Console);
                    }
                    else
                    {
                        SetDefaultAudioVisibility(device, false);
                    }
                }
                catch (Exception)
                { }
            }
        }

        public void SetDefaultAudioDevice(MMDevice? device, AudioDeviceRole role)
        {
            if (device == null)
                throw new ArgumentNullException("device");

            // BADNESS: The following code uses undocumented interfaces provided by the Audio SDK. This is completely
            // unsupported, and should be used for amusement purposes only. This is *extremely likely* to be broken 
            // in future updates and/or versions of Windows. If Larry Osterman was dead, he would be rolling over 
            // in his grave if he knew you were using this for nefarious purposes.
            var config = new PolicyConfig();

            int hr;
            if (config is IPolicyConfig2 config2)
            {   // Windows 7 -> Windows 8.1
                hr = config2.SetDefaultEndpoint(device.ID, role);
            }
            else
            {   // Windows 10+
                hr = ((IPolicyConfig3)config).SetDefaultEndpoint(device.ID, role);
            }

            if (hr != HResult.OK)
                throw Marshal.GetExceptionForHR(hr);
        }

        public void SetDefaultAudioVisibility(MMDevice? device, bool isVisiblity)
        {
            if (device == null)
                throw new ArgumentNullException("device");

            // BADNESS: The following code uses undocumented interfaces provided by the Audio SDK. This is completely
            // unsupported, and should be used for amusement purposes only. This is *extremely likely* to be broken 
            // in future updates and/or versions of Windows. If Larry Osterman was dead, he would be rolling over 
            // in his grave if he knew you were using this for nefarious purposes.
            var config = new PolicyConfig();

            int hr;
            if (config is IPolicyConfig2 config2)
            {   // Windows 7 -> Windows 8.1
                hr = config2.SetEndpointVisibility(device.ID, isVisiblity);
            }
            else
            {   // Windows 10+
                hr = ((IPolicyConfig3)config).SetEndpointVisibility(device.ID, isVisiblity);
            }

            if (hr != HResult.OK)
                throw Marshal.GetExceptionForHR(hr);
        }

        private void _recorder_DataRecorded(byte[] data)
        {
            Console.WriteLine($"_capturer_OnDataAvailable 录音数据:{data.Length}");
            this.Publish(AudioCommand.AudioData, new AudioData
            {
                Data = data
            });

        }

        //private void _capturer_OnDataAvailable(object? sender, byte[] data)
        //{
        //    Console.WriteLine($"_capturer_OnDataAvailable 录音数据:{data.Length}");
        //    if (_remoteWorkerConnection is { } worker)
        //    {
        //        worker.SendToAsync(new RawCommand((int)AudioCommand.AudioData, SerializerUtils.Serialize(new AudioData
        //        {
        //            Data = data
        //        })), QoS.QoS0);
        //    }
        //}

        private List<MicroDevice> GetMicroDevices()
        {
            var list = new List<MicroDevice>();
            //for (int i = 0; i < WaveInEvent.DeviceCount; i++)
            //{
            //    var capabilities = WaveInEvent.GetCapabilities(i);
            //    list.Add(new MicroDevice
            //    {
            //        Id = i,
            //        ProductName = capabilities.ProductName,
            //        Channels = capabilities.Channels,
            //    });
            //    Console.WriteLine($"设备 {i}: {capabilities.ProductName} - {capabilities.Channels} 个声道");
            //}

            try
            {
                var deviceEnumerator = new NAudio.CoreAudioApi.MMDeviceEnumerator();
                var hash = new Dictionary<string, string>();
                foreach (var device in deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Capture, DeviceState.All))
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(device.FriendlyName))
                        {
                            if (!hash.ContainsKey(device.FriendlyName))
                            {
                                hash.Add(device.FriendlyName, string.Empty);
                                list.Add(new MicroDevice
                                {
                                    ProductName = device.FriendlyName
                                });
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }

                }
            }
            catch (Exception)
            {
                foreach (var deviceName in WinSound.GetWaveInDeviceNames())
                {
                    list.Add(new MicroDevice
                    {
                        ProductName = deviceName
                    });
                }
            }




            return list;
        }

        private List<PlaySoundDevice> GetPlayDevices()
        {
            var list = new List<PlaySoundDevice>();
            //for (int i = 0; i < WaveInEvent.DeviceCount; i++)
            //{
            //    var capabilities = WaveInEvent.GetCapabilities(i);
            //    list.Add(new MicroDevice
            //    {
            //        Id = i,
            //        ProductName = capabilities.ProductName,
            //        Channels = capabilities.Channels,
            //    });
            //    Console.WriteLine($"设备 {i}: {capabilities.ProductName} - {capabilities.Channels} 个声道");
            //}

            try
            {
                var hash = new Dictionary<string, string>();
                var deviceEnumerator = new NAudio.CoreAudioApi.MMDeviceEnumerator();
                foreach (var device in deviceEnumerator.EnumerateAudioEndPoints(DataFlow.Render, DeviceState.All))
                {
                    try
                    {
                        if (!string.IsNullOrEmpty(device.FriendlyName))
                        {
                            if (!hash.ContainsKey(device.FriendlyName))
                            {
                                hash.Add(device.FriendlyName, string.Empty);
                                list.Add(new PlaySoundDevice
                                {
                                    ProductName = device.FriendlyName
                                });
                            }
                        }
                    }
                    catch (Exception)
                    {

                    }

                }
            }
            catch (Exception)
            {
                foreach (var deviceName in WinSound.GetWaveOutDeviceNames())
                {
                    list.Add(new PlaySoundDevice
                    {
                        ProductName = deviceName
                    });
                }
            }
            


            return list;
        }

    }
}
