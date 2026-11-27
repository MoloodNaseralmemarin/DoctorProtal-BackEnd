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
    public class GalleryAdminController : ControllerBase
    {
        private const string ImageFolder = "galleryImages";

        private readonly IGalleryService _galleryService;
        private readonly IFileStorageService _files;

        public GalleryAdminController(IGalleryService galleryService, IFileStorageService files)
        {
            _galleryService = galleryService;
            _files = files;
        }

        [HttpGet]
        [HttpGet("Index")]
        public async Task<ActionResult<PagedResult<GalleryAdminDto>>> GetPaged([FromQuery] GalleryQueryDto query)
            => Ok(await _galleryService.GetAdminPagedAsync(query));

        [HttpGet("Deleted")]
        public async Task<ActionResult<PagedResult<GalleryAdminDto>>> GetDeleted([FromQuery] GalleryQueryDto query)
            => Ok(await _galleryService.GetDeletedAsync(query));

        [HttpGet("GetById/{id:int}")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<GalleryAdminDto>> GetById(int id)
        {
            var image = await _galleryService.GetAdminByIdAsync(id);

            return image is null
                ? NotFound(new { status = 404, message = "Gallery image not found." })
                : Ok(image);
        }

        [HttpPost]
        [HttpPost("Create")]
        public async Task<ActionResult<GalleryAdminDto>> Create([FromBody] CreateGalleryImageDto dto)
        {
            var created = await _galleryService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        /// <summary>Creates a gallery image from an uploaded file.</summary>
        [HttpPost("Upload")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<GalleryAdminDto>> Upload([FromForm] UploadGalleryImageDto dto)
        {
            var imageUrl = await _files.SaveImageAsync(dto.Image!, ImageFolder);

            var created = await _galleryService.CreateAsync(new CreateGalleryImageDto
            {
                Title = dto.Title,
                ImageUrl = imageUrl,
                IsActive = dto.IsActive
            });

            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("Update/{id:int}")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<GalleryAdminDto>> Update(int id, [FromBody] UpdateGalleryImageDto dto)
            => Ok(await _galleryService.UpdateAsync(id, dto));

        /// <summary>Replaces the image file of an existing record.</summary>
        [HttpPut("{id:int}/Image")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<GalleryAdminDto>> ReplaceImage(int id, IFormFile file)
        {
            var imageUrl = await _files.SaveImageAsync(file, ImageFolder);
            return Ok(await _galleryService.SetImageAsync(id, imageUrl));
        }

        [HttpDelete("Delete/{id:int}")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _galleryService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id:int}/Restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _galleryService.RestoreAsync(id);
            return NoContent();
        }
    }
}
