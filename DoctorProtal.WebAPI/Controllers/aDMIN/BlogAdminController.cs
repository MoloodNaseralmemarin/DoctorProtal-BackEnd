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
    public class BlogAdminController : ControllerBase
    {
        private const string ImageFolder = "blogs";

        private readonly IBlogService _blogService;
        private readonly IFileStorageService _files;

        public BlogAdminController(IBlogService blogService, IFileStorageService files)
        {
            _blogService = blogService;
            _files = files;
        }

        [HttpGet]
        [HttpGet("Index")]
        public async Task<ActionResult<PagedResult<BlogListItemDto>>> GetPaged([FromQuery] BlogQueryDto query)
            => Ok(await _blogService.GetPagedAsync(query));

        [HttpGet("Deleted")]
        public async Task<ActionResult<PagedResult<BlogListItemDto>>> GetDeleted([FromQuery] BlogQueryDto query)
            => Ok(await _blogService.GetDeletedAsync(query));

        [HttpGet("GetById/{id:int}")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<BlogDto>> GetById(int id)
        {
            var blog = await _blogService.GetByIdAsync(id);

            return blog is null
                ? NotFound(new { status = 404, message = "Blog not found." })
                : Ok(blog);
        }

        [HttpPost]
        [HttpPost("Create")]
        public async Task<ActionResult<BlogDto>> Create([FromBody] CreateBlogDto dto)
        {
            var created = await _blogService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("Update/{id:int}")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<BlogDto>> Update(int id, [FromBody] UpdateBlogDto dto)
            => Ok(await _blogService.UpdateAsync(id, dto));

        [HttpPost("{id:int}/Image")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<BlogDto>> UploadImage(int id, IFormFile file)
        {
            var imageUrl = await _files.SaveImageAsync(file, ImageFolder);
            return Ok(await _blogService.SetImageAsync(id, imageUrl));
        }

        [HttpDelete("Delete/{id:int}")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _blogService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id:int}/Restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _blogService.RestoreAsync(id);
            return NoContent();
        }
    }
}
