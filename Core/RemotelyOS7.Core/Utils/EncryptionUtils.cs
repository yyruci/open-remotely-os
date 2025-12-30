using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace RemotelyOS7.Core
{
    public class EncryptionUtils
    {
        /// <summary>
        /// Aes加密-ECB模式
        /// </summary>
        /// <param name="src">待加密字符</param>
        /// <param name="secretKey">密钥</param>
        public static byte[] EncryptionAES_ECB(byte[] src, int offset, int len, string secretKey)
        {
            //加密后的字节数组
            byte[] encryByte;

            using (Aes aes = Aes.Create())
            {
                //密钥
                aes.Key = Encoding.UTF8.GetBytes(secretKey);
                //加密模式
                aes.Mode = CipherMode.ECB;
                //填充模式
                aes.Padding = PaddingMode.PKCS7;

                //加密器
                ICryptoTransform encryptor = aes.CreateEncryptor();

                using (ICryptoTransform decryptor = aes.CreateEncryptor())
                {
                    encryByte = decryptor.TransformFinalBlock(src, offset, len);
                }
                //创建内存流
                //using (MemoryStream memoryStream = new MemoryStream())
                //{
                //    //创建加密流（存储在内存流中）
                //    using (CryptoStream cryptoStream = new CryptoStream(memoryStream, encryptor, CryptoStreamMode.Write))
                //    {
                //        cryptoStream.Write(src, offset, len);
                //    }
                //    encryByte = memoryStream.ToArray();
                //}
            }

            return encryByte;
        }
        /// <summary>
        /// Aes解密-ECB模式
        /// </summary>
        /// <param name="decryString">待解密字符</param>
        /// <param name="secretKey">密钥</param>
        public static byte[] DecryptionAES_ECB(byte[] encryByte, int offset, int len, string secretKey)
        {
            byte[]? bytes = null;
            using (Aes aes = Aes.Create())
            {
                //密钥
                aes.Key = Encoding.UTF8.GetBytes(secretKey);
                //加密模式
                aes.Mode = CipherMode.ECB;
                //填充模式
                aes.Padding = PaddingMode.PKCS7;

                //解密器
                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    bytes = decryptor.TransformFinalBlock(encryByte, offset, len);
                }
            }
            return bytes;
        }
    }
}
