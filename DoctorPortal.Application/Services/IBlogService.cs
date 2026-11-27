using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;

namespace DoctorPortal.Application.Services
{
    public interface IBlogService
    {
        // Admin
        Task<PagedResult<BlogListItemDto>> GetPagedAsync(BlogQueryDto query);
        Task<PagedResult<BlogListItemDto>> GetDeletedAsync(PagedQueryDto query);
        Task<BlogDto?> GetByIdAsync(int id);
        Task<BlogDto> CreateAsync(CreateBlogDto dto);
        Task<BlogDto> UpdateAsync(int id, UpdateBlogDto dto);
        Task<BlogDto> SetImageAsync(int id, string imageUrl);
        Task DeleteAsync(int id);
        Task RestoreAsync(int id);

        // Public (active records only)
        Task<PagedResult<BlogListItemDto>> GetPublicPagedAsync(BlogQueryDto query);
        Task<BlogDto?> GetPublicByIdAsync(int id);
    }
}
