using DocPortal.Domain.Entities.Doctors;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IDoctorPortalRepository:IGenericRepository<DoctorProfile>
    {
    }

}
