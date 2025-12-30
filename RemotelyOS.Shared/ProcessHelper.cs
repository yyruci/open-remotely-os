using System.Diagnostics;
using System.Reflection;
using System.Runtime.InteropServices;

namespace RemotelyOS.Shared
{
    /// <summary>
    /// 进程相关的辅助工具类
    /// </summary>
    public static class ProcessHelper
    {
        /// <summary>
        /// 获取当前可执行文件的完整路径（高可靠性，多重回退机制）
        /// </summary>
        /// <returns>可执行文件的完整路径</returns>
        public static string GetExecutablePath()
        {
            try
            {
                // 方法1: 优先使用 Process.MainModule.FileName（最准确）
                var mainModule = Process.GetCurrentProcess().MainModule;
                if (mainModule != null && !string.IsNullOrWhiteSpace(mainModule.FileName))
                {
                    var path = mainModule.FileName;
                    if (File.Exists(path))
                    {
                        Console.WriteLine($"[GetExecutablePath] Method 1 (MainModule): {path}");
                        return path;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetExecutablePath] Method 1 failed: {ex.Message}");
            }

            try
            {
                // 方法2: 使用 Environment.ProcessPath (.NET 6+)
                var processPath = Environment.ProcessPath;
                if (!string.IsNullOrWhiteSpace(processPath) && File.Exists(processPath))
                {
                    Console.WriteLine($"[GetExecutablePath] Method 2 (ProcessPath): {processPath}");
                    return processPath;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetExecutablePath] Method 2 failed: {ex.Message}");
            }

            try
            {
                // 方法3: 使用 Assembly.Location
                var assemblyLocation = Assembly.GetExecutingAssembly().Location;
                if (!string.IsNullOrWhiteSpace(assemblyLocation))
                {
                    // 对于单文件发布，Location 可能返回空字符串
                    if (File.Exists(assemblyLocation))
                    {
                        Console.WriteLine($"[GetExecutablePath] Method 3 (Assembly.Location): {assemblyLocation}");
                        return assemblyLocation;
                    }
                    
                    // Windows: 尝试替换 .dll 为 .exe
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && 
                        assemblyLocation.EndsWith(".dll", StringComparison.OrdinalIgnoreCase))
                    {
                        var exePath = Path.ChangeExtension(assemblyLocation, ".exe");
                        if (File.Exists(exePath))
                        {
                            Console.WriteLine($"[GetExecutablePath] Method 3b (Assembly.Location -> .exe): {exePath}");
                            return exePath;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetExecutablePath] Method 3 failed: {ex.Message}");
            }

            try
            {
                // 方法4: 使用 AppContext.BaseDirectory + 进程名
                var baseDir = AppContext.BaseDirectory;
                var processName = Process.GetCurrentProcess().ProcessName;
                
                if (!string.IsNullOrWhiteSpace(baseDir) && !string.IsNullOrWhiteSpace(processName))
                {
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        // Windows: 尝试 .exe
                        var exePath = Path.Combine(baseDir, processName + ".exe");
                        if (File.Exists(exePath))
                        {
                            Console.WriteLine($"[GetExecutablePath] Method 4a (BaseDirectory + .exe): {exePath}");
                            return exePath;
                        }
                        
                        // Windows: 尝试 .dll
                        var dllPath = Path.Combine(baseDir, processName + ".dll");
                        if (File.Exists(dllPath))
                        {
                            Console.WriteLine($"[GetExecutablePath] Method 4b (BaseDirectory + .dll): {dllPath}");
                            return dllPath;
                        }
                    }
                    else
                    {
                        // Linux/macOS: 尝试无扩展名
                        var noExtPath = Path.Combine(baseDir, processName);
                        if (File.Exists(noExtPath))
                        {
                            Console.WriteLine($"[GetExecutablePath] Method 4c (BaseDirectory + no ext): {noExtPath}");
                            return noExtPath;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetExecutablePath] Method 4 failed: {ex.Message}");
            }

            try
            {
                // 方法5: Linux 特殊处理 - 读取 /proc/self/exe
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    var procSelfExe = "/proc/self/exe";
                    if (File.Exists(procSelfExe))
                    {
                        // 读取符号链接的真实路径
                        var linkInfo = new FileInfo(procSelfExe);
                        var realPath = linkInfo.LinkTarget;
                        
                        if (!string.IsNullOrWhiteSpace(realPath) && File.Exists(realPath))
                        {
                            Console.WriteLine($"[GetExecutablePath] Method 5 (Linux /proc/self/exe): {realPath}");
                            return realPath;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetExecutablePath] Method 5 failed: {ex.Message}");
            }

            try
            {
                // 方法6: macOS 特殊处理
                if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                {
                    var processPath = Process.GetCurrentProcess().MainModule?.FileName;
                    if (!string.IsNullOrWhiteSpace(processPath) && File.Exists(processPath))
                    {
                        Console.WriteLine($"[GetExecutablePath] Method 6 (macOS): {processPath}");
                        return processPath;
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[GetExecutablePath] Method 6 failed: {ex.Message}");
            }

            // 最后的回退：使用当前目录 + 进程名
            try
            {
                var currentDir = Directory.GetCurrentDirectory();
                var processName = Process.GetCurrentProcess().ProcessName;
                
                // 根据平台添加合适的扩展名
                string fallbackPath;
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    fallbackPath = Path.Combine(currentDir, processName + ".exe");
                    if (!File.Exists(fallbackPath))
                    {
                        fallbackPath = Path.Combine(currentDir, processName);
                    }
                }
                else
                {
                    fallbackPath = Path.Combine(currentDir, processName);
                }
                
                Console.WriteLine($"[GetExecutablePath] FALLBACK: Using current directory: {fallbackPath}");
                Console.WriteLine($"[GetExecutablePath] WARNING: Could not reliably determine executable path!");
                
                return fallbackPath;
            }
            catch
            {
                // 终极回退
                var ultimateFallback = Path.Combine(Directory.GetCurrentDirectory(), "app");
                Console.WriteLine($"[GetExecutablePath] ULTIMATE FALLBACK: {ultimateFallback}");
                return ultimateFallback;
            }
        }
    }
}
