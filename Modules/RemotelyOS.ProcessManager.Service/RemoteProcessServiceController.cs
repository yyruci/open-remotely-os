using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using RemotelyOS.Basic;
using RemotelyOS.Client.Core;
using RemotelyOS.ProcessManager.Core;
using RemotelyOS.Shared;
using RemotelyOS.Shared.Geo;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using BasicInfoResponse = RemotelyOS.ProcessManager.Core.BasicInfoResponse;
using ProcessInformation = RemotelyOS.ProcessManager.Core.ProcessInformation;

namespace RemotelyOS.FileManagement.Service
{
    /// <summary>
    /// 远程进程管理服务控制器（跨平台优化版）
    /// </summary>
    /// <remarks>
    /// 提供以下功能：
    /// - 进程列表获取和管理
    /// - TCP 连接监控和管理  
    /// - 系统信息获取
    /// - 窗口状态控制（仅 Windows）
    /// 
    /// 支持平台：Windows、Linux、macOS
    /// 
    /// 性能优化特性：
    /// - 异步并行处理
    /// - 智能缓存机制
    /// - 批量数据获取
    /// - 跨平台兼容性
    /// </remarks>
    public class RemoteProcessServiceController : RemotelyOSPublishController
    {
        #region 常量定义

        /// <summary>连接超时时间（毫秒）</summary>
        private const int CONNECTION_TIMEOUT_MS = 20_000;

        /// <summary>缓存过期时间</summary>
        private static readonly TimeSpan CACHE_EXPIRY_TIME = TimeSpan.FromSeconds(30);

        /// <summary>网络连接更新间隔</summary>
        private static readonly TimeSpan NETWORK_UPDATE_INTERVAL = TimeSpan.FromSeconds(2);

        /// <summary>Windows API 常量</summary>
        private const int WM_SYSCOMMAND = 0x112;
        private const int SC_MINIMIZE = 0xF020;
        private const int SC_MAXIMIZE = 0xF030;
        private const int WM_CLOSE = 0x0010;
        private const int SW_SHOWNORMAL = 1;
        private const int SW_SHOWMINIMIZED = 2;
        private const int SW_SHOWMAXIMIZED = 3;

        #endregion

        #region 字段和属性

        /// <summary>从端配置</summary>
        private readonly SlaveConfig _slaveConfig;

        /// <summary>超时计时器</summary>
        private System.Timers.Timer _timeoutTimer;

        /// <summary>是否已连接</summary>
        private bool _isConnected;

        /// <summary>服务名称</summary>
        public override string Name => "进程管理";

        #endregion

        #region 构造函数

        /// <summary>
        /// 初始化远程进程管理服务控制器
        /// </summary>
        /// <param name="slaveConfig">从端配置信息</param>
        public RemoteProcessServiceController(SlaveConfig slaveConfig)
        {
            _slaveConfig = slaveConfig;
        }

        #endregion

        #region 生命周期管理

        /// <summary>
        /// 连接开始时的初始化操作
        /// </summary>
        /// <remarks>
        /// 启动超时计时器，在指定时间内未收到初始化请求则断开连接
        /// </remarks>
        protected override Task OnBegin()
        {
            InitializeTimeoutTimer();
            return base.OnBegin();
        }

        /// <summary>
        /// 连接结束时的清理操作
        /// </summary>
        protected override Task OnEnd()
        {
            CleanupResources();
            return base.OnEnd();
        }

        /// <summary>
        /// 初始化超时计时器
        /// </summary>
        private void InitializeTimeoutTimer()
        {
            _timeoutTimer = new System.Timers.Timer
            {
                Interval = CONNECTION_TIMEOUT_MS
            };

            _timeoutTimer.Elapsed += async (sender, e) =>
            {
                var timer = _timeoutTimer; // 获取本地引用避免竞态条件
                timer?.Stop();
                if (!_isConnected && Connection != null)
                {
                    try
                    {
                        await Connection.StopAsync();
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"[InitializeTimeoutTimer] Error stopping connection: {ex.Message}");
                    }
                }
            };

            _timeoutTimer.Start();
        }

        /// <summary>
        /// 清理资源
        /// </summary>
        private void CleanupResources()
        {
            var timer = Interlocked.Exchange(ref _timeoutTimer, null);
            if (timer != null)
            {
                try
                {
                    timer.Stop();
                    timer.Dispose();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CleanupResources] Error disposing timer: {ex.Message}");
                }
            }
        }

        #endregion

        #region 数据处理核心

        /// <summary>
        /// 处理接收到的命令数据
        /// </summary>
        /// <param name="reader">数据包读取器</param>
        /// <returns>处理结果响应</returns>
        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            _isConnected = true;

            if (!CommandAnalyzer.CommandParse<ProcessCommand>(reader.Buffer, out var command, out var payload))
            {
                return Task.FromResult(Response.No());
            }

            return ProcessCommandAsync(command, payload);
        }

        /// <summary>
        /// 异步处理具体命令
        /// </summary>
        /// <param name="command">命令类型</param>
        /// <param name="payload">命令载荷</param>
        /// <returns>处理结果</returns>
        private async Task<Response> ProcessCommandAsync(ProcessCommand command, byte[] payload)
        {
            try
            {
                return command switch
                {
                    ProcessCommand.GetBasicInfo => HandleGetBasicInfo(),
                    ProcessCommand.GetProcessInformation => await HandleGetProcessInformationAsync(),
                    ProcessCommand.KillProcess => HandleKillProcess(payload),
                    ProcessCommand.SetWindowState => HandleSetWindowState(payload),
                    ProcessCommand.GetWindows => HandleGetWindows(),
                    ProcessCommand.CloseWindow => HandleCloseWindow(payload),
                    ProcessCommand.GetNetworkItems => await HandleGetNetworkItemsAsync(),
                    ProcessCommand.KillNetworkItem => HandleKillNetworkItem(payload),
                    ProcessCommand.GetSystemInfo => HandleGetSystemInfo(),
                    _ => Response.No()
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ProcessCommandAsync] Error processing {command}: {ex.Message}");
                return Response.No();
            }
        }

        #endregion

        #region 命令处理方法

        /// <summary>
        /// 处理获取基本信息命令
        /// </summary>
        private Response HandleGetBasicInfo()
        {
            return Response.Ok(new BasicInfoResponse { IsOK = true });
        }

        /// <summary>
        /// 处理获取进程信息命令
        /// </summary>
        private async Task<Response> HandleGetProcessInformationAsync()
        {
            var processList = await GetLocalProcessListAsync();
            return Response.Ok(new GetProcessResponse
            {
                IsOK = true,
                List = processList
            });
        }

        /// <summary>
        /// 处理结束进程命令
        /// </summary>
        private Response HandleKillProcess(byte[] payload)
        {
            var request = SerializerUtils.Deserialize<KillProcessRequest>(payload);
            KillProcesses(request);
            return Response.Ok();
        }

        /// <summary>
        /// 处理设置窗口状态命令
        /// </summary>
        private Response HandleSetWindowState(byte[] payload)
        {
            var request = SerializerUtils.Deserialize<SetWindowStateRequest>(payload);
            SetWindowState(request);
            return Response.Ok();
        }

        /// <summary>
        /// 处理获取窗口列表命令
        /// </summary>
        private Response HandleGetWindows()
        {
            var windows = GetWindowsList();
            return Response.Ok(new GetWindowsResponse
            {
                IsOK = true,
                Windows = windows
            });
        }

        /// <summary>
        /// 处理关闭窗口命令
        /// </summary>
        private Response HandleCloseWindow(byte[] payload)
        {
            var request = SerializerUtils.Deserialize<CloseWindowRequest>(payload);
            CloseWindow(request);
            return Response.Ok();
        }

        /// <summary>
        /// 处理获取网络连接命令
        /// </summary>
        private async Task<Response> HandleGetNetworkItemsAsync()
        {
            var connections = await GetTcpConnectionListOptimizedAsync();
            return Response.Ok(new TcpConnectionItemResult
            {
                TcpConnections = connections,
                IsOK = true
            });
        }

        /// <summary>
        /// 处理关闭网络连接命令
        /// </summary>
        private Response HandleKillNetworkItem(byte[] payload)
        {
            var request = SerializerUtils.Deserialize<KillTcpConnection>(payload);
            CloseTcpConnectionHandler(request);
            return Response.Ok();
        }

        /// <summary>
        /// 处理获取系统信息命令
        /// </summary>
        private Response HandleGetSystemInfo()
        {
            var systemInfo = GetSystemInfos();
            return Response.Ok(systemInfo);
        }

        #endregion

        #region 进程管理功能

        /// <summary>
        /// 异步获取本地进程列表（性能优化版本）
        /// </summary>
        /// <returns>进程信息列表</returns>
        private async Task<List<ProcessInformation>> GetLocalProcessListAsync()
        {
            var processes = Process.GetProcesses();
            return processes.Select(process => GetProcessInfoAsync(process)).ToList();
        }

        /// <summary>
        /// 异步获取单个进程信息
        /// </summary>
        /// <param name="process">进程对象</param>
        /// <param name="userInfoMap">用户信息映射</param>
        /// <returns>进程信息</returns>
        private ProcessInformation GetProcessInfoAsync(Process process)
        {

            var processInfo = new ProcessInformation
            {
                ProcessId = process.Id,
                ProcessName = process.ProcessName ?? "Unknown"
            };

            // 安全获取窗口信息
            try
            {
                processInfo.WindowHandler = process.MainWindowHandle.ToInt32();
                processInfo.WindowName = process.MainWindowTitle ?? string.Empty;
            }
            catch
            {
                processInfo.WindowHandler = 0;
                processInfo.WindowName = string.Empty;
            }

            // 安全获取会话和线程信息
            try
            {
                processInfo.SessionId = process.SessionId;
                processInfo.Threads = process.Threads.Count;
                processInfo.WorkingSet64 = process.WorkingSet64;
            }
            catch
            {
                processInfo.SessionId = -1;
                processInfo.Threads = 0;
                processInfo.WorkingSet64 = 0;
            }

            // 并行获取路径和用户信息
            //var pathTask = GetProcessPathAsync(process);
            //var userTask = GetProcessUserOptimizedAsync(process, userInfoMap);

            //await Task.WhenAll(pathTask, userTask);
            try
            {
                processInfo.LocalPath = "none";
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    processInfo.LocalPath = process.MainModule?.FileName ?? "none";
            }
            catch (Exception)
            {

            }


            processInfo.User = process.MachineName;

            return processInfo;

        }

        /// <summary>
        /// 批量结束指定的进程
        /// </summary>
        /// <param name="request">结束进程请求</param>
        private void KillProcesses(KillProcessRequest request)
        {
            if (request.ProcessIds == null || request.ProcessIds.Count == 0)
            {
                Console.WriteLine("[KillProcesses] Invalid request or empty process IDs");
                return;
            }

            Parallel.ForEach(request.ProcessIds, processId =>
            {
                try
                {
                    using var process = Process.GetProcessById(processId);
                    if (process != null && !process.HasExited)
                    {
                        process.Kill();
                        Console.WriteLine($"[KillProcesses] Successfully killed process: {processId}");
                    }
                }
                catch (ArgumentException)
                {
                    Console.WriteLine($"[KillProcesses] Process {processId} not found or already exited");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[KillProcesses] Failed to kill process {processId}: {ex.Message}");
                }
            });
        }

        #endregion
        #region 系统信息获取

        /// <summary>
        /// 获取完整的系统信息
        /// </summary>
        /// <returns>系统信息响应对象</returns>
        public SystemInformationResponse GetSystemInfos()
        {
            GeoLocationHelper.Initialize();

            var infos = new List<SystemInfoItem>();

            // 添加系统基本信息
            AddSystemBasicInfo(infos);

            // 添加网络信息
            AddNetworkInfo(infos);

            // 添加服务端信息
            AddServerInfo(infos);

            return new SystemInformationResponse
            {
                IsOK = true,
                SystemInfoItems = infos
            };
        }

        /// <summary>
        /// 添加系统基本信息
        /// </summary>
        /// <param name="infos">信息列表</param>
        private void AddSystemBasicInfo(List<SystemInfoItem> infos)
        {
            infos.Add(new SystemInfoItem { ItemName = "//系统信息", Value = string.Empty });

            infos.Add(new SystemInfoItem
            {
                ItemName = "CPU_速度",
                Value = $"{Environment.ProcessorCount}核"
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "CPU_信息",
                Value = DeviceInfo.CpuName
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "系统版本",
                Value = DeviceInfo.OSName
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "系统名称",
                Value = Environment.MachineName
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "登录账户",
                Value = Environment.UserName
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "系统内存",
                Value = $"{DeviceInfo.GetMyMemorySize / 1024 / 1024}MB"
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "系统已启动时间",
                Value = $"{Environment.TickCount / 3600000d:F1}时"
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "系统版本号",
                Value = Environment.Version.ToString()
            });
        }

        /// <summary>
        /// 添加网络信息
        /// </summary>
        /// <param name="infos">信息列表</param>
        private void AddNetworkInfo(List<SystemInfoItem> infos)
        {
            infos.Add(new SystemInfoItem
            {
                ItemName = "LAN IP",
                Value = DeviceInfo.GetLocalIPv4()
            });

            try
            {
                infos.Add(new SystemInfoItem
                {
                    ItemName = "WAN IP",
                    Value = GeoLocationHelper.GeoInfo.Ip
                });

                infos.Add(new SystemInfoItem
                {
                    ItemName = "国家",
                    Value = GeoLocationHelper.GeoInfo.Country
                });

                infos.Add(new SystemInfoItem
                {
                    ItemName = "ISP",
                    Value = GeoLocationHelper.GeoInfo.Isp
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[AddNetworkInfo] Failed to get geo info: {ex.Message}");
            }
        }

        /// <summary>
        /// 添加服务端信息
        /// </summary>
        /// <param name="infos">信息列表</param>
        private void AddServerInfo(List<SystemInfoItem> infos)
        {
            // 分隔符
            infos.Add(new SystemInfoItem { ItemName = string.Empty, Value = string.Empty });
            infos.Add(new SystemInfoItem { ItemName = "//服务端信息", Value = string.Empty });

            infos.Add(new SystemInfoItem
            {
                ItemName = "上线类型",
                Value = _slaveConfig.Host
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "上线端口",
                Value = _slaveConfig.Port.ToString()
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "安装方式",
                Value = GetInstallationType()
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "服务名称",
                Value = $"{_slaveConfig.ServiceDisplay}({_slaveConfig.ServiceName})"
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "服务描述",
                Value = _slaveConfig.ServiceDescribe
            });

            var executePath = ProcessHelper.GetExecutablePath();
            var root = !string.IsNullOrWhiteSpace(executePath)
                ? Path.GetDirectoryName(executePath)
                : string.Empty;

            infos.Add(new SystemInfoItem
            {
                ItemName = "运行目录",
                Value = root
            });

            infos.Add(new SystemInfoItem
            {
                ItemName = "安全软件",
                Value = DeviceInfo.GetAntivirus()
            });
        }

        #endregion

        #region TCP 连接管理

        /// <summary>
        /// 异步获取TCP连接列表（性能优化版本）
        /// </summary>
        /// <returns>TCP连接项数组</returns>
        private async Task<TcpConnectionItem[]> GetTcpConnectionListOptimizedAsync()
        {

            TcpConnectionItem[] newConnections = RuntimeInformation.IsOSPlatform(OSPlatform.Windows)
                ? await GetTcpConnectionListWindowsAsync()
                : await GetTcpConnectionListUnixOptimizedAsync();

            return newConnections;
        }

        /// <summary>
        /// Windows平台异步获取TCP连接
        /// </summary>
        /// <returns>TCP连接数组</returns>
        private async Task<TcpConnectionItem[]> GetTcpConnectionListWindowsAsync()
        {
            return await Task.Run(() =>
            {
                var table = GetTable();
                if (table == null)
                    return Array.Empty<TcpConnectionItem>();

                var connections = new TcpConnectionItem[table.Length];
                var processCache = new ConcurrentDictionary<uint, string>();

                Parallel.For(0, table.Length, i =>
                {
                    var processName = processCache.GetOrAdd(table[i].owningPid, pid =>
                    {
                        try
                        {
                            using var process = Process.GetProcessById((int)pid);
                            return process.ProcessName;
                        }
                        catch
                        {
                            return $"PID: {pid}";
                        }
                    });

                    connections[i] = new TcpConnectionItem
                    {
                        ProcessName = processName,
                        LocalAddress = table[i].LocalAddress.ToString(),
                        LocalPort = table[i].LocalPort.ToString(),
                        RemoteAddress = table[i].RemoteAddress.ToString(),
                        RemotePort = table[i].RemotePort.ToString(),
                        State = (TcpConnectionState)table[i].state
                    };
                });

                return connections;
            });
        }

        /// <summary>
        /// Unix平台优化的TCP连接获取
        /// </summary>
        /// <returns>TCP连接数组</returns>
        private async Task<TcpConnectionItem[]> GetTcpConnectionListUnixOptimizedAsync()
        {
            try
            {
                // 并行获取所有网络文件
                var tasks = new[]
                {
                    ParseNetworkFileAsync("/proc/net/tcp", "TCP"),
                    ParseNetworkFileAsync("/proc/net/tcp6", "TCP6"),
                    ParseNetworkFileAsync("/proc/net/udp", "UDP"),
                    ParseNetworkFileAsync("/proc/net/udp6", "UDP6")
                };

                var allConnections = await Task.WhenAll(tasks);
                var connections = allConnections.SelectMany(c => c).ToList();

                return connections.ToArray();
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetTcpConnectionListUnixOptimized] ERROR: {ex.Message}");
                return Array.Empty<TcpConnectionItem>();
            }
        }

        /// <summary>
        /// 关闭 TCP 连接（仅 Windows）
        /// </summary>
        /// <param name="kills">要关闭的连接列表</param>
        /// <remarks>需要管理员权限才能成功关闭连接，Linux/macOS 暂不支持</remarks>
        public void CloseTcpConnectionHandler(KillTcpConnection kills)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Console.WriteLine("[CloseTcpConnectionHandler] TCP connection closing is only supported on Windows");
                return;
            }

            var table = GetTable();
            if (table == null)
                return;

            foreach (var packet in kills.Kills)
            {
                for (var i = 0; i < table.Length; i++)
                {
                    if (IsConnectionMatch(packet, table[i]))
                    {
                        CloseConnection(table[i]);
                    }
                }
            }
        }

        /// <summary>
        /// 检查连接是否匹配
        /// </summary>
        /// <param name="packet">要关闭的连接信息</param>
        /// <param name="tableEntry">表中的连接条目</param>
        /// <returns>是否匹配</returns>
        private bool IsConnectionMatch(dynamic packet, MibTcprowOwnerPid tableEntry)
        {
            return packet.LocalAddress == tableEntry.LocalAddress.ToString() &&
                   packet.LocalPort == tableEntry.LocalPort.ToString() &&
                   packet.RemoteAddress == tableEntry.RemoteAddress.ToString() &&
                   packet.RemotePort == tableEntry.RemotePort.ToString();
        }

        /// <summary>
        /// 关闭单个连接
        /// </summary>
        /// <param name="connection">连接信息</param>
        private void CloseConnection(MibTcprowOwnerPid connection)
        {
            connection.state = 12; // 12 = Delete_TCB
            var ptr = Marshal.AllocCoTaskMem(Marshal.SizeOf(connection));
            try
            {
                Marshal.StructureToPtr(connection, ptr, false);
                var result = SetTcpEntry(ptr);
                Console.WriteLine($"[CloseConnection] Close connection result: {result}");
            }
            finally
            {
                Marshal.FreeCoTaskMem(ptr);
            }
        }

        #endregion

        #region 窗口管理功能

        /// <summary>
        /// 获取窗口列表（跨平台）
        /// </summary>
        /// <returns>窗口信息列表</returns>
        private List<WindowInformation> GetWindowsList()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                return GetWindowsListWindows();
            }

            // Linux/macOS 暂不支持窗口枚举
            Console.WriteLine("[GetWindowsList] Window enumeration is only supported on Windows");
            return new List<WindowInformation>();
        }

        /// <summary>
        /// 关闭窗口（跨平台，批量）
        /// </summary>
        /// <param name="request">关闭窗口请求</param>
        private void CloseWindow(CloseWindowRequest request)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Console.WriteLine("[CloseWindow] Window closing is only supported on Windows");
                return;
            }

            if (request.WindowHandles == null)
            {
                Console.WriteLine("[CloseWindow] Invalid request or window handles");
                return;
            }

            Parallel.ForEach(request.WindowHandles, windowHandle =>
            {
                CloseWindowWindows(new IntPtr(windowHandle));
            });
        }

        /// <summary>
        /// 设置窗口状态（跨平台）
        /// </summary>
        /// <param name="input">窗口状态设置请求</param>
        private void SetWindowState(SetWindowStateRequest input)
        {
            if (!RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                Console.WriteLine("[SetWindowState] Window state control is only supported on Windows");
                return;
            }

            if (input.Handlers == null)
            {
                Console.WriteLine("[SetWindowState] Invalid request or handlers");
                return;
            }

            SetWindowStateWindows(input);
        }

        /// <summary>
        /// Windows 平台设置窗口状态
        /// </summary>
        /// <param name="input">窗口状态请求</param>
        private void SetWindowStateWindows(SetWindowStateRequest input)
        {
            var command = input.State == 0 ? SC_MINIMIZE : SC_MAXIMIZE;

            Parallel.ForEach(input.Handlers, handler =>
            {
                try
                {
                    PostMessage(new IntPtr(handler), WM_SYSCOMMAND, command, 0);
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[SetWindowStateWindows] Failed to set window state for {handler}: {ex.Message}");
                }
            });
        }

        #endregion

        #region 跨平台辅助方法

        /// <summary>
        /// 获取安装方式（跨平台）
        /// </summary>
        /// <returns>安装方式描述</returns>
        private string GetInstallationType()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return GetWindowsInstallationType();
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    return GetLinuxInstallationType();
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    return GetMacOSInstallationType();
                }

                return "未知平台";
            }
            catch (Exception ex)
            {
                return $"检测失败: {ex.Message}";
            }
        }

        /// <summary>
        /// 获取Windows安装方式
        /// </summary>
        /// <returns>安装方式</returns>
        private string GetWindowsInstallationType()
        {
            var process = Process.GetCurrentProcess();
            return process.SessionId == 0 ? "服务启动" : "绿色/注册表启动";
        }

        /// <summary>
        /// 获取Linux安装方式
        /// </summary>
        /// <returns>安装方式</returns>
        private string GetLinuxInstallationType()
        {
            var ppid = GetParentProcessId();
            return ppid == 1 ? "systemd 服务启动" : "用户启动/自启动";
        }

        /// <summary>
        /// 获取macOS安装方式
        /// </summary>
        /// <returns>安装方式</returns>
        private string GetMacOSInstallationType()
        {
            var ppid = GetParentProcessId();
            return ppid == 1 ? "launchd 服务启动" : "用户启动/自启动";
        }

        /// <summary>
        /// 获取父进程 ID（Linux/macOS）
        /// </summary>
        /// <returns>父进程ID，失败返回-1</returns>
        private int GetParentProcessId()
        {
            try
            {
                var pid = Process.GetCurrentProcess().Id;
                var statusFile = $"/proc/{pid}/status";

                if (!File.Exists(statusFile))
                    return -1;

                var lines = File.ReadAllLines(statusFile);
                foreach (var line in lines)
                {
                    if (line.StartsWith("PPid:"))
                    {
                        var parts = line.Split(new[] { '\t', ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length > 1 && int.TryParse(parts[1], out var ppid))
                            return ppid;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetParentProcessId] Error: {ex.Message}");
            }

            return -1;
        }

        #endregion


        #region Unix 网络连接解析

        /// <summary>
        /// 异步解析网络文件（性能优化版本）
        /// </summary>
        /// <param name="filePath">网络文件路径</param>
        /// <param name="protocol">协议类型</param>
        /// <returns>连接信息列表</returns>
        private async Task<List<TcpConnectionItem>> ParseNetworkFileAsync(string filePath, string protocol)
        {
            var connections = new List<TcpConnectionItem>();

            if (!File.Exists(filePath))
                return connections;

            try
            {
                var lines = await File.ReadAllLinesAsync(filePath);
                var tasks = new List<Task<TcpConnectionItem?>>();

                for (int i = 1; i < lines.Length; i++) // 跳过标题行
                {
                    var line = lines[i];
                    tasks.Add(Task.Run(() => ParseNetworkLine(line, protocol)));
                }

                var results = await Task.WhenAll(tasks);
                connections.AddRange(results.Where(c => c.HasValue).Select(c => c.Value));
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ParseNetworkFileAsync] Error reading {filePath}: {ex.Message}");
            }

            return connections;
        }

        /// <summary>
        /// 解析单行网络连接信息
        /// </summary>
        /// <param name="line">网络文件中的一行</param>
        /// <param name="protocol">协议类型</param>
        /// <returns>连接信息，解析失败返回null</returns>
        private TcpConnectionItem? ParseNetworkLine(string line, string protocol)
        {
            if (string.IsNullOrWhiteSpace(line))
                return null;

            var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length < 10)
                return null;

            try
            {
                // 解析本地地址和端口
                var localParts = parts[1].Split(':');
                if (localParts.Length < 2)
                    return null;

                var localAddr = ParseHexAddress(localParts[0]);
                var localPort = Convert.ToInt32(localParts[1], 16);

                // 解析远程地址和端口
                var remoteParts = parts[2].Split(':');
                if (remoteParts.Length < 2)
                    return null;

                var remoteAddr = ParseHexAddress(remoteParts[0]);
                var remotePort = Convert.ToInt32(remoteParts[1], 16);

                // 解析状态
                var state = Convert.ToInt32(parts[3], 16);

                // 解析inode
                var inode = parts[9];
                var processName = GetProcessNameByInode(inode);

                return new TcpConnectionItem
                {
                    ProcessName = processName ?? "Unknown",
                    LocalAddress = localAddr ?? "0.0.0.0",
                    LocalPort = localPort.ToString(),
                    RemoteAddress = remoteAddr ?? "0.0.0.0",
                    RemotePort = remotePort.ToString(),
                    State = protocol.StartsWith("TCP") ? MapLinuxTcpState(state) : TcpConnectionState.Established,
                    Inode = inode ?? string.Empty
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ParseNetworkLine] Error parsing line: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 解析十六进制地址（支持IPv6）
        /// </summary>
        /// <param name="hexAddr">十六进制地址字符串</param>
        /// <returns>IP地址字符串</returns>
        private string ParseHexAddress(string hexAddr)
        {
            try
            {
                if (hexAddr.Length == 8) // IPv4
                {
                    return ParseIPv4Address(hexAddr);
                }
                else if (hexAddr.Length == 32) // IPv6
                {
                    return ParseIPv6Address(hexAddr);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ParseHexAddress] Error parsing {hexAddr}: {ex.Message}");
            }

            return hexAddr.Length == 32 ? "::" : "0.0.0.0";
        }

        /// <summary>
        /// 解析IPv4地址
        /// </summary>
        /// <param name="hexAddr">十六进制IPv4地址</param>
        /// <returns>IPv4地址字符串</returns>
        private string ParseIPv4Address(string hexAddr)
        {
            var bytes = new byte[4];
            for (int i = 0; i < 4; i++)
            {
                bytes[i] = Convert.ToByte(hexAddr.Substring(i * 2, 2), 16);
            }
            Array.Reverse(bytes);
            return new IPAddress(bytes).ToString();
        }

        /// <summary>
        /// 解析IPv6地址
        /// </summary>
        /// <param name="hexAddr">十六进制IPv6地址</param>
        /// <returns>IPv6地址字符串</returns>
        private string ParseIPv6Address(string hexAddr)
        {
            var bytes = new byte[16];
            for (int i = 0; i < 16; i++)
            {
                bytes[i] = Convert.ToByte(hexAddr.Substring(i * 2, 2), 16);
            }

            // IPv6地址需要按4字节组进行字节序转换
            for (int i = 0; i < 16; i += 4)
            {
                Array.Reverse(bytes, i, 4);
            }

            return new IPAddress(bytes).ToString();
        }

        /// <summary>
        /// 通过 inode 获取进程名称（优化版本）
        /// </summary>
        /// <param name="inode">inode值</param>
        /// <returns>进程名称</returns>
        private string GetProcessNameByInode(string inode)
        {
            if (string.IsNullOrEmpty(inode) || inode == "0")
                return "Unknown";

            try
            {
                // 方法1: 使用ss命令（推荐）
                var processName = GetProcessNameBySS(inode);
                if (!string.IsNullOrEmpty(processName))
                    return processName;

                // 方法2: 使用lsof命令（备选）
                processName = GetProcessNameByLsof(inode);
                if (!string.IsNullOrEmpty(processName))
                    return processName;

                // 方法3: 遍历/proc（最后备选，性能较差）
                return GetProcessNameByProcScan(inode);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetProcessNameByInode] Error for inode {inode}: {ex.Message}");
                return "Unknown";
            }
        }

        /// <summary>
        /// 使用ss命令获取进程名称
        /// </summary>
        /// <param name="inode">inode值</param>
        /// <returns>进程名称</returns>
        private string GetProcessNameBySS(string inode)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "ss",
                    Arguments = "-tulpn",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process != null)
                {
                    var output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();

                    var lines = output.Split('\n');
                    foreach (var line in lines)
                    {
                        if (line.Contains($"ino:{inode}"))
                        {
                            // 解析ss输出格式: users:(("process_name",pid=1234,fd=5))
                            var match = System.Text.RegularExpressions.Regex.Match(line, @"users:\(\(""([^""]+)""");
                            if (match.Success)
                                return match.Groups[1].Value;
                        }
                    }
                }
            }
            catch { }
            return string.Empty;
        }

        /// <summary>
        /// 使用lsof命令获取进程名称
        /// </summary>
        /// <param name="inode">inode值</param>
        /// <returns>进程名称</returns>
        private string GetProcessNameByLsof(string inode)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "lsof",
                    Arguments = $"-i -P -n",
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process != null)
                {
                    var output = process.StandardOutput.ReadToEnd();
                    process.WaitForExit();

                    // lsof输出解析比较复杂，这里简化处理
                    // 实际使用中可能需要更精确的解析
                }
            }
            catch { }
            return string.Empty;
        }

        /// <summary>
        /// 通过扫描/proc获取进程名称（性能较差的备选方案）
        /// </summary>
        /// <param name="inode">inode值</param>
        /// <returns>进程名称</returns>
        private string GetProcessNameByProcScan(string inode)
        {
            try
            {
                var processes = Process.GetProcesses();
                foreach (var proc in processes)
                {
                    try
                    {
                        var fdDir = $"/proc/{proc.Id}/fd";
                        if (!Directory.Exists(fdDir) || !CanAccessProcess(proc.Id))
                            continue;

                        var files = Directory.GetFiles(fdDir);
                        foreach (var file in files)
                        {
                            try
                            {
                                var linkTarget = GetSymbolicLinkTarget(file);
                                if (linkTarget.Contains($"socket:[{inode}]"))
                                    return proc.ProcessName;
                            }
                            catch { }
                        }
                    }
                    catch { }
                }
            }
            catch { }
            return "Unknown";
        }

        /// <summary>
        /// 检查是否可以访问进程信息
        /// </summary>
        /// <param name="processId">进程ID</param>
        /// <returns>是否可访问</returns>
        private bool CanAccessProcess(int processId)
        {
            try
            {
                var statusFile = $"/proc/{processId}/status";
                return File.Exists(statusFile);
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// 获取符号链接目标
        /// </summary>
        /// <param name="linkPath">链接路径</param>
        /// <returns>目标路径</returns>
        private string GetSymbolicLinkTarget(string linkPath)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = "readlink",
                    Arguments = linkPath,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    CreateNoWindow = true
                };

                using var process = Process.Start(startInfo);
                if (process != null)
                {
                    var result = process.StandardOutput.ReadToEnd().Trim();
                    process.WaitForExit();
                    return result;
                }
            }
            catch { }
            return string.Empty;
        }

        /// <summary>
        /// 映射 Linux TCP 状态
        /// </summary>
        /// <param name="state">Linux状态值</param>
        /// <returns>TCP连接状态</returns>
        private TcpConnectionState MapLinuxTcpState(int state)
        {
            return state switch
            {
                0x01 => TcpConnectionState.Established,
                0x02 => TcpConnectionState.SYN_Sent,
                0x03 => TcpConnectionState.Syn_Recieved,
                0x04 => TcpConnectionState.Finish_Wait_1,
                0x05 => TcpConnectionState.Finish_Wait_2,
                0x06 => TcpConnectionState.Time_Wait,
                0x07 => TcpConnectionState.Closed,
                0x08 => TcpConnectionState.Closed_Wait,
                0x09 => TcpConnectionState.Last_ACK,
                0x0A => TcpConnectionState.Listening,
                0x0B => TcpConnectionState.Closing,
                _ => TcpConnectionState.Closed
            };
        }

        #endregion

        #region Windows 窗口管理实现

        /// <summary>
        /// Windows 平台获取窗口列表
        /// </summary>
        /// <returns>窗口信息列表</returns>
        private List<WindowInformation> GetWindowsListWindows()
        {
            var windows = new List<WindowInformation>();

            EnumWindows((hWnd, lParam) =>
            {
                if (IsWindowVisible(hWnd))
                {
                    var windowInfo = CreateWindowInformation(hWnd);
                    if (windowInfo is { } info)
                    {
                        windows.Add(info);
                    }
                }
                return true; // 继续枚举
            }, IntPtr.Zero);

            return windows;
        }

        /// <summary>
        /// 创建窗口信息对象
        /// </summary>
        /// <param name="hWnd">窗口句柄</param>
        /// <returns>窗口信息，失败返回null</returns>
        private WindowInformation? CreateWindowInformation(IntPtr hWnd)
        {
            try
            {
                int length = GetWindowTextLength(hWnd);
                if (length <= 0)
                    return null;

                var sb = new StringBuilder(length + 1);
                GetWindowText(hWnd, sb, sb.Capacity);
                var title = sb.ToString();

                if (string.IsNullOrWhiteSpace(title))
                    return null;

                GetWindowThreadProcessId(hWnd, out uint processId);

                // 获取窗口类名
                var classNameBuilder = new StringBuilder(256);
                GetClassName(hWnd, classNameBuilder, classNameBuilder.Capacity);
                var className = classNameBuilder.ToString();

                // 获取窗口位置和大小
                GetWindowRect(hWnd, out RECT rect);
                int x = rect.Left;
                int y = rect.Top;
                int width = rect.Right - rect.Left;
                int height = rect.Bottom - rect.Top;

                // 获取窗口状态
                WINDOWPLACEMENT placement = new WINDOWPLACEMENT();
                placement.length = Marshal.SizeOf(placement);
                GetWindowPlacement(hWnd, ref placement);
                int windowState = GetWindowStateFromPlacement(placement);

                // 获取进程信息
                var (processName, processPath) = GetProcessInfoForWindow((int)processId);

                return new WindowInformation
                {
                    WindowHandle = (int)hWnd,
                    WindowTitle = title,
                    ClassName = className,
                    ProcessId = (int)processId,
                    ProcessName = processName,
                    ProcessPath = processPath,
                    IsVisible = true,
                    X = x,
                    Y = y,
                    Width = width,
                    Height = height,
                    WindowState = windowState
                };
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CreateWindowInformation] Error for window {hWnd}: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 从窗口放置信息获取窗口状态
        /// </summary>
        /// <param name="placement">窗口放置信息</param>
        /// <returns>窗口状态</returns>
        private int GetWindowStateFromPlacement(WINDOWPLACEMENT placement)
        {
            return placement.showCmd switch
            {
                SW_SHOWMINIMIZED => 1, // 最小化
                SW_SHOWMAXIMIZED => 2, // 最大化
                _ => 0 // 正常
            };
        }

        /// <summary>
        /// 获取窗口对应的进程信息
        /// </summary>
        /// <param name="processId">进程ID</param>
        /// <returns>进程名称和路径</returns>
        private (string processName, string processPath) GetProcessInfoForWindow(int processId)
        {
            try
            {
                using var process = Process.GetProcessById(processId);
                string processPath = string.Empty;
                try
                {
                    processPath = process.MainModule?.FileName ?? string.Empty;
                }
                catch { }

                return (process.ProcessName, processPath);
            }
            catch
            {
                return ("Unknown", string.Empty);
            }
        }

        /// <summary>
        /// Windows 平台关闭窗口
        /// </summary>
        /// <param name="windowHandle">窗口句柄</param>
        private void CloseWindowWindows(IntPtr windowHandle)
        {
            try
            {
                PostMessage(windowHandle, WM_CLOSE, 0, 0);
                Console.WriteLine($"[CloseWindowWindows] Sent WM_CLOSE to window {windowHandle}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CloseWindowWindows] Failed to close window: {ex.Message}");
            }
        }

        #endregion

        #region Windows API 声明

        /// <summary>发送窗口消息</summary>
        [DllImport("user32.dll", EntryPoint = "PostMessage")]
        private static extern int PostMessage(IntPtr hwnd, int wMsg, int wParam, int lParam);

        /// <summary>枚举窗口回调委托</summary>
        private delegate bool EnumWindowsProc(IntPtr hWnd, IntPtr lParam);

        /// <summary>枚举所有顶层窗口</summary>
        [DllImport("user32.dll")]
        private static extern bool EnumWindows(EnumWindowsProc lpEnumFunc, IntPtr lParam);

        /// <summary>获取窗口标题</summary>
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetWindowText(IntPtr hWnd, StringBuilder lpString, int nMaxCount);

        /// <summary>获取窗口标题长度</summary>
        [DllImport("user32.dll")]
        private static extern int GetWindowTextLength(IntPtr hWnd);

        /// <summary>获取窗口所属进程ID</summary>
        [DllImport("user32.dll")]
        private static extern uint GetWindowThreadProcessId(IntPtr hWnd, out uint lpdwProcessId);

        /// <summary>判断窗口是否可见</summary>
        [DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr hWnd);

        /// <summary>获取窗口类名</summary>
        [DllImport("user32.dll", CharSet = CharSet.Unicode)]
        private static extern int GetClassName(IntPtr hWnd, StringBuilder lpClassName, int nMaxCount);

        /// <summary>获取窗口矩形区域</summary>
        [DllImport("user32.dll")]
        private static extern bool GetWindowRect(IntPtr hWnd, out RECT lpRect);

        /// <summary>获取窗口放置信息</summary>
        [DllImport("user32.dll")]
        private static extern bool GetWindowPlacement(IntPtr hWnd, ref WINDOWPLACEMENT lpwndpl);

        /// <summary>获取扩展 TCP 连接表</summary>
        [DllImport("iphlpapi.dll", SetLastError = true)]
        private static extern uint GetExtendedTcpTable(
            IntPtr pTcpTable,
            ref int dwOutBufLen,
            bool sort,
            int ipVersion,
            TcpTableClass tblClass,
            uint reserved = 0);

        /// <summary>设置 TCP 连接状态</summary>
        [DllImport("iphlpapi.dll")]
        private static extern int SetTcpEntry(IntPtr pTcprow);

        #endregion

        #region Windows API 结构体

        /// <summary>窗口矩形结构</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct RECT
        {
            public int Left;
            public int Top;
            public int Right;
            public int Bottom;
        }

        /// <summary>窗口放置信息结构</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct WINDOWPLACEMENT
        {
            public int length;
            public int flags;
            public int showCmd;
            public System.Drawing.Point ptMinPosition;
            public System.Drawing.Point ptMaxPosition;
            public RECT rcNormalPosition;
        }

        /// <summary>TCP 连接行结构（包含进程 ID）</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct MibTcprowOwnerPid
        {
            public uint state;
            public uint localAddr;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public byte[] localPort;
            public uint remoteAddr;
            [MarshalAs(UnmanagedType.ByValArray, SizeConst = 4)] public byte[] remotePort;
            public uint owningPid;

            public IPAddress LocalAddress => new IPAddress(localAddr);
            public ushort LocalPort => BitConverter.ToUInt16(new byte[2] { localPort[1], localPort[0] }, 0);
            public IPAddress RemoteAddress => new IPAddress(remoteAddr);
            public ushort RemotePort => BitConverter.ToUInt16(new byte[2] { remotePort[1], remotePort[0] }, 0);
        }

        /// <summary>TCP 连接表结构</summary>
        [StructLayout(LayoutKind.Sequential)]
        private struct MibTcptableOwnerPid
        {
            public uint dwNumEntries;
            private readonly MibTcprowOwnerPid table;
        }

        /// <summary>TCP 表类型枚举</summary>
        private enum TcpTableClass
        {
            TcpTableBasicListener,
            TcpTableBasicConnections,
            TcpTableBasicAll,
            TcpTableOwnerPidListener,
            TcpTableOwnerPidConnections,
            TcpTableOwnerPidAll,
            TcpTableOwnerModuleListener,
            TcpTableOwnerModuleConnections,
            TcpTableOwnerModuleAll
        }

        #endregion

        #region Windows TCP 连接管理

        /// <summary>
        /// 获取 TCP 连接表（Windows）
        /// </summary>
        /// <returns>TCP 连接表数组</returns>
        private static MibTcprowOwnerPid[] GetTable()
        {
            MibTcprowOwnerPid[] tTable;
            var afInet = 2;
            var buffSize = 0;
            var ret = GetExtendedTcpTable(IntPtr.Zero, ref buffSize, true, afInet, TcpTableClass.TcpTableOwnerPidAll);
            var buffTable = Marshal.AllocHGlobal(buffSize);
            try
            {
                ret = GetExtendedTcpTable(buffTable, ref buffSize, true, afInet, TcpTableClass.TcpTableOwnerPidAll);
                if (ret != 0)
                    return null;

                var tab = (MibTcptableOwnerPid)Marshal.PtrToStructure(buffTable, typeof(MibTcptableOwnerPid));
                var rowPtr = (IntPtr)((long)buffTable + Marshal.SizeOf(tab.dwNumEntries));
                tTable = new MibTcprowOwnerPid[tab.dwNumEntries];

                for (var i = 0; i < tab.dwNumEntries; i++)
                {
                    var tcpRow = (MibTcprowOwnerPid)Marshal.PtrToStructure(rowPtr, typeof(MibTcprowOwnerPid));
                    tTable[i] = tcpRow;
                    rowPtr = (IntPtr)((long)rowPtr + Marshal.SizeOf(tcpRow));
                }
            }
            finally
            {
                Marshal.FreeHGlobal(buffTable);
            }
            return tTable;
        }

        #endregion
    }
}