namespace RemotelyOS.Regedit.Core
{
    public enum RegeditCommand
    {
        IsOK,
        S_NREG_LOAD_REGKEYS = 1000,                        //加载键
        S_NREG_CREATE_KEY,                                 //创建KEY
        S_NREG_CREATE_VALUE,                               //创建值
        S_NREG_RENAME_KEY,                                 //重命名键
        S_NREG_RENAME_VALUE,                               //重命名值
        S_NREG_DELETE_KEY,                                 //删除键
        S_NREG_DELETE_VALUE,                               //删除值
        S_NREG_CHANGE_VALUE,                               //更改值
    }
}
