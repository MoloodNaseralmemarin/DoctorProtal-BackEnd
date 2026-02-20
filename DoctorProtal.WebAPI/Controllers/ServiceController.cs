using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.WebAPI.Controllers
{
    [Route("api/")]
    [ApiController]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _serviceService;
        public ServiceController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }


        [Route("service")]
        [HttpGet]
        public async Task<IActionResult> Get()
        {
            var services = await _serviceService.GetAsync();
            return Ok(services);
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _serviceService.GetAllAsync());
        }

        // PUT
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(
               [FromBody] UploadServiceDto dto)
        {
            var result = await _serviceService.UpdateAsync(dto);

            if (result == null)
                return NotFound();

            return Ok(result);
        }

    }
}
