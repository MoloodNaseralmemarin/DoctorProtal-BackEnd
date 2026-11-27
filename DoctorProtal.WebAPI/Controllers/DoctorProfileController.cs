using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers
{
    /// <summary>Public doctor profile. Read-only by design.</summary>
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorProfileController : ControllerBase
    {
        private readonly IDoctorPortalService _doctorPortalService;

        public DoctorProfileController(IDoctorPortalService doctorPortalService)
        {
            _doctorPortalService = doctorPortalService;
        }

        /// <summary>Returns the single doctor profile.</summary>
        [HttpGet("profile")]
        public async Task<ActionResult<DoctorProfileDto>> GetProfile()
        {
            var profile = await _doctorPortalService.GetProfileAsync();

            return profile is null
                ? NotFound(new { status = 404, message = "Doctor profile not found." })
                : Ok(profile);
        }
    }
}
