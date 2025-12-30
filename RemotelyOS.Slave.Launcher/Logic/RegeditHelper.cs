using Microsoft.Win32;
using System;

namespace RemotelyOS.Slave.Launcher.Helpers
{

    public class RegeditHelper
    {
        public static bool SetValue(string node, string value)
        {
            bool result = true;
            try
            {
                RegistryKey key = Registry.CurrentUser;
                RegistryKey software = key.CreateSubKey("SYSTEM\\SoftWare\\RemotelyOS");
                software.SetValue(node, value);
            }
            catch
            {
                result = false;
            }

            return result;
        }

        public static string? GetValue(string node)
        {
            string value = null;

            try
            {
                RegistryKey key = Registry.CurrentUser;
                RegistryKey software = key.OpenSubKey("SYSTEM\\SoftWare\\RemotelyOS");
                value = software.GetValue(node)?.ToString();
            }
            catch { }

            return value;
        }
    }
}