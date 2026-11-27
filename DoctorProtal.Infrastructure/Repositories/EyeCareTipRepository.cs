using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Interfaces;
using DoctorPortal.Infrastructure.Persistence;

namespace DoctorPortal.Infrastructure.Repositories
{
    public class EyeCareTipRepository : GenericRepository<EyeCareTip>, IEyeCareTipRepository
    {
        public EyeCareTipRepository(DoctorPortalDBContext context) : base(context)
        {
        }
    }
}
