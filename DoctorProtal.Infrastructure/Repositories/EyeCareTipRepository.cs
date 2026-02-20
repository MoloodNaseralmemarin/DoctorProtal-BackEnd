using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class EyeCareTipRepository:GenericRepository<EyeCareTip>, IEyeCareTipRepository
    {
        private readonly DoctorPortalDBContext _context;
    public EyeCareTipRepository(DoctorPortalDBContext context) : base(context)
    {
        _context = context;
    }
}
}