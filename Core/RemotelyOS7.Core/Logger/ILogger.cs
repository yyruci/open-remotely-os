using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public interface ILoggerFactory
    {
        public ILogger CreateLogger<T>();

        public ILogger CreateLogger(string name);
    }

    public delegate void StringLogDelegate(string log);

    public interface ILogger
    {
        /// <summary>
        /// Trace
        /// </summary>
        /// <param name="o">记录的对象</param>
        void Trace(string o);

        /// <summary>
        /// Fatal
        /// </summary>
        /// <param name="o">记录的对象</param>
        void Fatal(string o);

        /// <summary>
        /// Debug
        /// </summary>
        /// <param name="o">记录的对象</param>
        void Debug(string o);

        /// <summary>
        /// Info
        /// </summary>
        /// <param name="o">记录的对象</param>
        void Info(string o);

        /// <summary>
        /// Warn
        /// </summary>
        /// <param name="o">记录的对象</param>
        void Warn(string o);

        /// <summary>
        /// Error
        /// </summary>
        /// <param name="o">记录的对象</param>
        void Error(string o);
    }

    public enum LogLevel
    {
        Trace,
        Fatal,
        Debug,
        Info,
        Warning,
        Error
    }
}
