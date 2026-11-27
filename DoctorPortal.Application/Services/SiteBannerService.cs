using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Sites;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Application.Services
{
    public class SiteBannerService : ISiteBannerService
    {
        private readonly ISiteBannerRepository _banners;

        public SiteBannerService(ISiteBannerRepository banners)
        {
            _banners = banners;
        }

        public async Task<SiteBannerDto?> GetAsync()
        {
            var banner = await _banners.GetQuery()
                .OrderByDescending(b => b.Id)
                .FirstOrDefaultAsync();

            return banner is null ? null : Map(banner);
        }

        public async Task<List<SiteBannerDto>> GetAdminListAsync(bool includeDeleted = false)
            => await _banners.GetQuery(includeDeleted)
                .OrderByDescending(b => b.Id)
                .AsNoTracking()
                .Select(b => new SiteBannerDto
                {
                    Id = b.Id,
                    ImageUrl = b.ImageUrl,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt
                })
                .ToListAsync();

        public async Task<string?> GetCurrentImageValueAsync()
        {
            var banner = await _banners.GetQuery()
                .OrderByDescending(b => b.Id)
                .FirstOrDefaultAsync();

            return banner?.ImageUrl;
        }

        public async Task<SiteBannerDto> SetImageAsync(string imageUrl)
        {
            var banner = await _banners.GetQuery()
                .OrderByDescending(b => b.Id)
                .FirstOrDefaultAsync();

            if (banner is null)
            {
                banner = new SiteBanner { ImageUrl = imageUrl };
                await _banners.AddAsync(banner);
            }
            else
            {
                banner.ImageUrl = imageUrl;
                _banners.Update(banner);
            }

            await _banners.SaveChangesAsync();

            return Map(banner);
        }

        public async Task DeleteAsync(int id)
        {
            var banner = await _banners.GetByIdAsync(id)
                ?? throw new NotFoundException("Site banner not found.");

            _banners.Remove(banner);
            await _banners.SaveChangesAsync();
        }

        public async Task RestoreAsync(int id)
        {
            var banner = await _banners.GetByIdAsync(id, includeDeleted: true)
                ?? throw new NotFoundException("Site banner not found.");

            if (!banner.IsDeleted)
                throw new ConflictException("Site banner is not deleted.");

            _banners.Restore(banner);
            await _banners.SaveChangesAsync();
        }

        private static SiteBannerDto Map(SiteBanner banner) => new()
        {
            Id = banner.Id,
            ImageUrl = banner.ImageUrl,
            CreatedAt = banner.CreatedAt,
            UpdatedAt = banner.UpdatedAt
        };
    }
}
