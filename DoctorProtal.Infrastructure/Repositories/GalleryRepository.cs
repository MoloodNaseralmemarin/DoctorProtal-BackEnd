using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class GalleryRepository : GenericRepository<GalleryImage>, IGalleryRepository
    {
        private readonly DoctorPortalDBContext _context;
        public GalleryRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }
        public async Task<PagedResult<GalleryImage>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = GetQuery()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<GalleryImage>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}