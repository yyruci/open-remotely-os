using RemotelyOS.Audio.Application;
using RemotelyOS.Audio.Core;
using RemotelyOS.Desktop.Core.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client.RemoteAudio
{
    public partial class RemoteAudioWindow : Form
    {
        private readonly RemoteAudioController audioApplication;

        private WinSoundRecord _recorder;
        private WinSoundPlayer _player;

        private short _samplesPerSecond = 8000;
        private short _bitsPerSample = 16;
        private short _channels = 1;
        private int _dataBufferSize = 1280;
        private int _soundBufferCount = 8;
        private bool isExit = false;

        public RemoteAudioWindow(RemoteAudioController audioApplication)
        {
            InitializeComponent();
            this.audioApplication = audioApplication;
            this.audioApplication.AudioData += AudioApplication_AudioData;
            Initialize();
            //this.audioCapturer = new AudioCapturer(0);
            //this.audioCapturer.OnDataAvailable += AudioCapturer_OnDataAvailable;
            //this.audioSound = new AudioPlaySound();
        }


        private async void Initialize()
        {
            if (await this.audioApplication.GetDeviceListAsync() is { } information && information.IsOK)
            {
                this.remotePlays.Items.AddRange(information.PlaySoundDevices.Select(c => c.ProductName).ToArray());
                this.remoteCaps.Items.AddRange(information.MicroDevices.Select(c => c.ProductName).ToArray());
            }

            var waveOutDeviceNames = WinSound.GetWaveOutDeviceNames();
            string waveOutDeviceName = waveOutDeviceNames.Count > 0 ? waveOutDeviceNames[0] : null;

            if (waveOutDeviceName != null)
            {
                _player = new WinSoundPlayer();
                _player.Open(waveOutDeviceName, _samplesPerSecond, _bitsPerSample, _channels, _dataBufferSize, _soundBufferCount);
            }
            else
            {
                MessageBox.Show("本机未找到播放设备!");
            }

            var waveInDeviceNames = WinSound.GetWaveInDeviceNames();
            string waveInDeviceName = waveInDeviceNames.Count > 0 ? waveInDeviceNames[0] : null;

            if (waveInDeviceName != null)
            {
                _recorder = new WinSoundRecord();
                _recorder.DataRecorded += Recorder_DataRecorded;
                _recorder.Open(waveInDeviceName, _samplesPerSecond, _bitsPerSample, _channels, _dataBufferSize, _soundBufferCount);
            }
            else
            {
                MessageBox.Show("本机未找到录音设备!");
            }

        }

        private void Recorder_DataRecorded(byte[] data)
        {
            _ = this.audioApplication.SendAudioData(data);
            UI(() =>
            {
                // 更新本地频谱分析器
                localSpectrumAnalyzer?.AddSamples(data);
            });
        }


        private void AudioApplication_AudioData(object? sender, byte[] data)
        {
            this._player?.PlayData(data);
            UI(() =>
            {
                // 更新远程频谱分析器
                remoteSpectrumAnalyzer?.AddSamples(data);
            });
        }

        private async void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if (localCheckBox.Checked)
            {
                if (string.IsNullOrEmpty(remotePlays.Text))
                {
                    MessageBox.Show("请选择远程播放设备!");
                    localCheckBox.Checked = false;
                    return;
                }

                if (MessageBox.Show("确认向远程发送本地声音吗?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                {
                    localCheckBox.Checked = false;
                    return;
                }

                if (await this.audioApplication.OpenPlaySoundDevice(remotePlays.Text, _samplesPerSecond, _bitsPerSample, _channels) is { } res)
                {
                    if (!res.IsOK)
                    {
                        MessageBox.Show("远程播放设备打开失败!");
                        localCheckBox.Checked = false;
                    }
                }

            }
            else
            {
                await this.audioApplication.CloseDevice(1);
            }

            //if (localCheckBox.Checked)
            //{
            //    if (!audioCapturer.ToggleAudio(localCheckBox.Checked))
            //    {
            //        MessageBox.Show("本地录音设备失败!");
            //        localCheckBox.Checked = false;
            //        return;
            //    }

            //    if (await this.audioApplication.OpenCaptuerDevice(1) is { } res)
            //    {
            //        if (!res.IsOK)
            //        {
            //            MessageBox.Show("远程播放设备打开失败!");
            //            remoteCheckBox.Checked = false;
            //        }
            //    }


            //}
            //else
            //{
            //    await this.audioApplication.CloseDevice(1);
            //}
        }

        private async void checkBox2_CheckedChanged(object sender, EventArgs e)
        {
            if (remoteCheckBox.Checked)
            {
                if (string.IsNullOrEmpty(remoteCaps.Text))
                {
                    MessageBox.Show("请选择远程录音设备!");
                    remoteCheckBox.Checked = false;
                    return;
                }

                if (MessageBox.Show("确认打开远程录音设备吗?", "提示", MessageBoxButtons.OKCancel, MessageBoxIcon.Exclamation) != DialogResult.OK)
                {
                    localCheckBox.Checked = false;
                    return;
                }

                if (await this.audioApplication.OpenCaptuerDevice(remoteCaps.Text, _samplesPerSecond, _bitsPerSample, _channels) is { } res)
                {
                    if (!res.IsOK)
                    {
                        MessageBox.Show("远程设备打开失败!");
                        remoteCheckBox.Checked = false;
                    }
                }
            }
            else
            {
                await this.audioApplication.CloseDevice(0);
            }
        }

        private void UI(Action action)
        {
            try
            {
                if (!isExit)
                    this.Invoke(action);
            }
            catch (Exception)
            {
            }
        }

        private void RemoteAudio_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                isExit = true;
                this.audioApplication?.Close();
                this._recorder?.Stop();
                this._player?.Close();
                localSpectrumAnalyzer?.Clear();
                remoteSpectrumAnalyzer?.Clear();
            }
            catch (Exception)
            {

            }


        }
    }
}
