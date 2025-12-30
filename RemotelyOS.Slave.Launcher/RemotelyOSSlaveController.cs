using NAudio.CoreAudioApi;
using RemotelyOS.Audio.Service;
using RemotelyOS.Bash.Service;
using RemotelyOS.Basic;
using RemotelyOS.Basic.Utils;
using RemotelyOS.Client.Core;
using RemotelyOS.Clipboard;
using RemotelyOS.Desktop.Core;
using RemotelyOS.Desktop.Core.Screen;
using RemotelyOS.Desktop.Core.Services;
using RemotelyOS.Desktop.Service;
using RemotelyOS.Desktop.Service.Block;
using RemotelyOS.Desktop.Service.Captuers;
using RemotelyOS.FileManagement.Service;

using RemotelyOS.Regedit.Service;
using RemotelyOS.ReverseProxy.Service;
using RemotelyOS.Shared;
using RemotelyOS.Shared.Geo;
using RemotelyOS.Slave.Launcher.Helpers;
using RemotelyOS.Slave.Launcher.Logic;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Diagnostics;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.Text;

namespace RemotelyOS.Slave.Launcher
{
    public class RemotelyOSSlaveController : RemotelyOSCommandController
    {
        /// <summary>
        /// 被控版本
        /// </summary>
        public double SLAVE_VERSION = 1.3;

        public override string Name => "被控端指令控";

        public override bool DataHandleAsync => true;

        private SlaveConfig _slaveConfig;
        public RemotelyOSSlaveController(IRemotelyOSBuilder remotelyOSBuilder, CommandLines commandLines, SlaveConfig slaveConfig)
        {
            _remotelyOSBuilder = remotelyOSBuilder;
            _commandLines = commandLines;
            _slaveConfig = slaveConfig;
        }

        private bool IsWindows => RuntimeInformation.IsOSPlatform(OSPlatform.Windows);

        protected override Task OnBegin()
        {
            if (IsWindows)
            {
                InitRDComponent();

                //屏幕墙
                if (ScreenUnitl.GetAllScreenInfo().FirstOrDefault(c => c.IsPrimary) is { } screen)
                {
                    _screenCap = new GDIScreenCapturer((int)(screen.Width * screen.XDpi), (int)(screen.Height * screen.YDpi));
                    _screenCap.CurrentScreen = screen;
                }
            }

            return base.OnBegin();
        }

        protected override async Task<Response> OnDataHandle(byte[] data, int lenght)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<ClientCommand>(data, out var command, out var playload))
            {
                switch (command)
                {
                    case ClientCommand.GetBasicInfo:
                        {
                            try
                            {
                                Logger?.Info($"GetBasicInfo");
                                if (await GetBasicInfo() is { } info)
                                    response = Response.Ok(info);
                                else
                                    response = Response.No();
                            }
                            catch (Exception)
                            {
                                response = Response.No();
                            }
                        }
                        break;
                    case ClientCommand.CreateDesktop:
                        {
                            if (IsWindows)
                            {
                                var type = BitConverter.ToInt32(playload, 0);
                                Logger?.Info($"Create CreateDesktop {type}");
                                var pool = RDComponentPool.Default;
                                IRDVideoServiceController controller = type switch
                                {
                                    2 => new RDRequestServiceController(pool),
                                    _ => throw new NotImplementedException($"不支持的远程桌面服务类型!{type}")
                                };
                                var commandChannel = await CreatePublishAppChannel((RemotelyOSPublishController)controller.RDCommandServiceController);
                                var videoChannel = await CreatePublishAppChannel((RemotelyOSPublishController)controller);

                                response = Response.Ok(new CreateRDChannelCommandData
                                {
                                    CommandChannel = commandChannel.Target,
                                    VideoChannel = videoChannel.Target,
                                    IsOK = commandChannel.IsOK && videoChannel.IsOK
                                });
                            }
                            else
                            {
                                response = Response.No();
                            }
                        }
                        break;
                    case ClientCommand.CreateRemoteFile:
                        {
                            Logger?.Info($"Create CreateRemoteFile");
                            response = Response.Ok(await CreatePublishAppChannel(new RemoteFileServiceController()));
                        }
                        break;
                    case ClientCommand.CreateProxy:
                        {
                            Logger?.Info($"Create CreateProxy");
                            response = Response.Ok(await CreatePublishAppChannel(new RemoteProxyServiceController()));
                        }
                        break;
                    case ClientCommand.CreateProcessManager:
                        {
                            Logger?.Info($"Create CreateProcessManager");
                            response = Response.Ok(await CreatePublishAppChannel(new RemoteProcessServiceController(_slaveConfig)));
                        }
                        break;
                    case ClientCommand.CreateBash:
                        {
                            var type = BitConverter.ToInt32(playload, 0);
                            Logger?.Info($"Create CreateBash t:{type}");
                            RemotelyOSPublishController controller = type switch
                            {
                                0 => new RemoteBashServiceController(),
                                _ => throw new NotImplementedException($"不支持的终端服务类型!{type}")
                            };
                            response = Response.Ok(await CreatePublishAppChannel(controller));
                        }
                        break;
                    case ClientCommand.CreateAudio:
                        {
                            if (IsWindows)
                            {
                                Logger?.Info($"Create CreateAudio");
                                response = Response.Ok(await CreatePublishAppChannel(new RemoteAudioServiceController()));
                            }
                            else
                            {
                                response = Response.No();
                            }

                        }
                        break;
                    case ClientCommand.CreateRegedit:
                        {
                            if (IsWindows)
                            {
                                Logger?.Info($"Create CreateRegedit");
                                response = Response.Ok(await CreatePublishAppChannel(new RegeditServiceController()));
                            }
                            else
                            {
                                response = Response.No();
                            }

                        }
                        break;
                    case ClientCommand.GetScreen:
                        {
                            if (IsWindows)
                            {
                                var input = SerializerUtils.Deserialize<GetScreenCommandData>(playload);
                                response = OnHandleGetScreen(input);
                            }
                            else
                            {
                                response = Response.No();
                            }

                        }
                        break;
                    case ClientCommand.SystemCommand:
                        {
                            var input = SerializerUtils.Deserialize<SessionCommandData>(playload);
                            Logger?.Info($"SystemCommand {input.Command}");
                            OnHandleSystemCommand(input);
                        }
                        break;
                    case ClientCommand.MessageBox:
                        {
                            if (IsWindows)
                            {
                                var input = SerializerUtils.Deserialize<MessageBoxCommandData>(playload);
                                Logger?.Info($"MessageBox {input.Title} {input.Body}");
                                OnHandleMessageBox(input);
                            }
                            else
                            {
                                response = Response.No();
                            }

                        }
                        break;
                    case ClientCommand.SetDescribe:
                        {
                            var input = SerializerUtils.Deserialize<DescribeCommandData>(playload);
                            Logger?.Info($"SetDescribe {input.Description}");
                            var success = ConfigStorageHelper.SetValue("Desc", input.Description);
                            Logger?.Info($"SetDescribe result: {success}");
                        }
                        break;
                    case ClientCommand.SetGroup:
                        {
                            var input = SerializerUtils.Deserialize<GroupCommandData>(playload);
                            Logger?.Info($"SetGroup {input.Group}");
                            var success = ConfigStorageHelper.SetValue("Group", input.Group);
                            Logger?.Info($"SetGroup result: {success}");
                        }
                        break;
                    case ClientCommand.SystemUpdate:
                        {
                            var input = SerializerUtils.Deserialize<SystemUpdateCommandData>(playload);
                            Logger?.Info($"SystemUpdate");
                            OnHandleSystemUpdate(input);
                        }
                        break;
                    default:
                        break;
                }
                if (command != ClientCommand.GetScreen)
                {
                    var desc = command.GetDescription();
                    TrayIcon.ShowTip($"RemotelyOS远程被控程序 正在执行 {desc}");
                }
            }
            return response;
        }

        #region 桌面服务初始化

        private WinAudioCapturer _audio;
        private CursorIconWatcher _curorIconWacther;
        private ClipboardService _clipboard;

        private bool apart = false;//a组件初始化
        private bool bpart = false;
        private async void InitRDComponent()
        {
            Logger?.Info($"Application_Ready");
            if (!apart)
            {
                _audio = new WinAudioCapturer();
                _audio.ToggleAudio(true);

                _curorIconWacther = new CursorIconWatcher();
                _curorIconWacther.Start();

                _clipboard = new ClipboardService()
                {
                    Clear = () =>
                    {
                        WindowsClipboard.SetText(string.Empty);
                    },
                    SetText = WindowsClipboard.SetText,
                    ContainsText = () =>
                    {
                        var text = WindowsClipboard.GetText() ?? String.Empty;

                        var b = !string.IsNullOrEmpty(text);

                        //Console.WriteLine($"ContainsText: {text}");

                        return b;
                    },
                    GetText = () =>
                    {
                        var text = WindowsClipboard.GetText() ?? String.Empty;

                        //Console.WriteLine($"GetText: {text}");

                        return text;
                    }
                };
                _clipboard.BeginWatching();

                var pool = RDComponentPool.Default;
                _audio.AudioSampleReady += (sender, data) => pool.AudioSample(data);
                _curorIconWacther.OnChange += (sender, cursor) => pool.CursorChange(cursor);
                _clipboard.ClipboardTextChanged += (e, text) => pool.ClipboardTextChanged(text);
                pool.OnSetClipboard += (s, text) => _clipboard.ClipboardSetText(text);

                apart = true;

            }
            if (!bpart)
                bpart = await LoadDll();
        }

        private async Task<bool> LoadDll()
        {
            Logger?.Info($"LoadDll");

            string[] files = ["avcodec-58.dll", "avdevice-58.dll", "avfilter-7.dll", "avformat-58.dll", "avutil-56.dll", "postproc-55.dll", "swresample-3.dll", "swscale-5.dll"];

            var currentDirectory = Path.GetDirectoryName(ProcessHelper.GetExecutablePath());
            var dir = Path.Combine(currentDirectory, "ffmpeg");
            Console.WriteLine(dir);
            if (!Directory.Exists(dir))
                Directory.CreateDirectory(dir);

            var result = true;

            try
            {
                foreach (var file in files)
                {
                    var path = Path.Combine(dir, file);
                    var relatePath = $"ffmpeg\\{file}";
                    if (await this.ReadFileInfoAsync(relatePath) is { } information && !string.IsNullOrEmpty(information.As))
                    {
                        using var fs = File.Open(Path.Combine(dir, file), FileMode.OpenOrCreate);

                        if (fs.Length != information.Size)
                        {
                            fs.Seek(0, SeekOrigin.Begin);
                            long offset = 0;
                            while (offset < information.Size)
                            {
                                if (await this.ReadFileAsync(relatePath, offset, 1024 * 200) is { } res && res.IsOK)
                                {
                                    fs.Write(res.Data);
                                    fs.Flush();
                                    offset += res.Data.Length;
                                }
                                else
                                {
                                    result = false;
                                    break;
                                }
                            }
                        }
                    }

                    Logger?.Info($"LoadDll {file} finished!");
                }
            }
            catch (Exception ex)
            {
                Logger?.Error($"LoadDll ERROR {ex.Message}");
            }


            return result;
        }

        #endregion

        #region 创建应用

        private async Task<CreateChannelCommandData> CreatePublishAppChannel<T>(T app, PacketCreator? creator = null, Action<Header>? headerHandle = null) where T : RemotelyOSPublishController
        {
            try
            {
                Logger?.Info($"{nameof(CreatePublishAppChannel)} {app.Name}");
                var channel = await _remotelyOSBuilder.CreatePublishbeChannel(app);
                Logger?.Info($"{nameof(CreatePublishAppChannel)} {app.Name} OK {channel.ConnectionId}");
                return new CreateChannelCommandData
                {
                    IsOK = true,
                    Target = channel.ConnectionId
                };
            }
            catch (Exception ex)
            {
                Logger?.Error($"{nameof(CreatePublishAppChannel)} err:{ex.Message + ex.StackTrace}");
                return new CreateChannelCommandData
                {
                    IsOK = false,
                    Message = ex.Message
                };
            }

        }

        #endregion

        #region 屏幕墙

        private Response OnHandleGetScreen(GetScreenCommandData input)
        {
            if (input.Width > 0 && input.Height > 0)
            {
                using (var ms = new MemoryStream())
                {
                    Logger?.Debug($"GetScreen {input.Width} {input.Height}");
                    if (GetScreen(input.Width, input.Height) is { } img)
                        img.Save(ms, ImageFormat.Jpeg);
                    return Response.Ok(ms.ToArray());
                }
            }

            return Response.No();
        }

        GDIScreenCapturer _screenCap;
        public Bitmap? GetScreen(int width, int height)
        {
            var bitmap = _screenCap?.GetBitmap();
            if (bitmap == null)
                return null;
            return ResizeImage(bitmap, width, height);
        }
        public Bitmap ResizeImage(Bitmap originalImage, int newWidth, int newHeight)
        {
            Bitmap resizedImage = new Bitmap(newWidth, newHeight);
            using (Graphics g = Graphics.FromImage(resizedImage))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(originalImage, 0, 0, newWidth, newHeight);
            }
            return resizedImage;
        }

        #endregion

        #region 处理系统会话命令

        /// <summary>
        /// 处理系统会话命令（跨平台）
        /// </summary>
        /// <param name="input">会话命令数据</param>
        /// <returns>执行结果</returns>
        /// <remarks>
        /// 支持的命令：
        /// - Shutdown: 关机
        /// - Reboot: 重启
        /// - LogOut: 注销
        /// - Unstall: 卸载
        /// - Restart: 重启程序
        /// 
        /// 跨平台实现：
        /// Windows: shutdown, logoff 命令
        /// Linux: shutdown, systemctl, pkill 命令
        /// macOS: shutdown, osascript 命令
        /// </remarks>
        private bool OnHandleSystemCommand(SessionCommandData input)
        {
            var command = input.Command;
            try
            {
                switch (command)
                {
                    case SessionCommand.Shutdown:
                        ExecuteShutdown();
                        break;
                    case SessionCommand.Reboot:
                        ExecuteReboot();
                        break;
                    case SessionCommand.LogOut:
                        ExecuteLogOut();
                        break;
                    case SessionCommand.Unstall:
                        Installer.Uninstall(_slaveConfig);
                        break;
                    case SessionCommand.Restart:
                        Restart();
                        break;
                }
                return true;
            }
            catch (Exception ex)
            {
                Logger?.Error($"OnHandleSystemCommand ERROR: {command} - {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 执行关机命令（跨平台）
        /// </summary>
        private void ExecuteShutdown()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    // Windows: shutdown -s -t 0
                    Process.Start("shutdown", "-s -t 0");
                    Logger?.Info("ExecuteShutdown: Windows shutdown command executed");
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    // Linux: shutdown -h now 或 systemctl poweroff
                    try
                    {
                        Process.Start("shutdown", "-h now");
                        Logger?.Info("ExecuteShutdown: Linux shutdown command executed");
                    }
                    catch
                    {
                        // 备用方案
                        Process.Start("systemctl", "poweroff");
                        Logger?.Info("ExecuteShutdown: Linux systemctl poweroff executed");
                    }
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    // macOS: shutdown -h now
                    Process.Start("shutdown", "-h now");
                    Logger?.Info("ExecuteShutdown: macOS shutdown command executed");
                }
            }
            catch (Exception ex)
            {
                Logger?.Error($"ExecuteShutdown ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// 执行重启命令（跨平台）
        /// </summary>
        private void ExecuteReboot()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    // Windows: shutdown -r -t 0
                    Process.Start("shutdown", "-r -t 0");
                    Logger?.Info("ExecuteReboot: Windows reboot command executed");
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    // Linux: shutdown -r now 或 systemctl reboot
                    try
                    {
                        Process.Start("shutdown", "-r now");
                        Logger?.Info("ExecuteReboot: Linux shutdown -r command executed");
                    }
                    catch
                    {
                        // 备用方案
                        Process.Start("systemctl", "reboot");
                        Logger?.Info("ExecuteReboot: Linux systemctl reboot executed");
                    }
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    // macOS: shutdown -r now
                    Process.Start("shutdown", "-r now");
                    Logger?.Info("ExecuteReboot: macOS reboot command executed");
                }
            }
            catch (Exception ex)
            {
                Logger?.Error($"ExecuteReboot ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// 执行注销命令（跨平台）
        /// </summary>
        private void ExecuteLogOut()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    // Windows: logoff
                    Process.Start("logoff");
                    Logger?.Info("ExecuteLogOut: Windows logoff command executed");
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    // Linux: 根据桌面环境使用不同命令
                    try
                    {
                        // GNOME/KDE/XFCE 通用方法：结束当前会话
                        var displayEnv = Environment.GetEnvironmentVariable("DISPLAY");
                        if (!string.IsNullOrEmpty(displayEnv))
                        {
                            // 尝试使用 loginctl
                            var sessionId = Environment.GetEnvironmentVariable("XDG_SESSION_ID");
                            if (!string.IsNullOrEmpty(sessionId))
                            {
                                Process.Start("loginctl", $"terminate-session {sessionId}");
                                Logger?.Info($"ExecuteLogOut: Linux loginctl terminate-session {sessionId}");
                            }
                            else
                            {
                                // 备用方案：杀死当前用户的所有进程
                                Process.Start("pkill", "-KILL -u $USER");
                                Logger?.Info("ExecuteLogOut: Linux pkill executed");
                            }
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger?.Error($"ExecuteLogOut Linux ERROR: {ex.Message}");
                    }
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    // macOS: 使用 osascript 注销
                    var startInfo = new ProcessStartInfo
                    {
                        FileName = "osascript",
                        Arguments = "-e 'tell application \"System Events\" to log out'",
                        UseShellExecute = false,
                        CreateNoWindow = true
                    };
                    Process.Start(startInfo);
                    Logger?.Info("ExecuteLogOut: macOS logout command executed");
                }
            }
            catch (Exception ex)
            {
                Logger?.Error($"ExecuteLogOut ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// 重启程序（跨平台优化版本）
        /// </summary>
        /// <remarks>
        /// 启动一个新进程来执行重启操作
        /// 
        /// Linux/macOS 优化：
        /// - 使用 setsid 创建新会话，使重启进程完全独立
        /// - 即使当前进程被杀掉，重启进程也能继续执行
        /// - 重启进程会负责终止当前进程并启动新实例
        /// 
        /// Windows：
        /// - 正常启动重启进程
        /// - 子进程默认就是独立的
        /// </remarks>
        private void Restart()
        {
            try
            {
                var execute = ProcessHelper.GetExecutablePath();
                var currentPid = Process.GetCurrentProcess().Id;

                Logger?.Info($"Restart: Current executable: {execute}");
                Logger?.Info($"Restart: Current PID: {currentPid}");

                // 启动新进程执行重启，传递当前进程PID
                var arguments = $"-restart -pid {currentPid}";
                ProcessStartInfo startInfo;

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ||
                    RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    // Unix 系统：使用 setsid 创建新会话，使重启进程完全独立
                    // 这样即使当前进程被异常终止，重启进程也能继续执行
                    startInfo = new ProcessStartInfo
                    {
                        FileName = "/bin/sh",
                        Arguments = $"-c \"setsid {execute} {arguments} </dev/null >/dev/null 2>&1 &\"",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };

                    Logger?.Info($"Restart: Using setsid to start restart process (detached from parent)");
                }
                else
                {
                    // Windows: 正常启动
                    startInfo = new ProcessStartInfo
                    {
                        FileName = execute,
                        Arguments = arguments,
                        UseShellExecute = false,
                        CreateNoWindow = false
                    };

                    Logger?.Info($"Restart: Windows mode - starting restart process");
                }

                var process = Process.Start(startInfo);

                if (process != null)
                {
                    Logger?.Info("Restart: Restart process started, waiting for it to terminate this process");

                    // Unix 系统：立即释放进程句柄
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ||
                        RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    {
                        process.Dispose();
                        Logger?.Info("Restart: Process handle released");
                    }
                }
                else
                {
                    Logger?.Error("Restart: Failed to start restart process - Process.Start returned null");
                }

                // 不主动退出，等待新进程来终止当前进程
            }
            catch (Exception ex)
            {
                Logger?.Error($"Restart ERROR: {ex.Message}\n{ex.StackTrace}");
            }
        }
        #endregion

        #region 消息框
        private void OnHandleMessageBox(MessageBoxCommandData input)
        {
            _ = Task.Run(() =>
            {
                string title = input.Title;
                string content = input.Body;
                Logger?.Info($"SendMessageBox {input.Title} {input.Body}");
                switch (input.MessageIcon)
                {
                    case MessageIcon.Error:
                        MessageBox(content, title, MB_ICONSTOP);
                        //MessageBox.Show(content, title, 0, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        break;

                    case MessageIcon.Question:
                        MessageBox(content, title, MB_ICONQUESTION);
                        //MessageBox.Show(content, title, 0, MessageBoxIcon.Question, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        break;

                    case MessageIcon.InforMation:
                        MessageBox(content, title, MB_ICONINFORMATION);
                        //MessageBox.Show(content, title, 0, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        break;

                    case MessageIcon.Exclaim:
                        MessageBox(content, title, MB_ICONEXCLAMATION);
                        //MessageBox.Show(content, title, 0, MessageBoxIcon.Exclamation, MessageBoxDefaultButton.Button1, MessageBoxOptions.DefaultDesktopOnly);
                        break;
                }
            });
        }
        public static void MessageBox(string msg, string title, uint type)
        {
            int result = MessageBoxEx(IntPtr.Zero, msg, title, 0, LANG_USER_DEFAULT);
            Console.WriteLine($"Result: {result}");
        }

        public const uint MB_ICONEXCLAMATION = 0x00000030;
        public const uint MB_ICONINFORMATION = 0x00000040;
        public const uint MB_ICONQUESTION = 0x00000020;
        public const uint MB_ICONSTOP = 0x00000010;

        public const ushort LANG_USER_DEFAULT = 0x0409; // English
        private readonly IRemotelyOSBuilder _remotelyOSBuilder;
        private readonly CommandLines _commandLines;

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        public static extern int MessageBoxEx(IntPtr hWnd, string text, string caption, uint type, ushort languageId);

        #endregion

        #region 获取设备基础信息
        private Task<ResourceBasicInfoCommandData> GetBasicInfo()
        {
            return Task.Run(() =>
            {
                var obj = new ResourceBasicInfoCommandData();
                try
                {
                    obj.CPUInfo = DeviceInfo.CpuName;
                    obj.MemorySize = 1024 * 1024 * 1024; //GetSystemInforHelper.GetMyMemorySize;
                    obj.DiskInfo = DeviceInfo.GetMyDriveInfo;
                    obj.NetworkInfo = DeviceInfo.GetMacAddress;
                    obj.OSName = DeviceInfo.OSName;
                    obj.Machine = Environment.MachineName;
                    obj.Antivirus = DeviceInfo.GetAntivirus();
                    obj.OS = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) ? OS.Windows : OS.Linux;
                    obj.Version = SLAVE_VERSION;
                    var softwares = new List<Software>();
                    //foreach (var appInfo in SoftwareInformationHelper.GetInstalledAppInfos())
                    //{
                    //    softwares.Add(new Software()
                    //    {
                    //        Display = appInfo.DisplayName,
                    //        InstallLocation = appInfo.InstallLocation,
                    //        ProductCode = appInfo.ProductCode,
                    //        UninstallString = appInfo.UninstallString
                    //    });
                    //}
                    obj.IsAdministrator = CheckIsAdministrator();
                    obj.Softwares = softwares.ToArray();
                    obj.MachineCode = DeviceInfo.GetMachineCode();
                    obj.TaskProcess = getWindowsInfo();
                    obj.UserName = Environment.UserName;
                    obj.Group = ConfigStorageHelper.GetValue("Group") ?? string.Empty;
                    obj.Describe = ConfigStorageHelper.GetValue("Desc") ?? string.Empty;
                    obj.IPAddress = GeoLocationHelper.GeoInfo.Ip;
                    obj.Country = GeoLocationHelper.GeoInfo.Country;
                    obj.City = GeoLocationHelper.GeoInfo.City;
                    obj.Time = DateTime.Now;
                    obj.IsOK = true;
                }
                catch (Exception ex)
                {
                    obj.ErrorMessage = ex.Message;
                    Logger?.Error($"GetBasicInfo ERROR {ex.Message}");
                }


                return Task.FromResult(obj);
            });
        }

        private bool CheckIsAdministrator()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                // Linux/macOS: 检查是否为 root 用户
                try
                {
                    using var process = Process.Start(new ProcessStartInfo
                    {
                        FileName = "id",
                        Arguments = "-u",
                        RedirectStandardOutput = true,
                        UseShellExecute = false,
                        CreateNoWindow = true
                    });

                    if (process != null)
                    {
                        process.WaitForExit();
                        var output = process.StandardOutput.ReadToEnd().Trim();
                        return output == "0"; // root 用户的 UID 是 0
                    }
                }
                catch
                {
                    return false;
                }
            }
            return false;
        }

        private string getWindowsInfo()
        {
            try
            {
                Process[] MyProcesses = Process.GetProcesses();
                var sb = new List<string>();
                foreach (Process MyProcess in MyProcesses)
                {
                    if (MyProcess.MainWindowTitle.Length > 0)
                    {
                        sb.Add(MyProcess.MainWindowTitle);
                    }
                }
                return string.Join("、", sb);
            }
            catch
            {
                return string.Empty;

            }
        }
        #endregion

        #region 获取活动窗口标题

        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        [DllImport("user32.dll")]
        private static extern IntPtr GetForegroundWindow();

        private string GetCurrentActiveWindowTitle()
        {
            IntPtr hWnd = GetForegroundWindow();

            StringBuilder sb = new StringBuilder(256);
            GetWindowText(hWnd, sb, sb.Capacity);
            string title = sb.ToString();
            return title;
        }

        #endregion

        #region 系统更新
        private bool OnHandleSystemUpdate(SystemUpdateCommandData input)
        {
            try
            {
                Task.Run(async () =>
                {
                    try
                    {
                        var path = input.FileName;
                        var reset = input.Reset;
                        if (await this.ReadFileInfoAsync(path) is { } file && !string.IsNullOrEmpty(file.As))
                        {
                            var execute = ProcessHelper.GetExecutablePath();
                            var currentDir = Path.GetDirectoryName(execute);

                            // 下载新程序到固定文件名
                            var updateFileName = "update_bin";
                            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                                updateFileName += ".exe";

                            var updateFile = Path.Combine(currentDir, updateFileName);

                            Logger?.Info($"Application_Update downloading to: {updateFile}");

                            using (var fs = File.Open(updateFile, FileMode.Create, FileAccess.Write, FileShare.None))
                            {
                                fs.SetLength(0);

                                long offset = 0;
                                while (offset < file.Size)
                                {
                                    if (await this.ReadFileAsync(path, offset, 1024 * 512) is { } res && res.IsOK)
                                    {
                                        fs.Write(res.Data);
                                        offset += res.Data.Length;
                                    }
                                    else
                                        break;
                                }

                                if (file.Size != offset)
                                {
                                    Logger?.Error($"Application_Update download incomplete: {offset}/{file.Size}");
                                    return;
                                }

                                Logger?.Info($"Application_Update download finished {file.Size}");
                            }

                            // 删除配置文件（如果需要重置）
                            if (reset)
                            {
                                try
                                {
                                    var runJsonPath = Path.Combine(currentDir, "run.json");
                                    if (File.Exists(runJsonPath))
                                    {
                                        File.Delete(runJsonPath);
                                        Logger?.Info("Application_Update deleted run.json");
                                    }
                                }
                                catch (Exception ex)
                                {
                                    Logger?.Error($"Application_Update delete run.json failed: {ex.Message}");
                                }
                            }

                            // 设置 Linux/macOS 可执行权限
                            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                            {
                                try
                                {
                                    var chmodProcess = Process.Start(new ProcessStartInfo
                                    {
                                        FileName = "chmod",
                                        Arguments = $"+x \"{updateFile}\"",
                                        UseShellExecute = false,
                                        CreateNoWindow = true
                                    });
                                    chmodProcess?.WaitForExit();
                                    Logger?.Info($"Application_Update set executable permission");
                                }
                                catch (Exception ex)
                                {
                                    Logger?.Error($"Application_Update chmod failed: {ex.Message}");
                                }
                            }

                            // 启动新程序执行更新（跨平台优化版本）
                            Logger?.Info($"Application_Update starting update process");

                            var currentPid = Process.GetCurrentProcess().Id;
                            var updateArgs = $"-update -source \"{updateFile}\" -target \"{execute}\" -pid {currentPid}";

                            Logger?.Info($"Application_Update arguments: {updateArgs}");

                            ProcessStartInfo startInfo;

                            if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ||
                                RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                            {
                                // Unix 系统：使用 setsid 创建新会话，使更新进程完全独立
                                // 这样即使当前进程被异常终止，更新进程也能继续执行
                                startInfo = new ProcessStartInfo
                                {
                                    FileName = "/bin/sh",
                                    Arguments = $"-c \"setsid {updateFile} {updateArgs} </dev/null >/dev/null 2>&1 &\"",
                                    UseShellExecute = false,
                                    CreateNoWindow = true,
                                    RedirectStandardInput = true,
                                    RedirectStandardOutput = true,
                                    RedirectStandardError = true
                                };

                                Logger?.Info($"Application_Update using setsid to start update process (detached from parent)");
                            }
                            else
                            {
                                // Windows: 正常启动
                                startInfo = new ProcessStartInfo
                                {
                                    FileName = updateFile,
                                    Arguments = updateArgs,
                                    UseShellExecute = false,
                                    CreateNoWindow = false
                                };

                                Logger?.Info($"Application_Update Windows mode - starting update process");
                            }

                            try
                            {
                                var ps = Process.Start(startInfo);
                                if (ps is { })
                                {
                                    Logger?.Info($"Application_Update process started");
                                    Logger?.Info($"Application_Update waiting for update process to terminate this process");

                                    // Unix 系统：立即释放进程句柄
                                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ||
                                        RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                                    {
                                        ps.Dispose();
                                        Logger?.Info($"Application_Update process handle released");
                                    }

                                    // 等待一下让日志输出
                                    await Task.Delay(500);

                                    // 不主动退出，等待更新程序来终止当前进程
                                }
                                else
                                {
                                    Logger?.Error($"Application_Update failed to start - Process.Start returned null");
                                }
                            }
                            catch (Exception ex)
                            {
                                Logger?.Error($"Application_Update ProcessStart ERROR {ex.Message}\n{ex.StackTrace}");
                            }

                        }
                    }
                    catch (Exception ex)
                    {
                        Logger?.Error($"Application_Update ERROR {ex.Message}\n{ex.StackTrace}");
                    }
                });
                return true;
            }
            catch (Exception ex)
            {
                Logger?.Error($"Application_Update outer ERROR {ex.Message}");
                return false;
            }
        }

        #endregion
    }
}
