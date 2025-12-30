using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Channels;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public interface IDataPacket
    {
        /// <summary>
        /// 消息唯一ID
        /// </summary>
        public int MessageId { get; }

        /// <summary>
        /// 动态头
        /// </summary>
        public byte[] Header { get; }

        /// <summary>
        /// 数据缓冲区
        /// </summary>
        public byte[] Buffer { get; }

        /// <summary>
        /// 读取偏移
        /// </summary>
        public int Offset { get; }

        /// <summary>
        /// 数据长度
        /// </summary>
        public int Length { get; }
    }

    public interface IPacketBuilder : IDataPacket
    {

        public byte[] ToBuffer();
    }

    public interface IPacketReader : IDataPacket
    {
        /// <summary>
        /// 数据读取中事件
        /// </summary>
        public event EventHandler<int> OnReading;

        /// <summary>
        /// 当前通信管道
        /// </summary>
        public IConnection Connection { get; }

        /// <summary>
        /// 获取包头数据
        /// </summary>
        /// <returns></returns>
        public byte[] GetPacketHeadData();

        /// <summary>
        /// 数据包读取完成
        /// </summary>
        public bool IsCompleted { get; }

        /// <summary>
        /// 读取数据内容
        /// </summary>
        /// <param name="offset">目标偏移</param>
        /// <param name="token">设置一个取消等待的源</param>
        /// <returns></returns>
        public Task<int> ReadAsync(int offset, int length, CancellationToken token);

        /// <summary>
        /// 读取数据
        /// </summary>
        /// <returns></returns>
        public Task<bool> WaitReadToEndAsync(CancellationToken token);
    }
}
