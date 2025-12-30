using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.FileManagement.Core
{
    public class FileStreamManagement : IDisposable
    {
        private ConcurrentDictionary<string, FileStreamContext> _readWriteStreams = new ConcurrentDictionary<string, FileStreamContext>();

        public FileStreamManagement()
        {
            Task.Run(async () =>
            {
                while (true)
                {
                    try
                    {
                        var now = DateTime.Now;
                        foreach (var stream in _readWriteStreams.Values.ToArray())
                        {
                            if ((now - stream.LastAccessTime).TotalMilliseconds > 60_000)
                            {
                                _readWriteStreams.TryRemove(stream.FileStream.Name, out _);
                            }
                        }
                    }
                    catch (Exception)
                    {
                    }
                    finally
                    {
                        await Task.Delay(5000);
                    }

                }
            });
        }

        public void Dispose()
        {
            foreach (var item in _readWriteStreams.Values.ToArray())
            {
                if (_readWriteStreams.TryRemove(item.FileStream.Name, out var ctx))
                {
                    ctx.FileStream.Close();
                    ctx.FileStream.Dispose();
                }
            }
        }

        public byte[] ReadFile(string path, long index, long size)
        {
            DateTime now = DateTime.Now;
            if (!_readWriteStreams.TryGetValue(path, out var ctx))
            {
                if (File.Exists(path))
                    File.SetAttributes(path, FileAttributes.Normal);
                _readWriteStreams.TryAdd(path, ctx = new FileStreamContext
                {
                    FileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite),
                    LastAccessTime = now
                });
            }
            if (ctx is { })
            {
                lock (ctx)
                {
                    ctx.LastAccessTime = now;
                    var bytes = new byte[size];
                    ctx.FileStream.Seek(index, SeekOrigin.Begin);
                    var len = ctx.FileStream.Read(bytes, 0, bytes.Length);
                    if (len < size)
                    {
                        return bytes.Take(len).ToArray();
                    }
                    return bytes;
                }
            }

            throw new Exception();
        }

        public bool WriteFile(string path, byte[] bytes, long index)
        {
            DateTime now = DateTime.Now;
            if (!_readWriteStreams.TryGetValue(path, out var ctx))
            {
                if (!Directory.Exists(Path.GetDirectoryName(path)))
                    Directory.CreateDirectory(Path.GetDirectoryName(path));

                if (File.Exists(path))
                    File.SetAttributes(path, FileAttributes.Normal);
                _readWriteStreams.TryAdd(path, ctx = new FileStreamContext
                {
                    FileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite),
                    LastAccessTime = now
                });
            }
            if (ctx is { })
            {
                lock (ctx)
                {
                    ctx.LastAccessTime = now;
                    ctx.FileStream.Seek(index, SeekOrigin.Begin);
                    ctx.FileStream.Write(bytes, 0, bytes.Length);
                    ctx.FileStream.Flush();
                    return true;
                }
            }

            throw new Exception();
        }
        public bool SetLenght(string path, long len)
        {
            DateTime now = DateTime.Now;
            if (!_readWriteStreams.TryGetValue(path, out var ctx))
            {
                if (!Directory.Exists(Path.GetDirectoryName(path)))
                    Directory.CreateDirectory(Path.GetDirectoryName(path));

                if (File.Exists(path))
                    File.SetAttributes(path, FileAttributes.Normal);
                _readWriteStreams.TryAdd(path, ctx = new FileStreamContext
                {
                    FileStream = new FileStream(path, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.ReadWrite),
                    LastAccessTime = now
                });
            }

            if (ctx is { })
            {
                lock (ctx)
                {
                    ctx.LastAccessTime = now;
                    ctx.FileStream.SetLength(len);
                    ctx.FileStream.Seek(0, SeekOrigin.Begin);
                    ctx.FileStream.Flush();
                    return true;
                }
            }
            return false;
        }

        public bool Release(string path)
        {
            if (_readWriteStreams.TryRemove(path, out var ctx))
            {
                ctx.FileStream.Flush();
                ctx.FileStream.Close();
                ctx.FileStream.Dispose();
                return true;
            }
            return false;
        }


        class FileStreamContext
        {
            public FileStream FileStream { get; set; }

            public DateTime LastAccessTime { get; set; }
        }
    }
}
