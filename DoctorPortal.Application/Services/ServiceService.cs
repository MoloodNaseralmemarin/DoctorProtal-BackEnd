using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Entities.Services;
using DoctorPortal.Domain.Interfaces;



namespace DoctorPortal.Application.Services;

public class ServiceService : IServiceService
{
    private readonly IServiceRepository _serviceRepository;

    public ServiceService(
        IServiceRepository serviceRepository)
    {
        _serviceRepository = serviceRepository;
    }

    public async Task<List<ServiceDto>> GetAsync()
    {
        var services = await _serviceRepository.GetAllAsync();
        if (services == null || !services.Any())
            return new List<ServiceDto>();

        return services.Select(s => new ServiceDto
        {
            Title = s.Title,
        }).ToList();
    }
    public async Task<IEnumerable<Service>> GetAllAsync()
    {
        return await _serviceRepository.GetAllAsync();
    }


    public async Task<Service?> UpdateAsync(UploadServiceDto dto)
    {
        var service = await _serviceRepository.GetByIdAsync(dto.Id);
        if (service == null)
            return null;

        service.Title =dto.Title;
        await _serviceRepository.SaveChangesAsync();

        return service;
    }

}

