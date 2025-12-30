using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS.Basic.Utils
{
    public static class EnumHelper
    {
        public static TAttribute? GetAttribute<TAttribute>(this Enum @enum) where TAttribute : Attribute
        {
            FieldInfo? info = @enum.GetType().GetField(@enum.ToString());
            return info?.GetCustomAttribute<TAttribute>();
        }

        public static string GetDescription(this Enum @enum)
        {
            return @enum.GetAttribute<DescriptionAttribute>()?.Description ?? @enum.ToString();
        }

        public static bool HasAttribute<TAttribute>(this Enum @enum) where TAttribute : Attribute
        {
            return @enum.GetAttribute<TAttribute>() != null;
        }
    }
}
