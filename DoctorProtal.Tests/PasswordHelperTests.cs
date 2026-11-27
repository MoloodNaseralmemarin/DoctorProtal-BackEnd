using DoctorPortal.Domain.Helpers;
using System.Security.Cryptography;
using System.Text;

namespace DoctorProtal.Tests
{
    public class PasswordHelperTests
    {
        [Fact]
        public void New_hash_verifies_and_rejects_wrong_password()
        {
            var hash = PasswordHelper.HashPassword("Secret123!");

            Assert.True(PasswordHelper.VerifyPassword("Secret123!", hash));
            Assert.False(PasswordHelper.VerifyPassword("wrong", hash));
            Assert.False(PasswordHelper.NeedsRehash(hash));
        }

        [Fact]
        public void Legacy_sha256_hashes_keep_working_and_are_flagged_for_upgrade()
        {
            const string password = "OldPassword1";
            var salt = Guid.NewGuid().ToString("N");

            using var sha = SHA256.Create();
            var hash = Convert.ToBase64String(
                sha.ComputeHash(Encoding.UTF8.GetBytes(password + salt)));
            var legacy = $"{salt}:{hash}";

            Assert.True(PasswordHelper.VerifyPassword(password, legacy));
            Assert.False(PasswordHelper.VerifyPassword("nope", legacy));
            Assert.True(PasswordHelper.NeedsRehash(legacy));
        }

        [Fact]
        public void Empty_password_never_verifies()
        {
            Assert.False(PasswordHelper.VerifyPassword("", "anything"));
            Assert.False(PasswordHelper.VerifyPassword("x", null));
        }
    }
}
