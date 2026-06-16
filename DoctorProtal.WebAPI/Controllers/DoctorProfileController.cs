using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Mvc;


namespace DoctorPortal.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]

    public class DoctorProfileController : ControllerBase
    {
        private readonly IDoctorPortalService _doctorPortalService;
        public DoctorProfileController(IDoctorPortalService doctorPortalService)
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
        [HttpGet("profile")]
        public async Task<IActionResult> GetProfile()
        {
            var profile = await _doctorPortalService.GetProfileAsync();
            return Ok(profile);
        }
    }
}
