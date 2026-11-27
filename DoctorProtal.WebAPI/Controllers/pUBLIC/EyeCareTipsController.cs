using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Common;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Public
{
    /// <summary>Public eye care tips endpoint. Read-only by design.</summary>
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Public)]
    [ApiController]
    [Route("api/[controller]")]
    public class EyeCareTipsController : ControllerBase
    {
        private readonly IEyeCareTipService _service;

        public EyeCareTipsController(IEyeCareTipService service)
        {
            _service = service;
        }

        /// <summary>Active tips, paged (defaults kept for the existing frontend).</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<EyeCareTipDto>>> Get(
            int pageNumber = 1,
            int pageSize = 3,
            string? search = null,
            string? sortBy = null,
            bool sortDescending = false)
        {
            var query = new EyeCareTipQueryDto
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                Search = search,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            return Ok(await _service.GetPublicPagedAsync(query));
        }

        [HttpGet("{id:int}")]
        public async Task<ActionResult<EyeCareTipDto>> GetById(int id)
        {
            var tip = await _service.GetPublicByIdAsync(id);

            return tip is null
                ? NotFound(new { status = 404, message = "Eye care tip not found." })
                : Ok(tip);
        }

        [HttpGet("active")]
        public async Task<ActionResult<List<EyeCareTipDto>>> GetActive()
            => Ok(await _service.GetActiveAsync());
    }
}
