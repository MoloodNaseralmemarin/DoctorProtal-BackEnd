using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Domain.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Options;

namespace DoctorPortal.Application.Services
{
    public class GalleryService : IGalleryService
    {
        private readonly IGalleryRepository _galleryRepository;
        private readonly IHttpContextAccessor _httpContextAccessor;
        private readonly StaticFileOption _staticFileOption;

        public GalleryService(
            IGalleryRepository galleryRepository,
            IHttpContextAccessor httpContextAccessor,
            IOptions<StaticFileOption> staticFileOption)
        {
            _galleryRepository = galleryRepository;
            _httpContextAccessor = httpContextAccessor;
            _staticFileOption = staticFileOption.Value;
        }

        public async Task<PagedResult<GalleryImage>> GetPagedAsync(
            int pageNumber,
            int pageSize)
        {
            var result = await _galleryRepository
                .GetPagedAsync(pageNumber, pageSize);

            var request = _httpContextAccessor.HttpContext?.Request;

            var baseUrl = $"{request?.Scheme}://{request?.Host}";

            foreach (var item in result.Items)
            {
                if (!string.IsNullOrWhiteSpace(item.ImageUrl))
                {
                    item.ImageUrl =
                        $"{baseUrl}{_staticFileOption.GalleryImagesPath}/{item.ImageUrl}";
                }
            }

            return result;
        }
    }
}