using Newtonsoft.Json;
using RemotelyOS.Basic;
using RemotelyOS.Basic.Enums;
using RemotelyOS.Client.Core;
using RemotelyOS.Shared;
using RemotelyOS.Slave.Launcher.Helpers;
using RemotelyOS.Slave.Launcher.Logic;
using RemotelyOS7.Core.Utils;
using System;
using System.Configuration.Install;
using System.Diagnostics;
using System.Drawing;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Security.Principal;
using System.ServiceProcess;
using System.Threading.Tasks;

namespace RemotelyOS.Slave.Launcher
{
    /// <summary>
    /// RemotelyOS 客户端主程序类
    /// 负责程序启动、配置管理、服务安装、自更新等核心功能
    /// </summary>
    public static class Program
    {
        #region 常量定义

        /// <summary>用户模式启动参数</summary>
        private const string SERVICE_USER_START = "-user";

        /// <summary>配置扩展：隐藏自身文件</summary>
        private const string EXTEND_HIDE_SELF = "hide_self";

        /// <summary>配置扩展：以服务方式安装</summary>
        private const string EXTEND_SERVICE_INSTALL = "服务安装";

        /// <summary>配置扩展：以注册表方式安装（自启动）</summary>
        private const string EXTEND_REGISTRY_INSTALL = "注册安装";

        /// <summary>更新命令参数</summary>
        private const string ARG_UPDATE = "-update";

        /// <summary>重启命令参数</summary>
        private const string ARG_RESTART = "-restart";

        /// <summary>更新源文件路径参数</summary>
        private const string ARG_SOURCE_PATH = "-source";

        /// <summary>更新目标文件路径参数</summary>
        private const string ARG_TARGET_PATH = "-target";

        /// <summary>旧进程PID参数</summary>
        private const string ARG_PID = "-pid";

        /// <summary>最小工作线程数</summary>
        private const int MIN_WORKER_THREADS = 50;

        /// <summary>重连延迟时间（毫秒）</summary>
        private const int RECONNECT_DELAY_MS = 5000;

        #endregion

        #region 程序入口

        /// <summary>
        /// 程序主入口点
        /// </summary>
        /// <param name="args">命令行参数</param>
        /// <remarks>
        /// 执行流程：
        /// 1. 解析命令行参数
        /// 2. 检查是否为更新命令（-update）-> 执行文件替换和重启
        /// 3. 检查是否为重启命令（-restart）-> 执行程序重启
        /// 4. 正常启动 -> 读取配置并运行主程序
        /// </remarks>
        [STAThread]
        static void Main(string[] args)
        {
            // 解析命令行参数
            var commandLine = new CommandLines(args);


            var updateFileName = "update_bin";
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                updateFileName += ".exe";

            if (File.Exists($"./{updateFileName}"))
            {
                Thread.Sleep(2000);
                File.Delete($"./{updateFileName}");//删除临时文件
            }

            // 处理更新命令：由 update_bin 程序调用，用于替换主程序文件
            if (commandLine.GetArgument(ARG_UPDATE) is { })
            {
                HandleUpdateCommand(commandLine);
                return;
            }

            // 处理重启命令：由主程序调用，用于重启自身
            if (commandLine.GetArgument(ARG_RESTART) is { })
            {
                HandleRestartCommand(commandLine);
                return;
            }

            // 正常启动流程：读取配置并运行主程序
            var slaveConfig = ReadConfig() ?? CreateDefaultConfig();
            Task.WaitAll(Run(commandLine, slaveConfig));
        }

        #endregion

        #region 配置管理

        /// <summary>
        /// 创建默认配置
        /// </summary>
        /// <returns>默认的 SlaveConfig 配置对象</returns>
        /// <remarks>
        /// 当配置文件不存在或读取失败时使用
        /// 包含默认的服务器地址、端口、用户名、密码等信息
        /// </remarks>
        private static SlaveConfig CreateDefaultConfig()
        {
            return new SlaveConfig
            {
                Host = "1.15.53.71",
                //Host = "127.0.0.1",
                Port = 1523,
                User = "client",
                Password = "123456",
                ServiceDescribe = "RemotelyOS被控端",
                ServiceDisplay = "RemotelyOSClient",
                ServiceName = "RemotelyOSClient",
                Describe = "RemotelyOS远程被控端",
                Group = "默认分组",
                Extends = [""],
                FileRoot = ""
            };
        }

        /// <summary>
        /// 读取配置信息
        /// </summary>
        /// <returns>SlaveConfig 配置对象，读取失败返回 null</returns>
        /// <remarks>
        /// 配置读取优先级：
        /// 1. Debug 模式：尝试读取 run.json 文件
        /// 2. Release 模式：从可执行文件末尾读取嵌入的配置数据
        /// 
        /// 配置数据格式（嵌入在 exe 文件末尾）：
        /// [配置数据] + [4字节大小] + [2字节标志 0x88 0x88]
        /// </remarks>
        private static SlaveConfig? ReadConfig()
        {
            try
            {
                var executablePath = ProcessHelper.GetExecutablePath();
#if !DEBUG
                // Debug 模式：尝试读取 run.json 文件
                var f = Path.Combine(Path.GetDirectoryName(executablePath), "run.json");
                if (File.Exists(f))
                    return JsonConvert.DeserializeObject<SlaveConfig>(File.ReadAllText(f));
                //else
                //    File.WriteAllText(f, JsonConvert.SerializeObject(new SlaveConfig()));
#endif

                // Release 模式：从可执行文件末尾读取嵌入的配置
                using (var fs = File.Open(executablePath, FileMode.Open, FileAccess.Read, FileShare.Read))
                {
                    // 读取文件末尾的头部信息（4字节大小 + 2字节标志）
                    var headSize = 4 + 2;
                    fs.Seek(fs.Length - headSize, SeekOrigin.Begin);

                    // 读取配置数据大小（4字节）
                    var size = new byte[4];
                    fs.Read(size);

                    // 读取标志位（2字节，应为 0x88 0x88）
                    var flag = new byte[2];
                    fs.Read(flag);

                    Console.WriteLine($"{BitConverter.ToInt32(size)}  - {flag[0].ToString()} - {flag[1].ToString()}");

                    // 验证标志位是否正确
                    if (flag[0] == 0x88 && flag[1] == 0x88)
                    {
                        // 定位到配置数据起始位置
                        fs.Seek(fs.Length - (BitConverter.ToInt32(size) + headSize), SeekOrigin.Begin);

                        // 读取配置数据
                        var body = new byte[BitConverter.ToInt32(size)];
                        fs.Read(body);

                        // 反序列化配置对象
                        var config = SerializerUtils.Deserialize<SlaveConfig>(body);

                        Console.WriteLine($"{config.Host}:{config.Port} {config.Describe} {config.Group}");

                        return config;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"读取配置异常:{ex.ToString()}");
            }
            return null;
        }

        #endregion

        #region 主运行逻辑

        /// <summary>
        /// 主运行方法
        /// </summary>
        /// <param name="commandLine">命令行参数</param>
        /// <param name="slaveConfig">配置对象</param>
        /// <remarks>
        /// 执行流程：
        /// 1. 初始化配置存储（Desc、Group）
        /// 2. 处理文件隐藏（如果配置了 hide_self）
        /// 3. 处理文件根目录迁移（如果配置了 FileRoot）
        /// 4. 配置线程池最小线程数
        /// 5. 检测运行模式：
        ///    - Windows 服务模式（SessionId == 0）-> 启动 WindowsService
        ///    - 用户模式 -> 处理安装/自启动配置，初始化网络，运行主循环
        /// </remarks>
        public static async Task Run(CommandLines commandLine, SlaveConfig slaveConfig)
        {
            var executablePath = ProcessHelper.GetExecutablePath();

            Console.WriteLine(JsonConvert.SerializeObject(slaveConfig));

            slaveConfig.Extends ??= Array.Empty<string>();

            // 1. 初始化配置存储（将 Desc 和 Group 保存到跨平台存储）
            InitializeConfigStorage(slaveConfig);

            // 2. 处理文件隐藏（仅 Windows，需要 hide_self 配置）
            HandleFileHiding(executablePath, slaveConfig);

            // 3. 处理文件根目录迁移（如果当前路径与配置的 FileRoot 不同）
            HandleFileRootMigration(executablePath, slaveConfig);

            // 4. 配置线程池最小线程数（提高并发性能）
            ThreadPool.SetMinThreads(MIN_WORKER_THREADS, MIN_WORKER_THREADS);

            // 5. 检测运行模式
            // Windows 服务模式检测：SessionId == 0 表示运行在 Session 0（服务会话）
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && Process.GetCurrentProcess().SessionId == 0)
            {
                // 以 Windows 服务方式运行
                ServiceBase.Run([new WindowsService()]);
            }
            else
            {
                // 用户模式运行
                // 如果不是通过 -user 参数启动，则处理安装/自启动配置
                if (commandLine.GetArgument(SERVICE_USER_START) is not { })
                {
                    HandleInstallation(executablePath, slaveConfig, commandLine);
                }
                Console.WriteLine("Ready 1");
                // 初始化网络连接
                InitNetwork(slaveConfig, commandLine);
                Console.WriteLine("Ready");
                // 运行主循环（保持程序运行）
                RunMainLoop();
            }
        }

        #endregion

        #region DLL 入口

        /// <summary>
        /// DLL 导出函数入口
        /// </summary>
        /// <param name="phost">服务器地址指针</param>
        /// <param name="port">服务器端口</param>
        /// <param name="pdesc">描述信息指针</param>
        /// <param name="pgroup">分组信息指针</param>
        /// <param name="phttp">文件根目录指针</param>
        /// <remarks>
        /// 使用 UnmanagedCallersOnly 属性导出为非托管函数
        /// 允许从 C/C++ 等非托管代码调用
        /// 入口点名称: run_service
        /// </remarks>
        [UnmanagedCallersOnly(EntryPoint = "run_service")]
        public async static void Run(IntPtr phost, int port, IntPtr pdesc, IntPtr pgroup, IntPtr phttp)
        {
            // 将指针转换为字符串
            string host = Marshal.PtrToStringAnsi(phost);
            string desc = Marshal.PtrToStringAnsi(pdesc);
            string group = Marshal.PtrToStringAnsi(pgroup);
            string http = Marshal.PtrToStringAnsi(phttp);

            Console.WriteLine($"{host} {port} {desc} {group} {http}");

            // 创建配置对象
            var clientInitSetting = new SlaveConfig()
            {
                Host = host,
                Port = port,
                Describe = desc,
                Group = group,
                Extends = [],
                FileRoot = http
            };

            // 调用主运行方法
            await Run(new CommandLines(string.Empty), clientInitSetting);
        }

        #endregion
        #region 辅助方法

        /// <summary>
        /// 初始化配置存储
        /// </summary>
        /// <param name="slaveConfig">配置对象</param>
        /// <remarks>
        /// 将 Desc（描述）和 Group（分组）信息保存到跨平台存储
        /// Windows: 保存到注册表
        /// Linux/macOS: 保存到 JSON 文件
        /// </remarks>
        private static void InitializeConfigStorage(SlaveConfig slaveConfig)
        {
            // 如果 Desc 不存在，则保存
            if (ConfigStorageHelper.GetValue("Desc") is not { })
            {
                ConfigStorageHelper.SetValue("Desc", slaveConfig.Describe);
            }
            // 如果 Group 不存在，则保存
            if (ConfigStorageHelper.GetValue("Group") is not { })
            {
                ConfigStorageHelper.SetValue("Group", slaveConfig.Group);
            }
        }

        /// <summary>
        /// 处理文件隐藏
        /// </summary>
        /// <param name="executablePath">可执行文件路径</param>
        /// <param name="slaveConfig">配置对象</param>
        /// <remarks>
        /// 仅在 Windows 平台且配置了 hide_self 扩展时生效
        /// 将文件属性设置为 System + Hidden
        /// </remarks>
        private static void HandleFileHiding(string executablePath, SlaveConfig slaveConfig)
        {
            if (slaveConfig.Extends.Any(c => c == EXTEND_HIDE_SELF) &&
                RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                try
                {
                    // 设置文件为系统文件 + 隐藏文件
                    File.SetAttributes(executablePath, FileAttributes.System | FileAttributes.Hidden);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"文件隐藏失败: {ex.Message}");
                }
            }
        }

        /// <summary>
        /// 处理文件根目录迁移
        /// </summary>
        /// <param name="executablePath">当前可执行文件路径</param>
        /// <param name="slaveConfig">配置对象</param>
        /// <remarks>
        /// 如果配置的 FileRoot 与当前目录不同，则：
        /// 1. 将程序复制到 FileRoot 目录
        /// 2. 启动新位置的程序
        /// 3. 退出当前程序
        /// 仅在 Release 模式下生效
        /// </remarks>
        private static void HandleFileRootMigration(string executablePath, SlaveConfig slaveConfig)
        {
            if (string.IsNullOrWhiteSpace(slaveConfig.FileRoot))
                return;

            var targetRoot = slaveConfig.FileRoot.TrimEnd('\\', '/');

#if !DEBUG
            var currentRoot = Path.GetDirectoryName(executablePath);
            if (!targetRoot.Equals(currentRoot, StringComparison.OrdinalIgnoreCase))
            {
                try
                {
                    if (!Directory.Exists(targetRoot))
                        Directory.CreateDirectory(targetRoot);

                    var fileName = Path.GetFileName(executablePath);
                    var destPath = Path.Combine(targetRoot, fileName);

                    File.Copy(executablePath, destPath, true);
                    Process.Start(destPath);
                    Environment.Exit(0);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"文件迁移失败: {ex.Message}");
                }
            }
#endif
        }

        /// <summary>
        /// 处理安装配置
        /// </summary>
        /// <param name="executablePath">可执行文件路径</param>
        /// <param name="slaveConfig">配置对象</param>
        /// <param name="commandLine">命令行参数</param>
        /// <remarks>
        /// 根据配置的 Extends 字段决定安装方式：
        /// 1. 服务安装（EXTEND_SERVICE_INSTALL）：
        ///    - 检查管理员权限
        ///    - Windows: 安装 Windows 服务
        ///    - Linux: 安装 systemd 服务
        /// 2. 注册表安装（EXTEND_REGISTRY_INSTALL）：
        ///    - 设置开机自启动
        /// </remarks>
        private static void HandleInstallation(string executablePath, SlaveConfig slaveConfig, CommandLines commandLine)
        {
            // 服务安装模式
            if (slaveConfig.Extends.Contains(EXTEND_SERVICE_INSTALL))
            {
                // 检查是否有管理员权限
                if (!CheckIsAdministrator())
                {
                    Console.WriteLine("服务安装失败: 需要管理员权限!");
                    return;
                }

                // 根据平台安装对应的服务
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    InstallWindowsServiceAnRun(executablePath, slaveConfig.ServiceDisplay, slaveConfig.ServiceName, slaveConfig.ServiceDescribe);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    InstallLinuxServiceAnRun(executablePath, slaveConfig.ServiceName,
                        slaveConfig.ServiceDescribe);
                }
                else
                {
                    Console.WriteLine("当前平台不支持服务安装");
                }
            }
            // 注册表安装模式（自启动）
            else if (slaveConfig.Extends.Contains(EXTEND_REGISTRY_INSTALL))
            {
                Console.WriteLine("设置自启动...");
                SetAutoRun(true, executablePath);
            }
        }

        /// <summary>
        /// 运行主循环
        /// </summary>
        /// <remarks>
        /// 根据平台选择不同的主循环实现：
        /// - Windows: 使用消息循环（当前简化为 Thread.Sleep）
        /// - Unix: 使用无限睡眠保持程序运行
        /// </remarks>
        private static void RunMainLoop()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                RunWindowsMessageLoop();
            }
            else
            {
                RunUnixMainLoop();
            }
        }

        /// <summary>
        /// Unix 平台主循环
        /// </summary>
        /// <remarks>
        /// 使用无限睡眠保持程序运行
        /// 实际的工作由后台线程（网络连接等）完成
        /// </remarks>
        private static void RunUnixMainLoop()
        {
            // Linux/macOS: 保持程序运行
            Thread.Sleep(Timeout.Infinite);
        }

        /// <summary>
        /// Windows 平台主循环
        /// </summary>
        /// <remarks>
        /// 当前简化为无限睡眠
        /// 注释部分为 Win32 消息循环的实现（可用于处理热键等）
        /// </remarks>
        private static void RunWindowsMessageLoop()
        {
            if(RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                TrayIcon.Create();
            }
            while (true)
            {
                if (GetMessage(out MSG msg, IntPtr.Zero, 0, 0))
                {
                    TranslateMessage(ref msg);
                    _ = DispatchMessage(ref msg);
                }
            }
        }

        #region Win32消息循环函数
        private const int WM_HOTKEY = 0x0312;
        private const uint MOD_CONTROL = 0x2;
        private const uint MOD_SHIFT = 0x4;
        private const int VK_O = 0x4F;
        private const int HOTKEY_ID = 0x1000;

        [DllImport("user32.dll")]
        private static extern bool RegisterHotKey(IntPtr hWnd, int id, uint fsModifiers, uint vk);
        [DllImport("user32.dll")]
        private static extern bool UnregisterHotKey(IntPtr hWnd, int id);

        [StructLayout(LayoutKind.Sequential)]
        public struct MSG
        {
            public IntPtr hwnd;
            public uint message;
            public UIntPtr wParam;
            public IntPtr lParam;
            public uint time;
            public System.Drawing.Point pt;
        }

        [DllImport("user32.dll")]
        private static extern bool GetMessage(out MSG lpMsg, IntPtr hWnd, uint wMsgFilterMin, uint wMsgFilterMax);

        [DllImport("user32.dll")]
        private static extern bool TranslateMessage(ref MSG lpMsg);

        [DllImport("user32.dll")]
        private static extern IntPtr DispatchMessage(ref MSG lpMsg);

        #endregion

        #endregion

        private static Task InitNetwork(SlaveConfig slaveConfig, CommandLines commandLines)
        {
            IRemotelyOSBuilder remotelyOSBuilder = new DefaultRemotelyOSBuilder(
               slaveConfig.Host,
               slaveConfig.Port,
               slaveConfig.User,
               slaveConfig.Password,
               c =>
               {
                   c[nameof(Agent)] = Agent.Slave.ToString();
               });

            var remotelyOSSlaveController = new RemotelyOSSlaveController(remotelyOSBuilder, commandLines, slaveConfig);
            return Task.Factory.StartNew(async () =>
            {
                while (true)
                {
                    try
                    {
                        if (remotelyOSSlaveController.Connection == null || !remotelyOSSlaveController.Connection.IsConnected)
                        {
                            await remotelyOSBuilder.CreateCommandChannel(remotelyOSSlaveController,
                                headerHandle: c =>
                                {
                                    c[nameof(Origin)] = Origin.Command.ToString();
                                });
                        }
                    }
                    catch (Exception ex)
                    {
                        var log = $"Slave服务器连接失败:{ex.Message + ex.StackTrace}";
                        //remotelyOSSlaveController.Logger?.Error(log);
                        Console.WriteLine(log);
                    }
                    finally
                    {
                        await Task.Delay(RECONNECT_DELAY_MS);
                    }
                }
            }, TaskCreationOptions.LongRunning);
        }

        #region 安装Windows服务
        private static void InstallWindowsServiceAnRun(string path, string display, string servName, string desc)
        {
            if (InstallWindowsService(path, display, servName, desc))
            {
                var serv = ServiceController.GetServices().FirstOrDefault(ser => ser.ServiceName == servName);
                if (serv?.Status != ServiceControllerStatus.Running)
                {
                    serv?.Start();
                    serv?.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                    if (serv?.Status == ServiceControllerStatus.Running)
                    {
                        Console.WriteLine("Windows 服务安装成功!");
                        Environment.Exit(0);
                    }
                    else
                    {
                        Console.WriteLine("Windows 服务启动失败!");
                    }
                }
            }
        }
        private static bool InstallWindowsService(string path, string display, string servName, string desc)
        {
            try
            {
                var serv = ServiceController.GetServices().FirstOrDefault(ser => ser.ServiceName == servName);

                if (serv == null)
                {
                    var command = new[] { "/assemblypath=" + path };
                    var context = new InstallContext("", command);
                    var serviceInstaller = new ServiceInstaller
                    {
                        Context = context,
                        DisplayName = display,
                        Description = desc,
                        ServiceName = servName,
                        StartType = ServiceStartMode.Automatic,
                        Parent = new ServiceProcessInstaller()
                    };

                    var state = new System.Collections.Specialized.ListDictionary();
                    serviceInstaller.Install(state);


                }
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Windows 服务安装失败: {ex.Message}");
                return false;
            }
        }

        #endregion

        #region 停止系统服务

        /// <summary>
        /// 停止系统服务（跨平台）
        /// </summary>
        /// <param name="serviceName">服务名称</param>
        /// <remarks>
        /// Windows: 使用 ServiceController API
        /// Linux: 使用 systemctl stop 命令
        /// macOS: 使用 launchctl stop 命令
        /// </remarks>
        private static void StopService(string serviceName)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    // Windows: 使用 ServiceController
                    var service = ServiceController.GetServices()
                        .FirstOrDefault(x => x.ServiceName == serviceName);

                    if (service != null && service.Status == ServiceControllerStatus.Running)
                    {
                        service.Stop();
                        service.WaitForStatus(ServiceControllerStatus.Stopped, TimeSpan.FromSeconds(30));
                        Console.WriteLine($"[StopService] Windows 服务 {serviceName} 已停止");
                    }
                    else
                    {
                        Console.WriteLine($"[StopService] 服务 {serviceName} 未运行或不存在");
                    }
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    // Linux: 使用 systemctl stop
                    var serviceFileName = $"{serviceName.ToLower()}.service";
                    Console.WriteLine($"[StopService] 停止 Linux 服务: {serviceFileName}");
                    RunCommand("systemctl", $"stop {serviceFileName}");
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    // macOS: 使用 launchctl stop
                    Console.WriteLine($"[StopService] 停止 macOS 服务: {serviceName}");
                    RunCommand("launchctl", $"stop {serviceName}");
                }
                else
                {
                    Console.WriteLine("[StopService] 当前平台不支持服务管理");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StopService] 停止服务失败: {ex.Message}");
                Console.WriteLine($"[StopService] 堆栈跟踪: {ex.StackTrace}");
            }
        }

        #endregion

        #region 权限检查

        private static bool CheckIsAdministrator()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                // Windows: 使用 WindowsIdentity 检查用户角色
                var identity = WindowsIdentity.GetCurrent();
                var principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                // Linux/macOS: 检查是否为 root 用户
                try
                {
                    // 执行 id -u 命令获取当前用户 UID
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

        #endregion

        #region 自启动设置

        /// <summary>
        /// 设置程序自启动（跨平台）
        /// </summary>
        /// <param name="isRun">true=启用自启动, false=禁用自启动</param>
        /// <param name="path">程序可执行文件路径</param>
        /// <remarks>
        /// Windows: 使用注册表 HKCU\Software\Microsoft\Windows\CurrentVersion\Run
        /// Linux: 使用 ~/.config/autostart/remotely-os.desktop (XDG 标准)
        /// macOS: 使用 ~/Library/LaunchAgents/com.remotely-os.client.plist (launchd)
        /// </remarks>
        private static void SetAutoRun(bool isRun, string path)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    SetAutoRunWindows(isRun, path);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    SetAutoRunLinux(isRun, path);
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    SetAutoRunMacOS(isRun, path);
                }
                else
                {
                    Console.WriteLine("[SetAutoRun] 当前平台不支持自启动设置");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SetAutoRun] 设置自启动失败: {ex.Message}");
                Console.WriteLine($"[SetAutoRun] 堆栈跟踪: {ex.StackTrace}");
            }
        }

        /// <summary>
        /// Windows 平台设置自启动
        /// 使用注册表添加/删除启动项
        /// </summary>
        private static void SetAutoRunWindows(bool isRun, string path)
        {
            try
            {
                Microsoft.Win32.RegistryKey keys;

                // Win8~10 启动键位于 CurrentUser 内
                if ((Environment.OSVersion.Version.Major == 6 && Environment.OSVersion.Version.Minor == 2)
                    || (Environment.OSVersion.Version.Major == 10 && Environment.OSVersion.Version.Minor == 0))
                {
                    keys = Microsoft.Win32.Registry.CurrentUser;
                }
                else
                {
                    keys = Microsoft.Win32.Registry.LocalMachine;
                }

                if (isRun)
                {
                    // 添加到启动项
                    Microsoft.Win32.RegistryKey key = keys.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", true);
                    if (key != null)
                    {
                        key.SetValue("RemotelyOS", $"{path} -user");
                        Console.WriteLine("[SetAutoRun] Windows 自启动已启用");
                    }
                }
                else
                {
                    // 从启动项移除
                    Microsoft.Win32.RegistryKey key = keys.OpenSubKey("Software\\Microsoft\\Windows\\CurrentVersion\\Run", true);
                    if (key != null)
                    {
                        try
                        {
                            key.DeleteValue("RemotelyOS");
                            Console.WriteLine("[SetAutoRun] Windows 自启动已禁用");
                        }
                        catch
                        {
                            // 键不存在，忽略
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SetAutoRun] Windows 设置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// Linux 平台设置自启动
        /// 使用 ~/.config/autostart 目录（XDG 标准）
        /// </summary>
        private static void SetAutoRunLinux(bool isRun, string path)
        {
            try
            {
                // 使用 ~/.config/autostart 目录（XDG 标准）
                var homeDir = Environment.GetEnvironmentVariable("HOME") ?? "/root";
                var autostartDir = Path.Combine(homeDir, ".config", "autostart");
                var desktopFile = Path.Combine(autostartDir, "remotely-os.desktop");

                if (isRun)
                {
                    // 创建目录
                    if (!Directory.Exists(autostartDir))
                    {
                        Directory.CreateDirectory(autostartDir);
                    }

                    // 创建 .desktop 文件
                    var desktopContent = $@"[Desktop Entry]
Type=Application
Name=RemotelyOS Client
Exec={path} -user
Hidden=false
NoDisplay=false
X-GNOME-Autostart-enabled=true
Comment=RemotelyOS 远程控制客户端
";
                    File.WriteAllText(desktopFile, desktopContent);

                    // 设置可执行权限
                    RunCommand("chmod", $"+x \"{desktopFile}\"");

                    Console.WriteLine($"[SetAutoRun] Linux 自启动已启用: {desktopFile}");
                }
                else
                {
                    // 删除 .desktop 文件
                    if (File.Exists(desktopFile))
                    {
                        File.Delete(desktopFile);
                        Console.WriteLine("[SetAutoRun] Linux 自启动已禁用");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SetAutoRun] Linux 设置失败: {ex.Message}");
            }
        }

        /// <summary>
        /// macOS 平台设置自启动
        /// 使用 ~/Library/LaunchAgents (launchd)
        /// </summary>
        private static void SetAutoRunMacOS(bool isRun, string path)
        {
            try
            {
                // 使用 ~/Library/LaunchAgents
                var homeDir = Environment.GetEnvironmentVariable("HOME") ?? "/Users/Shared";
                var launchAgentsDir = Path.Combine(homeDir, "Library", "LaunchAgents");
                var plistFile = Path.Combine(launchAgentsDir, "com.remotely-os.client.plist");

                if (isRun)
                {
                    // 创建目录
                    if (!Directory.Exists(launchAgentsDir))
                    {
                        Directory.CreateDirectory(launchAgentsDir);
                    }

                    // 创建 plist 文件
                    var plistContent = $@"<?xml version=""1.0"" encoding=""UTF-8""?>
<!DOCTYPE plist PUBLIC ""-//Apple//DTD PLIST 1.0//EN"" ""http://www.apple.com/DTDs/PropertyList-1.0.dtd"">
<plist version=""1.0"">
<dict>
    <key>Label</key>
    <string>com.remotely-os.client</string>
    <key>ProgramArguments</key>
    <array>
        <string>{path}</string>
        <string>-user</string>
    </array>
    <key>RunAtLoad</key>
    <true/>
    <key>KeepAlive</key>
    <true/>
</dict>
</plist>";
                    File.WriteAllText(plistFile, plistContent);

                    // 加载 launchd 服务
                    RunCommand("launchctl", $"load \"{plistFile}\"");

                    Console.WriteLine($"[SetAutoRun] macOS 自启动已启用: {plistFile}");
                }
                else
                {
                    // 卸载并删除 plist 文件
                    if (File.Exists(plistFile))
                    {
                        RunCommand("launchctl", $"unload \"{plistFile}\"");
                        File.Delete(plistFile);
                        Console.WriteLine("[SetAutoRun] macOS 自启动已禁用");
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[SetAutoRun] macOS 设置失败: {ex.Message}");
            }
        }

        #endregion

        #region Linux 服务管理

        private static void InstallLinuxServiceAnRun(string executablePath, string serviceName, string description)
        {
            if (InstallLinuxService(executablePath, serviceName, description))
            {
                var serviceFileName = $"{serviceName.ToLower()}.service";

                RunCommand("systemctl", $"start {serviceFileName}");
                // 等待服务启动
                Thread.Sleep(2000);

                // 检查服务状态
                using var statusProcess = Process.Start(new ProcessStartInfo
                {
                    FileName = "systemctl",
                    Arguments = $"is-active {serviceFileName}",
                    RedirectStandardOutput = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });

                string status = "unknown";
                if (statusProcess != null)
                {
                    statusProcess.WaitForExit();
                    status = statusProcess.StandardOutput.ReadToEnd().Trim();
                }

                if (status == "active")
                {
                    Console.WriteLine("");
                    Console.WriteLine("========================================");
                    Console.WriteLine("Linux 服务安装成功!");
                    Console.WriteLine("========================================");
                    Console.WriteLine($"服务名称: {serviceFileName}");
                    Console.WriteLine($"服务状态: {status}");
                    Console.WriteLine($"开机自启: 已启用");
                    Console.WriteLine($"日志标识: RemotelyOS");
                    Console.WriteLine("");
                    Console.WriteLine("常用命令:");
                    Console.WriteLine($"  查看状态: systemctl status {serviceFileName}");
                    Console.WriteLine($"  查看日志: journalctl -u {serviceFileName} -f");
                    Console.WriteLine($"  按标识查看: journalctl -t RemotelyOS -f");
                    Console.WriteLine($"  停止服务: systemctl stop {serviceFileName}");
                    Console.WriteLine($"  重启服务: systemctl restart {serviceFileName}");
                    Console.WriteLine($"  禁用自启: systemctl disable {serviceFileName}");
                    Console.WriteLine("========================================");
                    Environment.Exit(0);
                }
                else
                {
                    Console.WriteLine($"[InstallService] Linux 服务安装失败! 状态: {status}");
                    Console.WriteLine($"[InstallService] 请检查日志: journalctl -u {serviceFileName} -n 50");
                }
            }
        }

        /// <summary>
        /// 安装 Linux systemd 服务
        /// </summary>
        /// <param name="executablePath">可执行文件路径</param>
        /// <param name="serviceName">服务名称</param>
        /// <param name="description">服务描述</param>
        /// <summary>
        /// 安装 Linux systemd 服务（改进版）
        /// </summary>
        /// <param name="executablePath">可执行文件路径</param>
        /// <param name="serviceName">服务名称</param>
        /// <param name="description">服务描述</param>
        /// <remarks>
        /// 功能：
        /// - 创建 systemd 服务单元文件
        /// - 配置开机自启动（WantedBy=multi-user.target）
        /// - 配置日志输出到 systemd journal
        /// - 配置自动重启（Restart=always）
        /// - 启动服务并验证状态
        /// </remarks>
        private static bool InstallLinuxService(string executablePath, string serviceName, string description)
        {
            try
            {
                var serviceFileName = $"{serviceName.ToLower()}.service";
                var serviceFilePath = $"/etc/systemd/system/{serviceFileName}";

                // 创建服务配置内容
                var serviceContent = $@"[Unit]
Description={description}
After=network.target
Documentation=https://github.com/your-repo

[Service]
Type=simple
ExecStart={executablePath} -user
Restart=always
RestartSec=10
User=root
WorkingDirectory={Path.GetDirectoryName(executablePath)}

# 日志配置 - 输出到 systemd journal
StandardOutput=journal
StandardError=journal
SyslogIdentifier=RemotelyOS

# 资源限制
LimitNOFILE=65536
LimitNPROC=4096

[Install]
WantedBy=multi-user.target
";

                // 写入服务文件
                File.WriteAllText(serviceFilePath, serviceContent);
                Console.WriteLine($"[InstallService] 服务文件已创建: {serviceFilePath}");

                // 重新加载 systemd
                RunCommand("systemctl", "daemon-reload");
                Console.WriteLine("[InstallService] Systemd 已重新加载");

                // 启用服务（开机自启动）
                RunCommand("systemctl", $"enable {serviceFileName}");
                Console.WriteLine($"[InstallService] 服务 {serviceFileName} 已启用（开机自启动）");

                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[InstallService] Error: {ex.Message}");
                Console.WriteLine($"[InstallService] Stack Trace: {ex.StackTrace}");
                return false;
            }
        }

        private static void RunCommand(string command, string arguments)
        {
            try
            {
                using var process = Process.Start(new ProcessStartInfo
                {
                    FileName = command,
                    Arguments = arguments,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                });

                if (process != null)
                {
                    process.WaitForExit();
                    var output = process.StandardOutput.ReadToEnd();
                    var error = process.StandardError.ReadToEnd();

                    if (!string.IsNullOrWhiteSpace(output))
                        Console.WriteLine(output);
                    if (!string.IsNullOrWhiteSpace(error))
                        Console.WriteLine($"Error: {error}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"命令执行失败: {ex.Message}");
            }
        }

        #endregion

        #region 自更新和重启

        /// <summary>
        /// 处理更新命令：读取配置判断安装方式，服务模式下先停止服务再终止进程再替换文件再启动服务
        /// </summary>
        private static void HandleUpdateCommand(CommandLines commandLine)
        {
            try
            {
                var sourcePath = commandLine.GetArgument(ARG_SOURCE_PATH);
                var targetPath = commandLine.GetArgument(ARG_TARGET_PATH);
                var oldPidStr = commandLine.GetArgument(ARG_PID);
                var executablePath = ProcessHelper.GetExecutablePath();

                if (string.IsNullOrWhiteSpace(sourcePath) || string.IsNullOrWhiteSpace(targetPath))
                {
                    Log("[Update] 缺少必要参数: -source 或 -target");
                    return;
                }

                Log($"[Update] 开始更新: {sourcePath} -> {targetPath}");
                Log($"[Update] Old PID: {oldPidStr}");

                // 读取配置，判断安装方式
                var slaveConfig = ReadConfig() ?? CreateDefaultConfig();
                var isServiceInstall = slaveConfig.Extends.Contains(EXTEND_SERVICE_INSTALL);

                Log($"[Update] Service install mode: {isServiceInstall}");

                // 终止旧进程
                if (!string.IsNullOrWhiteSpace(oldPidStr) && int.TryParse(oldPidStr, out var oldPid))
                {
                    try
                    {
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))//如果是windows必须所有程序退出才能更新
                        {
                            StopService(slaveConfig.ServiceName);
                            var ps = Process.GetProcessById(oldPid);
                            foreach (var item in Process.GetProcessesByName(ps.ProcessName))
                            {
                                item.Kill();
                            }
                        }



                        var oldProcess = Process.GetProcessById(oldPid);
                        Log($"[Update] Terminating old process: {oldPid}");

                        Thread.Sleep(1000);

                        if (oldProcess is { })
                        {
                            oldProcess.Kill();
                            oldProcess.WaitForExit(5000);
                        }
                        Log($"[Update] Old process terminated");
                    }
                    catch (Exception ex)
                    {
                        Log($"[Update] Failed to terminate old process: {ex.Message}");
                    }
                }



                // 等待资源释放
                Thread.Sleep(1000);

                // 替换文件
                try
                {

                    File.Delete(targetPath);
                    Task.Delay(5000).Wait();

                    // 直接覆盖目标文件
                    File.Copy(sourcePath, targetPath, true);
                    Log($"[Update] 文件替换成功");

                    // 设置可执行权限 (Linux/macOS)
                    if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        try
                        {
                            RunCommand("chmod", $"+x \"{targetPath}\"");
                            Log($"[Update] 已设置可执行权限");
                        }
                        catch (Exception ex)
                        {
                            Log($"[Update] 设置权限失败: {ex.Message}");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Log($"[Update] 文件替换失败: {ex.Message}");
                    return;
                }

                // 读取配置，根据安装方式启动新程序
                try
                {
                    // 根据安装方式启动
                    if (isServiceInstall)
                    {
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            var serv = ServiceController.GetServices().FirstOrDefault(ser => ser.ServiceName == slaveConfig.ServiceName);
                            if (serv == null)
                            {
                                Log($"InstallWindowsServiceAnRun Windows {executablePath}-{slaveConfig.ServiceDisplay}-{slaveConfig.ServiceName}-{slaveConfig.ServiceDescribe}");
                                InstallWindowsServiceAnRun(executablePath, slaveConfig.ServiceDisplay, slaveConfig.ServiceName, slaveConfig.ServiceDescribe);
                            }
                            else
                            {
                                if (serv?.Status != ServiceControllerStatus.Running)
                                {
                                    serv?.Start();
                                    serv?.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                                    if (serv?.Status == ServiceControllerStatus.Running)
                                    {
                                        Log("Windows 服务启动成功!");
                                        Environment.Exit(0);
                                    }
                                    else
                                    {
                                        Log("Windows 服务启动失败!");
                                    }
                                }
                                //如果服务已启动，则不理会
                            }
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            var serviceFileName = $"{slaveConfig.ServiceName.ToLower()}.service";
                            var serviceFilePath = $"/etc/systemd/system/{serviceFileName}";

                            Log($"[Restart] 检查 Linux 服务: {serviceFileName}");
                            // 检查服务文件是否存在
                            if (!File.Exists(serviceFilePath))
                            {
                                Log($"[Restart] 服务未安装，开始安装服务");
                                InstallLinuxServiceAnRun(executablePath, slaveConfig.ServiceName,
                                slaveConfig.ServiceDescribe);
                            }

                            using var statusProcess = Process.Start(new ProcessStartInfo
                            {
                                FileName = "systemctl",
                                Arguments = $"is-active {serviceFileName}",
                                RedirectStandardOutput = true,
                                UseShellExecute = false,
                                CreateNoWindow = true
                            });

                            string status = "unknown";
                            if (statusProcess != null)
                            {
                                statusProcess.WaitForExit();
                                status = statusProcess.StandardOutput.ReadToEnd().Trim();
                            }

                            if (status != "active")
                            {
                                RunCommand("systemctl", $"start {serviceFileName}");
                            }
                            //如果服务已启动，则不理会
                        }
                        Log("[Restart] 服务模式：启动服务");
                    }
                    else
                    {
                        Log("[Restart] 普通模式：启动进程");
                        RestartAsNormalProcess(executablePath);
                    }

                    Log("[Update] 更新完成");
                }
                catch (Exception ex)
                {
                    Log($"[Update] 启动新程序失败: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Log($"[Update] 更新失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 处理重启命令：读取配置判断安装方式，服务模式下先停止服务再终止进程再启动服务
        /// </summary>
        private static void HandleRestartCommand(CommandLines commandLine)
        {
            try
            {
                Log("[Restart] 开始重启程序");

                // 读取配置，判断安装方式
                var slaveConfig = ReadConfig() ?? CreateDefaultConfig();
                var executablePath = ProcessHelper.GetExecutablePath();
                var isServiceInstall = slaveConfig.Extends.Contains(EXTEND_SERVICE_INSTALL);
                var oldPidStr = commandLine.GetArgument(ARG_PID);

                Log($"path: {executablePath}");
                Log($"[Restart] Service install mode: {isServiceInstall}");
                Log($"[Restart] Old PID: {oldPidStr}");

                // 终止旧进程
                if (!string.IsNullOrWhiteSpace(oldPidStr) && int.TryParse(oldPidStr, out var oldPid))
                {
                    try
                    {
                        var oldProcess = Process.GetProcessById(oldPid);
                        Log($"[Restart] Terminating old process: {oldPid}");

                        Thread.Sleep(1000);

                        if (oldProcess is { })
                        {
                            oldProcess.Kill();
                            oldProcess.WaitForExit(5000);
                        }
                        Log($"[Restart] Old process terminated");
                    }
                    catch (Exception ex)
                    {
                        Log($"[Restart] Failed to terminate old process: {ex.Message}");
                    }
                }

                Thread.Sleep(1000);

                // 根据安装方式启动
                if (isServiceInstall)
                {
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        var serv = ServiceController.GetServices().FirstOrDefault(ser => ser.ServiceName == slaveConfig.ServiceName);
                        if (serv == null)
                            InstallWindowsServiceAnRun(executablePath, slaveConfig.ServiceDisplay, slaveConfig.ServiceName, slaveConfig.ServiceDescribe);
                        else
                        {
                            if (serv?.Status != ServiceControllerStatus.Running)
                            {
                                serv?.Start();
                                serv?.WaitForStatus(ServiceControllerStatus.Running, TimeSpan.FromSeconds(10));

                                if (serv?.Status == ServiceControllerStatus.Running)
                                {
                                    Log("Windows 服务启动成功!");
                                    Environment.Exit(0);
                                }
                                else
                                {
                                    Log("Windows 服务启动失败!");
                                }
                            }
                            //如果服务已启动，则不理会
                        }
                    }
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                    {
                        var serviceFileName = $"{slaveConfig.ServiceName.ToLower()}.service";
                        var serviceFilePath = $"/etc/systemd/system/{serviceFileName}";

                        Log($"[Restart] 检查 Linux 服务: {serviceFileName}");
                        // 检查服务文件是否存在
                        if (!File.Exists(serviceFilePath))
                        {
                            Log($"[Restart] 服务未安装，开始安装服务");
                            InstallLinuxServiceAnRun(executablePath, slaveConfig.ServiceName,
                            slaveConfig.ServiceDescribe);
                        }

                        using var statusProcess = Process.Start(new ProcessStartInfo
                        {
                            FileName = "systemctl",
                            Arguments = $"is-active {serviceFileName}",
                            RedirectStandardOutput = true,
                            UseShellExecute = false,
                            CreateNoWindow = true
                        });

                        string status = "unknown";
                        if (statusProcess != null)
                        {
                            statusProcess.WaitForExit();
                            status = statusProcess.StandardOutput.ReadToEnd().Trim();
                        }

                        if (status != "active")
                        {
                            RunCommand("systemctl", $"start {serviceFileName}");
                        }
                        //如果服务已启动，则不理会
                    }
                    Log("[Restart] 服务模式：启动服务");
                }
                else
                {
                    Log("[Restart] 普通模式：启动进程");
                    RestartAsNormalProcess(executablePath);
                }


            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Restart] 重启失败: {ex.Message}");
            }
        }


        private static void Log(string log)
        {
            var executablePath = ProcessHelper.GetExecutablePath();
            var root = Path.GetDirectoryName(executablePath);
            File.AppendAllText(Path.Combine(root, "debuglog.txt"), log + Environment.NewLine);
        }

        /// <summary>
        /// 停止服务（不管服务是否在运行，都尝试停止）
        /// </summary>
        private static void StopService(SlaveConfig slaveConfig)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    Console.WriteLine($"[StopService] 停止 Windows 服务: {slaveConfig.ServiceName}");
                    RunCommand("sc", $"stop {slaveConfig.ServiceName}");

                    //windows不
                    //var p = Process.GetCurrentProcess();
                    //foreach (var screenCaster in Process.GetProcessesByName(p.ProcessName))
                    //{
                    //    if (screenCaster.Id != p.Id)
                    //        screenCaster.Kill();
                    //}
                    Thread.Sleep(2000); // 等待服务停止
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    var serviceFileName = $"{slaveConfig.ServiceName.ToLower()}.service";
                    Console.WriteLine($"[StopService] 停止 Linux 服务: {serviceFileName}");
                    RunCommand("systemctl", $"stop {serviceFileName}");
                    Thread.Sleep(2000); // 等待服务停止
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[StopService] 停止服务失败（可能服务未运行）: {ex.Message}");
            }
        }

        /// <summary>
        /// 以服务方式重启
        /// </summary>
        private static void RestartAsService(SlaveConfig slaveConfig)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    // Windows 服务
                    Console.WriteLine($"[Restart] 检查 Windows 服务: {slaveConfig.ServiceName}");

                    // 检查服务是否存在
                    bool serviceExists = false;
                    try
                    {
                        var service = ServiceController.GetServices()
                            .FirstOrDefault(x => x.ServiceName == slaveConfig.ServiceName);
                        serviceExists = service != null;
                    }
                    catch
                    {
                        serviceExists = false;
                    }

                    if (!serviceExists)
                    {
                        Console.WriteLine($"[Restart] 服务未安装，开始安装服务");
                        var executablePath = ProcessHelper.GetExecutablePath();
                        InstallWindowsServiceAnRun(executablePath, slaveConfig.ServiceDisplay, slaveConfig.ServiceName, slaveConfig.ServiceDescribe);
                    }
                    else
                    {
                        RunCommand("sc", "");
                    }
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    // Linux systemd 服务
                    var serviceFileName = $"{slaveConfig.ServiceName.ToLower()}.service";
                    var serviceFilePath = $"/etc/systemd/system/{serviceFileName}";

                    Console.WriteLine($"[Restart] 检查 Linux 服务: {serviceFileName}");
                    // 检查服务文件是否存在
                    if (!File.Exists(serviceFilePath))
                    {
                        Console.WriteLine($"[Restart] 服务未安装，开始安装服务");
                        var executablePath = ProcessHelper.GetExecutablePath();
                        InstallLinuxServiceAnRun(executablePath, slaveConfig.ServiceName,
                        slaveConfig.ServiceDescribe);
                    }
                    //else
                    {
                        Console.WriteLine($"[Restart] 服务已安装，启动服务");
                        RunCommand("systemctl", $"restart {serviceFileName}");
                    }
                }
                else
                {
                    Console.WriteLine("[Restart] 当前平台不支持服务模式");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Restart] 服务启动失败: {ex.Message}");
            }
        }

        /// <summary>
        /// 以普通进程方式重启（跨平台优化版本）
        /// </summary>
        /// <remarks>
        /// Linux/macOS: 使用 setsid 创建新会话，使新进程完全脱离父进程
        /// Windows: 正常启动进程
        /// 
        /// 为什么需要 setsid：
        /// - 在 Linux 中，当父进程退出时，子进程会收到 SIGHUP 信号
        /// - 默认情况下，SIGHUP 会导致子进程也退出
        /// - setsid 创建新会话，使子进程成为会话领导进程，完全独立于父进程
        /// - 即使父进程被杀掉，子进程也能继续运行
        /// </remarks>
        private static void RestartAsNormalProcess(string executablePath)
        {
            try
            {
                ProcessStartInfo startInfo;

                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ||
                    RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    // Unix 系统：使用 setsid 创建新会话，完全脱离父进程
                    // 命令解析：
                    // - setsid: 创建新会话，新进程成为会话领导进程
                    // - </dev/null: 重定向标准输入，避免等待输入
                    // - >/dev/null 2>&1: 重定向标准输出和错误输出，避免管道阻塞
                    // - &: 后台运行，shell 立即返回
                    startInfo = new ProcessStartInfo
                    {
                        FileName = "/bin/sh",
                        Arguments = $"-c \"setsid {executablePath} {SERVICE_USER_START} </dev/null >/dev/null 2>&1 &\"",
                        UseShellExecute = false,
                        CreateNoWindow = true,
                        RedirectStandardInput = true,
                        RedirectStandardOutput = true,
                        RedirectStandardError = true
                    };

                    Console.WriteLine($"[Restart] 使用 setsid 启动新进程（脱离父进程）");
                    Console.WriteLine($"[Restart] 命令: setsid {executablePath} {SERVICE_USER_START}");
                }
                else
                {
                    // Windows: 正常启动
                    // Windows 不需要特殊处理，子进程默认就是独立的
                    startInfo = new ProcessStartInfo
                    {
                        FileName = executablePath,
                        Arguments = SERVICE_USER_START,
                        UseShellExecute = false,
                        CreateNoWindow = false
                    };

                    Console.WriteLine($"[Restart] Windows 模式启动新进程");
                }

                var process = Process.Start(startInfo);

                if (process != null)
                {
                    Console.WriteLine($"[Restart] 程序已启动: {executablePath}");

                    // Unix 系统：立即释放进程句柄，避免等待子进程
                    // 这样父进程可以立即退出，不会阻塞
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) ||
                        RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    {
                        process.Dispose();
                        Console.WriteLine($"[Restart] 已释放进程句柄");
                    }
                }
                else
                {
                    Console.WriteLine($"[Restart] 启动失败：Process.Start 返回 null");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Restart] 启动失败: {ex.Message}");
                Console.WriteLine($"[Restart] 堆栈跟踪: {ex.StackTrace}");
            }
        }

        #endregion
    }
}