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
    public class UserAdminController : ControllerBase
    {
        private readonly IUserService _userService;

        public UserAdminController(IUserService userService)
        {
            _userService = userService;
        }

        [HttpGet]
        [HttpGet("Index")]
        public async Task<ActionResult<PagedResult<UserDto>>> GetPaged([FromQuery] UserQueryDto query)
            => Ok(await _userService.GetPagedAsync(query));

        [HttpGet("Deleted")]
        public async Task<ActionResult<PagedResult<UserDto>>> GetDeleted([FromQuery] UserQueryDto query)
            => Ok(await _userService.GetDeletedAsync(query));

        [HttpGet("GetById/{id:int}")]
        [HttpGet("{id:int}")]
        public async Task<ActionResult<UserDto>> GetById(int id)
        {
            var user = await _userService.GetByIdAsync(id);

            return user is null
                ? NotFound(new { status = 404, message = "User not found." })
                : Ok(user);
        }

        [HttpPost]
        [HttpPost("Create")]
        public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserDto dto)
        {
            var created = await _userService.CreateAsync(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }

        [HttpPut("Update/{id:int}")]
        [HttpPut("{id:int}")]
        public async Task<ActionResult<UserDto>> Update(int id, [FromBody] UpdateUserDto dto)
            => Ok(await _userService.UpdateAsync(id, dto));

        [HttpPut("{id:int}/Password")]
        public async Task<IActionResult> ChangePassword(int id, [FromBody] ChangePasswordDto dto)
        {
            await _userService.ChangePasswordAsync(id, dto);
            return NoContent();
        }

        [HttpDelete("Delete/{id:int}")]
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _userService.DeleteAsync(id);
            return NoContent();
        }

        [HttpPost("{id:int}/Restore")]
        public async Task<IActionResult> Restore(int id)
        {
            await _userService.RestoreAsync(id);
            return NoContent();
        }
    }
}
