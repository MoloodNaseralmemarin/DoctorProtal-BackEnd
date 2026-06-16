using DocPortal.Domain.Entities.Common;
using DoctorPortal.Domain.Entities.Services;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        Task AddAsync(T entity);
        Task<T> GetSingleAsync();
        Task<T> GetByIdAsync(int id);
        Task<IEnumerable<T>> GetAllAsync();
        void Remove(T entity);
        void Update(T entity);
        void UpdateRange(IEnumerable<T> entities);
        Task SaveChangesAsync();
        IQueryable<T> GetQuery();
        Task<List<T>> GetByIdsAsync(List<int> ids);
    }
}

