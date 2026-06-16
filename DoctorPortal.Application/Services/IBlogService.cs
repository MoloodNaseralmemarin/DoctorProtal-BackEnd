
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.EyeCareTips;

namespace DoctorPortal.Application.Services
{
    public interface IBlogService
    {
        Task<IEnumerable<Blog>> GetAllAsync();
        Task<Blog?> GetByIdAsync(int id);
        Task<IEnumerable<Blog>> GetActiveAsync();
        Task CreateAsync(Blog model);
        Task UpdateAsync(int id, Blog model);
        Task DeleteAsync(int id);


        Task<PagedResult<Blog>> GetPagedAsync(int pageNumber, int pageSize);

        Task<PagedResult<Blog>> GetActivePagedAsync(int pageNumber, int pageSize);
    }
}
