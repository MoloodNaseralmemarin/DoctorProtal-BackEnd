using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Entities.Services;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;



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
            Id=s.Id,
            Title = s.Title,
            Description= s.Description
            
        }).ToList();
    }
    public async Task<IEnumerable<Service>> GetAllAsync()
    {
        return await _serviceRepository.GetAllAsync();
    }

    public async Task<List<Service>> UpdateAsync(List<UploadServiceDto> dtos)
    {
        if (dtos == null || !dtos.Any())
            return new List<Service>();

        var ids = dtos.Select(x => x.Id).ToList();

        var services = await _serviceRepository.GetByIdsAsync(ids);

        var dtoDictionary = dtos.ToDictionary(x => x.Id);

        foreach (var service in services)
        {
            if (dtoDictionary.TryGetValue(service.Id, out var dto))
            {
                service.Title = dto.Title;
            }
        }

        await _serviceRepository.SaveChangesAsync();  // فقط همین کافیه

        return services;
    }
}

