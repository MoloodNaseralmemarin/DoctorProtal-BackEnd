using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceAdminController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        public ServiceAdminController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }
        [HttpPut("update")]
        public async Task<IActionResult> UpdateAynic(
               [FromBody] List<UploadServiceDto> dtos)
        {
            if (dtos == null || !dtos.Any())
                return BadRequest("List is empty");

            var result = await _serviceService.UpdateAsync(dtos);

            if (result == null || !result.Any())
                return NotFound();

            return NoContent();
        }

    }
}
