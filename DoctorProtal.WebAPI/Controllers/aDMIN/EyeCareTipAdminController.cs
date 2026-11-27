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
    public class EyeCareTipAdminController : ControllerBase
    {
        private readonly IEyeCareTipService _service;

        public EyeCareTipAdminController(IEyeCareTipService service)
        {
            _service = service;
        }

        [HttpGet]
        [HttpGet("Index")]
        public async Task<ActionResult<PagedResult<EyeCareTipDto>>> GetPaged([FromQuery] EyeCareTipQueryDto query)
            => Ok(await _service.GetPagedAsync(query));

        [HttpGet("Deleted")]
        public async Task<ActionResult<PagedResult<EyeCareTipDto>>> GetDeleted([FromQuery] EyeCareTipQueryDto query)
            => Ok(await _service.GetDeletedAsync(query));

        [HttpGet("GetById/{id:int}")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<EyeCareTipDto>> GetById(int id)
        {
            var tip = await _service.GetByIdAsync(id);

            return tip is null
                ? NotFound(new { status = 404, message = "Eye care tip not found." })
                : Ok(tip);
        }

        [HttpPost]
        [HttpPost("Create")]
        public async Task<ActionResult<EyeCareTipDto>> Create([FromBody] CreateEyeCareTipDto dto)
        {
            var created = await _service.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("Update/{id:int}")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<EyeCareTipDto>> Update(int id, [FromBody] UpdateEyeCareTipDto dto)
            => Ok(await _service.UpdateAsync(id, dto));

        [HttpDelete("Delete/{id:int}")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _service.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id:int}/Restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _service.RestoreAsync(id);
            return NoContent();
        }
    }
}
