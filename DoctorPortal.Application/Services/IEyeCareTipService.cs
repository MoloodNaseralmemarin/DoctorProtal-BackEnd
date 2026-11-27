using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;

namespace DoctorPortal.Application.Services
{
    public interface IEyeCareTipService
    {
        // Admin
        Task<PagedResult<EyeCareTipDto>> GetPagedAsync(EyeCareTipQueryDto query);
        Task<PagedResult<EyeCareTipDto>> GetDeletedAsync(PagedQueryDto query);
        Task<EyeCareTipDto?> GetByIdAsync(int id);
        Task<EyeCareTipDto> CreateAsync(CreateEyeCareTipDto dto);
        Task<EyeCareTipDto> UpdateAsync(int id, UpdateEyeCareTipDto dto);
        Task DeleteAsync(int id);
        Task RestoreAsync(int id);

        // Public (active records only)
        Task<PagedResult<EyeCareTipDto>> GetPublicPagedAsync(EyeCareTipQueryDto query);
        Task<EyeCareTipDto?> GetPublicByIdAsync(int id);
        Task<List<EyeCareTipDto>> GetActiveAsync();
    }
}
