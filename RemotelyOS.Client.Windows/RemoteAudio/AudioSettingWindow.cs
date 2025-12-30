using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace RemotelyOS.Audio
{
    public partial class AudioSettingWindow : Form
    {
        public AudioSettingWindow()
        {
            InitializeComponent();
        }

        public short SamplesPerSec { get; set; } = 8000;

        public short BitsPerSample { get; set; } = 16;
        public short Channels { get; set; } = 1;


        private void button1_Click(object sender, EventArgs e)
        {
            SamplesPerSec = short.Parse(nSamplesPerSec.Text);
            BitsPerSample = short.Parse(wBitsPerSample.Text);
            Channels = short.Parse(nChannels.Text);
            MessageBox.Show("设置保存成功.", "提示", 0, MessageBoxIcon.Exclamation);
            this.Close();
        }

        private void AudioConfigurationManager_Load(object sender, EventArgs e)
        {
            nSamplesPerSec.Text = SamplesPerSec.ToString();
            wBitsPerSample.Text = BitsPerSample.ToString();
            nChannels.Text = Channels.ToString();
        }
    }
}
