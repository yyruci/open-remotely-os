using Microsoft.Win32;
using RemotelyOS.Basic;
using RemotelyOS.Regedit.Core;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Text;

namespace RemotelyOS.Regedit.Application
{
    public class RegeditController : RemotelyOSSubscribeController, IRemotelyOSLife
    {
        public event EventHandler AppReady;
        public event EventHandler AppClosed;

        public override string Name => "注册表管理";


        protected override Task OnBegin()
        {
            Task.Run(async () =>
            {
                if (await this.RequestAsync(RegeditCommand.IsOK, 20_000) is { } info)
                {
                    AppReady?.Invoke(this, EventArgs.Empty);
                }
                else
                {
                    await Connection.StopAsync();
                    throw new Exception("找不到目标通道,连接已关闭!");
                }
            });
            return base.OnBegin();
        }

        protected override Task OnEnd()
        {
            AppClosed?.Invoke(this, EventArgs.Empty);
            return base.OnEnd();
        }
        protected override Task OnDataHandle(IPacketReader reader)
        {
            return Task.CompletedTask;
        }

        private const int TimeOut = 10_000;

        /// <summary>
        /// Loads the registry keys of a given root key.
        /// </summary>
        /// <param name="rootKeyName">The root key name.</param>
        public Task<GetRegistryKeysResponsePacket?> LoadRegistryKey(string rootKeyName)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoLoadRegistryKeyPacket, GetRegistryKeysResponsePacket>(RegeditCommand.S_NREG_LOAD_REGKEYS,
                new DoLoadRegistryKeyPacket()
                {
                    RootKeyName = rootKeyName
                }, timeout: TimeOut);
        }

        /// <summary>
        /// Creates a registry key at the given parent path.
        /// </summary>
        /// <param name="parentPath">The parent path.</param>
        public Task<GetCreateRegistryKeyResponsePacket?> CreateRegistryKey(string parentPath)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoCreateRegistryKeyPacket, GetCreateRegistryKeyResponsePacket>(RegeditCommand.S_NREG_CREATE_KEY,
                new DoCreateRegistryKeyPacket()
                {
                    ParentPath = parentPath
                }, timeout: TimeOut);
        }

        /// <summary>
        /// Deletes the given registry key.
        /// </summary>
        /// <param name="parentPath">The parent path of the registry key to delete.</param>
        /// <param name="keyName">The registry key name to delete.</param>
        public Task<GetDeleteRegistryKeyResponsePacket?> DeleteRegistryKey(string parentPath, string keyName)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoDeleteRegistryKeyPacket, GetDeleteRegistryKeyResponsePacket>(RegeditCommand.S_NREG_DELETE_KEY,
                new DoDeleteRegistryKeyPacket()
                {
                    ParentPath = parentPath,
                    KeyName = keyName
                }, timeout: TimeOut);
        }

        /// <summary>
        /// Renames the given registry key.
        /// </summary>
        /// <param name="parentPath">The parent path of the registry key to rename.</param>
        /// <param name="oldKeyName">The old name of the registry key.</param>
        /// <param name="newKeyName">The new name of the registry key.</param>
        public Task<GetRenameRegistryKeyResponsePacket?> RenameRegistryKey(string parentPath, string oldKeyName, string newKeyName)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoRenameRegistryKeyPacket, GetRenameRegistryKeyResponsePacket>(RegeditCommand.S_NREG_RENAME_KEY,
                new DoRenameRegistryKeyPacket()
                {
                    ParentPath = parentPath,
                    OldKeyName = oldKeyName,
                    NewKeyName = newKeyName
                }, timeout: TimeOut);
        }

        /// <summary>
        /// Creates a registry key value.
        /// </summary>
        /// <param name="keyPath">The registry key path.</param>
        /// <param name="kind">The kind of registry key value.</param>
        public Task<GetCreateRegistryValueResponsePacket?> CreateRegistryValue(string keyPath, RegistryValueKind kind)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoCreateRegistryValuePacket, GetCreateRegistryValueResponsePacket>(RegeditCommand.S_NREG_CREATE_VALUE,
                new DoCreateRegistryValuePacket()
                {
                    KeyPath = keyPath,
                    Kind = kind
                }, timeout: TimeOut);
        }

        /// <summary>
        /// Deletes the registry key value.
        /// </summary>
        /// <param name="keyPath">The registry key path.</param>
        /// <param name="valueName">The registry key value name to delete.</param>
        public Task<GetDeleteRegistryValueResponsePacket?> DeleteRegistryValue(string keyPath, string valueName)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoDeleteRegistryValuePacket, GetDeleteRegistryValueResponsePacket>(RegeditCommand.S_NREG_DELETE_VALUE,
                new DoDeleteRegistryValuePacket()
                {
                    KeyPath = keyPath,
                    ValueName = valueName
                }, timeout: TimeOut);
        }

        /// <summary>
        /// Renames the registry key value.
        /// </summary>
        /// <param name="keyPath">The registry key path.</param>
        /// <param name="oldValueName">The old registry key value name.</param>
        /// <param name="newValueName">The new registry key value name.</param>
        public Task<GetRenameRegistryValueResponsePacket?> RenameRegistryValue(string keyPath, string oldValueName, string newValueName)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoRenameRegistryValuePacket, GetRenameRegistryValueResponsePacket>(RegeditCommand.S_NREG_RENAME_VALUE,
                new DoRenameRegistryValuePacket()
                {
                    KeyPath = keyPath,
                    OldValueName = oldValueName,
                    NewValueName = newValueName
                }, timeout: TimeOut);
        }

        /// <summary>
        /// Changes the registry key value.
        /// </summary>
        /// <param name="keyPath">The registry key path.</param>
        /// <param name="value">The updated registry key value.</param>
        public Task<GetChangeRegistryValueResponsePacket?> ChangeRegistryValue(string keyPath, RegValueData value)
        {
            return this.RequestCommandDataAsync<RegeditCommand, DoChangeRegistryValuePacket, GetChangeRegistryValueResponsePacket>(RegeditCommand.S_NREG_CHANGE_VALUE,
                new DoChangeRegistryValuePacket()
                {
                    KeyPath = keyPath,
                    Value = value
                }, timeout: TimeOut);
        }

    }
}
