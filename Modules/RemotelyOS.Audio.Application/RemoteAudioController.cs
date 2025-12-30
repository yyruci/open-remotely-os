using RemotelyOS.Audio.Core;
using RemotelyOS.Audio.Core.Command;
using RemotelyOS.Basic;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Reflection.PortableExecutable;

namespace RemotelyOS.Audio.Application
{
    public class RemoteAudioController : RemotelyOSSubscribeController, IRemotelyOSLife
    {
        public override string Name => "远程语音";

        public event EventHandler AppReady;
        public event EventHandler AppClosed;
        public event EventHandler<byte[]> AudioData;

        protected override Task OnBegin()
        {
            Task.Run(async () =>
            {

                if (await GetDeviceListAsync() is { } info)
                {
                    AppReady?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    _ = Connection.StopAsync();
                    throw new Exception("找不到目标通道,连接已关闭!");
                }
            });
            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            AppClosed?.Invoke(this, EventArgs.Empty);
            return base.OnEnd();
        }
        protected override Task OnDataHandle(IPacketReader reader)
        {
            if (CommandAnalyzer.CommandParse<AudioCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case AudioCommand.AudioData:
                        {
                            var input = SerializerUtils.Deserialize<AudioData>(playload);
                            AudioData?.Invoke(this, input.Data);
                            break;
                        }
                }
            }

            return Task.CompletedTask;
        }

        public virtual Task<GetDeviceListResponse?> GetDeviceListAsync()
        {
            return this.RequestCommandDataAsync<AudioCommand, GetDeviceListResponse>(AudioCommand.GetDeviceInfo, 50_000);
        }

        public virtual Task<DeviceOperationResponse?> OpenCaptuerDevice(string device, short samplesPerSecond, short bitsPerSample, short channels)
        {
            return this.RequestCommandDataAsync<AudioCommand, OpenAudioCaptuerRequest, DeviceOperationResponse>(AudioCommand.OpenCaptuerDevice, new OpenAudioCaptuerRequest
            {
                Device = device,
                SamplesPerSecond = samplesPerSecond,
                BitsPerSample = bitsPerSample,
                Channels = channels
            }, 50_000);
        }

        public virtual Task<DeviceOperationResponse?> OpenPlaySoundDevice(string device, short samplesPerSecond, short bitsPerSample, short channels)
        {
            return this.RequestCommandDataAsync<AudioCommand, OpenAudioPlayRequest, DeviceOperationResponse>(AudioCommand.OpenPlaySoundDevice, new OpenAudioPlayRequest
            {
                Device = device,
                SamplesPerSecond = samplesPerSecond,
                BitsPerSample = bitsPerSample,
                Channels = channels
            }, 50_000);
        }

        public virtual Task CloseDevice(int type)
        {
            return this.RequestAsync(AudioCommand.CloseDevice, new CloseAudioDeviceRequest
            {
                Type = type
            }, timeout: 50_000);

        }

        public virtual Task SendAudioData(byte[] data)
        {
            return this.RequestAsync(AudioCommand.AudioData, new AudioData
            {
                Data = data
            }, timeout: 50_000);
        }


        public virtual void Close()
        {
            _ = Connection.StopAsync();
        }


    }
}
