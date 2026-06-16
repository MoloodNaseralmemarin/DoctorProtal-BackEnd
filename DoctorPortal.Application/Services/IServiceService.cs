using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Entities.Services;

namespace DoctorPortal.Application.Services
{
    public interface IServiceService
    {
        Task<List<ServiceDto>> GetAsync();

        Task<IEnumerable<Service>> GetAllAsync();
        Task<List<Service>> UpdateAsync(List<UploadServiceDto> dtos);
    }
}
