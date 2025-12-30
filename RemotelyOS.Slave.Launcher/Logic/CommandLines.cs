using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Slave.Launcher.Logic
{
    public class CommandLines
    {
        private Dictionary<string, string> _arguments = new Dictionary<string, string>();

        public CommandLines(string arg)
        : this(ParseCommandLine(arg))
        {
        }
        
        public CommandLines(string[] args)
        {
            for (int i = 0; i < args.Length; i++)
            {
                var arg = args[i];
                
                // 支持 -key:value 格式
                if (arg.Contains(':'))
                {
                    var splits = arg.Split(':', 2, StringSplitOptions.RemoveEmptyEntries);
                    if (splits.Length == 2)
                    {
                        _arguments[splits[0]] = splits[1];
                        continue;
                    }
                }
                
                // 支持 -key value 格式
                if (arg.StartsWith("-") && i + 1 < args.Length && !args[i + 1].StartsWith("-"))
                {
                    _arguments[arg] = args[i + 1];
                    i++; // 跳过下一个参数（已作为值使用）
                }
                else
                {
                    // 单独的标志参数
                    _arguments[arg] = arg;
                }
            }
        }

        public string? GetArgument(string key)
        {
            return _arguments.ContainsKey(key) ? _arguments[key] : null;
        }
        
        /// <summary>
        /// 解析命令行字符串，正确处理引号
        /// </summary>
        private static string[] ParseCommandLine(string commandLine)
        {
            if (string.IsNullOrWhiteSpace(commandLine))
                return Array.Empty<string>();
            
            var args = new List<string>();
            var currentArg = new StringBuilder();
            bool inQuotes = false;
            
            for (int i = 0; i < commandLine.Length; i++)
            {
                char c = commandLine[i];
                
                if (c == '"')
                {
                    inQuotes = !inQuotes;
                }
                else if (c == ' ' && !inQuotes)
                {
                    if (currentArg.Length > 0)
                    {
                        args.Add(currentArg.ToString());
                        currentArg.Clear();
                    }
                }
                else
                {
                    currentArg.Append(c);
                }
            }
            
            if (currentArg.Length > 0)
            {
                args.Add(currentArg.ToString());
            }
            
            return args.ToArray();
        }
    }
}
