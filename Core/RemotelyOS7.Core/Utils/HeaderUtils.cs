using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public static class HeaderUtils
    {
        public static T ToHeader<T>(this byte[] header) where T : HeaderBase, new()
        {
            var desc = new T();
            desc.FromBuffer(header);
            return desc;
        }
        public static byte[] ToHeaderData(this HeaderBase header)
        {
            return header.ToBytes().ToArray();
        }

    }
    public abstract class HeaderBase
    {
        protected int Index { get; set; }
        public abstract bool FromBuffer(byte[] header);

        public abstract List<byte> ToBytes();
    }
}
