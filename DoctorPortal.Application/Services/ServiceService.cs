using DoctorPortal.Application.Common;
using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Services;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Application.Services
{
    public class ServiceService : IServiceService
    {
        private readonly IServiceRepository _services;

        public ServiceService(IServiceRepository services)
        {
            _services = services;
        }

        // ---------- Public ----------

        public async Task<List<ServiceDto>> GetAsync()
            => await _services.GetQuery()
                .Where(s => s.IsActive)
                .OrderBy(s => s.Id)
                .AsNoTracking()
                .Select(s => new ServiceDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description
                })
                .ToListAsync();

        public async Task<PagedResult<ServiceDto>> GetPublicPagedAsync(ServiceQueryDto query)
        {
            var page = await ToPagedAsync(_services.GetQuery().Where(s => s.IsActive), query);

            return new PagedResult<ServiceDto>
            {
                Items = page.Items.Select(s => new ServiceDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description
                }).ToList(),
                TotalCount = page.TotalCount,
                PageNumber = page.PageNumber,
                PageSize = page.PageSize
            };
        }

        public async Task<ServiceDto?> GetPublicByIdAsync(int id)
        {
            var service = await _services.GetByIdAsync(id);
            return service is null || !service.IsActive
                ? null
                : new ServiceDto { Id = service.Id, Title = service.Title, Description = service.Description };
        }

        // ---------- Admin ----------

        public Task<PagedResult<ServiceAdminDto>> GetPagedAsync(ServiceQueryDto query)
            => ToPagedAsync(_services.GetQuery(), query);

        public Task<PagedResult<ServiceAdminDto>> GetDeletedAsync(PagedQueryDto query)
            => ToPagedAsync(_services.GetQuery(includeDeleted: true).Where(s => s.IsDeleted), query);

        public async Task<ServiceAdminDto?> GetByIdAsync(int id)
        {
            var service = await _services.GetByIdAsync(id);
            return service is null ? null : Map(service);
        }

        public async Task<ServiceAdminDto> CreateAsync(CreateServiceDto dto)
        {
            var service = new Service
            {
                Title = dto.Title.Trim(),
                Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim(),
                IsActive = dto.IsActive
            };

            await _services.AddAsync(service);
            await _services.SaveChangesAsync();

            return Map(service);
        }

        public async Task<ServiceAdminDto> UpdateAsync(int id, UpdateServiceDto dto)
        {
            var service = await _services.GetByIdAsync(id)
                ?? throw new NotFoundException("Service not found.");

            service.Title = dto.Title.Trim();
            service.Description = string.IsNullOrWhiteSpace(dto.Description) ? null : dto.Description.Trim();
            service.IsActive = dto.IsActive;

            _services.Update(service);
            await _services.SaveChangesAsync();

            return Map(service);
        }

        /// <summary>Legacy bulk title update (existing admin screen).</summary>
        public async Task<List<ServiceDto>> UpdateAsync(List<UploadServiceDto> dtos)
        {
            if (dtos is null || dtos.Count == 0)
                return new List<ServiceDto>();

            var ids = dtos.Select(d => d.Id).Distinct().ToList();
            var services = await _services.GetByIdsAsync(ids);
            var byId = dtos
                .GroupBy(d => d.Id)
                .ToDictionary(g => g.Key, g => g.First().Title.Trim());

            foreach (var service in services)
            {
                if (byId.TryGetValue(service.Id, out var title) && title.Length > 0)
                    service.Title = title;
            }

            await _services.SaveChangesAsync();

            return services
                .OrderBy(s => s.Id)
                .Select(s => new ServiceDto { Id = s.Id, Title = s.Title, Description = s.Description })
                .ToList();
        }

        public async Task DeleteAsync(int id)
        {
            var service = await _services.GetByIdAsync(id)
                ?? throw new NotFoundException("Service not found.");

            _services.Remove(service);
            await _services.SaveChangesAsync();
        }

        public async Task RestoreAsync(int id)
        {
            var service = await _services.GetByIdAsync(id, includeDeleted: true)
                ?? throw new NotFoundException("Service not found.");

            if (!service.IsDeleted)
                throw new ConflictException("Service is not deleted.");

            _services.Restore(service);
            await _services.SaveChangesAsync();
        }

        // ---------- helpers ----------

        private static Task<PagedResult<ServiceAdminDto>> ToPagedAsync(IQueryable<Service> source, PagedQueryDto query)
        {
            var filtered = source;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                filtered = filtered.Where(s => s.Title.Contains(term));
            }

            if (query.IsActive.HasValue)
                filtered = filtered.Where(s => s.IsActive == query.IsActive.Value);

            var ordered = ApplySort(filtered, query);

            return ordered
                .Select(s => new ServiceAdminDto
                {
                    Id = s.Id,
                    Title = s.Title,
                    Description = s.Description,
                    IsActive = s.IsActive,
                    CreatedAt = s.CreatedAt,
                    UpdatedAt = s.UpdatedAt
                })
                .ToPagedResultAsync(query);
        }

        private static IQueryable<Service> ApplySort(IQueryable<Service> source, PagedQueryDto query)
        {
            if (string.IsNullOrWhiteSpace(query.SortBy))
                return source.OrderBy(s => s.Id);

            return query.SortBy.Trim().ToLowerInvariant() switch
            {
                "title" => query.SortDescending ? source.OrderByDescending(s => s.Title) : source.OrderBy(s => s.Title),
                "isactive" => query.SortDescending ? source.OrderByDescending(s => s.IsActive) : source.OrderBy(s => s.IsActive),
                "createdat" => query.SortDescending ? source.OrderByDescending(s => s.CreatedAt) : source.OrderBy(s => s.CreatedAt),
                "updatedat" => query.SortDescending ? source.OrderByDescending(s => s.UpdatedAt) : source.OrderBy(s => s.UpdatedAt),
                _ => source.OrderBy(s => s.Id)
            };
        }

        private static ServiceAdminDto Map(Service service) => new()
        {
            Id = service.Id,
            Title = service.Title,
            Description = service.Description,
            IsActive = service.IsActive,
            CreatedAt = service.CreatedAt,
            UpdatedAt = service.UpdatedAt
        };
    }
}
