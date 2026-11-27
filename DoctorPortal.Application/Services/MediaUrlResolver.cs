using Microsoft.AspNetCore.Http;

namespace DoctorPortal.Application.Services
{
    public class MediaUrlResolver : IMediaUrlResolver
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public MediaUrlResolver(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string? Resolve(string? storedValue, string defaultFolder)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return null;

            var value = storedValue.Trim();

            if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return value;

            var request = _httpContextAccessor.HttpContext?.Request;
            var baseUrl = request is null ? string.Empty : $"{request.Scheme}://{request.Host}";

            return value.StartsWith('/')
                ? $"{baseUrl}{value}"
                : $"{baseUrl}/images/{defaultFolder}/{value}";
        }
    }
}
