using System.Security.Cryptography;

namespace Orion_GKK_UI.Security
{
    /// <summary>
    /// PBKDF2 (HMAC-SHA256) tabanlı şifre hash doğrulayıcı.
    /// Saklanan format: v1|iterasyon|saltBase64|hashBase64
    /// Hash üretimi deploy sırasında yapılır; uygulama yalnızca doğrulama yapar.
    /// </summary>
    public static class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int KeySize = 32;

        /// <summary>
        /// Yeni bir hash üretir (kullanıcı ekleme/şifre değiştirme senaryoları için).
        /// </summary>
        public static string Hash(string password, int iterations = 100_000)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
            byte[] key = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, KeySize);
            return $"v1|{iterations}|{Convert.ToBase64String(salt)}|{Convert.ToBase64String(key)}";
        }

        /// <summary>
        /// Verilen düz metin şifreyi saklanan hash ile sabit-zamanlı olarak karşılaştırır.
        /// </summary>
        public static bool Verify(string password, string? storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            var parts = storedHash.Split('|');
            if (parts.Length != 4 || parts[0] != "v1")
                return false;

            if (!int.TryParse(parts[1], out int iterations) || iterations <= 0)
                return false;

            byte[] salt;
            byte[] expectedKey;
            try
            {
                salt = Convert.FromBase64String(parts[2]);
                expectedKey = Convert.FromBase64String(parts[3]);
            }
            catch (FormatException)
            {
                return false;
            }

            byte[] actualKey = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, HashAlgorithmName.SHA256, expectedKey.Length);
            return CryptographicOperations.FixedTimeEquals(actualKey, expectedKey);
        }
    }
}
