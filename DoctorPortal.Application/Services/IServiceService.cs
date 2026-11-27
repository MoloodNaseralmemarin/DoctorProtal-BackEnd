using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;

namespace DoctorPortal.Application.Services
{
    public interface IServiceService
    {
        // Public
        Task<List<ServiceDto>> GetAsync();
        Task<PagedResult<ServiceDto>> GetPublicPagedAsync(ServiceQueryDto query);
        Task<ServiceDto?> GetPublicByIdAsync(int id);

        // Admin
        Task<PagedResult<ServiceAdminDto>> GetPagedAsync(ServiceQueryDto query);
        Task<PagedResult<ServiceAdminDto>> GetDeletedAsync(PagedQueryDto query);
        Task<ServiceAdminDto?> GetByIdAsync(int id);
        Task<ServiceAdminDto> CreateAsync(CreateServiceDto dto);
        Task<ServiceAdminDto> UpdateAsync(int id, UpdateServiceDto dto);
        Task<List<ServiceDto>> UpdateAsync(List<UploadServiceDto> dtos);
        Task DeleteAsync(int id);
        Task RestoreAsync(int id);
    }
}
