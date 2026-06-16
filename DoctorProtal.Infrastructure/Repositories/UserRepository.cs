using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class UserRepository: GenericRepository<User>, IUserRepository
    {
        private readonly DoctorPortalDBContext _context;
        public UserRepository(DoctorPortalDBContext context) : base(context)
        {
            _context = context;
        }


    }
}
