using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Admin
{
    /// <summary>
    /// DoctorProfile is a singleton record.
    /// Only Read and Update exist here — there is deliberately no
    /// Create or Delete endpoint, so no caller can add a second profile
    /// or remove the existing one.
    /// </summary>
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Admin)]
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorProfileAdminController : ControllerBase
    {
        private const string ImageFolder = "doctor";

        private readonly IDoctorPortalService _doctorPortalService;
        private readonly IFileStorageService _files;

        public DoctorProfileAdminController(IDoctorPortalService doctorPortalService, IFileStorageService files)
        {
            _doctorPortalService = doctorPortalService;
            _files = files;
        }

        [HttpGet]
        [HttpGet("Get")]
        public async Task<ActionResult<DoctorProfileDto>> Get()
        {
            var profile = await _doctorPortalService.GetProfileAsync();

            return profile is null
                ? NotFound(new { status = 404, message = "Doctor profile not found." })
                : Ok(profile);
        }

        [HttpPut]
        [HttpPut("Update")]
        public async Task<ActionResult<DoctorProfileDto>> Update([FromBody] UpdateDoctorProfileDto dto)
            => Ok(await _doctorPortalService.UpdateAsync(dto));

        [HttpPost("Image")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<DoctorProfileDto>> UploadImage(IFormFile file)
        {
            var imageUrl = await _files.SaveImageAsync(file, ImageFolder);
            return Ok(await _doctorPortalService.SetImageAsync(imageUrl));
        }
    }
}
