using System.Security.Cryptography;

namespace CoffeeBeans.Web.Helpers
{
    // تشفير كلمات المرور بطريقة PBKDF2 آمنة، بدون الحاجة لأي باكدج خارجي إضافي
    public static class PasswordHasher
    {
        private const int SaltSize = 16;   // 128 بت
        private const int HashSize = 32;   // 256 بت
        private const int Iterations = 100_000;

        public static string HashPassword(string password)
        {
            using var rfc2898 = new Rfc2898DeriveBytes(password, SaltSize, Iterations, HashAlgorithmName.SHA256);
            var salt = rfc2898.Salt;
            var hash = rfc2898.GetBytes(HashSize);
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.', 3);
            if (parts.Length != 3) return false;

            var iterations = int.Parse(parts[0]);
            var salt = Convert.FromBase64String(parts[1]);
            var storedHashBytes = Convert.FromBase64String(parts[2]);

            using var rfc2898 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256);
            var computedHash = rfc2898.GetBytes(storedHashBytes.Length);

            return CryptographicOperations.FixedTimeEquals(computedHash, storedHashBytes);
        }
    }
}