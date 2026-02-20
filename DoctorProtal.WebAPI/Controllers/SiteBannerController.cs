using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/")]
public class SiteBannerController : ControllerBase
{
    private readonly ISiteBannerService _siteBannerService;

    public SiteBannerController(ISiteBannerService siteBannerService)
    {
        _siteBannerService = siteBannerService;
    }

    [Route("site-banner")]
    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var banner = await _siteBannerService.GetAsync();
        return Ok(banner);
    }

    [HttpPut("banner-upload")]
    [Consumes("multipart/form-data")]
    public async Task<IActionResult> Upload([FromForm] UploadSiteBannerDto dto)
    {
        await _siteBannerService.UploadAsync(dto);
        return Ok(new { message = "بنر با موفقیت ذخیره شد" });
    }

}