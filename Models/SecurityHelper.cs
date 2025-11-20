using System;
using System.Security.Cryptography;

namespace CampusRoomFinder.Models
{
    public static class SecurityHelper
    {
        public static (string hash, string salt) HashPassword(string password)
        {
            using var rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[16]; rng.GetBytes(salt);
            using var derive = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            var hash = derive.GetBytes(32);
            return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
        }

        public static bool VerifyPassword(string password, string storedHashBase64, string storedSaltBase64)
        {
            var salt = Convert.FromBase64String(storedSaltBase64);
            using var derive = new Rfc2898DeriveBytes(password, salt, 100_000, HashAlgorithmName.SHA256);
            var hash = derive.GetBytes(32);
            return Convert.ToBase64String(hash) == storedHashBase64;
        }
    }
}
