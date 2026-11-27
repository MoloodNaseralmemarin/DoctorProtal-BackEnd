using DoctorPortal.Domain.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    /// <summary>List row (admin and public).</summary>
    public class BlogListItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    /// <summary>Full record (admin and public detail).</summary>
    public class BlogDto : BlogListItemDto
    {
        public string? BodyText { get; set; }
    }

    public class CreateBlogDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(200, MinimumLength = 1)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Description is required.")]
        [StringLength(1000, MinimumLength = 1)]
        public string Description { get; set; } = null!;

        [StringLength(100_000)]
        public string? BodyText { get; set; }

        [StringLength(500)]
        public string? ImageUrl { get; set; }

        public bool IsActive { get; set; } = true;
    }

    public class UpdateBlogDto : CreateBlogDto
    {
    }

    public class BlogQueryDto : PagedQueryDto
    {
    }
}
