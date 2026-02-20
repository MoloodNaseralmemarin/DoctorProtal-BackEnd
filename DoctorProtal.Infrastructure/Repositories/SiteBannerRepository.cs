using DoctorPortal.Domain.Entities.Sites;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class SiteBannerRepository : GenericRepository<SiteBanner>, ISiteBannerRepository
    {
        private readonly DoctorPortalDBContext _context;
        public SiteBannerRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }
    }
}
