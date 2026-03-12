using System.Security.Cryptography;
using Microsoft.AspNetCore.Cryptography.KeyDerivation;

namespace Catalog.Infrastructure.Security
{
    public static class PasswordHasher
    {
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            var hash = Convert.ToBase64String(
                                KeyDerivation.Pbkdf2(
                                    password,
                                    salt,
                                    KeyDerivationPrf.HMACSHA256,
                                    10000,
                                    32));

            return $"{Convert.ToBase64String(salt)}.{hash}";
        }

        public static bool VerifyPassword(string password, string storedHash)
        {
            var parts = storedHash.Split('.');

            var salt = Convert.FromBase64String(parts[0]);

            var hash = Convert.ToBase64String(
                                KeyDerivation.Pbkdf2(
                                    password,
                                    salt,
                                    KeyDerivationPrf.HMACSHA256,
                                    10000,
                                    32));

            return hash == parts[1];
        }
    }
}
