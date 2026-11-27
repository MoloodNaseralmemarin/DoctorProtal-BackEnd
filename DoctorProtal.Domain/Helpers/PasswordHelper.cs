using System.Security.Cryptography;
using System.Text;

namespace DoctorPortal.Domain.Helpers
{
    /// <summary>
    /// Password hashing.
    /// New hashes use PBKDF2-SHA256. Hashes written by the previous
    /// implementation ("salt:sha256base64") are still accepted so existing
    /// accounts keep working; they are re-hashed on the next successful login.
    /// </summary>
    public static class PasswordHelper
    {
        private const int Iterations = 100_000;
        private const int SaltSize = 16;
        private const int KeySize = 32;
        private const string Prefix = "v2";

        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password must not be empty.", nameof(password));

            var salt = RandomNumberGenerator.GetBytes(SaltSize);
            var key = Rfc2898DeriveBytes.Pbkdf2(
                Encoding.UTF8.GetBytes(password), salt, Iterations, HashAlgorithmName.SHA256, KeySize);

            return string.Join(':',
                Prefix,
                Iterations.ToString(),
                Convert.ToBase64String(salt),
                Convert.ToBase64String(key));
        }

        public static bool VerifyPassword(string password, string? storedHash)
        {
            if (string.IsNullOrWhiteSpace(password) || string.IsNullOrWhiteSpace(storedHash))
                return false;

            var parts = storedHash.Split(':');

            return parts.Length switch
            {
                4 when parts[0] == Prefix => VerifyPbkdf2(password, parts),
                2 => VerifyLegacySha256(password, parts[0], parts[1]),
                _ => false
            };
        }

        /// <summary>True when the stored hash is in the legacy format and should be upgraded.</summary>
        public static bool NeedsRehash(string? storedHash)
            => !string.IsNullOrWhiteSpace(storedHash)
               && !storedHash.StartsWith(Prefix + ":", StringComparison.Ordinal);

        private static bool VerifyPbkdf2(string password, string[] parts)
        {
            if (!int.TryParse(parts[1], out var iterations) || iterations <= 0)
                return false;

            try
            {
                var salt = Convert.FromBase64String(parts[2]);
                var expected = Convert.FromBase64String(parts[3]);
                var actual = Rfc2898DeriveBytes.Pbkdf2(
                    Encoding.UTF8.GetBytes(password), salt, iterations, HashAlgorithmName.SHA256, expected.Length);

                return CryptographicOperations.FixedTimeEquals(actual, expected);
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool VerifyLegacySha256(string password, string salt, string hash)
        {
            try
            {
                using var sha = SHA256.Create();
                var computed = Convert.ToBase64String(
                    sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt)));

                return CryptographicOperations.FixedTimeEquals(
                    Encoding.UTF8.GetBytes(hash),
                    Encoding.UTF8.GetBytes(computed));
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}
