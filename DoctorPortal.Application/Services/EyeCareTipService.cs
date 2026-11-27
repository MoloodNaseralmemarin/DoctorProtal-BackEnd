using DoctorPortal.Application.Common;
using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Application.Services
{
    public class EyeCareTipService : IEyeCareTipService
    {
        private readonly IEyeCareTipRepository _tips;

        public EyeCareTipService(IEyeCareTipRepository tips)
        {
            _tips = tips;
        }

        public Task<PagedResult<EyeCareTipDto>> GetPagedAsync(EyeCareTipQueryDto query)
            => ToPagedAsync(_tips.GetQuery(), query);

        public Task<PagedResult<EyeCareTipDto>> GetDeletedAsync(PagedQueryDto query)
            => ToPagedAsync(_tips.GetQuery(includeDeleted: true).Where(t => t.IsDeleted), query);

        public Task<PagedResult<EyeCareTipDto>> GetPublicPagedAsync(EyeCareTipQueryDto query)
            => ToPagedAsync(_tips.GetQuery().Where(t => t.IsActive), query);

        public async Task<EyeCareTipDto?> GetByIdAsync(int id)
        {
            var tip = await _tips.GetByIdAsync(id);
            return tip is null ? null : Map(tip);
        }

        public async Task<EyeCareTipDto?> GetPublicByIdAsync(int id)
        {
            var tip = await _tips.GetByIdAsync(id);
            return tip is null || !tip.IsActive ? null : Map(tip);
        }

        public async Task<List<EyeCareTipDto>> GetActiveAsync()
            => await _tips.GetQuery()
                .Where(t => t.IsActive)
                .OrderByDescending(t => t.CreatedAt)
                .AsNoTracking()
                .Select(t => new EyeCareTipDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    BodyText = t.BodyText,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt
                })
                .ToListAsync();

        public async Task<EyeCareTipDto> CreateAsync(CreateEyeCareTipDto dto)
        {
            var tip = new EyeCareTip
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                BodyText = NormalizeBody(dto.BodyText),
                IsActive = dto.IsActive
            };

            await _tips.AddAsync(tip);
            await _tips.SaveChangesAsync();

            return Map(tip);
        }

        public async Task<EyeCareTipDto> UpdateAsync(int id, UpdateEyeCareTipDto dto)
        {
            var tip = await _tips.GetByIdAsync(id)
                ?? throw new NotFoundException("Eye care tip not found.");

            tip.Title = dto.Title.Trim();
            tip.Description = dto.Description.Trim();
            tip.BodyText = NormalizeBody(dto.BodyText);
            tip.IsActive = dto.IsActive;

            _tips.Update(tip);
            await _tips.SaveChangesAsync();

            return Map(tip);
        }

        public async Task DeleteAsync(int id)
        {
            var tip = await _tips.GetByIdAsync(id)
                ?? throw new NotFoundException("Eye care tip not found.");

            _tips.Remove(tip);
            await _tips.SaveChangesAsync();
        }

        public async Task RestoreAsync(int id)
        {
            var tip = await _tips.GetByIdAsync(id, includeDeleted: true)
                ?? throw new NotFoundException("Eye care tip not found.");

            if (!tip.IsDeleted)
                throw new ConflictException("Eye care tip is not deleted.");

            _tips.Restore(tip);
            await _tips.SaveChangesAsync();
        }

        // ---------- helpers ----------

        private static string? NormalizeBody(string? bodyText)
            => string.IsNullOrWhiteSpace(bodyText) ? null : bodyText.Trim();

        private static Task<PagedResult<EyeCareTipDto>> ToPagedAsync(IQueryable<EyeCareTip> source, PagedQueryDto query)
        {
            var filtered = source;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                filtered = filtered.Where(t => t.Title.Contains(term) || t.Description.Contains(term));
            }

            if (query.IsActive.HasValue)
                filtered = filtered.Where(t => t.IsActive == query.IsActive.Value);

            var ordered = ApplySort(filtered, query);

            return ordered
                .Select(t => new EyeCareTipDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description,
                    BodyText = t.BodyText,
                    IsActive = t.IsActive,
                    CreatedAt = t.CreatedAt,
                    UpdatedAt = t.UpdatedAt
                })
                .ToPagedResultAsync(query);
        }

        private static IQueryable<EyeCareTip> ApplySort(IQueryable<EyeCareTip> source, PagedQueryDto query)
        {
            if (string.IsNullOrWhiteSpace(query.SortBy))
                return source.OrderByDescending(t => t.CreatedAt);

            return query.SortBy.Trim().ToLowerInvariant() switch
            {
                "title" => query.SortDescending ? source.OrderByDescending(t => t.Title) : source.OrderBy(t => t.Title),
                "isactive" => query.SortDescending ? source.OrderByDescending(t => t.IsActive) : source.OrderBy(t => t.IsActive),
                "updatedat" => query.SortDescending ? source.OrderByDescending(t => t.UpdatedAt) : source.OrderBy(t => t.UpdatedAt),
                "createdat" => query.SortDescending ? source.OrderByDescending(t => t.CreatedAt) : source.OrderBy(t => t.CreatedAt),
                _ => source.OrderByDescending(t => t.CreatedAt)
            };
        }

        private static EyeCareTipDto Map(EyeCareTip tip) => new()
        {
            Id = tip.Id,
            Title = tip.Title,
            Description = tip.Description,
            BodyText = tip.BodyText,
            IsActive = tip.IsActive,
            CreatedAt = tip.CreatedAt,
            UpdatedAt = tip.UpdatedAt
        };
    }
}
