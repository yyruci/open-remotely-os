using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core;
public class DefaultLoggerFactory : ILoggerFactory
{
    public static bool IsDebugEnabled { get; set; }
    public DefaultLoggerFactory()
    {
        var process = Process.GetCurrentProcess();
        var logs = Path.Combine(Path.GetDirectoryName(process.MainModule.FileName), "logs");
        if (!Directory.Exists(logs))
            Directory.CreateDirectory(logs);

        Task.Factory.StartNew(async () =>
        {
            while (!cts.IsCancellationRequested)
            {
                IsDebugEnabled = File.Exists("./debug");
                await Task.Delay(5000);
            }

        }, TaskCreationOptions.LongRunning);

        Task.Factory.StartNew(async () =>
        {
            while (!cts.IsCancellationRequested)
            {
                var now = DateTime.Now;
                using StreamWriter fs = new StreamWriter(Path.Combine(logs, $"{now.ToString("yyyyMMdd")}.txt"), true);
                bool isLoop = true;
                do
                {
                    while (logsQueue.Count > 0 && logsQueue.TryDequeue(out var item))
                    {
#if DEBUG
                        Console.WriteLine($"{item.time}-{item.log}");
#endif
                        await fs.WriteLineAsync(item.log);
                        await fs.FlushAsync();
                        if (item.time.Day != now.Day)
                            isLoop = false;
                    }
                    logsEvent.Wait();
                    cts.Token.ThrowIfCancellationRequested();
                    await Task.Delay(1000);
                } while (isLoop);

            }

        }, TaskCreationOptions.LongRunning);
        //var loggerRepository = LogManager.GetRepository(Assembly.GetEntryAssembly());
        //XmlConfigurator.Configure(loggerRepository, new FileInfo("log4net.config"));
    }
    private readonly ManualResetEventSlim logsEvent = new ManualResetEventSlim(false);
    private readonly ConcurrentQueue<(string log, DateTime time)> logsQueue = new ConcurrentQueue<(string log, DateTime time)>();
    private readonly CancellationTokenSource cts = new CancellationTokenSource();
    public ILogger CreateLogger<T>()
    {
        return new DefalutLogger(typeof(T).FullName, (log, time) =>
        {
            if (!cts.IsCancellationRequested)
            {
                logsQueue.Enqueue((log, time));
                logsEvent.Set();
            }
        });
    }

    public ILogger CreateLogger(string name)
    {
        return new DefalutLogger(name, (log, time) =>
        {
            if (!cts.IsCancellationRequested)
            {
                logsQueue.Enqueue((log, time));
                logsEvent.Set();
            }
        });
    }


    public class DefalutLogger : ILogger
    {
        private readonly string _name;
        private readonly Action<string, DateTime> _log;
        public DefalutLogger(string name, Action<string, DateTime> log)
        {
            _name = name;
            _log = log;
            //_log = LogManager.GetLogger(name);
        }

        private DateTime _lastTime = DateTime.Now;
        private bool _isExit = false;

        public event Action<LogLevel, string> OnLogged;

        public void Debug(string msg)
        {
            var now = DateTime.Now;
            if (DefaultLoggerFactory.IsDebugEnabled)
            {

                var log = $"{now} [{_name}] [Debug] [{Thread.CurrentThread.ManagedThreadId}] {msg}";
                _log?.Invoke(log, now);
                Console.WriteLine(log);
                System.Diagnostics.Debug.WriteLine(log);
            }
            //Console.WriteLine($"{_name} {DateTime.Now}:{msg}");
        }

        public void Info(string msg)
        {
            var now = DateTime.Now;
            _log?.Invoke($"{now} [{_name}] [Info] [{Thread.CurrentThread.ManagedThreadId}] {msg}", now);
            //Console.WriteLine($"{_name} {DateTime.Now}:{msg}");
        }

        public void Warn(string msg)
        {
            var now = DateTime.Now;
            _log?.Invoke($"{now} [{_name}] [Warn] [{Thread.CurrentThread.ManagedThreadId}] {msg}", now);
        }

        public void Error(string msg)
        {
            var now = DateTime.Now;
            _log?.Invoke($"{now} [{_name}] [Error] [{Thread.CurrentThread.ManagedThreadId}] {msg}", now);
            //Console.WriteLine($"{_name} {DateTime.Now}:{msg}");
        }

        public void Fatal(string msg)
        {
            if (DefaultLoggerFactory.IsDebugEnabled)
            {
                var now = DateTime.Now;
                _log?.Invoke($"{now} [{_name}] [Fatal] [{Thread.CurrentThread.ManagedThreadId}] {msg}", now);
            }
        }

        public void Trace(string msg)
        {
            if (DefaultLoggerFactory.IsDebugEnabled)
            {
                var now = DateTime.Now;
                _log?.Invoke($"{now} [{_name}] [Trace] [{Thread.CurrentThread.ManagedThreadId}] {msg}", now);
            }
        }
    }
}