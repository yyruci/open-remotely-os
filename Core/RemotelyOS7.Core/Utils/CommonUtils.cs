using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public class CommonUtils
    {
        public static int GenerateId()
        {
            return Guid.NewGuid().GetHashCode();
        }
        public static string GenerateGuidId()
        {
            return Guid.NewGuid().ToString();
        }

        public static ushort CheckDigit(byte[] buffer, int index, int count)
        {
            long result = 0;
            for (int i = 0; i < count; i++)
            {
                result += buffer[index + i];
            }

            return (ushort)(result & 0xffff);
        }

        public static string Md5(string input)
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(input);
            var hashBytes = md5.ComputeHash(inputBytes);
            var sb = new StringBuilder();
            foreach (var hashByte in hashBytes)
            {
                sb.Append(hashByte.ToString("X2"));
            }
            return sb.ToString();
        }
    }
}
