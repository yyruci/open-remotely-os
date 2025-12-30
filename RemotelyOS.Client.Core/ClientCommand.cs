using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Client.Core
{
    public enum ClientCommand
    {
        /// <summary>
        /// 获取基础设备信息
        /// </summary>
        [Description("获取基础设备信息")]
        GetBasicInfo,

        /// <summary>
        /// 远程桌面
        /// </summary>
        [Description("远程桌面")]
        CreateDesktop,

        /// <summary>
        /// 远程文件管理
        /// </summary>
        [Description("远程文件管理")]
        CreateRemoteFile,


        /// <summary>
        /// SOCKET5代理
        /// </summary>
        [Description("SOCKET5代理")]
        CreateProxy,

        /// <summary>
        /// 进程管理
        /// </summary>
        [Description("进程管理")]
        CreateProcessManager,


        /// <summary>
        /// 键盘管理
        /// </summary>
        [Description("键盘管理")]
        CreateKeyboard,

        /// <summary>
        /// 远程终端
        /// </summary>
        [Description("远程终端")]
        CreateBash,

        /// <summary>
        /// 远程语音
        /// </summary>
        [Description("远程语音")]
        CreateAudio,

        /// <summary>
        /// 远程剪切板
        /// </summary>
        [Description("远程剪切板")]
        CreateClipboard,

        /// <summary>
        /// 注册表
        /// </summary>
        [Description("远程注册表")]
        CreateRegedit,

        /// <summary>
        /// 屏幕墙
        /// </summary>
        [Description("屏幕墙")]
        GetScreen,

        /// <summary>
        /// 系统命令
        /// </summary>
        [Description("系统命令")]
        SystemCommand,

        /// <summary>
        /// 消息
        /// </summary>
        [Description("消息")]
        MessageBox,

        /// <summary>
        /// 备注
        /// </summary>
        [Description("备注")]
        SetDescribe,

        /// <summary>
        /// 分组
        /// </summary>
        [Description("分组")]
        SetGroup,

        /// <summary>
        /// 更新
        /// </summary>
        [Description("更新")]
        SystemUpdate
    }
}
