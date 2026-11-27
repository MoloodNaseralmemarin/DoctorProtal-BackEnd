using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Public
{
    /// <summary>Public site banner. Read-only by design.</summary>
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Public)]
    [ApiController]
    [Route("api/[controller]")]
    public class SiteBannerController : ControllerBase
    {
        private readonly ISiteBannerService _siteBannerService;

        public SiteBannerController(ISiteBannerService siteBannerService)
        {
            _siteBannerService = siteBannerService;
        }

        /// <summary>Current banner; "site-banner" is kept for the existing frontend.</summary>
        [HttpGet]
        [HttpGet("site-banner")]
        public async Task<ActionResult<SiteBannerDto>> Get()
        {
            var banner = await _siteBannerService.GetAsync();

            return banner is null
                ? NotFound(new { status = 404, message = "Site banner not found." })
                : Ok(banner);
        }
    }
}
