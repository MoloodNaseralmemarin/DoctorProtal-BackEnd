using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class GalleryController : ControllerBase
    {
        private readonly IGalleryService _galleryService;

        public GalleryController(IGalleryService galleryService)
        {
            _galleryService = galleryService;
        }

        [HttpGet]
        public async Task<IActionResult> Get(int pageNumber = 1, int pageSize = 6)
        {
            var result = await _galleryService.GetPagedAsync(pageNumber, pageSize);
            return Ok(result);
        }
    }
}