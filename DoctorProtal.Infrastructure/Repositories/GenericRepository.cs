using DocPortal.Domain.Entities.Common;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;


namespace DoctorPortal.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : BaseEntity
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(DbContext context)
        {
            _context = context;
            _dbSet = context.Set<T>();
        }

        public async Task AddAsync(T entity)
        {
            entity.CreatedAt = DateTime.UtcNow;
            entity.IsDeleted=false;
            await _dbSet.AddAsync(entity);
        }
        public async Task<T> GetSingleAsync()
        {
            return await _context.Set<T>().SingleOrDefaultAsync();
        }

        public async Task<T> GetByIdAsync(int id) => await _dbSet.FindAsync(id);
        public async Task<IEnumerable<T>> GetAllAsync() => await _dbSet.ToListAsync();
        public void Remove(T entity) => _dbSet.Remove(entity);
        public void Update(T entity) => _dbSet.Update(entity);
        public async Task SaveChangesAsync() => await _context.SaveChangesAsync();

        public IQueryable<T> GetQuery()
        {
            return _dbSet.AsQueryable();
        }
        public void UpdateRange(IEnumerable<T> entities)
             => _dbSet.UpdateRange(entities);

        public async Task<List<T>> GetByIdsAsync(List<int> ids)
        {
            return await _dbSet
                .Where(e => ids.Contains(EF.Property<int>(e, "Id")))
                .ToListAsync();
        }

    }
}

