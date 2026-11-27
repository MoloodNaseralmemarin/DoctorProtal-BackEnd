using DoctorPortal.Domain.Entities.Footers;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class FooterRepository : GenericRepository<Footer>, IFooterRepository
    {
        public FooterRepository(DoctorPortalDBContext context) : base(context)
        {
        }

        public Task<Footer?> GetAggregateAsync(bool includeDeleted = false)
            => GetQuery(includeDeleted)
                .Include(f => f.AddressLines)
                .Include(f => f.Services)
                .Include(f => f.Socials)
                .Include(f => f.Links)
                .OrderBy(f => f.Id)
                .FirstOrDefaultAsync();

        public Task<bool> AnyFooterAsync()
            => GetQuery(includeDeleted: true).AnyAsync();
    }
}
