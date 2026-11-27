using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Common;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Public
{
    /// <summary>Public gallery endpoint. Read-only by design.</summary>
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Public)]
    [ApiController]
    [Route("api/[controller]")]
    public class GalleryController : ControllerBase
    {
        private readonly IGalleryService _galleryService;

        public GalleryController(IGalleryService galleryService)
        {
            _galleryService = galleryService;
        }

        /// <summary>Active gallery images, paged (defaults kept for the existing frontend).</summary>
        [HttpGet]
        public async Task<ActionResult<PagedResult<GalleryImageDto>>> Get(int pageNumber = 1, int pageSize = 6)
            => Ok(await _galleryService.GetPagedAsync(pageNumber, pageSize));

        [HttpGet("{id:int}")]
        public async Task<ActionResult<GalleryImageDto>> GetById(int id)
        {
            var image = await _galleryService.GetPublicByIdAsync(id);

            return image is null
                ? NotFound(new { status = 404, message = "Gallery image not found." })
                : Ok(image);
        }
    }
}
