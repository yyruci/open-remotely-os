using RemotelyOS.Basic.Utils;
using RemotelyOS.Client.Core;
using RemotelyOS.Client.Properties;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace RemotelyOS.Client
{
    public partial class CreateClientWindow : Form
    {
        private readonly SystemSetting systemSetting;

        public CreateClientWindow(SystemSetting systemSetting)
        {
            InitializeComponent();
            this.systemSetting = systemSetting;
            this.installHost.Text = systemSetting.ServerSetting.ServerHost;

            //AOT 才支持压缩
            this.compressCheckBox.Visible = false;
        }

        private void button5_Click(object sender, EventArgs e)
        {
            createlogTextBox.Clear();

            var file = Path.Combine("./data", windows.Checked ? "RemotelyOS.Slave.Launcher.exe" : "RemotelyOS.Slave.Launcher");
            if (File.Exists(file))
            {
                InstallLogText("文件已找到,正在准备配置信息!");
                var host = installHost.Text;
                var port = (int)installPort.Value;
                var des = installDescribe.Text;
                var group = installGroup.Text;
                var hideSelf = installHideSelf.Checked;
                var serviceDisplay = installServiceDisplay.Text;
                var serviceAs = installServiceAs.Text;
                var serviceDesc = installServiceDescribe.Text;
                var mode = installMode.Text;
                var file_root = enable_root.Checked ? fileRoot.Text : string.Empty;
                var isCompress = compressCheckBox.Checked;
                var usr = user.Text;
                var pwd = passwd.Text;
                var offline_record = offlineRecord.Checked;
                var extends = new List<string>();
                if (hideSelf)
                {
                    extends.Add("hide_self");
                }

                extends.Add(mode);
                if (string.IsNullOrEmpty(host))
                {
                    InstallLogText("服务器地址不能为空");
                    return;
                }
                if (port <= 0 && port > short.MaxValue)
                {
                    InstallLogText("服务器端口未正确配置");
                    return;
                }
                if (string.IsNullOrEmpty(des))
                {
                    InstallLogText("备注不能为空");
                    return;
                }
                if (string.IsNullOrEmpty(group))
                {
                    InstallLogText("分组不能为空");
                    return;
                }
                if (string.IsNullOrEmpty(serviceDisplay))
                {
                    InstallLogText("服务显示名称不能为空");
                    return;
                }
                if (string.IsNullOrEmpty(serviceAs))
                {
                    InstallLogText("服务名称不能为空!");
                    return;
                }
                if (string.IsNullOrEmpty(serviceDesc))
                {
                    InstallLogText("服务描述不能为空");
                    return;
                }
                if(ChineseHelper.ContainsChinese(serviceAs))
                {
                    InstallLogText("服务别名不允许汉字!");
                    return;
                }
                //if (string.IsNullOrEmpty(file_root))
                //{
                //    InstallLogText("下载地址不能为空!");
                //    return;
                //}
                InstallLogText("配置信息准备完成,准备序列化信息!");
                var clientConfig = new SlaveConfig
                {
                    Host = host,
                    Port = port,
                    User = usr,
                    Password = pwd,
                    Describe = des,
                    ServiceDisplay = serviceDisplay,
                    ServiceName = serviceAs,
                    ServiceDescribe = serviceDesc,
                    Group = group,
                    FileRoot = file_root,
                    Extends = extends.ToArray(),
                    OfflineRecord = offline_record
                };
                var bin = SerializerUtils.Serialize(clientConfig);//Encoding.UTF8.GetBytes(JsonConvert.SerializeObject(clientConfig));
                InstallLogText("序列化信息完成,正在保存文件!");

                //SaveFileDialog saveFileDialog = new SaveFileDialog();
                var saveFileDialog = new UserSaveDialog();
                saveFileDialog.DefaultFileName = windows.Checked ? "RemotelyOSClient.exe" : "RemotelyOSClient";
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        var target = saveFileDialog.SelectedFilePath;
                        File.Copy(file, target);
                        using var fs = File.Open(target, FileMode.Open, FileAccess.ReadWrite, FileShare.ReadWrite);
                        fs.Seek(0, SeekOrigin.End);
                        fs.Write(bin, 0, bin.Length);
                        fs.Write(BitConverter.GetBytes(bin.Length));
                        fs.Write([0x88, 0x88]);
                        fs.Flush();
                        fs.Close();

                        if (isCompress)
                        {
                            var upxfile = "./upx.exe";
                            if (!File.Exists(upxfile))
                            {
                                InstallLogText("释放压缩组件文件.");
                                File.WriteAllBytes(upxfile, Resources.upx);

                            }
                            InstallLogText("正在压缩文件,请稍等....");
                            var ps = Process.Start(new ProcessStartInfo
                            {
                                FileName = upxfile,
                                Arguments = target,
                                CreateNoWindow = true,
                                WindowStyle = ProcessWindowStyle.Hidden
                            });
                            ps.WaitForExit();
                            InstallLogText("压缩文件完成。");
                        }


                        InstallLogText($"文件已保存到{target}!");
                    }
                    catch (Exception ex)
                    {

                        InstallLogText($"文件保存失败,原因:{ex.Message}!");
                    }

                }
                else
                {
                    InstallLogText("取消任务!");
                }
            }
            else
            {
                InstallLogText("配置文件不存在,请检查!");
            }
        }

        private void InstallLogText(string msg)
        {
            createlogTextBox.AppendText($"{DateTime.Now} {msg} {Environment.NewLine}");
        }

        private void enable_root_CheckedChanged(object sender, EventArgs e)
        {
            fileRoot.Enabled = enable_root.Checked;
        }
    }
}
