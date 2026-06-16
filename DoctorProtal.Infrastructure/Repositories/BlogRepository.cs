using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class BlogRepository : GenericRepository<Blog>, IBlogRepository
    {
        private readonly DoctorPortalDBContext _context;
        public BlogRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }

        public async Task<PagedResult<Blog>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = GetQuery()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Blog>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize

            };
        }


        public async Task<PagedResult<Blog>> GetActivePagedAsync(int pageNumber, int pageSize)
        {
            var query = GetQuery()
                .Where(x => !x.IsDeleted && x.IsActive)
                .OrderByDescending(x => x.CreatedAt);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<Blog>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}

