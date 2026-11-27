using DoctorPortal.Application.Common;
using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Domain.Interfaces;

namespace DoctorPortal.Application.Services
{
    public class GalleryService : IGalleryService
    {
        private const string ImageFolder = "galleryImages";

        private readonly IGalleryRepository _gallery;
        private readonly IMediaUrlResolver _media;

        public GalleryService(IGalleryRepository gallery, IMediaUrlResolver media)
        {
            _gallery = gallery;
            _media = media;
        }

        public async Task<PagedResult<GalleryImageDto>> GetPagedAsync(int pageNumber, int pageSize)
        {
            var query = new GalleryQueryDto { PageNumber = pageNumber, PageSize = pageSize };

            var page = await _gallery.GetQuery()
                .Where(g => g.IsActive)
                .OrderByDescending(g => g.CreatedAt)
                .ToPagedResultAsync(query);

            return new PagedResult<GalleryImageDto>
            {
                Items = page.Items.Select(g => new GalleryImageDto
                {
                    Id = g.Id,
                    Title = g.Title,
                    ImageUrl = _media.Resolve(g.ImageUrl, ImageFolder),
                    IsActive = g.IsActive
                }).ToList(),
                TotalCount = page.TotalCount,
                PageNumber = page.PageNumber,
                PageSize = page.PageSize
            };
        }

        public async Task<GalleryImageDto?> GetPublicByIdAsync(int id)
        {
            var image = await _gallery.GetByIdAsync(id);

            return image is null || !image.IsActive
                ? null
                : new GalleryImageDto
                {
                    Id = image.Id,
                    Title = image.Title,
                    ImageUrl = _media.Resolve(image.ImageUrl, ImageFolder),
                    IsActive = image.IsActive
                };
        }

        public async Task<PagedResult<GalleryAdminDto>> GetAdminPagedAsync(GalleryQueryDto query)
        {
            var page = await ApplyQuery(_gallery.GetQuery(), query);
            return MapPage(page);
        }

        public async Task<PagedResult<GalleryAdminDto>> GetDeletedAsync(PagedQueryDto query)
        {
            var page = await ApplyQuery(_gallery.GetQuery(includeDeleted: true).Where(g => g.IsDeleted), query);
            return MapPage(page);
        }

        public async Task<GalleryAdminDto?> GetAdminByIdAsync(int id)
        {
            var image = await _gallery.GetByIdAsync(id);
            return image is null ? null : MapAdmin(image);
        }

        public async Task<GalleryAdminDto> CreateAsync(CreateGalleryImageDto dto)
        {
            var image = new GalleryImage
            {
                Title = dto.Title.Trim(),
                ImageUrl = dto.ImageUrl.Trim(),
                IsActive = dto.IsActive
            };

            await _gallery.AddAsync(image);
            await _gallery.SaveChangesAsync();

            return MapAdmin(image);
        }

        public async Task<GalleryAdminDto> UpdateAsync(int id, UpdateGalleryImageDto dto)
        {
            var image = await _gallery.GetByIdAsync(id)
                ?? throw new NotFoundException("Gallery image not found.");

            image.Title = dto.Title.Trim();
            image.ImageUrl = dto.ImageUrl.Trim();
            image.IsActive = dto.IsActive;

            _gallery.Update(image);
            await _gallery.SaveChangesAsync();

            return MapAdmin(image);
        }

        public async Task<GalleryAdminDto> SetImageAsync(int id, string imageUrl)
        {
            var image = await _gallery.GetByIdAsync(id)
                ?? throw new NotFoundException("Gallery image not found.");

            image.ImageUrl = imageUrl;
            _gallery.Update(image);
            await _gallery.SaveChangesAsync();

            return MapAdmin(image);
        }

        public async Task DeleteAsync(int id)
        {
            var image = await _gallery.GetByIdAsync(id)
                ?? throw new NotFoundException("Gallery image not found.");

            _gallery.Remove(image);
            await _gallery.SaveChangesAsync();
        }

        public async Task RestoreAsync(int id)
        {
            var image = await _gallery.GetByIdAsync(id, includeDeleted: true)
                ?? throw new NotFoundException("Gallery image not found.");

            if (!image.IsDeleted)
                throw new ConflictException("Gallery image is not deleted.");

            _gallery.Restore(image);
            await _gallery.SaveChangesAsync();
        }

        // ---------- helpers ----------

        private static Task<PagedResult<GalleryImage>> ApplyQuery(
            IQueryable<GalleryImage> source,
            PagedQueryDto query)
        {
            var filtered = source;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                filtered = filtered.Where(g => g.Title.Contains(term));
            }

            if (query.IsActive.HasValue)
                filtered = filtered.Where(g => g.IsActive == query.IsActive.Value);

            var ordered = string.IsNullOrWhiteSpace(query.SortBy)
                ? filtered.OrderByDescending(g => g.CreatedAt)
                : query.SortBy.Trim().ToLowerInvariant() switch
                {
                    "title" => query.SortDescending ? filtered.OrderByDescending(g => g.Title) : filtered.OrderBy(g => g.Title),
                    "isactive" => query.SortDescending ? filtered.OrderByDescending(g => g.IsActive) : filtered.OrderBy(g => g.IsActive),
                    _ => query.SortDescending ? filtered.OrderByDescending(g => g.CreatedAt) : filtered.OrderBy(g => g.CreatedAt)
                };

            return ordered.ToPagedResultAsync(query);
        }

        private PagedResult<GalleryAdminDto> MapPage(PagedResult<GalleryImage> page) => new()
        {
            Items = page.Items.Select(MapAdmin).ToList(),
            TotalCount = page.TotalCount,
            PageNumber = page.PageNumber,
            PageSize = page.PageSize
        };

        private GalleryAdminDto MapAdmin(GalleryImage image) => new()
        {
            Id = image.Id,
            Title = image.Title,
            ImageUrl = image.ImageUrl,
            FullImageUrl = _media.Resolve(image.ImageUrl, ImageFolder),
            IsActive = image.IsActive,
            CreatedAt = image.CreatedAt,
            UpdatedAt = image.UpdatedAt
        };
    }
}
