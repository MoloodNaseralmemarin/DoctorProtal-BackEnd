using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DoctorPortal.WebAPI.Controllers.Admin
{
    /// <summary>
    /// The footer is a single aggregate: main fields, address lines,
    /// service titles, social links and URL-bearing links.
    /// </summary>
    [Authorize(Roles = Roles.Admin)]
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Admin)]
    [ApiController]
    [Route("api/[controller]")]
    public class FooterAdminController : ControllerBase
    {
        private const string LogoFolder = "footer";

        private readonly IFooterService _footerService;
        private readonly IFileStorageService _files;

        public FooterAdminController(IFooterService footerService, IFileStorageService files)
        {
            _footerService = footerService;
            _files = files;
        }

        [HttpGet]
        public async Task<ActionResult<FooterAdminDto>> Get()
        {
            var footer = await _footerService.GetAdminAsync();

            return footer is null
                ? NotFound(new { status = 404, message = "Footer has not been created yet." })
                : Ok(footer);
        }

        /// <summary>Creates the footer; rejected when one already exists.</summary>
        [HttpPost]
        public async Task<ActionResult<FooterAdminDto>> Create([FromBody] UpdateFooterDto dto)
            => Ok(await _footerService.CreateAsync(dto));

        [HttpPut]
        [HttpPut("Update")]
        public async Task<ActionResult<FooterAdminDto>> Update([FromBody] UpdateFooterDto dto)
            => Ok(await _footerService.UpdateAsync(dto));

        [HttpPost("logo")]
        [Consumes("multipart/form-data")]
        public async Task<ActionResult<FooterAdminDto>> UploadLogo(IFormFile file)
        {
            var current = await _footerService.GetAdminAsync();
            var imageUrl = await _files.SaveImageAsync(file, LogoFolder);
            var updated = await _footerService.SetLogoAsync(imageUrl);

            _files.TryDelete(current?.LogoUrl, LogoFolder);

            return Ok(updated);
        }

        /// <summary>Soft-deletes the footer and all of its children.</summary>
        [HttpDelete]
        public async Task<IActionResult> Delete()
        {
            await _footerService.DeleteAsync();
            return NoContent();
        }

        [HttpPost("restore")]
        public async Task<ActionResult<FooterAdminDto>> Restore()
            => Ok(await _footerService.RestoreAsync());

        // ---------- Address lines ----------

        [HttpPost("address-lines")]
        public async Task<ActionResult<FooterAdminDto>> AddAddressLine([FromBody] UpsertFooterAddressLineDto dto)
            => Ok(await _footerService.AddAddressLineAsync(dto));

        [HttpPut("address-lines/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> UpdateAddressLine(int id, [FromBody] UpsertFooterAddressLineDto dto)
            => Ok(await _footerService.UpdateAddressLineAsync(id, dto));

        [HttpDelete("address-lines/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> DeleteAddressLine(int id)
            => Ok(await _footerService.DeleteAddressLineAsync(id));

        [HttpPost("address-lines/{id:int}/restore")]
        public async Task<ActionResult<FooterAdminDto>> RestoreAddressLine(int id)
            => Ok(await _footerService.RestoreAddressLineAsync(id));

        // ---------- Service titles ----------

        [HttpPost("services")]
        public async Task<ActionResult<FooterAdminDto>> AddService([FromBody] UpsertFooterServiceDto dto)
            => Ok(await _footerService.AddServiceAsync(dto));

        [HttpPut("services/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> UpdateService(int id, [FromBody] UpsertFooterServiceDto dto)
            => Ok(await _footerService.UpdateServiceAsync(id, dto));

        [HttpDelete("services/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> DeleteService(int id)
            => Ok(await _footerService.DeleteServiceAsync(id));

        [HttpPost("services/{id:int}/restore")]
        public async Task<ActionResult<FooterAdminDto>> RestoreService(int id)
            => Ok(await _footerService.RestoreServiceAsync(id));

        // ---------- Social links ----------

        [HttpPost("socials")]
        public async Task<ActionResult<FooterAdminDto>> AddSocial([FromBody] UpsertFooterSocialDto dto)
            => Ok(await _footerService.AddSocialAsync(dto));

        [HttpPut("socials/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> UpdateSocial(int id, [FromBody] UpsertFooterSocialDto dto)
            => Ok(await _footerService.UpdateSocialAsync(id, dto));

        [HttpDelete("socials/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> DeleteSocial(int id)
            => Ok(await _footerService.DeleteSocialAsync(id));

        [HttpPost("socials/{id:int}/restore")]
        public async Task<ActionResult<FooterAdminDto>> RestoreSocial(int id)
            => Ok(await _footerService.RestoreSocialAsync(id));

        // ---------- Navigation / useful / service links ----------

        [HttpPost("links")]
        public async Task<ActionResult<FooterAdminDto>> AddLink([FromBody] UpsertFooterLinkDto dto)
            => Ok(await _footerService.AddLinkAsync(dto));

        [HttpPut("links/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> UpdateLink(int id, [FromBody] UpsertFooterLinkDto dto)
            => Ok(await _footerService.UpdateLinkAsync(id, dto));

        [HttpDelete("links/{id:int}")]
        public async Task<ActionResult<FooterAdminDto>> DeleteLink(int id)
            => Ok(await _footerService.DeleteLinkAsync(id));

        [HttpPost("links/{id:int}/restore")]
        public async Task<ActionResult<FooterAdminDto>> RestoreLink(int id)
            => Ok(await _footerService.RestoreLinkAsync(id));
    }
}
