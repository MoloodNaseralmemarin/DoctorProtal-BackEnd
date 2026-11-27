using Microsoft.AspNetCore.Http;

namespace DoctorPortal.Application.Services
{
    public interface IFileStorageService
    {
        /// <summary>
        /// Validates and stores an uploaded image under wwwroot/images/{folder}.
        /// Returns a root-relative URL ("/images/{folder}/{name}").
        /// </summary>
        Task<string> SaveImageAsync(IFormFile file, string folder);

        /// <summary>Best-effort removal of a previously stored file. Never throws.</summary>
        void TryDelete(string? storedValue, string folder);
    }
}
