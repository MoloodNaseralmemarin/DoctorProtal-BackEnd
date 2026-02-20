using DocPortal.Domain.Entities.Doctors;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class DoctorPortalRepository : GenericRepository<DoctorProfile>, IDoctorPortalRepository
    {
        private readonly DoctorPortalDBContext _context;

        public DoctorPortalRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }
    }
}
