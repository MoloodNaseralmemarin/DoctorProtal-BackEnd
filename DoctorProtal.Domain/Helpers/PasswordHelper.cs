using System.Security.Cryptography;
using System.Text;

namespace DoctorPortal.Domain.Helpers
{
    public static class PasswordHelper
    {
        // هش کردن رمز
        public static string HashPassword(string password)
        {
            var salt = Guid.NewGuid().ToString("N"); // salt تصادفی
            var combined = password + salt;
            using var sha = SHA256.Create();
            var hash = Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(combined)));
            return $"{salt}:{hash}";
        }

        // بررسی رمز
        public static bool VerifyPassword(string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            var parts = storedHash.Split(':');
            if (parts.Length != 2)
                return false;

            var salt = parts[0];
            var hash = parts[1];

            using var sha = SHA256.Create();
            var computedHash = Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt)));

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(hash),
                Encoding.UTF8.GetBytes(computedHash)
            );
        }

    }
}
