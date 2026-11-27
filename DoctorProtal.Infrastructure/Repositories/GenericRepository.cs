using DocPortal.Domain.Entities.Common;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly DoctorPortalDBContext Context;
        protected readonly DbSet<T> DbSet;

        public GenericRepository(DoctorPortalDBContext context)
        {
            Context = context;
            DbSet = context.Set<T>();
        }

        public IQueryable<T> GetQuery(bool includeDeleted = false)
            => includeDeleted
                ? DbSet.IgnoreQueryFilters().AsQueryable()
                : DbSet.AsQueryable();

        public Task<T?> GetByIdAsync(int id, bool includeDeleted = false)
            => GetQuery(includeDeleted).FirstOrDefaultAsync(e => e.Id == id);

        public Task<T?> GetSingleAsync(bool includeDeleted = false)
            => GetQuery(includeDeleted).FirstOrDefaultAsync();

        public async Task<List<T>> GetAllAsync(bool includeDeleted = false)
            => await GetQuery(includeDeleted).AsNoTracking().ToListAsync();

        public async Task<List<T>> GetByIdsAsync(List<int> ids)
            => await GetQuery().Where(e => ids.Contains(e.Id)).ToListAsync();

        public Task<bool> ExistsAsync(int id)
            => GetQuery().AnyAsync(e => e.Id == id);

        public async Task AddAsync(T entity) => await DbSet.AddAsync(entity);

        public void Update(T entity) => DbSet.Update(entity);

        public void UpdateRange(IEnumerable<T> entities) => DbSet.UpdateRange(entities);

        /// <summary>
        /// Logical delete. The DbContext's SaveChanges converts the Deleted
        /// state into IsDeleted = true plus the deletion audit fields.
        /// </summary>
        public void Remove(T entity) => DbSet.Remove(entity);

        public void Restore(T entity)
        {
            entity.IsDeleted = false;
            entity.DeletedAtUtc = null;
            entity.DeletedByUserId = null;
            DbSet.Update(entity);
        }

        public Task SaveChangesAsync() => Context.SaveChangesAsync();
    }
}
