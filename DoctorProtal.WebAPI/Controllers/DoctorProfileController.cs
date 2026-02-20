using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Mvc;


namespace DoctorPortal.WebAPI.Controllers
{
    [ApiController]
    [Route("api/")]

    public class DoctorProfileController : ControllerBase
    {
        private readonly IDoctorPortalService _doctorPortalService;
        public DoctorProfileController(IDoctorPortalService doctorPortalService)
        {
            _doctorPortalService=doctorPortalService;
        }


        [Route("index")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var banner = await _doctorPortalService.GetAsync();
            return Ok(banner);
        }

        [Route("edit")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] DoctorProfileDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var profile = await _doctorPortalService.GetAsync();
            if (profile == null)
                return NotFound();

            profile.FullName = dto.FullName;
            profile.ClinicInfo = dto.ClinicInfo;
            await _doctorPortalService.UpdateAsync(profile);
            return NoContent();
        }




    }
}
