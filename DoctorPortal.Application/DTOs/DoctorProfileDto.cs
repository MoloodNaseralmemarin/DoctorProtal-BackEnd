using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    public class DoctorProfileDto
    {
        public string FullName { get; set; } = string.Empty;
        public string ClinicInfo { get; set; } = string.Empty;
        public string? Specialty { get; set; }
        public string? Education { get; set; }
        public string? Services { get; set; }
        public string? ImageUrl { get; set; }
    }

    /// <summary>
    /// Update payload for the single existing profile.
    /// There is deliberately no create/delete counterpart.
    /// </summary>
    public class UpdateDoctorProfileDto
    {
        [Required(ErrorMessage = "FullName is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string FullName { get; set; } = null!;

        [Required(ErrorMessage = "ClinicInfo is required.")]
        [StringLength(20000, MinimumLength = 1)]
        public string ClinicInfo { get; set; } = null!;

        [StringLength(200)]
        public string? Specialty { get; set; }

        [StringLength(200)]
        public string? Education { get; set; }

        [StringLength(500)]
        public string? Services { get; set; }
    }
}
