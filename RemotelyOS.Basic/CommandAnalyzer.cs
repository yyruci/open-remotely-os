using RemotelyOS7.Core;
using RemotelyOS7.Core.Utils;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Basic
{
    public class CommandAnalyzer
    {
        public byte[] CreateCommandData<TCommand>(TCommand command) where TCommand : Enum
            => CreateCommandData(command, Array.Empty<byte>());

        public byte[] CreateCommandData<TCommand, TData>(TCommand command, TData data) 
            where TCommand : Enum 
            where TData : struct
            => CreateCommandData(command, SerializerUtils.Serialize(data));

        public byte[] CreateCommandData<TCommand>(TCommand command, byte[] data) where TCommand : Enum
        {
            var buffer = new List<byte>();
            buffer.AddRange([245, 255]);//防止校验和为0
            buffer.AddRange(BitConverter.GetBytes(Convert.ToInt32(command)));
            buffer.AddRange(data);
            ushort checkSum = 0;
            if (buffer.Count >= 100)
            {
                var size = 100;
                var digit = buffer.TakeLast(size).ToArray();
                checkSum = CommonUtils.CheckDigit(digit, 0, size);
            }
            else
            {
                checkSum = CommonUtils.CheckDigit(buffer.ToArray(), 0, buffer.Count);
            }

            buffer.InsertRange(0, BitConverter.GetBytes(checkSum));
            return buffer.ToArray();
        }

        public bool CommandParse<TCommand>(byte[] src, out TCommand command, out byte[] data) where TCommand : Enum
        {
            command = default;
            data = Array.Empty<byte>();
            try
            {
                if (src.Length >= 6) //头部数据长度
                {
                    int index = 0;
                    ushort checkSum = BitConverter.ToUInt16(src, index);
                    index += sizeof(ushort);
                    index += sizeof(ushort);//防止校验和为0,增加的冗余数据
                    command = (TCommand)Enum.ToObject(typeof(TCommand), BitConverter.ToInt32(src, index));
                    index += sizeof(int);
                    data = new byte[src.Length - index];
                    Array.Copy(src, index, data, 0, data.Length);

                    ushort sum = 0;
                    var count = src.Length - 2;//整个数据校验和计算，-2是校验和不参与计算
                    if (count >= 100)
                    {
                        var size = 100;
                        var digit = src.TakeLast(size).ToArray();
                        sum = CommonUtils.CheckDigit(digit, 0, size);
                    }
                    else
                    {
                        sum = CommonUtils.CheckDigit(src, 2, count);
                    }

                    return checkSum == sum;
                }
                else
                {
                    return false;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
