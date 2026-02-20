
using DoctorPortal.Domain.Entities.Blogs;

namespace DoctorPortal.Application.Services
{
    public interface IBlogService
    {
        Task<IEnumerable<Blog>> GetAllAsync();
        Task<Blog?> GetByIdAsync(int id);
        Task<IEnumerable<Blog>> GetActiveAsync();
        Task<int> CreateAsync(Blog model);
        Task UpdateAsync(int id, Blog model);
        Task DeleteAsync(int id);
    }
}
