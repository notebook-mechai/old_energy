
using System.Security.Cryptography;
using System.Text;


namespace AfaEnergyDashboard.Application.Utilities
{
    public static class Security
    {
        static string salt = "QxLUF1bgIAdeQX";

        public static string Decrypt(string inputText, string key)
        {
            var inputBytes = Convert.FromBase64String(inputText);
            var pdb = new Rfc2898DeriveBytes(key, Encoding.UTF8.GetBytes(salt), 1000, HashAlgorithmName.SHA1);

            using (var ms = new MemoryStream())
            {
                var alg = Aes.Create();

                alg.Key = pdb.GetBytes(32);
                alg.IV = pdb.GetBytes(16);

                using (var cs = new CryptoStream(ms, alg.CreateDecryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(inputBytes, 0, inputBytes.Length);
                }
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }

        public static string Encrypt(string inputText, string key)
        {
            var inputBytes = Encoding.UTF8.GetBytes(inputText);
            var pdb = new Rfc2898DeriveBytes(key, Encoding.UTF8.GetBytes(salt), 1000, HashAlgorithmName.SHA1);
            using (var ms = new MemoryStream())
            {
                var alg = Aes.Create();

                alg.Key = pdb.GetBytes(32);
                alg.IV = pdb.GetBytes(16);

                using (var cs = new CryptoStream(ms, alg.CreateEncryptor(), CryptoStreamMode.Write))
                {
                    cs.Write(inputBytes, 0, inputBytes.Length);
                }
                return Convert.ToBase64String(ms.ToArray());
            }
        }
    }
}
