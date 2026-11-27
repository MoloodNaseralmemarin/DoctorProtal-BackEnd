using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.WebAPI.Swagger;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

namespace DoctorPortal.WebAPI.Controllers.Admin
{
    [ApiExplorerSettings(GroupName = SwaggerDocNames.Admin)]
    [ApiController]
    [Route("api/login")]
    public class AccountController : ControllerBase
    {
        private readonly IUserService _userService;

        public AccountController(IUserService userService)
        {
            _userService = userService;
        }

        /// <summary>Exchanges username + password for a JWT.</summary>
        /// <remarks>Limited to 5 attempts per minute per client IP.</remarks>
        [AllowAnonymous]
        [EnableRateLimiting("login")]
        [HttpPost]
        public async Task<ActionResult<LoginResponseDto>> Login([FromBody] LoginRequestDto dto)
        {
            var result = await _userService.LoginAsync(dto);

            if (result is null)
                return Unauthorized(new { status = 401, message = "Invalid username or password." });

            return Ok(result);
        }
    }
}
