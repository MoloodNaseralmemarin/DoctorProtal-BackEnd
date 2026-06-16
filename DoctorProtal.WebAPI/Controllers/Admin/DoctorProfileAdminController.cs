using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;


namespace DoctorPortal.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class DoctorProfileAdminController : ControllerBase
    {
        private readonly IDoctorPortalService _doctorPortalService;
        public DoctorProfileAdminController(IDoctorPortalService doctorPortalService)
        {
            _doctorPortalService=doctorPortalService;
        }

        /// <summary>
        /// Retrieves the main doctor profile information.
        /// Returns a single static doctor record for the portal.
        /// </summary>
        /// <returns>Doctor profile data</returns>
        /// <summary>
        /// دریافت اطلاعات پروفایل اصلی پزشک.
        /// این متد فقط یک رکورد ثابت را برمی‌گرداند.
        /// </summary>

        [HttpPut]
        [Route("Update")]
        public async Task<IActionResult> Update([FromBody] DoctorProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var profile = await _doctorPortalService.GetProfileAsync();
            if (profile == null)
                return NotFound();

            profile.FullName = dto.FullName;
            profile.ClinicInfo = dto.ClinicInfo;
            await _doctorPortalService.UpdateAsync(profile);
            return NoContent();
        }
    }
}
