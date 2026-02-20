using DoctorPortal.Domain.Entities.Footers;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;


namespace DoctorPortal.Infrastructure.Repositories
{
    public class FooterRepository : GenericRepository<Footer>, IFooterRepository
    {
        private readonly DoctorPortalDBContext _context;

        public FooterRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }
    }
}

