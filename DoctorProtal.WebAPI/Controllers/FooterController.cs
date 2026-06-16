using DoctorPortal.Application.Services;
using Microsoft.AspNetCore.Mvc;

[ApiController]
[Route("api/[controller]")]
public class FooterController : ControllerBase
{
    private readonly IFooterService _footerService;

    public FooterController(IFooterService footerService)
    {
        _footerService = footerService;
    }

    [HttpGet]
    public async Task<IActionResult> GetFooter()
    {
        var footer = await _footerService.GetFooterAsync();

        if (footer == null)
            return NotFound();

        return Ok(footer);
    }
}
