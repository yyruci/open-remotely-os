using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public interface IDataHandler
    {
        Task OnPacketHandle(IPacketReaderConnection connection, IPacketReader dataPacket);

        Task OnDisconnected(IPacketReaderConnection connection);
    }

    public class Response
    {
        public static Response Ok(byte[] data) => GetResponse(true, data);
        public static Response Ok<T>(T o) => GetResponse(true, SerializerUtils.Serialize(o));
        public static Response Ok() => GetResponse(true, Array.Empty<byte>());


        public static Response No(byte[] data) => GetResponse(false, data);
        public static Response No<T>(T o) => GetResponse(false, SerializerUtils.Serialize(o));
        public static Response No() => GetResponse(false, Array.Empty<byte>());
        private static Response GetResponse(bool isOK, byte[] data) => new Response()
        {
            IsOK = isOK,
            Data = data
        };
        public bool IsOK { get; private set; }

        public required byte[] Data { get; set; }

        public T? GetData<T>() where T : new()
        {
            if (Data.Length <= 0)
                return default;

            return SerializerUtils.Deserialize<T>(Data);
        }

        public static implicit operator bool(Response response)
        {
            return response.IsOK;
        }
    }
}
