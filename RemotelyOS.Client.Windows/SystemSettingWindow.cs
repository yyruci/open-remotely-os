using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client
{
    public partial class SystemSettingWindow : Form
    {
        private readonly SystemSetting systemSetting;

        public SystemSettingWindow(SystemSetting systemSetting)
        {
            InitializeComponent();
            this.systemSetting = systemSetting;
            screenInterval.Value = systemSetting.ScreenInterval;
            screenHeight.Value = systemSetting.ScreenHeight;
            screenWidth.Value = systemSetting.ScreenWidth;
            unActiveTime.Value = systemSetting.UnActiveTime;
            serverHost.Text = systemSetting.ServerSetting.ServerHost;
            serverPort.Value = systemSetting.ServerSetting.ServerPort;
            account.Text = systemSetting.ServerSetting.Account;
            password.Text = systemSetting.ServerSetting.Password;
            carouselChk.Checked = systemSetting.ScreenCarousel;
            carouselInterval.Value = systemSetting.ScreenCarouselInterval;
        }

        private void button2_Click(object sender, EventArgs e)
        {
            systemSetting.ScreenWidth = (int)screenWidth.Value;
            systemSetting.ScreenHeight = (int)screenHeight.Value;
            systemSetting.ScreenInterval = (int)screenInterval.Value;
            systemSetting.UnActiveTime = (int)unActiveTime.Value;
            systemSetting.ServerSetting.ServerHost = serverHost.Text;
            systemSetting.ServerSetting.ServerPort = (int)serverPort.Value;
            systemSetting.ServerSetting.Account = account.Text;
            systemSetting.ServerSetting.Password = password.Text;
            systemSetting.ScreenCarousel = carouselChk.Checked;
            systemSetting.ScreenCarouselInterval = (int)carouselInterval.Value;
            systemSetting.Save();
            MessageBox.Show("设置已保存!");
        }
    }
}
