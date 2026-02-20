using DoctorPortal.Domain.Entities.Services;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class ServiceRepository : GenericRepository<Service>, IServiceRepository
    {
        private readonly DoctorPortalDBContext _context;
        public ServiceRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }
    }
}