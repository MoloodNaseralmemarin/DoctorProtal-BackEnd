using DocPortal.Domain.Entities.Common;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IGenericRepository<T> where T : BaseEntity
    {
        /// <summary>
        /// Queryable source. Soft-deleted rows are excluded unless
        /// <paramref name="includeDeleted"/> is true (admin/trash views only).
        /// </summary>
        IQueryable<T> GetQuery(bool includeDeleted = false);

        Task<T?> GetByIdAsync(int id, bool includeDeleted = false);

        Task<T?> GetSingleAsync(bool includeDeleted = false);

        Task<List<T>> GetAllAsync(bool includeDeleted = false);

        Task<List<T>> GetByIdsAsync(List<int> ids);

        Task<bool> ExistsAsync(int id);

        Task AddAsync(T entity);

        void Update(T entity);

        void UpdateRange(IEnumerable<T> entities);

        /// <summary>
        /// Marks the entity as deleted. The DbContext converts this into a
        /// logical (soft) delete — no row is physically removed.
        /// </summary>
        void Remove(T entity);

        /// <summary>Clears the soft-delete flags of a previously deleted entity.</summary>
        void Restore(T entity);

        Task SaveChangesAsync();
    }
}
