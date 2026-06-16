using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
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
}