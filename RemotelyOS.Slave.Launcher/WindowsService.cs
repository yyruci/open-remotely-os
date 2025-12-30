using RemotelyOS.Shared;
using RemotelyOS.Shared.Win32;
using RemotelyOS7.Core;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Linq;
using System.ServiceProcess;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Slave.Launcher
{
    partial class WindowsService : ServiceBase
    {

        public WindowsService()
        {
            InitializeComponent();
            CanHandleSessionChangeEvent = true;
            CanStop = true;
        }

        private static string DesktopConnectionId = "";

        protected override void OnStart(string[] args)
        {
            DesktopConnectionId = CommonUtils.GenerateGuidId();

            LuancherService();

            //ConnectServer(new ServerDescribe
            //{
            //    IP = Program.ClientInitSetting.Host,
            //    //Host = "210.22.92.198",
            //    Port = Program.ClientInitSetting.Port,
            //    Token = "AAAAAAAAAAAAAAAAAAA"
            //});
            try
            {
                // Set Secure Attention Sequence policy to allow app to simulate Ctrl + Alt + Del.
                var subkey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", true);
                subkey.SetValue("SoftwareSASGeneration", "3", Microsoft.Win32.RegistryValueKind.DWord);
            }
            catch (Exception ex)
            {

            }
            Task.Run(async () =>
            {
                //守护线程
                while (true)
                {
                    bool active = false;
                    var p = Process.GetCurrentProcess();
                    foreach (var screenCaster in Process.GetProcessesByName(p.ProcessName))
                    {
                        if (screenCaster.Id != p.Id)
                        {
                            active = true;
                            break;
                        }
                    }


                    if (!active)
                        LuancherService();

                    await Task.Delay(5000);
                }
            });
            Task.Run(async () =>
            {
                while (true)
                {
                    var f = "C:\\sas";
                    if (File.Exists(f))
                    {
                        var content = File.ReadAllText(f);
                        File.Delete(f);

                        //if (bool.TryParse(content, out var b))
                        //{
                        //    File.WriteAllText("C:\\s.sas", b.ToString());
                        User32.SendSAS(false);
                        //File.WriteAllText("C:\\s.sas", "");
                        //}
                    }
                    //User32.SendSAS(false);
                    await Task.Delay(1000);
                }
            });
        }

        private void LuancherService()
        {
            var openProcessString = ProcessHelper.GetExecutablePath();
            var result = Win32Interop.OpenInteractiveProcess(
                openProcessString + $"  -user -desktopId:{DesktopConnectionId}", "default", false,
                out _);
        }

        protected override void OnStop()
        {
            try
            {

                var p = Process.GetCurrentProcess();
                foreach (var screenCaster in Process.GetProcessesByName(p.ProcessName))
                {
                    if (screenCaster.Id != p.Id)
                        screenCaster.Kill();
                }

                // Remove Secure Attention Sequence policy to allow app to simulate Ctrl + Alt + Del.
                var subkey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Policies\System", true);
                if (subkey.GetValue("SoftwareSASGeneration") != null)
                {
                    subkey.DeleteValue("SoftwareSASGeneration");
                }
            }
            catch (Exception ex)
            {
            }

            Environment.Exit(0);
        }
    }
}
