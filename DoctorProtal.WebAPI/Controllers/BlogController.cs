using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.Services;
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

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetById(int id)
        {
            var item = await _blogService.GetByIdAsync(id);
            if (item == null)
                return NotFound();

            return Ok(item);
        }
    }

}
