using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class GalleryRepository : GenericRepository<GalleryImage>, IGalleryRepository
    {
        public GalleryRepository(DoctorPortalDBContext context) : base(context)
        {
        }
    }
}
