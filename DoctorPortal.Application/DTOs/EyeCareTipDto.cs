using DoctorPortal.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    public class EyeCareTipDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? BodyText { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateEyeCareTipDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(700, MinimumLength = 1)]
        public string Description { get; set; } = null!;

        [StringLength(100000)]
        public string? BodyText { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateEyeCareTipDto : CreateEyeCareTipDto
    {
    }

    public class EyeCareTipQueryDto : PagedQueryDto
    {
    }
}
