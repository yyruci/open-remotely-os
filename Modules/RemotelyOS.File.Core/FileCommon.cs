using Microsoft.Win32;
using RemotelyOS.FileManagement.Core.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.FileManagement.Core
{
    public class FileCommon
    {

        public static List<FileInformation> GetSpecialFolder()
        {
            var home = new List<FileInformation>();
            try
            {
                if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
                {
                    if (Registry.CurrentUser.OpenSubKey(@"SOFTWARE\Microsoft\Windows\CurrentVersion\Explorer\Shell Folders") is { } reg)
                    {
                        var desktop = reg.GetValue("Desktop")?.ToString();
                        if (!string.IsNullOrEmpty(desktop))
                        {
                            home.Add(new FileInformation
                            {
                                As = "桌面",
                                FullName = desktop,
                                FileType = FileType.Folder
                            });
                        }

                        var personalPath = reg.GetValue("Personal")?.ToString();
                        if (!string.IsNullOrEmpty(personalPath))
                        {
                            home.Add(new FileInformation
                            {
                                As = "我的文档",
                                FullName = personalPath,
                                FileType = FileType.Folder
                            });
                        }

                        var musicPath = reg.GetValue("My Music")?.ToString();
                        if (!string.IsNullOrEmpty(musicPath))
                        {
                            home.Add(new FileInformation
                            {
                                As = "我的音乐",
                                FullName = musicPath,
                                FileType = FileType.Folder
                            });
                        }

                        var picPath = reg.GetValue("My Pictures")?.ToString();
                        if (!string.IsNullOrEmpty(picPath))
                        {
                            home.Add(new FileInformation
                            {
                                As = "我的照片",
                                FullName = picPath,
                                FileType = FileType.Folder
                            });
                        }

                        var videoPath = reg.GetValue("My Video")?.ToString();
                        if (!string.IsNullOrEmpty(videoPath))
                        {
                            home.Add(new FileInformation
                            {
                                As = "我的视频",
                                FullName = videoPath,
                                FileType = FileType.Folder
                            });
                        }
                    }
                }
                else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
                {
                    // Linux特殊文件夹
                    var homeDir = Environment.GetFolderPath(Environment.SpecialFolder.UserProfile);
                    
                    if (!string.IsNullOrEmpty(homeDir))
                    {
                        home.Add(new FileInformation
                        {
                            As = "主目录",
                            FullName = homeDir,
                            FileType = FileType.Folder
                        });
                    }

                    var desktopPath = Path.Combine(homeDir, "Desktop");
                    if (Directory.Exists(desktopPath))
                    {
                        home.Add(new FileInformation
                        {
                            As = "桌面",
                            FullName = desktopPath,
                            FileType = FileType.Folder
                        });
                    }

                    var documentsPath = Path.Combine(homeDir, "Documents");
                    if (Directory.Exists(documentsPath))
                    {
                        home.Add(new FileInformation
                        {
                            As = "文档",
                            FullName = documentsPath,
                            FileType = FileType.Folder
                        });
                    }

                    var downloadsPath = Path.Combine(homeDir, "Downloads");
                    if (Directory.Exists(downloadsPath))
                    {
                        home.Add(new FileInformation
                        {
                            As = "下载",
                            FullName = downloadsPath,
                            FileType = FileType.Folder
                        });
                    }

                    var picturesPath = Path.Combine(homeDir, "Pictures");
                    if (Directory.Exists(picturesPath))
                    {
                        home.Add(new FileInformation
                        {
                            As = "图片",
                            FullName = picturesPath,
                            FileType = FileType.Folder
                        });
                    }

                    var musicPath = Path.Combine(homeDir, "Music");
                    if (Directory.Exists(musicPath))
                    {
                        home.Add(new FileInformation
                        {
                            As = "音乐",
                            FullName = musicPath,
                            FileType = FileType.Folder
                        });
                    }

                    var videosPath = Path.Combine(homeDir, "Videos");
                    if (Directory.Exists(videosPath))
                    {
                        home.Add(new FileInformation
                        {
                            As = "视频",
                            FullName = videosPath,
                            FileType = FileType.Folder
                        });
                    }
                }
            }
            catch (Exception)
            {

            }
            return home;
        }

        public static List<FileInformation> GetDrivelist()
        {
            var fileLst = new List<FileInformation>();
            
            if (RuntimeInformation.IsOSPlatform(OSPlatform.Windows))
            {
                string[] chars = new string[] {
                        "A",
                        "B",
                        "C",
                        "D",
                        "E",
                        "F",
                        "G",
                        "H",
                        "I",
                        "J",
                        "K",
                        "L",
                        "M",
                        "N",
                        "O",
                        "P",
                        "Q",
                        "R",
                        "S",
                        "T",
                        "U",
                        "V",
                        "W",
                        "X",
                        "Y",
                        "Z" };

                for (int i = 1; i < chars.Length; i++)
                {
                    string strDevice = chars[i] + ":\\";
                    if (Directory.Exists(strDevice))
                    {
                        ulong Z, S, R = 0;
                        GetDiskFreeSpaceEx(strDevice, out S, out Z, out R);
                        fileLst.Add(new FileInformation()
                        {
                            As = strDevice,
                            FullName = strDevice,
                            Size = (long)Z,
                            //UsingSize = (long)S,
                            FileType = FileType.Disk,
                            Access = DateTime.Now
                        });
                    }
                }
            }
            else if (RuntimeInformation.IsOSPlatform(OSPlatform.Linux))
            {
                // Linux根目录
                fileLst.Add(new FileInformation()
                {
                    As = "/",
                    FullName = "/",
                    Size = GetLinuxDiskSize("/"),
                    FileType = FileType.Disk,
                    Access = DateTime.Now
                });

                // 常见的挂载点
                var mountPoints = new[] { "/home", "/usr", "/var", "/tmp", "/opt" };
                foreach (var mountPoint in mountPoints)
                {
                    if (Directory.Exists(mountPoint) && IsLinuxMountPoint(mountPoint))
                    {
                        fileLst.Add(new FileInformation()
                        {
                            As = mountPoint,
                            FullName = mountPoint,
                            Size = GetLinuxDiskSize(mountPoint),
                            FileType = FileType.Disk,
                            Access = DateTime.Now
                        });
                    }
                }

                // 检查/mnt和/media下的挂载点
                try
                {
                    if (Directory.Exists("/mnt"))
                    {
                        foreach (var dir in Directory.GetDirectories("/mnt"))
                        {
                            if (IsLinuxMountPoint(dir))
                            {
                                fileLst.Add(new FileInformation()
                                {
                                    As = Path.GetFileName(dir),
                                    FullName = dir,
                                    Size = GetLinuxDiskSize(dir),
                                    FileType = FileType.Disk,
                                    Access = DateTime.Now
                                });
                            }
                        }
                    }

                    if (Directory.Exists("/media"))
                    {
                        foreach (var userDir in Directory.GetDirectories("/media"))
                        {
                            foreach (var dir in Directory.GetDirectories(userDir))
                            {
                                if (IsLinuxMountPoint(dir))
                                {
                                    fileLst.Add(new FileInformation()
                                    {
                                        As = Path.GetFileName(dir),
                                        FullName = dir,
                                        Size = GetLinuxDiskSize(dir),
                                        FileType = FileType.Disk,
                                        Access = DateTime.Now
                                    });
                                }
                            }
                        }
                    }
                }
                catch (Exception)
                {
                    // 忽略权限错误
                }
            }

            return fileLst;
        }

        [DllImport("kernel32.dll")]
        public static extern bool GetDiskFreeSpaceEx(
            string lpDirectoryName,
            out ulong lpFreeBytesAvailable,
            out ulong lpTotalNumberOfBytes,
            out ulong lpTotalNumberOfFreeBytes);

        private static long GetLinuxDiskSize(string path)
        {
            try
            {
                var driveInfo = new DriveInfo(path);
                return driveInfo.TotalSize;
            }
            catch
            {
                return 0;
            }
        }

        private static bool IsLinuxMountPoint(string path)
        {
            try
            {
                // 简单检查是否为挂载点：检查是否有不同的设备ID
                var parentInfo = new DirectoryInfo(Path.GetDirectoryName(path) ?? "/");
                var dirInfo = new DirectoryInfo(path);
                
                // 如果无法访问或者是根目录，认为是挂载点
                if (path == "/" || !Directory.Exists(path))
                    return true;

                // 检查是否为空目录或有内容的目录（简单判断）
                return Directory.GetFileSystemEntries(path).Length > 0;
            }
            catch
            {
                return false;
            }
        }
    }
}
