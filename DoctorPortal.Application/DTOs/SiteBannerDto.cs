

using Microsoft.AspNetCore.Http;

namespace DoctorPortal.Application.DTOs
{
    public class SiteBannerDto
    {
        public string ImageUrl { get; set; }
    }
    public class UploadSiteBannerDto
    {
        public int Id { get; set; }
        public IFormFile Image { get; set; }
    }
}