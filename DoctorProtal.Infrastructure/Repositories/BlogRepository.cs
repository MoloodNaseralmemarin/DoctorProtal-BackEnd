using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class BlogRepository:GenericRepository<Blog>, IBlogRepository
    {
        private readonly DoctorPortalDBContext _context;
        public BlogRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }
    }
}
