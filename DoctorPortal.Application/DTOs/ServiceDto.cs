using DoctorPortal.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    /// <summary>Public shape (unchanged: id / title / description).</summary>
    public class ServiceDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    /// <summary>Admin shape with state and audit fields.</summary>
    public class ServiceAdminDto : ServiceDto
    {
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateServiceDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = null!;

        [StringLength(2000)]
        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateServiceDto : CreateServiceDto
    {
    }

    /// <summary>Legacy bulk title update payload.</summary>
    public class UploadServiceDto
    {
        [Range(1, int.MaxValue)]
        public int Id { get; set; }

        [Required]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = null!;
    }

    public class ServiceQueryDto : PagedQueryDto
    {
    }
}
