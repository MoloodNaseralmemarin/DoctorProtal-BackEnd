using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;

namespace DoctorPortal.Application.Services
{
    public interface IUserService
    {
        /// <summary>Returns null when the credentials are invalid or the account is inactive.</summary>
        Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto);

        Task<PagedResult<UserDto>> GetPagedAsync(UserQueryDto query);
        Task<PagedResult<UserDto>> GetDeletedAsync(PagedQueryDto query);
        Task<UserDto?> GetByIdAsync(int id);
        Task<UserDto> CreateAsync(CreateUserDto dto);
        Task<UserDto> UpdateAsync(int id, UpdateUserDto dto);
        Task ChangePasswordAsync(int id, ChangePasswordDto dto);
        Task DeleteAsync(int id);
        Task RestoreAsync(int id);
    }
}
