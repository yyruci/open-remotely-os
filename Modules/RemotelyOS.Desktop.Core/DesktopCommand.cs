using System.ComponentModel;

namespace RemotelyOS.Desktop.Core
{
    public enum VideoCommand
    {
        [Description("获取视频基础信息")]
        GetBasicInfo,

        [Description("启动推流")]
        BeginStream,

        [Description("视频帧")]
        VideoPacket,

        [Description("获取关键帧")]
        KeyFrame,
        [Description("控制信息")]
        Control,
    }

    public enum ControlCommand
    {
        [Description("重置远程")]
        Reset,

        [Description("活动状态")]
        Active,

        [Description("视频质量")]
        SetQuality,

        [Description("选择屏幕")]
        SelectMonitor,

        [Description("鼠标数据")]
        Mouse,

        [Description("键盘数据")]
        Keyborad,

        [Description("剪切板数据/双向")]
        Clipboard,

        [Description("SAS")]
        SAS,

        [Description("鼠标指针状态")]
        CursorIconUpdate,

        [Description("本地声音")]
        AudioSample,

        [Description("系统会话切换")]
        SessionChanged
    }
}
