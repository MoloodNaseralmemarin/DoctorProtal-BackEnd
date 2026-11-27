using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Common;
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
    public class ServiceAdminController : ControllerBase
    {
        private readonly IServiceService _serviceService;

        public ServiceAdminController(IServiceService serviceService)
        {
            _serviceService = serviceService;
        }

        [HttpGet]
        [HttpGet("Index")]
        public async Task<ActionResult<PagedResult<ServiceAdminDto>>> GetPaged([FromQuery] ServiceQueryDto query)
            => Ok(await _serviceService.GetPagedAsync(query));

        [HttpGet("Deleted")]
        public async Task<ActionResult<PagedResult<ServiceAdminDto>>> GetDeleted([FromQuery] ServiceQueryDto query)
            => Ok(await _serviceService.GetDeletedAsync(query));

        [HttpGet("GetById/{id:int}")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<ServiceAdminDto>> GetById(int id)
        {
            var service = await _serviceService.GetByIdAsync(id);

            return service is null
                ? NotFound(new { status = 404, message = "Service not found." })
                : Ok(service);
        }

        [HttpPost]
        [HttpPost("Create")]
        public async Task<ActionResult<ServiceAdminDto>> Create([FromBody] CreateServiceDto dto)
        {
            var created = await _serviceService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("Update/{id:int}")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<ServiceAdminDto>> Update(int id, [FromBody] UpdateServiceDto dto)
            => Ok(await _serviceService.UpdateAsync(id, dto));

        /// <summary>Legacy bulk title update used by the existing admin screen.</summary>
        [HttpPut("update")]
        public async Task<ActionResult<List<ServiceDto>>> BulkUpdate([FromBody] List<UploadServiceDto> dtos)
        {
            if (dtos is null || dtos.Count == 0)
                return BadRequest(new { status = 400, message = "List is empty." });

            var result = await _serviceService.UpdateAsync(dtos);

            if (result.Count == 0)
                return NotFound(new { status = 404, message = "No matching services found." });

            return Ok(result);
        }

        [HttpDelete("Delete/{id:int}")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _serviceService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id:int}/Restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _serviceService.RestoreAsync(id);
            return NoContent();
        }
    }
}
