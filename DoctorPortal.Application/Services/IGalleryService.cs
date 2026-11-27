using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;

namespace DoctorPortal.Application.Services
{
    public interface IGalleryService
    {
        // Public
        Task<PagedResult<GalleryImageDto>> GetPagedAsync(int pageNumber, int pageSize);
        Task<GalleryImageDto?> GetPublicByIdAsync(int id);

        // Admin
        Task<PagedResult<GalleryAdminDto>> GetAdminPagedAsync(GalleryQueryDto query);
        Task<PagedResult<GalleryAdminDto>> GetDeletedAsync(PagedQueryDto query);
        Task<GalleryAdminDto?> GetAdminByIdAsync(int id);
        Task<GalleryAdminDto> CreateAsync(CreateGalleryImageDto dto);
        Task<GalleryAdminDto> UpdateAsync(int id, UpdateGalleryImageDto dto);
        Task<GalleryAdminDto> SetImageAsync(int id, string imageUrl);
        Task DeleteAsync(int id);
        Task RestoreAsync(int id);
    }
}
