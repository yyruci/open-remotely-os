using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;

namespace RemotelyOS.Basic.Utils
{
    public static class ChineseHelper
    {
        // 预编译，提高多次调用性能
        private static readonly Regex HasChineseRegex =
            new Regex(@"\p{IsCJKUnifiedIdeographs}", RegexOptions.Compiled);

        /// <summary>
        /// 只要出现任意一个汉字就返回 true
        /// </summary>
        public static bool ContainsChinese(string text)
        {
            if (string.IsNullOrEmpty(text)) return false;
            return HasChineseRegex.IsMatch(text);
        }
    }
}
