using DoctorPortal.Application.DTOs;

namespace DoctorPortal.Application.Services
{
    public interface ISiteBannerService
    {
        /// <summary>The single live banner shown on the public site, or null.</summary>
        Task<SiteBannerDto?> GetAsync();

        Task<List<SiteBannerDto>> GetAdminListAsync(bool includeDeleted = false);

        /// <summary>Creates the banner when missing, otherwise updates it.</summary>
        Task<SiteBannerDto> SetImageAsync(string imageUrl);

        /// <summary>Current stored image value, used to clean up the replaced file.</summary>
        Task<string?> GetCurrentImageValueAsync();

        Task DeleteAsync(int id);

        Task RestoreAsync(int id);
    }
}
