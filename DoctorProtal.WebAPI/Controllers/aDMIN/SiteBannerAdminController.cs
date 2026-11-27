using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Admin
{
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Admin)]
    [ApiController]
    [Route("api/[controller]")]
    public class SiteBannerAdminController : ControllerBase
    {
        private const string ImageFolder = "sitebanner";

        private readonly ISiteBannerService _siteBannerService;
        private readonly IFileStorageService _files;

        public SiteBannerAdminController(ISiteBannerService siteBannerService, IFileStorageService files)
        {
            _siteBannerService = siteBannerService;
            _files = files;
        }

        [HttpGet]
        public async Task<ActionResult<List<SiteBannerDto>>> GetAll()
            => Ok(await _siteBannerService.GetAdminListAsync());

        /// <summary>Replaces the single banner image.</summary>
        [HttpPut("banner-upload")]
        [HttpPost("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<SiteBannerDto>> Upload([FromForm] UploadSiteBannerDto dto)
        {
            var previous = await _siteBannerService.GetCurrentImageValueAsync();

            var imageUrl = await _files.SaveImageAsync(dto.Image!, ImageFolder);
            var banner = await _siteBannerService.SetImageAsync(imageUrl);

            _files.TryDelete(previous, ImageFolder);

            return Ok(banner);
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _siteBannerService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id:int}/Restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _siteBannerService.RestoreAsync(id);
            return NoContent();
        }
    }
}
