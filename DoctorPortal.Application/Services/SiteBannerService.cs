using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Entities.Sites;
using DoctorPortal.Domain.Interfaces;
using Microsoft.Extensions.Options;


namespace DoctorPortal.Application.Services;

public class SiteBannerService : ISiteBannerService
{
    private readonly ISiteBannerRepository _siteBannerRepository;
    private readonly StaticFileOption _options;

    public SiteBannerService(
        ISiteBannerRepository siteBannerRepository,
       IOptions<StaticFileOption> options)
    {
        _siteBannerRepository = siteBannerRepository;
        _options = options.Value;
    }

    public async Task<SiteBannerDto> GetAsync()
    {
        var banner = await _siteBannerRepository.GetFirstAsync();
        if (banner == null) return null;

        var imageUrl = string.Join("/",
            _options.BaseUrl.TrimEnd('/'),
            _options.SiteBannerPath.Trim('/'),
            banner.ImageUrl);


        return new SiteBannerDto
        {
            ImageUrl = imageUrl
        };
    }

    private readonly string _bannerFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "images", "sitebanner");

    public async Task UploadAsync(UploadSiteBannerDto dto)
    {
        if (dto.Image == null || dto.Image.Length == 0)
            throw new ArgumentException("فایلی انتخاب نشده است.");

        const long maxFileSize = 5 * 1024 * 1024;
        if (dto.Image.Length > maxFileSize)
            throw new ArgumentException("فایل انتخابی بزرگتر از سایز مجاز است.");

        var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif" };
        var extension = Path.GetExtension(dto.Image.FileName).ToLowerInvariant();
        if (string.IsNullOrEmpty(extension) || !allowedExtensions.Contains(extension))
            throw new ArgumentException("نوع عکس ارسالی اشتباه است.");

        if (!Directory.Exists(_bannerFolder))
            Directory.CreateDirectory(_bannerFolder);

        // حذف فایل‌های قبلی
        var existingFiles = Directory.GetFiles(_bannerFolder);
        foreach (var file in existingFiles)
            File.Delete(file);

        var newFileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(_bannerFolder, newFileName);

        // ذخیره فایل
        using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await dto.Image.CopyToAsync(stream);
        }

        // ===== آپدیت دیتابیس =====
        var banner = await _siteBannerRepository.GetFirstAsync();

        if (banner == null)
        {
            banner = new SiteBanner
            {
                ImageUrl = newFileName
            };
            await _siteBannerRepository.AddAsync(banner);
        }
        else
        {
            banner.ImageUrl = newFileName;
        }

        await _siteBannerRepository.SaveChangesAsync();
    }

}

