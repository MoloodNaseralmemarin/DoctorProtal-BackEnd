using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class UserRepository : GenericRepository<User>, IUserRepository
    {
        public UserRepository(DoctorPortalDBContext context) : base(context)
        {
        }

        public Task<User?> GetByUserNameAsync(string userName)
            => GetQuery(includeDeleted: true)
                .FirstOrDefaultAsync(u => u.UserName.ToLower() == userName.ToLower());
    }
}
