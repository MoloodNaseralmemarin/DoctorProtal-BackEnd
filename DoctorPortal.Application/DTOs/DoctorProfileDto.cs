using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    public class DoctorProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public string ClinicInfo { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
    }

    /// <summary>
    /// Update payload for the single existing profile.
    /// There is deliberately no create/delete counterpart.
    /// </summary>
    public class UpdateDoctorProfileDto
    {
        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(50, MinimumLength = 1)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "ClinicInfo is required.")]
        [StringLength(1000, MinimumLength = 1)]
        public string ClinicInfo { get; set; } = null!;
    }
}
