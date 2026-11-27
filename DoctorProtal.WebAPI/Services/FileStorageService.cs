using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Common;

namespace DoctorPortal.WebAPI.Services
{
    /// <summary>
    /// Stores uploaded images under wwwroot/images/{folder} with a generated
    /// name and strict validation. Never trusts the client file name.
    /// </summary>
    public class FileStorageService : IFileStorageService
    {
        private static readonly string[] AllowedExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        private const long MaxFileSize = 5 * 1024 * 1024;

        private readonly IWebHostEnvironment _environment;

        public FileStorageService(IWebHostEnvironment environment)
        {
            _environment = environment;
        }

        public async Task<string> SaveImageAsync(IFormFile file, string folder)
        {
            if (file is null || file.Length == 0)
                throw new ValidationAppException("No file was uploaded.");

            if (file.Length > MaxFileSize)
                throw new ValidationAppException("The file is larger than the 5 MB limit.");

            var extension = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (string.IsNullOrEmpty(extension) || !AllowedExtensions.Contains(extension))
                throw new ValidationAppException("Only jpg, jpeg, png, gif and webp images are allowed.");

            if (!file.ContentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase))
                throw new ValidationAppException("The uploaded file is not an image.");

            var directory = Path.Combine(WebRoot(), "images", folder);
            Directory.CreateDirectory(directory);

            var fileName = $"{Guid.NewGuid():N}{extension}";
            var fullPath = Path.Combine(directory, fileName);

            await using (var stream = new FileStream(fullPath, FileMode.CreateNew))
            {
                await file.CopyToAsync(stream);
            }

            return $"/images/{folder}/{fileName}";
        }

        public void TryDelete(string? storedValue, string folder)
        {
            if (string.IsNullOrWhiteSpace(storedValue))
                return;

            try
            {
                var value = storedValue.Trim();

                if (value.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                    value.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                    return;

                var fileName = Path.GetFileName(value);
                if (string.IsNullOrWhiteSpace(fileName))
                    return;

                var path = Path.Combine(WebRoot(), "images", folder, fileName);

                if (File.Exists(path))
                    File.Delete(path);
            }
            catch
            {
                // Cleanup is best-effort: a missing/locked file must not fail the request.
            }
        }

        private string WebRoot()
            => _environment.WebRootPath
               ?? Path.Combine(_environment.ContentRootPath, "wwwroot");
    }
}
