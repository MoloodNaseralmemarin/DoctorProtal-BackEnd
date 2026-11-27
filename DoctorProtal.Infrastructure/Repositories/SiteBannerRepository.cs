using DoctorPortal.Domain.Entities.Sites;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class SiteBannerRepository : GenericRepository<SiteBanner>, ISiteBannerRepository
    {
        public SiteBannerRepository(DoctorPortalDBContext context) : base(context)
        {
        }
    }
}
