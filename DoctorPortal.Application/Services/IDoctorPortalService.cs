using DoctorPortal.Application.DTOs;

namespace DoctorPortal.Application.Services
{
    /// <summary>
    /// DoctorProfile is a singleton: read + update only.
    /// There is intentionally no create or delete operation.
    /// </summary>
    public interface IDoctorPortalService
    {
        Task<DoctorProfileDto?> GetProfileAsync();

        Task<DoctorProfileDto> UpdateAsync(UpdateDoctorProfileDto dto);

        Task<DoctorProfileDto> SetImageAsync(string imageUrl);
    }
}
