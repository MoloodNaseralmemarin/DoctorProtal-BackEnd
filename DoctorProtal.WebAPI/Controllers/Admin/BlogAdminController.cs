using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Blogs;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers
{
    [Authorize]
    [ApiController]
    [Route("api/[controller]")]
    public class BlogAdminController : ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogAdminController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [HttpGet("Index")]
        public async Task<IActionResult> Get(int pageNumber = 1, int pageSize = 3)
        {
            var result = await _blogService.GetPagedAsync(pageNumber, pageSize);
            return Ok(result);
        }

        [HttpPost("Create")]
        public async Task<IActionResult> Create(Blog model)
        {
            await _blogService.CreateAsync(model);
            return Ok();
        }

        [HttpGet("GetById/{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _blogService.GetByIdAsync(id);

            if (item == null)
                return NotFound();

            return Ok(item);
        }

        [HttpPut("Update/{id:int}")]
        public async Task<IActionResult> Update(int id, Blog model)
        {
            await _blogService.UpdateAsync(id, model);
            return NoContent();
        }

        [HttpDelete("Delete/{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _blogService.DeleteAsync(id);
            return NoContent();
        }
    }
}