using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.Users
{
    public class User : BaseEntity
    {
        [Required]
        public string FullName { get; set; } = null!;

        [Required]
        public string UserName { get; set; } = null!;

        [Required]
        public string PasswordHash { get; set; } = null!;

        /// <summary>Authorization role. "Admin" grants access to every admin endpoint.</summary>
        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = Roles.Admin;

        public bool IsActive { get; set; } = true;
    }

    public static class Roles
    {
        public const string Admin = "Admin";
        public const string Viewer = "Viewer";
    }
}
