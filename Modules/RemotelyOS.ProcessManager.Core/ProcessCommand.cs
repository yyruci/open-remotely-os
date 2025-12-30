namespace RemotelyOS.ProcessManager.Core
{
    public enum ProcessCommand
    {
        GetBasicInfo,
        GetProcessInformation,
        GetWindows,

        KillProcess,

        SetWindowState,
        CloseWindow,

        GetNetworkItems,
        KillNetworkItem,

        GetSystemInfo
    }
}
