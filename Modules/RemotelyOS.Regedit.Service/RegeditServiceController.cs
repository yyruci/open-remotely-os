using RemotelyOS.Basic;
using RemotelyOS.Clipboard.Core;
using RemotelyOS.Regedit.Core;
using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System.Text;

namespace RemotelyOS.Regedit.Service
{
    public class RegeditServiceController : RemotelyOSPublishController
    {

        private System.Timers.Timer _timeoutTimer = new System.Timers.Timer();
        private bool _isConnected;

        public override string Name => "注册表服务";

        protected override Task OnBegin()
        {

            _timeoutTimer.Interval = 20_000;//20秒后还未收到初始化请求，说明未建立连接
            _timeoutTimer.Elapsed += (sender, e) =>
            {
                _timeoutTimer.Stop();
                if (!_isConnected)
                    _ = Connection.StopAsync();
            };
            _timeoutTimer.Start();
            return base.OnBegin();
        }

        protected override Task OnEnd()
        {

            return base.OnEnd();
        }
        protected override Task<Response> OnDataHandle(IPacketReader reader)
        {
            Response response = Response.Ok();
            if (CommandAnalyzer.CommandParse<RegeditCommand>(reader.Buffer, out var command, out var playload))
            {
                switch (command)
                {
                    case RegeditCommand.IsOK:
                        {
                            _isConnected = true;
                            response = Response.Ok(new BasicInfoResponse()
                            {
                                IsOK = true
                            });
                        }
                        break;
                    case RegeditCommand.S_NREG_LOAD_REGKEYS:
                        {
                            var input = SerializerUtils.Deserialize<DoLoadRegistryKeyPacket>(playload);
                            response = Response.Ok(HandleGetRegistryKey(input));
                        }
                        break;
                    case RegeditCommand.S_NREG_CREATE_KEY:
                        {
                            var input = SerializerUtils.Deserialize<DoCreateRegistryKeyPacket>(playload);
                            response = Response.Ok(HandleCreateRegistryKey(input));

                        }
                        break;
                    case RegeditCommand.S_NREG_CREATE_VALUE:
                        {
                            var input = SerializerUtils.Deserialize<DoCreateRegistryValuePacket>(playload);
                            response = Response.Ok(HandleCreateRegistryValue(input));

                        }
                        break;
                    case RegeditCommand.S_NREG_RENAME_KEY:
                        {
                            var input = SerializerUtils.Deserialize<DoRenameRegistryKeyPacket>(playload);
                            response = Response.Ok(HandleRenameRegistryKey(input));


                        }
                        break;
                    case RegeditCommand.S_NREG_RENAME_VALUE:
                        {
                            var input = SerializerUtils.Deserialize<DoRenameRegistryValuePacket>(playload);
                            response = Response.Ok(HandleRenameRegistryValue(input));

                        }
                        break;
                    case RegeditCommand.S_NREG_DELETE_KEY:
                        {
                            var input = SerializerUtils.Deserialize<DoDeleteRegistryKeyPacket>(playload);
                            response = Response.Ok(HandleDeleteRegistryKey(input));

                        }
                        break;
                    case RegeditCommand.S_NREG_DELETE_VALUE:
                        {
                            var input = SerializerUtils.Deserialize<DoDeleteRegistryValuePacket>(playload);
                            response = Response.Ok(HandleDeleteRegistryValue(input));

                        }
                        break;
                    case RegeditCommand.S_NREG_CHANGE_VALUE:
                        {
                            var input = SerializerUtils.Deserialize<DoChangeRegistryValuePacket>(playload);
                            response = Response.Ok(HandleChangeRegistryValue(input));

                        }
                        break;
                    default:
                        break;
                }
            }

            return Task.FromResult(response);
        }

        public GetRegistryKeysResponsePacket HandleGetRegistryKey(DoLoadRegistryKeyPacket packet)
        {
            GetRegistryKeysResponsePacket responsePacket = new GetRegistryKeysResponsePacket();
            try
            {
                RegistrySeeker seeker = new RegistrySeeker();
                seeker.BeginSeeking(packet.RootKeyName);

                responsePacket.Matches = seeker.Matches;
                responsePacket.IsError = false;
            }
            catch (Exception e)
            {
                responsePacket.IsError = true;
                responsePacket.ErrorMsg = e.Message;
            }
            responsePacket.RootKey = packet.RootKeyName;
            return responsePacket;
        }

        #region Registry Key Edit

        public GetCreateRegistryKeyResponsePacket HandleCreateRegistryKey(DoCreateRegistryKeyPacket packet)
        {
            GetCreateRegistryKeyResponsePacket responsePacket = new GetCreateRegistryKeyResponsePacket();
            string errorMsg;
            string newKeyName = "";

            try
            {
                responsePacket.IsError = !(RegistryEditor.CreateRegistryKey(packet.ParentPath, out newKeyName, out errorMsg));
            }
            catch (Exception ex)
            {
                responsePacket.IsError = true;
                errorMsg = ex.Message;
            }

            responsePacket.ErrorMsg = errorMsg;
            responsePacket.Match = new RegSeekerMatchPacket
            {
                Key = newKeyName,
                Data = RegistryKeyHelper.GetDefaultValues(),
                HasSubKeys = false
            };
            responsePacket.ParentPath = packet.ParentPath;

            return responsePacket;
        }

        public GetDeleteRegistryKeyResponsePacket HandleDeleteRegistryKey(DoDeleteRegistryKeyPacket packet)
        {
            GetDeleteRegistryKeyResponsePacket responsePacket = new GetDeleteRegistryKeyResponsePacket();
            string errorMsg;
            try
            {
                responsePacket.IsError = !(RegistryEditor.DeleteRegistryKey(packet.KeyName, packet.ParentPath, out errorMsg));
            }
            catch (Exception ex)
            {
                responsePacket.IsError = true;
                errorMsg = ex.Message;
            }
            responsePacket.ErrorMsg = errorMsg;
            responsePacket.ParentPath = packet.ParentPath;
            responsePacket.KeyName = packet.KeyName;

            return responsePacket;
        }

        public GetRenameRegistryKeyResponsePacket HandleRenameRegistryKey(DoRenameRegistryKeyPacket packet)
        {
            GetRenameRegistryKeyResponsePacket responsePacket = new GetRenameRegistryKeyResponsePacket();
            string errorMsg;
            try
            {
                responsePacket.IsError = !(RegistryEditor.RenameRegistryKey(packet.OldKeyName, packet.NewKeyName, packet.ParentPath, out errorMsg));
            }
            catch (Exception ex)
            {
                responsePacket.IsError = true;
                errorMsg = ex.Message;
            }
            responsePacket.ErrorMsg = errorMsg;
            responsePacket.ParentPath = packet.ParentPath;
            responsePacket.OldKeyName = packet.OldKeyName;
            responsePacket.NewKeyName = packet.NewKeyName;

            return responsePacket;
        }

        #endregion

        #region RegistryValue Edit

        public GetCreateRegistryValueResponsePacket HandleCreateRegistryValue(DoCreateRegistryValuePacket packet)
        {
            GetCreateRegistryValueResponsePacket responsePacket = new GetCreateRegistryValueResponsePacket();
            string errorMsg;
            string newKeyName = "";
            try
            {
                responsePacket.IsError = !(RegistryEditor.CreateRegistryValue(packet.KeyPath, packet.Kind, out newKeyName, out errorMsg));
            }
            catch (Exception ex)
            {
                responsePacket.IsError = true;
                errorMsg = ex.Message;
            }
            responsePacket.ErrorMsg = errorMsg;
            responsePacket.Value = RegistryKeyHelper.CreateRegValueData(newKeyName, packet.Kind, packet.Kind.GetDefault());
            responsePacket.KeyPath = packet.KeyPath;

            return responsePacket;
        }


        public GetDeleteRegistryValueResponsePacket HandleDeleteRegistryValue(DoDeleteRegistryValuePacket packet)
        {
            GetDeleteRegistryValueResponsePacket responsePacket = new GetDeleteRegistryValueResponsePacket();
            string errorMsg;
            try
            {
                responsePacket.IsError = !(RegistryEditor.DeleteRegistryValue(packet.KeyPath, packet.ValueName, out errorMsg));
            }
            catch (Exception ex)
            {
                responsePacket.IsError = true;
                errorMsg = ex.Message;
            }
            responsePacket.ErrorMsg = errorMsg;
            responsePacket.ValueName = packet.ValueName;
            responsePacket.KeyPath = packet.KeyPath;

            return responsePacket;
        }

        public GetRenameRegistryValueResponsePacket HandleRenameRegistryValue(DoRenameRegistryValuePacket packet)
        {
            GetRenameRegistryValueResponsePacket responsePacket = new GetRenameRegistryValueResponsePacket();
            string errorMsg;
            try
            {
                responsePacket.IsError = !(RegistryEditor.RenameRegistryValue(packet.OldValueName, packet.NewValueName, packet.KeyPath, out errorMsg));
            }
            catch (Exception ex)
            {
                responsePacket.IsError = true;
                errorMsg = ex.Message;
            }
            responsePacket.ErrorMsg = errorMsg;
            responsePacket.KeyPath = packet.KeyPath;
            responsePacket.OldValueName = packet.OldValueName;
            responsePacket.NewValueName = packet.NewValueName;

            return responsePacket;
        }


        public GetChangeRegistryValueResponsePacket HandleChangeRegistryValue(DoChangeRegistryValuePacket packet)
        {
            GetChangeRegistryValueResponsePacket responsePacket = new GetChangeRegistryValueResponsePacket();
            string errorMsg;
            try
            {
                responsePacket.IsError = !(RegistryEditor.ChangeRegistryValue(packet.Value, packet.KeyPath, out errorMsg));
            }
            catch (Exception ex)
            {
                responsePacket.IsError = true;
                errorMsg = ex.Message;
            }
            responsePacket.ErrorMsg = errorMsg;
            responsePacket.KeyPath = packet.KeyPath;
            responsePacket.Value = packet.Value;

            return responsePacket;
        }

        #endregion
    }
}
