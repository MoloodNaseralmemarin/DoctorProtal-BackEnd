using Microsoft.AspNetCore.Http;

namespace DoctorPortal.Application.DTOs
{
    public class SiteBannerDto
    {
        public int Id { get; set; }
        public string? ImageUrl { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

    public class UploadSiteBannerDto
    {
        public int Id { get; set; }
        public IFormFile? Image { get; set; }
    }
}
