using System.Security.Cryptography;
using System.Text;

namespace CipherVault.Utilities
{
    public class EncryptionService
    {
        private readonly string _key = "12345678901234561234567890123456";
        private readonly string _iv = "1234567890123456";

        public string Encrypt(string plainText)
        {
            using Aes aes = Aes.Create();

            aes.Key = Encoding.UTF8.GetBytes(_key);
            aes.IV = Encoding.UTF8.GetBytes(_iv);

            ICryptoTransform encryptor = aes.CreateEncryptor();

            using MemoryStream ms = new MemoryStream();

            using CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write);

            using StreamWriter sw = new StreamWriter(cs);

            sw.Write(plainText);

            sw.Close();

            return Convert.ToBase64String(ms.ToArray());
        }

        public string Decrypt(string cipherText)
        {
            using Aes aes = Aes.Create();

            aes.Key = Encoding.UTF8.GetBytes(_key);
            aes.IV = Encoding.UTF8.GetBytes(_iv);

            ICryptoTransform decryptor = aes.CreateDecryptor();

            byte[] buffer = Convert.FromBase64String(cipherText);

            using MemoryStream ms = new MemoryStream(buffer);

            using CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read);

            using StreamReader sr = new StreamReader(cs);

            return sr.ReadToEnd();
        }
    }
}