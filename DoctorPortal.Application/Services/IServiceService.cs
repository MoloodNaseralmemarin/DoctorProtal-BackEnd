using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Entities.Services;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public interface IServiceService
    {
        Task<List<ServiceDto>> GetAsync();

        Task<IEnumerable<Service>> GetAllAsync();
        Task<Service?> UpdateAsync(UploadServiceDto dto);
    }
}
