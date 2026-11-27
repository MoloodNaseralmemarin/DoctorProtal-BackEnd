using DoctorPortal.Domain.Common;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    /// <summary>Public gallery item; ImageUrl is an absolute URL.</summary>
    public class GalleryImageDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? ImageUrl { get; set; }
        public bool IsActive { get; set; }
    }

    public class GalleryAdminDto : GalleryImageDto
    {
        /// <summary>Absolute URL for preview in the admin panel.</summary>
        public string? FullImageUrl { get; set; }

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class CreateGalleryImageDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "ImageUrl is required.")]
        [StringLength(500, MinimumLength = 1)]
        public string ImageUrl { get; set; } = null!;

        public bool IsActive { get; set; } = true;
    }

    public class UpdateGalleryImageDto : CreateGalleryImageDto
    {
    }

    /// <summary>Multipart create (upload + metadata in one request).</summary>
    public class UploadGalleryImageDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string Title { get; set; } = null!;

        public bool IsActive { get; set; } = true;

        public IFormFile? Image { get; set; }
    }

    public class GalleryQueryDto : PagedQueryDto
    {
    }
}
