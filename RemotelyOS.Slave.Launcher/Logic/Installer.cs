using Microsoft.Win32;
using RemotelyOS.Client.Core;
using RemotelyOS.Shared;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Slave.Launcher.Helpers
{
    /// <summary>
    /// 程序卸载器（跨平台）
    /// </summary>
    /// <remarks>
    /// 支持 Windows、Linux、macOS 平台的程序卸载
    /// 包括：
    /// - 结束所有相关进程
    /// - 删除程序文件
    /// - 删除配置文件
    /// - 删除服务
    /// - 清理注册表/配置存储
    /// - 删除自启动项
    /// </remarks>
    public class Installer
    {
        /// <summary>
        /// 服务名称（向后兼容）
        /// </summary>
        [Obsolete("请使用 Uninstall(SlaveConfig) 方法")]
        public static string svcName { get; set; }

        /// <summary>
        /// 卸载程序（跨平台 - 智能模式）
        /// </summary>
        /// <param name="config">配置对象，用于智能判断卸载内容</param>
        /// <remarks>
        /// 执行流程：
        /// 1. 根据配置判断安装方式（服务/自启动）
        /// 2. 结束所有同名进程
        /// 3. 执行智能自删除脚本
        /// 4. 退出当前进程
        /// 
        /// 智能卸载特性：
        /// - 根据 Extends 判断是否删除服务
        /// - 根据 ServiceName 确定服务名称
        /// - 根据 FileRoot 确定安装目录
        /// - 根据安装方式清理对应的自启动项
        /// </remarks>
        public static void Uninstall(SlaveConfig? config = null)
        {
            try
            {
                Console.WriteLine("[Uninstall] Starting intelligent uninstall process...");
                
                // 打印配置信息
                if (config.HasValue)
                {
                    Console.WriteLine($"[Uninstall] Service Name: {config.Value.ServiceName}");
                    Console.WriteLine($"[Uninstall] File Root: {config.Value.FileRoot}");
                    Console.WriteLine($"[Uninstall] Extends: {string.Join(", ", config.Value.Extends ?? Array.Empty<string>())}");
                }
                else
                {
                    Console.WriteLine("[Uninstall] No config provided, using default uninstall");
                }
                
                // 1. 结束所有同名进程（除了当前进程）
                KillOtherInstances();
                
                // 2. 执行智能自删除
                BeginKillSelf(config);
                
                // 3. 退出当前进程
                Environment.Exit(0);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Uninstall] ERROR: {ex.Message}");
                Environment.Exit(1);
            }
        }

        /// <summary>
        /// 结束所有同名进程（除了当前进程）
        /// </summary>
        private static void KillOtherInstances()
        {
            try
            {
                var currentPs = Process.GetCurrentProcess();
                var processName = currentPs.ProcessName;
                
                Console.WriteLine($"[KillOtherInstances] Current process: {processName} (PID: {currentPs.Id})");
                
                foreach (var ps in Process.GetProcesses())
                {
                    if (ps.ProcessName == processName && ps.Id != currentPs.Id)
                    {
                        try
                        {
                            Console.WriteLine($"[KillOtherInstances] Killing process: {ps.ProcessName} (PID: {ps.Id})");
                            ps.Kill();
                            ps.WaitForExit(5000); // 等待最多5秒
                        }
                        catch (Exception ex)
                        {
                            Console.WriteLine($"[KillOtherInstances] Failed to kill PID {ps.Id}: {ex.Message}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[KillOtherInstances] ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// 开始自删除流程（跨平台）
        /// </summary>
        /// <param name="config">配置对象</param>
        private static void BeginKillSelf(SlaveConfig? config)
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                BeginKillSelfWindows(config);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                BeginKillSelfLinux(config);
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                BeginKillSelfMacOS(config);
            }
            else
            {
                Console.WriteLine("[BeginKillSelf] Unsupported platform");
            }
        }

        /// <summary>
        /// Windows 平台自删除
        /// </summary>
        /// <param name="config">配置对象</param>
        private static void BeginKillSelfWindows(SlaveConfig? config)
        {
            try
            {
                var execute = ProcessHelper.GetExecutablePath();
                var currentDir = Path.GetDirectoryName(execute);
                string vBatFile = Path.Combine(currentDir, "uninstall.bat");
                
                Console.WriteLine($"[BeginKillSelfWindows] Creating uninstall script: {vBatFile}");
                
                // 智能判断安装方式
                bool isServiceInstall = config.HasValue && 
                    config.Value.Extends != null && 
                    config.Value.Extends.Contains("服务安装");
                bool isRegistryInstall = config.HasValue && 
                    config.Value.Extends != null && 
                    config.Value.Extends.Contains("注册表安装");
                string serviceName = config?.ServiceName ?? svcName ?? "RemotelyOSClient";
                
                Console.WriteLine($"[BeginKillSelfWindows] Install type - Service: {isServiceInstall}, Registry: {isRegistryInstall}");
                Console.WriteLine($"[BeginKillSelfWindows] Service name: {serviceName}");
                
                // 创建批处理文件
                Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
                using (StreamWriter vStreamWriter = new StreamWriter(vBatFile, false, Encoding.GetEncoding("GB2312")))
                {
                    var processName = Process.GetCurrentProcess().ProcessName;
                    vStreamWriter.Write(
                        "@echo off" + Environment.NewLine +
                        "echo ========================================" + Environment.NewLine +
                        "echo RemotelyOS Intelligent Uninstall Script" + Environment.NewLine +
                        "echo ========================================" + Environment.NewLine +
                        "echo." + Environment.NewLine +
                        "echo Waiting for process to exit..." + Environment.NewLine +
                        $"taskkill /F /IM \"{processName}.exe\" 2>nul" + Environment.NewLine +
                        "timeout /t 2 /nobreak >nul" + Environment.NewLine +
                        "echo." + Environment.NewLine +
                        "echo [1/5] Deleting program files..." + Environment.NewLine +
                        $"del /F /Q \"{execute}\" 2>nul" + Environment.NewLine +
                        $"del /F /Q \"{Path.Combine(currentDir, "run.json")}\" 2>nul" + Environment.NewLine +
                        $"del /F /Q \"{Path.Combine(currentDir, "id")}\" 2>nul" + Environment.NewLine +
                        $"del /F /Q /A:H \"{execute}\" 2>nul" + Environment.NewLine +
                        "echo." + Environment.NewLine +
                        "echo [2/5] Deleting directories..." + Environment.NewLine +
                        $"rmdir /s /q \"{Path.Combine(currentDir, "logs")}\" 2>nul" + Environment.NewLine +
                        $"rmdir /s /q \"{Path.Combine(currentDir, "deps")}\" 2>nul" + Environment.NewLine +
                        $"rmdir /s /q \"{Path.Combine(currentDir, "ffmpeg")}\" 2>nul" + Environment.NewLine);
                    
                    // 根据配置智能删除服务
                    if (isServiceInstall)
                    {
                        vStreamWriter.WriteLine("echo.");
                        vStreamWriter.WriteLine($"echo [3/5] Removing Windows Service: {serviceName}");
                        vStreamWriter.WriteLine($"sc stop \"{serviceName}\" 2>nul");
                        vStreamWriter.WriteLine($"sc delete \"{serviceName}\" 2>nul");
                        vStreamWriter.WriteLine("echo Service removed.");
                    }
                    else
                    {
                        vStreamWriter.WriteLine("echo.");
                        vStreamWriter.WriteLine("echo [3/5] Skipping service removal (not installed as service)");
                    }
                    
                    // 根据配置智能删除注册表自启动项
                    if (isRegistryInstall)
                    {
                        vStreamWriter.WriteLine("echo.");
                        vStreamWriter.WriteLine("echo [4/5] Removing registry autostart entries...");
                        vStreamWriter.WriteLine("reg delete \"HKCU\\Software\\Microsoft\\Windows\\CurrentVersion\\Run\" /v \"RemotelyOS\" /f 2>nul");
                        vStreamWriter.WriteLine("reg delete \"HKLM\\Software\\Microsoft\\Windows\\CurrentVersion\\Run\" /v \"RemotelyOS\" /f 2>nul");
                        vStreamWriter.WriteLine("echo Registry entries removed.");
                    }
                    else
                    {
                        vStreamWriter.WriteLine("echo.");
                        vStreamWriter.WriteLine("echo [4/5] Skipping registry removal (not installed via registry)");
                    }
                    
                    // 清理配置注册表
                    vStreamWriter.WriteLine("echo.");
                    vStreamWriter.WriteLine("echo [5/5] Cleaning up configuration...");
                    vStreamWriter.WriteLine("reg delete \"HKCU\\SYSTEM\\SoftWare\\RemotelyOS\" /f 2>nul");
                    
                    // 删除自身
                    vStreamWriter.WriteLine("echo.");
                    vStreamWriter.WriteLine("echo Cleaning up uninstall script...");
                    vStreamWriter.WriteLine($"del \"{vBatFile}\"");
                    vStreamWriter.WriteLine("echo.");
                    vStreamWriter.WriteLine("echo ========================================");
                    vStreamWriter.WriteLine("echo Uninstall completed successfully!");
                    vStreamWriter.WriteLine("echo ========================================");
                }
                
                // 清理注册表配置
                CleanupWindowsRegistry();
                
                // 执行批处理文件
                Console.WriteLine("[BeginKillSelfWindows] Starting uninstall script...");
                Process.Start(new ProcessStartInfo
                {
                    FileName = vBatFile,
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BeginKillSelfWindows] ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// Linux 平台自删除
        /// </summary>
        /// <param name="config">配置对象</param>
        private static void BeginKillSelfLinux(SlaveConfig? config)
        {
            try
            {
                var execute = ProcessHelper.GetExecutablePath();
                var currentDir = Path.GetDirectoryName(execute);
                string shellScript = Path.Combine(currentDir, "uninstall.sh");
                
                Console.WriteLine($"[BeginKillSelfLinux] Creating uninstall script: {shellScript}");
                
                // 智能判断安装方式
                bool isServiceInstall = config.HasValue && 
                    config.Value.Extends != null && 
                    config.Value.Extends.Contains("服务安装");
                bool isRegistryInstall = config.HasValue && 
                    config.Value.Extends != null && 
                    config.Value.Extends.Contains("注册表安装");
                string serviceName = config?.ServiceName ?? svcName ?? "RemotelyOSClient";
                
                Console.WriteLine($"[BeginKillSelfLinux] Install type - Service: {isServiceInstall}, Autostart: {isRegistryInstall}");
                Console.WriteLine($"[BeginKillSelfLinux] Service name: {serviceName}");
                
                // 创建 Shell 脚本
                using (StreamWriter writer = new StreamWriter(shellScript, false, Encoding.UTF8))
                {
                    var processName = Process.GetCurrentProcess().ProcessName;
                    
                    writer.WriteLine("#!/bin/bash");
                    writer.WriteLine("# RemotelyOS Intelligent Uninstall Script");
                    writer.WriteLine("echo '========================================'");
                    writer.WriteLine("echo 'RemotelyOS Intelligent Uninstall Script'");
                    writer.WriteLine("echo '========================================'");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo 'Waiting for process to exit...'");
                    writer.WriteLine($"sleep 2");
                    writer.WriteLine($"pkill -9 {processName} 2>/dev/null");
                    writer.WriteLine("sleep 1");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '[1/5] Deleting program files...'");
                    writer.WriteLine($"rm -f \"{execute}\" 2>/dev/null");
                    writer.WriteLine($"rm -f \"{Path.Combine(currentDir, "run.json")}\" 2>/dev/null");
                    writer.WriteLine($"rm -f \"{Path.Combine(currentDir, "id")}\" 2>/dev/null");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '[2/5] Deleting directories...'");
                    writer.WriteLine($"rm -rf \"{Path.Combine(currentDir, "logs")}\" 2>/dev/null");
                    writer.WriteLine($"rm -rf \"{Path.Combine(currentDir, "ffmpeg")}\" 2>/dev/null");
                    
                    // 根据配置智能删除 systemd 服务
                    writer.WriteLine("echo ''");
                    if (isServiceInstall)
                    {
                        var serviceFile = $"/etc/systemd/system/{serviceName.ToLower()}.service";
                        writer.WriteLine($"echo '[3/5] Removing systemd service: {serviceName}'");
                        writer.WriteLine($"systemctl stop {serviceName.ToLower()}.service 2>/dev/null");
                        writer.WriteLine($"systemctl disable {serviceName.ToLower()}.service 2>/dev/null");
                        writer.WriteLine($"rm -f {serviceFile} 2>/dev/null");
                        writer.WriteLine("systemctl daemon-reload 2>/dev/null");
                        writer.WriteLine("echo 'Service removed.'");
                    }
                    else
                    {
                        writer.WriteLine("echo '[3/5] Skipping service removal (not installed as service)'");
                    }
                    
                    // 根据配置智能删除自启动项
                    writer.WriteLine("echo ''");
                    if (isRegistryInstall)
                    {
                        var homeDir = Environment.GetEnvironmentVariable("HOME") ?? "/root";
                        var autostartFile = Path.Combine(homeDir, ".config", "autostart", "remotely-os.desktop");
                        writer.WriteLine("echo '[4/5] Removing XDG autostart entry...'");
                        writer.WriteLine($"rm -f \"{autostartFile}\" 2>/dev/null");
                        writer.WriteLine("echo 'Autostart entry removed.'");
                    }
                    else
                    {
                        writer.WriteLine("echo '[4/5] Skipping autostart removal (not installed via autostart)'");
                    }
                    
                    // 删除配置文件
                    var homeDirectory = Environment.GetEnvironmentVariable("HOME") ?? "/root";
                    var configFile = Path.Combine(homeDirectory, ".config", "remotely-os", "config.json");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '[5/5] Cleaning up configuration...'");
                    writer.WriteLine($"rm -f \"{configFile}\" 2>/dev/null");
                    
                    // 删除自身
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo 'Cleaning up uninstall script...'");
                    writer.WriteLine($"rm -f \"{shellScript}\"");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '========================================'");
                    writer.WriteLine("echo 'Uninstall completed successfully!'");
                    writer.WriteLine("echo '========================================'");
                }
                
                // 设置可执行权限
                RunCommand("chmod", $"+x \"{shellScript}\"");
                
                // 执行脚本
                Console.WriteLine("[BeginKillSelfLinux] Starting uninstall script...");
                Process.Start(new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"\"{shellScript}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BeginKillSelfLinux] ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// macOS 平台自删除
        /// </summary>
        /// <param name="config">配置对象</param>
        private static void BeginKillSelfMacOS(SlaveConfig? config)
        {
            try
            {
                var execute = ProcessHelper.GetExecutablePath();
                var currentDir = Path.GetDirectoryName(execute);
                string shellScript = Path.Combine(currentDir, "uninstall.sh");
                
                Console.WriteLine($"[BeginKillSelfMacOS] Creating uninstall script: {shellScript}");
                
                // 智能判断安装方式
                bool isServiceInstall = config.HasValue && 
                    config.Value.Extends != null && 
                    config.Value.Extends.Contains("服务安装");
                bool isRegistryInstall = config.HasValue && 
                    config.Value.Extends != null && 
                    config.Value.Extends.Contains("注册表安装");
                string serviceName = config?.ServiceName ?? svcName ?? "RemotelyOSClient";
                
                Console.WriteLine($"[BeginKillSelfMacOS] Install type - Service: {isServiceInstall}, Autostart: {isRegistryInstall}");
                Console.WriteLine($"[BeginKillSelfMacOS] Service name: {serviceName}");
                
                // 创建 Shell 脚本
                using (StreamWriter writer = new StreamWriter(shellScript, false, Encoding.UTF8))
                {
                    var processName = Process.GetCurrentProcess().ProcessName;
                    
                    writer.WriteLine("#!/bin/bash");
                    writer.WriteLine("# RemotelyOS Intelligent Uninstall Script for macOS");
                    writer.WriteLine("echo '========================================'");
                    writer.WriteLine("echo 'RemotelyOS Intelligent Uninstall Script'");
                    writer.WriteLine("echo '========================================'");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo 'Waiting for process to exit...'");
                    writer.WriteLine($"sleep 2");
                    writer.WriteLine($"pkill -9 {processName} 2>/dev/null");
                    writer.WriteLine("sleep 1");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '[1/5] Deleting program files...'");
                    writer.WriteLine($"rm -f \"{execute}\" 2>/dev/null");
                    writer.WriteLine($"rm -f \"{Path.Combine(currentDir, "run.json")}\" 2>/dev/null");
                    writer.WriteLine($"rm -f \"{Path.Combine(currentDir, "id")}\" 2>/dev/null");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '[2/5] Deleting directories...'");
                    writer.WriteLine($"rm -rf \"{Path.Combine(currentDir, "logs")}\" 2>/dev/null");
                    writer.WriteLine($"rm -rf \"{Path.Combine(currentDir, "ffmpeg")}\" 2>/dev/null");
                    
                    // 根据配置智能删除 launchd 服务
                    writer.WriteLine("echo ''");
                    if (isServiceInstall)
                    {
                        var homeDir = Environment.GetEnvironmentVariable("HOME") ?? "/Users/Shared";
                        var plistFile = Path.Combine(homeDir, "Library", "LaunchAgents", $"com.{serviceName.ToLower()}.plist");
                        writer.WriteLine($"echo '[3/5] Removing launchd service: {serviceName}'");
                        writer.WriteLine($"launchctl unload \"{plistFile}\" 2>/dev/null");
                        writer.WriteLine($"rm -f \"{plistFile}\" 2>/dev/null");
                        writer.WriteLine("echo 'Service removed.'");
                    }
                    else
                    {
                        writer.WriteLine("echo '[3/5] Skipping service removal (not installed as service)'");
                    }
                    
                    // 根据配置智能删除自启动项
                    writer.WriteLine("echo ''");
                    if (isRegistryInstall)
                    {
                        var homeDirectory = Environment.GetEnvironmentVariable("HOME") ?? "/Users/Shared";
                        var launchAgentFile = Path.Combine(homeDirectory, "Library", "LaunchAgents", "com.remotely-os.client.plist");
                        writer.WriteLine("echo '[4/5] Removing LaunchAgent autostart entry...'");
                        writer.WriteLine($"launchctl unload \"{launchAgentFile}\" 2>/dev/null");
                        writer.WriteLine($"rm -f \"{launchAgentFile}\" 2>/dev/null");
                        writer.WriteLine("echo 'Autostart entry removed.'");
                    }
                    else
                    {
                        writer.WriteLine("echo '[4/5] Skipping autostart removal (not installed via autostart)'");
                    }
                    
                    // 删除配置文件
                    var homeDir2 = Environment.GetEnvironmentVariable("HOME") ?? "/Users/Shared";
                    var configFile = Path.Combine(homeDir2, ".config", "remotely-os", "config.json");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '[5/5] Cleaning up configuration...'");
                    writer.WriteLine($"rm -f \"{configFile}\" 2>/dev/null");
                    
                    // 删除自身
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo 'Cleaning up uninstall script...'");
                    writer.WriteLine($"rm -f \"{shellScript}\"");
                    writer.WriteLine("echo ''");
                    writer.WriteLine("echo '========================================'");
                    writer.WriteLine("echo 'Uninstall completed successfully!'");
                    writer.WriteLine("echo '========================================'");
                }
                
                // 设置可执行权限
                RunCommand("chmod", $"+x \"{shellScript}\"");
                
                // 执行脚本
                Console.WriteLine("[BeginKillSelfMacOS] Starting uninstall script...");
                Process.Start(new ProcessStartInfo
                {
                    FileName = "/bin/bash",
                    Arguments = $"\"{shellScript}\"",
                    UseShellExecute = false,
                    CreateNoWindow = true
                });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[BeginKillSelfMacOS] ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// 清理 Windows 注册表
        /// </summary>
        private static void CleanupWindowsRegistry()
        {
            try
            {
                // 清理配置存储
                RegistryKey key = Registry.CurrentUser;
                try
                {
                    key.DeleteSubKeyTree("SYSTEM\\SoftWare\\RemotelyOS", false);
                    Console.WriteLine("[CleanupWindowsRegistry] Deleted registry key: SYSTEM\\SoftWare\\RemotelyOS");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"[CleanupWindowsRegistry] Failed to delete registry key: {ex.Message}");
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[CleanupWindowsRegistry] ERROR: {ex.Message}");
            }
        }

        /// <summary>
        /// 执行系统命令
        /// </summary>
        private static void RunCommand(string fileName, string arguments)
        {
            try
            {
                var startInfo = new ProcessStartInfo
                {
                    FileName = fileName,
                    Arguments = arguments,
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using var process = Process.Start(startInfo);
                if (process != null)
                {
                    process.WaitForExit(5000);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[RunCommand] ERROR: {fileName} {arguments} - {ex.Message}");
            }
        }
    }
}
