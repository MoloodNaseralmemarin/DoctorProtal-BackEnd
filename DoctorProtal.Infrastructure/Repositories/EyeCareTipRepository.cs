using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class EyeCareTipRepository:GenericRepository<EyeCareTip>, IEyeCareTipRepository
    {
        private readonly DoctorPortalDBContext _context;
    public EyeCareTipRepository(DoctorPortalDBContext context) : base(context)
    {
        _context = context;
    }

        public async Task<PagedResult<EyeCareTip>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = GetQuery()
                .Where(x => !x.IsDeleted)
                .OrderByDescending(x => x.CreatedAt);

            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            return new PagedResult<EyeCareTip>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = pageNumber,
                PageSize = pageSize
            };
        }
    }
}