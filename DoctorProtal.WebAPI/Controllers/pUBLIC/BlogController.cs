using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Common;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Public
{
    /// <summary>Public blog endpoint. Read-only by design.</summary>
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Public)]
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        /// <summary>Published (active) blogs, paged.</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<BlogListItemDto>>> Get([FromQuery] BlogQueryDto query)
            => Ok(await _blogService.GetPublicPagedAsync(query));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<BlogDto>> GetById(int id)
        {
            var blog = await _blogService.GetPublicByIdAsync(id);

            return blog is null
                ? NotFound(new { status = 404, message = "Blog not found." })
                : Ok(blog);
        }
    }
}
