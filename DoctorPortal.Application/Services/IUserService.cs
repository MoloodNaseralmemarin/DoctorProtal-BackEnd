using DoctorPortal.Application.DTOs;


namespace DoctorPortal.Application.Services
{
    public interface IUserService
    {
        Task<string?> LoginAsync(LoginRequestDto dto);
    }
}
