using DoctorPortal.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    public class LoginRequestDto
    {
        [Required(ErrorMessage = "UserName is required.")]
        [StringLength(100, MinimumLength = 1)]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 1)]
        public string Password { get; set; } = null!;
    }

    public class LoginResponseDto
    {
        public string Token { get; set; } = string.Empty;
        public DateTime ExpiresAtUtc { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
    }

    /// <summary>Admin read model — never contains the password hash.</summary>
    public class UserDto
    {
        public int Id { get; set; }
        public string FullName { get; set; } = string.Empty;
        public string UserName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateUserDto
    {
        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "UserName is required.")]
        [StringLength(100, MinimumLength = 3)]
        [RegularExpression("^[A-Za-z0-9._-]+$", ErrorMessage = "UserName may only contain letters, digits, dot, underscore or dash.")]
        public string UserName { get; set; } = null!;

        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = null!;

        [Required(ErrorMessage = "Role is required.")]
        [StringLength(50, MinimumLength = 1)]
        public string Role { get; set; } = "Admin";

        public bool IsActive { get; set; } = true;
    }

    public class UpdateUserDto
    {
        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "Role is required.")]
        [StringLength(50, MinimumLength = 1)]
        public string Role { get; set; } = "Admin";

        public bool IsActive { get; set; } = true;
    }

    public class ChangePasswordDto
    {
        [Required(ErrorMessage = "Password is required.")]
        [StringLength(100, MinimumLength = 8)]
        public string Password { get; set; } = null!;
    }

    public class UserQueryDto : PagedQueryDto
    {
    }
}
