using DocPortal.Domain.Entities.Doctors;
using DoctorPortal.Application.DTOs;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public interface IDoctorPortalService
    {
        Task<DoctorProfileDto> GetProfileAsync();
        Task UpdateAsync(DoctorProfileDto dto);
    }
}
