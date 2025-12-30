using MemoryPack;
using RemotelyOS.Basic;

namespace RemotelyOS.Client.Core;

[MemoryPackable]
public partial struct ResourceBasicInfoCommandData
{
    public bool IsOK { get; set; }

    /// <summary>
    /// CPU信息
    /// </summary>
    public string CPUInfo { get; set; }


    /// <summary>
    /// 内存大小
    /// </summary>
    public long MemorySize { get; set; }


    /// <summary>
    /// 磁盘信息
    /// </summary>
    public string DiskInfo { get; set; }

    /// <summary>
    /// 网络信息
    /// </summary>
    public string NetworkInfo { get; set; }

    /// <summary>
    /// 操作系统名称
    /// </summary>
    public string OSName { get; set; }

    /// <summary>
    /// 平台类型
    /// </summary>
    public OS OS { get; set; }

    /// <summary>
    /// 唯一机器码
    /// </summary>
    public string MachineCode { get; set; }

    /// <summary>
    /// 网卡MAC
    /// </summary>
    public string Machine { get; set; }


    /// <summary>
    /// IPV4
    /// </summary>
    public string IPAddress { get; set; }

    /// <summary>
    /// 软件信息
    /// </summary>

    public Software[] Softwares { get; set; }

    /// <summary>
    /// 用户名称
    /// </summary>

    public string UserName { get; set; }

    /// <summary>
    /// 备注
    /// </summary>

    public string Describe { get; set; }

    /// <summary>
    /// 分组
    /// </summary>
    public string Group { get; set; }

    /// <summary>
    /// 国家
    /// </summary>
    public string Country { get; set; }

    /// <summary>
    /// 城市
    /// </summary>
    public string City { get; set; }

    /// <summary>
    /// 安全软件
    /// </summary>
    public string Antivirus { get; set; }

    /// <summary>
    /// 进程
    /// </summary>
    public string TaskProcess { get; set; }

    /// <summary>
    /// 被控端版本
    /// </summary>
    public double Version { get; set; }

    /// <summary>
    /// 是否管理员
    /// </summary>
    public bool IsAdministrator { get; set; }

    /// <summary>
    /// 错误信息
    /// </summary>
    public string ErrorMessage { get; set; }

    /// <summary>
    /// 被控端启动时间
    /// </summary>
    public DateTime Time { get; set; }
}

[MemoryPackable]
public partial struct Software
{

    public string Display { get; set; }


    public string InstallLocation { get; set; }


    public string ProductCode { get; set; }


    public string UninstallString { get; set; }
}

public enum OS
{
    Windows,
    Linux
}