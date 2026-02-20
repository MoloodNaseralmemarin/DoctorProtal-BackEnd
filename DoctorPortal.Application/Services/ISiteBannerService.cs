using DoctorPortal.Application.DTOs;

namespace DoctorPortal.Application.Services
{
    public interface ISiteBannerService
    {
        Task<SiteBannerDto> GetAsync();
        Task UploadAsync(UploadSiteBannerDto dto);
    }
}
