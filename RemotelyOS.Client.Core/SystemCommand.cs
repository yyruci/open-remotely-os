using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.Core
{
    public enum SystemCommand
    {
        /// <summary>
        /// 获取设备资源列表
        /// </summary>
        [Description("获取设备资源列表")]
        GetResourceList,

        /// <summary>
        /// 设备状态更新
        /// </summary>
        [Description("设备状态更新")]
        ResourceUpdate,

        /// <summary>
        /// 读取文件基本信息
        /// </summary>
        [Description("读取文件基本信息")]
        ReadFileInfo,

        /// <summary>
        /// 写文件到服务端
        /// </summary>
        [Description("写文件到服务端")]
        WriteFile,

        /// <summary>
        /// 读取文件
        /// </summary>
        [Description("读取文件")]
        ReadFile,

        /// <summary>
        /// 设备文件长度
        /// </summary>
        [Description("设备文件长度")]
        SetLenght,
    }
}
