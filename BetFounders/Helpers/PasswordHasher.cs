using System.Security.Cryptography;
namespace BetFounders.Helpers
{

    public static class PasswordHasher
    {
        public static void CreatePasswordHash(string password, out byte[] passwordHash, out byte[] passwordSalt)
        {
            using var hmac = new Rfc2898DeriveBytes(password, saltSize: 32, iterations: 100_000, HashAlgorithmName.SHA256);

            passwordSalt = hmac.Salt;
            passwordHash = hmac.GetBytes(64);
        }

        public static async Task<bool> VerifyPassword(string password, byte[] storedHash, byte[] storedSalt)
        {
            using var hmac = new Rfc2898DeriveBytes(password, storedSalt, 100_000, HashAlgorithmName.SHA256);

            var computedHash = hmac.GetBytes(64);
            return CryptographicOperations.FixedTimeEquals(computedHash, storedHash);
        }
    }

}
