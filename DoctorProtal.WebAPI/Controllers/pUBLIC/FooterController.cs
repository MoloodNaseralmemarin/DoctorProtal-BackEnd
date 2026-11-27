using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Public
{
    /// <summary>Public footer endpoint. Read-only by design.</summary>
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Public)]
    [ApiController]
    [Route("api/[controller]")]
    public class FooterController : ControllerBase
    {
        private readonly IFooterService _footerService;

        public FooterController(IFooterService footerService)
        {
            _footerService = footerService;
        }

        /// <summary>Published footer content; 404 when unpublished or missing.</summary>
        [HttpGet]
        public async Task<ActionResult<FooterDto>> GetFooter()
        {
            var footer = await _footerService.GetFooterAsync();

            return footer is null
                ? NotFound(new { status = 404, message = "Footer is not available." })
                : Ok(footer);
        }
    }
}
