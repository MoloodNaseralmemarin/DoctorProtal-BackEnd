using DocPortal.Domain.Entities.Doctors;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.EyeCareTips;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IEyeCareTipRepository : IGenericRepository<EyeCareTip>
    {
        Task<PagedResult<EyeCareTip>> GetPagedAsync(int pageNumber, int pageSize);
    }
}
