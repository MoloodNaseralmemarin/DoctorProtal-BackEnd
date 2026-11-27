using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Public
{
    /// <summary>Public clinic services. Read-only by design.</summary>
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Public)]
    [ApiController]
    [Route("api/[controller]")]
    public class ServiceController : ControllerBase
    {
        private readonly IServiceService _serviceService;

        public ServiceController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        /// <summary>Active services. "Index" is kept for the existing frontend.</summary>
        [HttpGet]
        [HttpGet("Index")]
        public async Task<ActionResult<List<ServiceDto>>> Get()
            => Ok(await _serviceService.GetAsync());

        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceDto>> GetById(int id)
        {
            var service = await _serviceService.GetPublicByIdAsync(id);

            return service is null
                ? NotFound(new { status = 404, message = "Service not found." })
                : Ok(service);
        }
    }
}
