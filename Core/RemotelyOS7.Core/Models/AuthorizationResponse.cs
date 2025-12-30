using MemoryPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core.Models
{
    [MemoryPackable]
    public partial struct AuthorizationResponse
    {
        public long Id { get; set; }
        public bool Status { get; set; }

        public string Message { get; set; }
    }
}
