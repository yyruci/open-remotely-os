using RemotelyOS.Basic;
using RemotelyOS7.Core;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Service.Launcher.Controller
{
    public class SlaveController : CommonController
    {
        public override string Name => "被控指令控制";

        protected override Task<Response> OnDataHandle(byte[] data, int lenght)
        {
            return base.OnDataHandle(data, lenght);
        }
    }
}
