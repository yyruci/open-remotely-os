using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.InteropServices;
using System.Text.Json;

namespace RemotelyOS.Slave.Launcher.Helpers
{
    /// <summary>
    /// 跨平台配置存储助手
    /// Windows: 使用注册表存储
    /// Linux/macOS: 使用JSON文件存储
    /// </summary>
    public class ConfigStorageHelper
    {
        private const string RegistryPath = "SYSTEM\\SoftWare\\RemotelyOS";
        private static readonly string ConfigFilePath = GetConfigFilePath();

        private static string GetConfigFilePath()
        {
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                // Windows: 使用用户目录
                var appData = Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData);
                var configDir = Path.Combine(appData, "RemotelyOS");
                if (!Directory.Exists(configDir))
                    Directory.CreateDirectory(configDir);
                return Path.Combine(configDir, "config.json");
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                // Linux: 使用 /etc 或用户目录
                var configDir = "/etc/remotely-os";
                try
                {
                    // 尝试使用系统配置目录
                    if (!Directory.Exists(configDir))
                        Directory.CreateDirectory(configDir);
                    var testFile = Path.Combine(configDir, ".test");
                    File.WriteAllText(testFile, "test");
                    File.Delete(testFile);
                    return Path.Combine(configDir, "config.json");
                }
                catch
                {
                    // 如果没有权限，使用用户目录
                    var homeDir = Environment.GetEnvironmentVariable("HOME") ?? "/tmp";
                    configDir = Path.Combine(homeDir, ".remotely-os");
                    if (!Directory.Exists(configDir))
                        Directory.CreateDirectory(configDir);
                    return Path.Combine(configDir, "config.json");
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
            {
                // macOS: 使用用户目录
                var homeDir = Environment.GetEnvironmentVariable("HOME") ?? "/tmp";
                var configDir = Path.Combine(homeDir, "Library", "Application Support", "RemotelyOS");
                if (!Directory.Exists(configDir))
                    Directory.CreateDirectory(configDir);
                return Path.Combine(configDir, "config.json");
            }

            // 默认使用当前目录
            return Path.Combine(Directory.GetCurrentDirectory(), "remotely-os-config.json");
        }

        /// <summary>
        /// 设置配置值
        /// </summary>
        public static bool SetValue(string key, string value)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return SetValueWindows(key, value);
                }
                else
                {
                    return SetValueFile(key, value);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ConfigStorageHelper.SetValue Error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 获取配置值
        /// </summary>
        public static string? GetValue(string key)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return GetValueWindows(key);
                }
                else
                {
                    return GetValueFile(key);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ConfigStorageHelper.GetValue Error: {ex.Message}");
                return null;
            }
        }

        /// <summary>
        /// 删除配置值
        /// </summary>
        public static bool DeleteValue(string key)
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return DeleteValueWindows(key);
                }
                else
                {
                    return DeleteValueFile(key);
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ConfigStorageHelper.DeleteValue Error: {ex.Message}");
                return false;
            }
        }

        /// <summary>
        /// 获取所有配置
        /// </summary>
        public static Dictionary<string, string> GetAllValues()
        {
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    return GetAllValuesWindows();
                }
                else
                {
                    return GetAllValuesFile();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"ConfigStorageHelper.GetAllValues Error: {ex.Message}");
                return new Dictionary<string, string>();
            }
        }

        #region Windows Registry Implementation

        private static bool SetValueWindows(string key, string value)
        {
            try
            {
                using var registryKey = Registry.CurrentUser.CreateSubKey(RegistryPath);
                registryKey?.SetValue(key, value);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static string? GetValueWindows(string key)
        {
            try
            {
                using var registryKey = Registry.CurrentUser.OpenSubKey(RegistryPath);
                return registryKey?.GetValue(key)?.ToString();
            }
            catch
            {
                return null;
            }
        }

        private static bool DeleteValueWindows(string key)
        {
            try
            {
                using var registryKey = Registry.CurrentUser.OpenSubKey(RegistryPath, true);
                registryKey?.DeleteValue(key, false);
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static Dictionary<string, string> GetAllValuesWindows()
        {
            var result = new Dictionary<string, string>();
            try
            {
                using var registryKey = Registry.CurrentUser.OpenSubKey(RegistryPath);
                if (registryKey != null)
                {
                    foreach (var valueName in registryKey.GetValueNames())
                    {
                        var value = registryKey.GetValue(valueName)?.ToString();
                        if (value != null)
                        {
                            result[valueName] = value;
                        }
                    }
                }
            }
            catch { }
            return result;
        }

        #endregion

        #region File-based Implementation (Linux/macOS)

        private static readonly object _fileLock = new object();

        private static Dictionary<string, string> LoadConfigFile()
        {
            lock (_fileLock)
            {
                try
                {
                    if (File.Exists(ConfigFilePath))
                    {
                        var json = File.ReadAllText(ConfigFilePath);
                        var config = JsonSerializer.Deserialize<Dictionary<string, string>>(json);
                        return config ?? new Dictionary<string, string>();
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"LoadConfigFile Error: {ex.Message}");
                }
                return new Dictionary<string, string>();
            }
        }

        private static bool SaveConfigFile(Dictionary<string, string> config)
        {
            lock (_fileLock)
            {
                try
                {
                    var json = JsonSerializer.Serialize(config, new JsonSerializerOptions
                    {
                        WriteIndented = true
                    });
                    File.WriteAllText(ConfigFilePath, json);
                    
                    // Linux: 设置文件权限为 600 (仅所有者可读写)
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux) || 
                        RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    {
                        try
                        {
                            // 使用 chmod 命令设置权限
                            var process = System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                            {
                                FileName = "chmod",
                                Arguments = $"600 \"{ConfigFilePath}\"",
                                RedirectStandardOutput = true,
                                RedirectStandardError = true,
                                UseShellExecute = false,
                                CreateNoWindow = true
                            });
                            process?.WaitForExit();
                        }
                        catch { }
                    }
                    
                    return true;
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"SaveConfigFile Error: {ex.Message}");
                    return false;
                }
            }
        }

        private static bool SetValueFile(string key, string value)
        {
            var config = LoadConfigFile();
            config[key] = value;
            return SaveConfigFile(config);
        }

        private static string? GetValueFile(string key)
        {
            var config = LoadConfigFile();
            return config.TryGetValue(key, out var value) ? value : null;
        }

        private static bool DeleteValueFile(string key)
        {
            var config = LoadConfigFile();
            if (config.Remove(key))
            {
                return SaveConfigFile(config);
            }
            return true;
        }

        private static Dictionary<string, string> GetAllValuesFile()
        {
            return LoadConfigFile();
        }

        #endregion
    }
}
