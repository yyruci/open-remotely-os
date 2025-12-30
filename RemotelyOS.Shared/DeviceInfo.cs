using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.X86;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using RemotelyOS7.Core;

namespace RemotelyOS.Shared
{

    public class DeviceInfo
    {

        private static string _cpuName = string.Empty;

        public static string CpuName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_cpuName))
                {

                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        _cpuName = GetShellResult("(gwmi win32_processor).Name");
                        if (string.IsNullOrWhiteSpace(_cpuName))
                        {
                            _cpuName = GetCommandResult("wmic", "cpu get ProcessorId");
                        }
                    }
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                    {
                        // Try multiple methods for better Linux compatibility
                        _cpuName = GetLinuxCpuName();
                    }
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    {
                        _cpuName = GetCommandResult("sysctl", "-n machdep.cpu.brand_string");
                    }
                }

                return _cpuName;
            }
        }

        //获取驱动器信息
        public static string GetMyDriveInfo
        {
            get
            {
                string[] MyDrive = Environment.GetLogicalDrives();
                long s0 = 0, s1 = 0;
                foreach (string MyDriveLetter in MyDrive)
                {
                    try
                    {
                        DriveInfo MyDriveInfo = new DriveInfo(MyDriveLetter);
                        if (MyDriveInfo.DriveType == DriveType.CDRom || MyDriveInfo.DriveType == DriveType.Removable)
                            continue;
                        s0 += MyDriveInfo.TotalSize;
                        s1 += MyDriveInfo.TotalFreeSpace;
                    }
                    catch { }
                }
                return "总空间:" + (s0 / 1073741824).ToString() + "GB 可用空间:" + (s1 / 1073741824).ToString() + "GB";
            }
        }

        private static long _memorySize = int.MinValue;

        //获取内存信息
        public static long GetMyMemorySize
        {
            get
            {
                if (_memorySize <= 0)
                {

                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        long.TryParse(GetShellResult("(gwmi Win32_ComputerSystem).TotalPhysicalMemory"), out _memorySize);
                    }
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                    {
                        _memorySize = GetLinuxMemorySize();
                    }
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    {
                        var memStr = GetCommandResult("sysctl", "-n hw.memsize");
                        long.TryParse(memStr, out _memorySize);
                    }
                }

                return _memorySize;
            }
        }
        //获取操作系统版本
        private static string _osName = string.Empty;

        public static string OSName
        {
            get
            {
                if (string.IsNullOrWhiteSpace(_osName))
                {
                    if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                    {
                        _osName = GetShellResult("(Get-WmiObject Win32_OperatingSystem).Caption");
                        if (string.IsNullOrWhiteSpace(_osName))
                        {
                            _osName = GetCommandResult("wmic", "os get Caption");
                        }
                    }
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                    {
                        _osName = GetLinuxOSName();
                    }
                    else if (RuntimeInformation.IsOSPlatform(OSPlatform.OSX))
                    {
                        _osName = GetCommandResult("sw_vers", "-productName") + " " + GetCommandResult("sw_vers", "-productVersion");
                    }
                }
                return _osName;
            }
        }

        public static string GetAntivirus()
        {
            try
            {
                var names = new Dictionary<string, string>() {
                    {"360tray.exe", "360安全卫士"},
                    {"360sd.exe", "360杀毒"},
                    {"a2guard.exe", "a-squared杀毒"},
                    {"ad-watch.exe", "Lavasoft杀毒"},
                    {"cleaner8.exe", "The Cleaner杀毒"},
                    {"vba32lder.exe", "vb32杀毒"},
                    {"MongoosaGUI.exe", "Mongoosa杀毒"},
                    {"CorantiControlCenter32.exe", "Coranti2012杀毒"},
                    {"F-PROT.EXE", "F-PROT杀毒"},
                    {"CMCTrayIcon.exe", "CMC杀毒"},
                    {"K7TSecurity.exe", "K7杀毒"},
                    {"UnThreat.exe", "UnThreat杀毒"},
                    {"CKSoftShiedAntivirus4.exe", "Shield Antivirus杀毒"},
                    {"AVWatchService.exe", "VIRUSfighter杀毒"},
                    {"ArcaTasksService.exe", "ArcaVir杀毒"},
                    {"iptray.exe", "Immunet杀毒"},
                    {"PSafeSysTray.exe", "PSafe杀毒"},
                    {"nspupsvc.exe", "nProtect杀毒"},
                    {"SpywareTerminatorShield.exe", "SpywareTerminator杀毒"},
                    {"BKavService.exe", "Bkav杀毒"},
                    {"MsMpEng.exe", "Microsoft Security Essentials"},
                    {"SBAMSvc.exe", "VIPRE"},
                    {"ccSvcHst.exe", "Norton杀毒"},
                    {"f-secure.exe", "冰岛"},
                    {"avp.exe", "卡巴斯基"},
                    {"KvMonXP.exe", "江民杀毒"},
                    {"RavMonD.exe", "瑞星杀毒"},
                    {"Mcshield.exe", "麦咖啡"},
                    {"egui.exe", "NOD32"},
                    {"kxetray.exe", "金山毒霸"},
                    {"knsdtray.exe", "可牛杀毒"},
                    {"TMBMSRV.exe", "趋势杀毒"},
                    {"avcenter.exe", "Avira(小红伞)"},
                    {"ashDisp.exe", "Avast网络安全"},
                    {"rtvscan.exe", "诺顿杀毒"},
                    {"ksafe.exe", "金山卫士"},
                    {"QQPCRTP.exe", "QQ电脑管家"},
                    {"Miner.exe", "流量矿石"},
                    {"AYAgent.aye", "韩国胶囊"},
                    {"patray.exe", "安博士"},
                    {"V3Svc.exe", "安博士V3"},
                    {"avgwdsvc.exe", "AVG杀毒"},
                    {"ccSetMgr.exe", "赛门铁克"},
                    {"QUHLPSVC.EXE", "QUICK HEAL杀毒"},
                    {"mssecess.exe", "微软杀毒"},
                    {"SavProgress.exe", "Sophos杀毒"},
                    {"fsavgui.exe", "F-Secure杀毒"},
                    {"vsserv.exe", "比特梵德"},
                    {"remupd.exe", "熊猫卫士"},
                    {"FortiTray.exe", "飞塔"},
                    {"safedog.exe", "安全狗"},
                    {"parmor.exe", "木马克星"},
                    {"beikesan.exe", "贝壳云安全"},
                    {"KSWebShield.exe", "金山网盾"},
                    {"TrojanHunter.exe", "木马猎手"},
                    {"GG.exe", "巨盾网游安全盾"},
                    {"adam.exe", "绿鹰安全精灵"},
                    {"AST.exe", "超级巡警"},
                    {"ananwidget.exe", "墨者安全专家"},
                    {"AVK.exe", "GData"},
                    {"ccapp.exe", "Symantec Norton"},
                    {"avg.exe", "AVG Anti-Virus"},
                    {"spidernt.exe", "Dr.web"},
                    {"avgaurd.exe", "Avira Antivir"},
                    {"F-PROT.exe", "F-Prot AntiVirus"},
                    {"vsmon.exe", "ZoneAlarm"},
                    {"avp.exee", "Kaspersky"},
                    {"cpf.exe", "Comodo"},
                    {"outpost.exe", "Outpost Firewall"},
                    {"rfwmain.exe", "瑞星防火墙"},
                    {"kpfwtray.exe", "金山网镖"},
                    {"FYFireWall.exe", "风云防火墙"},
                    {"MPMon.exe", "微点主动防御"},
                    {"pfw.exe", "天网防火墙"},
                    {"S.exe", "在抓鸡"},
                    {"1433.exe", "在扫1433"},
                    {"DUB.exe", "在爆破"},
                    {"ServUDaemon.exe", "发现S-U"},
                    {"BaiduSdSvc.exe", "百度杀软"},
                };

                //return (!string.IsNullOrEmpty(antivirusName)) ? antivirusName : "N/A";
                //var searcherPreVista = new ManagementObjectSearcher(string.Format(@"\\{0}\root\SecurityCenter", Environment.MachineName), "SELECT * FROM AntivirusProduct");
                //var searcherPostVista = new ManagementObjectSearcher(string.Format(@"\\{0}\root\SecurityCenter2", Environment.MachineName), "SELECT * FROM AntivirusProduct");
                //var preVistaResult = searcherPreVista.Get().OfType<ManagementObject>();
                //var postVistaResult = searcherPostVista.Get().OfType<ManagementObject>();

                //var instances = preVistaResult.Concat(postVistaResult);

                //var installedAntivirusses = instances
                //    .Select(i => i.Properties.OfType<PropertyData>())
                //    .Where(pd => pd.Any(p => p.Name == "displayName") && pd.Any(p => p.Name == "pathToSignedProductExe"))
                //    .Select(pd => new
                //    {
                //        Name = pd.Single(p => p.Name == "displayName").Value,
                //        Path = pd.Single(p => p.Name == "pathToSignedProductExe").Value
                //    })
                //    .ToArray();

                //foreach (var antiVirus in installedAntivirusses)
                //{
                //    Console.WriteLine("{0}: {1}", antiVirus.Name, antiVirus.Path);
                //}

                var sb = new StringBuilder();
                foreach (var item in names.Join(Process.GetProcesses(), i => i.Key.Replace(".exe", string.Empty).ToLower(), j => j.ProcessName.ToLower(), (i, j) => i.Value))
                {
                    sb.Append($"{item};");
                }
                return sb.ToString();
            }
            catch
            {
                return "Unknown";
            }
        }

        public static string GetLocalIPv4()
        {
            try
            {
                string HostName = Dns.GetHostName();
                IPHostEntry IpEntry = Dns.GetHostEntry(HostName);
                for (int i = 0; i < IpEntry.AddressList.Length; i++)
                {
                    if (IpEntry.AddressList[i].AddressFamily == AddressFamily.InterNetwork)
                        return IpEntry.AddressList[i].ToString();
                }
                return string.Empty;
            }
            catch
            {
                return string.Empty;
            }
        }

        private static string _cpuId = string.Empty;

        public static string CpuId
        {
            get
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(_cpuId))
                    {
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            _cpuId = GetShellResult("(gwmi win32_processor).ProcessorId");
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            _cpuId = GetLinuxCpuId();
                        }
                    }
                    return _cpuId;
                }
                catch (Exception)
                {
                    return string.Empty;
                }
            }
        }

        private static string _serialize = string.Empty;
        //获取硬盘序列号
        public static string DiskSerialNumber
        {
            get
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(_serialize))
                    {
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            _serialize = GetShellResult("(gwmi Win32_DiskDrive).SerialNumber");
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            _serialize = GetLinuxDiskSerialNumber();
                        }
                    }
                    return _serialize;
                }
                catch (Exception ex)
                {
                    return string.Empty;
                }
            }
        }

        private static string _mac = string.Empty;
        //获取网卡MAC
        public static string GetMacAddress
        {
            get
            {

                try
                {
                    if (string.IsNullOrWhiteSpace(_mac))
                    {
                        if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                        {
                            _mac = GetShellResult("(gwmi Win32_NetworkAdapter | ?{$_.PhysicalAdapter}).MACAddress -join ','");
                        }
                        else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                        {
                            _mac = GetLinuxMacAddress();
                        }
                    }
                    return _mac;
                }
                catch (Exception ex)
                {
                    return string.Empty;
                }
            }
        }

        public static string GetMachineCode()
        {
            var cpuId = CpuId;
            var disk = DiskSerialNumber;
            return CommonUtils.Md5(cpuId + disk);
        }

        private static string GetShellResult(string cmd)
        {
            string output = string.Empty;

            try
            {
                var psi = new ProcessStartInfo
                {
                    FileName = "powershell.exe",
                    Arguments = $"-NoProfile -Command \"{cmd}\"",
                    RedirectStandardOutput = true,
                    RedirectStandardError = true,
                    UseShellExecute = false,
                    CreateNoWindow = true
                };

                using var proc = Process.Start(psi)!;
                output = proc.StandardOutput.ReadToEnd().Trim();
                string error = proc.StandardError.ReadToEnd().Trim();
                proc.WaitForExit();
            }
            catch (Exception)
            {
            }


            //if (!string.IsNullOrEmpty(error))
            //    Console.WriteLine("ERROR: " + error);
            //else
            //    Console.WriteLine("CPU ID = " + output);

            return output;
        }

        private static string GetCommandResult(string exe, string arg)
        {
            string res = string.Empty;
            try
            {
                var start = new ProcessStartInfo(exe, arg)
                {
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                };
                var ps = new Process();
                ps.StartInfo = start;

                //ps.BeginOutputReadLine();


                ps.Start();
                ps.OutputDataReceived += (sender, e) =>
                {
                    res += e.Data;
                };
                ps.BeginOutputReadLine();
                ps.WaitForExit();

            }
            catch (Exception)
            {

            }

            return res;
        }

        // Linux specific helper methods
        private static string GetLinuxCpuName()
        {
            try
            {
                // Try reading /proc/cpuinfo first (most compatible)
                if (File.Exists("/proc/cpuinfo"))
                {
                    var lines = File.ReadAllLines("/proc/cpuinfo");
                    var modelLine = lines.FirstOrDefault(l => l.StartsWith("model name", StringComparison.OrdinalIgnoreCase));
                    if (modelLine != null)
                    {
                        var parts = modelLine.Split(':');
                        if (parts.Length > 1)
                        {
                            return parts[1].Trim();
                        }
                    }
                }

                // Fallback to lscpu command
                var result = GetCommandResult("lscpu", "");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var lines = result.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    var modelLine = lines.FirstOrDefault(l => l.StartsWith("Model name:", StringComparison.OrdinalIgnoreCase));
                    if (modelLine != null)
                    {
                        var parts = modelLine.Split(':');
                        if (parts.Length > 1)
                        {
                            return parts[1].Trim();
                        }
                    }
                }

                // Last resort: try dmidecode (requires root)
                result = GetCommandResult("dmidecode", "-t processor");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var lines = result.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    var versionLine = lines.FirstOrDefault(l => l.Contains("Version:"));
                    if (versionLine != null)
                    {
                        var parts = versionLine.Split(':');
                        if (parts.Length > 1)
                        {
                            return parts[1].Trim();
                        }
                    }
                }
            }
            catch { }

            return "Unknown CPU";
        }

        private static long GetLinuxMemorySize()
        {
            try
            {
                // Try reading /proc/meminfo (most compatible)
                if (File.Exists("/proc/meminfo"))
                {
                    var lines = File.ReadAllLines("/proc/meminfo");
                    var memTotalLine = lines.FirstOrDefault(l => l.StartsWith("MemTotal:", StringComparison.OrdinalIgnoreCase));
                    if (memTotalLine != null)
                    {
                        var match = Regex.Match(memTotalLine, @"(\d+)");
                        if (match.Success && long.TryParse(match.Value, out long memKb))
                        {
                            return memKb * 1024; // Convert KB to bytes
                        }
                    }
                }

                // Fallback to free command
                var result = GetCommandResult("free", "-b");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var lines = result.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    if (lines.Length > 1)
                    {
                        var memLine = lines[1];
                        var parts = memLine.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
                        if (parts.Length > 1 && long.TryParse(parts[1], out long memBytes))
                        {
                            return memBytes;
                        }
                    }
                }
            }
            catch { }

            return 0;
        }

        private static string GetLinuxOSName()
        {
            try
            {
                // Try /etc/os-release first (systemd standard)
                if (File.Exists("/etc/os-release"))
                {
                    var lines = File.ReadAllLines("/etc/os-release");
                    var prettyName = lines.FirstOrDefault(l => l.StartsWith("PRETTY_NAME=", StringComparison.OrdinalIgnoreCase));
                    if (prettyName != null)
                    {
                        return prettyName.Substring("PRETTY_NAME=".Length).Trim('\"');
                    }

                    var name = lines.FirstOrDefault(l => l.StartsWith("NAME=", StringComparison.OrdinalIgnoreCase));
                    var version = lines.FirstOrDefault(l => l.StartsWith("VERSION=", StringComparison.OrdinalIgnoreCase));
                    if (name != null)
                    {
                        var osName = name.Substring("NAME=".Length).Trim('\"');
                        if (version != null)
                        {
                            osName += " " + version.Substring("VERSION=".Length).Trim('\"');
                        }
                        return osName;
                    }
                }

                // Try /etc/lsb-release (LSB standard)
                if (File.Exists("/etc/lsb-release"))
                {
                    var lines = File.ReadAllLines("/etc/lsb-release");
                    var description = lines.FirstOrDefault(l => l.StartsWith("DISTRIB_DESCRIPTION=", StringComparison.OrdinalIgnoreCase));
                    if (description != null)
                    {
                        return description.Substring("DISTRIB_DESCRIPTION=".Length).Trim('\"');
                    }
                }

                // Try lsb_release command
                var result = GetCommandResult("lsb_release", "-d");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var parts = result.Split(':');
                    if (parts.Length > 1)
                    {
                        return parts[1].Trim();
                    }
                }

                // Try uname
                result = GetCommandResult("uname", "-sr");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    return result.Trim();
                }

                // Check for specific distribution files
                var distFiles = new[] 
                {
                    "/etc/redhat-release",
                    "/etc/debian_version",
                    "/etc/SuSE-release",
                    "/etc/arch-release",
                    "/etc/gentoo-release"
                };

                foreach (var file in distFiles)
                {
                    if (File.Exists(file))
                    {
                        var content = File.ReadAllText(file).Trim();
                        if (!string.IsNullOrWhiteSpace(content))
                        {
                            return content.Split('\n')[0];
                        }
                    }
                }
            }
            catch { }

            return "Linux";
        }

        private static string GetLinuxCpuId()
        {
            try
            {
                // Try to get CPU serial from /proc/cpuinfo
                if (File.Exists("/proc/cpuinfo"))
                {
                    var lines = File.ReadAllLines("/proc/cpuinfo");
                    var serialLine = lines.FirstOrDefault(l => l.StartsWith("Serial", StringComparison.OrdinalIgnoreCase));
                    if (serialLine != null)
                    {
                        var parts = serialLine.Split(':');
                        if (parts.Length > 1)
                        {
                            return parts[1].Trim();
                        }
                    }
                }

                // Try dmidecode for processor UUID (requires root)
                var result = GetCommandResult("dmidecode", "-t processor");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var lines = result.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    var idLine = lines.FirstOrDefault(l => l.Contains("ID:"));
                    if (idLine != null)
                    {
                        var parts = idLine.Split(':');
                        if (parts.Length > 1)
                        {
                            return parts[1].Trim();
                        }
                    }
                }

                // Fallback: use machine-id
                if (File.Exists("/etc/machine-id"))
                {
                    return File.ReadAllText("/etc/machine-id").Trim();
                }
                if (File.Exists("/var/lib/dbus/machine-id"))
                {
                    return File.ReadAllText("/var/lib/dbus/machine-id").Trim();
                }
            }
            catch { }

            return string.Empty;
        }

        private static string GetLinuxDiskSerialNumber()
        {
            try
            {
                // Try lsblk command first
                var result = GetCommandResult("lsblk", "-dno SERIAL");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var lines = result.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    if (lines.Length > 0)
                    {
                        return string.Join(",", lines.Select(l => l.Trim()).Where(l => !string.IsNullOrWhiteSpace(l)));
                    }
                }

                // Try reading from /sys/block
                var blockDevices = Directory.Exists("/sys/block") ? Directory.GetDirectories("/sys/block") : new string[0];
                var serials = new List<string>();
                foreach (var device in blockDevices)
                {
                    var deviceName = Path.GetFileName(device);
                    // Skip loop, ram, and other virtual devices
                    if (deviceName.StartsWith("loop") || deviceName.StartsWith("ram") || deviceName.StartsWith("dm-"))
                        continue;

                    var serialFile = Path.Combine(device, "device", "serial");
                    if (File.Exists(serialFile))
                    {
                        var serial = File.ReadAllText(serialFile).Trim();
                        if (!string.IsNullOrWhiteSpace(serial))
                        {
                            serials.Add(serial);
                        }
                    }
                }

                if (serials.Count > 0)
                {
                    return string.Join(",", serials);
                }

                // Try hdparm (requires root)
                result = GetCommandResult("hdparm", "-I /dev/sda");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var lines = result.Split(new[] { '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    var serialLine = lines.FirstOrDefault(l => l.Contains("Serial Number:"));
                    if (serialLine != null)
                    {
                        var parts = serialLine.Split(':');
                        if (parts.Length > 1)
                        {
                            return parts[1].Trim();
                        }
                    }
                }
            }
            catch { }

            return string.Empty;
        }

        private static string GetLinuxMacAddress()
        {
            try
            {
                var macAddresses = new List<string>();

                // Try reading from /sys/class/net
                if (Directory.Exists("/sys/class/net"))
                {
                    var interfaces = Directory.GetDirectories("/sys/class/net");
                    foreach (var iface in interfaces)
                    {
                        var ifaceName = Path.GetFileName(iface);
                        // Skip loopback and virtual interfaces
                        if (ifaceName == "lo" || ifaceName.StartsWith("veth") || ifaceName.StartsWith("docker"))
                            continue;

                        var addressFile = Path.Combine(iface, "address");
                        if (File.Exists(addressFile))
                        {
                            var mac = File.ReadAllText(addressFile).Trim();
                            if (!string.IsNullOrWhiteSpace(mac) && mac != "00:00:00:00:00:00")
                            {
                                macAddresses.Add(mac.ToUpper());
                            }
                        }
                    }
                }

                if (macAddresses.Count > 0)
                {
                    return string.Join(",", macAddresses);
                }

                // Fallback to ip command
                var result = GetCommandResult("ip", "link show");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var matches = Regex.Matches(result, @"link/ether\s+([0-9a-fA-F:]{17})");
                    foreach (Match match in matches)
                    {
                        if (match.Success && match.Groups.Count > 1)
                        {
                            var mac = match.Groups[1].Value.ToUpper();
                            if (mac != "00:00:00:00:00:00")
                            {
                                macAddresses.Add(mac);
                            }
                        }
                    }
                }

                if (macAddresses.Count > 0)
                {
                    return string.Join(",", macAddresses);
                }

                // Fallback to ifconfig
                result = GetCommandResult("ifconfig", "-a");
                if (!string.IsNullOrWhiteSpace(result))
                {
                    var matches = Regex.Matches(result, @"(?:ether|HWaddr)\s+([0-9a-fA-F:]{17})");
                    foreach (Match match in matches)
                    {
                        if (match.Success && match.Groups.Count > 1)
                        {
                            var mac = match.Groups[1].Value.ToUpper();
                            if (mac != "00:00:00:00:00:00")
                            {
                                macAddresses.Add(mac);
                            }
                        }
                    }
                }

                if (macAddresses.Count > 0)
                {
                    return string.Join(",", macAddresses.Distinct());
                }
            }
            catch { }

            return string.Empty;
        }
    }
}