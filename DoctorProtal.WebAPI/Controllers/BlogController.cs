using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Blogs;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class BlogController : ControllerBase
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
            => Ok(await _blogService.GetAllAsync());

        [HttpGet("{id:int}")]
        public async Task<IActionResult> Get(int id)
        {
            var item = await _blogService.GetByIdAsync(id);
            if (item == null) return NotFound();
            return Ok(item);
        }

        [HttpGet("active")]
        public async Task<IActionResult> GetActive()
            => Ok(await _blogService.GetActiveAsync());

        [HttpPost]
        public async Task<IActionResult> Create(Blog model)
        {
            var id = await _blogService.CreateAsync(model);
            return Ok(new { id });
        }

        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Blog model)
        {
            await _blogService.UpdateAsync(id, model);
            return NoContent();
        }

        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _blogService.DeleteAsync(id);
            return NoContent();
        }
    }

}
