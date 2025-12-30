using MemoryPack;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core.Utils
{
    public class SerializerUtils
    {
        public static byte[] Serialize<T>(T obj)
        {
            return MemoryPackSerializer.Serialize(obj);
            //using (MemoryStream ms = new MemoryStream())
            //{
            //    Serializer.Serialize(ms, obj);
            //    return ms.ToArray();
            //}
        }
        public static T DeserializeA<T>(byte[] data)
        {
            return MemoryPackSerializer.Deserialize<T>(data);
            //using (MemoryStream ms = new MemoryStream(data))
            //{
            //    return Serializer.Deserialize<T>(ms);
            //}
        }
        public static T Deserialize<T>(byte[] data) where T : new()
        {
            return MemoryPackSerializer.Deserialize<T>(data);
            //using (MemoryStream ms = new MemoryStream(data))
            //{
            //    return Serializer.Deserialize<T>(ms);
            //}
        }
    }
}
