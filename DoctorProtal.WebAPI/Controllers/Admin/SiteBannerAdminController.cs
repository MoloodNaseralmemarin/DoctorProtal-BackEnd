using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class SiteBannerAdminController : ControllerBase
    {
        private readonly ISiteBannerService _siteBannerService;

        public SiteBannerAdminController(ISiteBannerService siteBannerService)
        {
            _siteBannerService = siteBannerService;
        }
        [HttpPut("banner-upload")]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> Upload([FromForm] UploadSiteBannerDto dto)
        {
            await _siteBannerService.UploadAsync(dto);
            return Ok(new { message = "بنر با موفقیت ذخیره شد" });
        }

    }
}