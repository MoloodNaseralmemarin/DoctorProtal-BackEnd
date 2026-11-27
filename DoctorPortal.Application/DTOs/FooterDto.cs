using DoctorPortal.Domain.Entities.Footers;
using Microsoft.AspNetCore.Http;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Application.DTOs
{
    // ---------- Public ----------

    /// <summary>
    /// Public footer payload. The existing keys (address / services / social /
    /// copyright) keep their shape; new blocks are additive.
    /// </summary>
    public class FooterDto
    {
        public AddressDto Address { get; set; } = new();
        public List<string> Services { get; set; } = new();
        public List<SocialDto> Social { get; set; } = new();
        public string? Copyright { get; set; }
        public string? LogoUrl { get; set; }
        public string? Email { get; set; }
        public string? Description { get; set; }
        public List<FooterLinkDto> NavigationLinks { get; set; } = new();
        public List<FooterLinkDto> UsefulLinks { get; set; } = new();
    }

    public class AddressDto
    {
        public string? Title { get; set; }
        public List<string> Lines { get; set; } = new();
        public PhoneDto Phone { get; set; } = new();
    }

    public class PhoneDto
    {
        public string? Landline { get; set; }
        public string? Mobile { get; set; }
    }

    public class SocialDto
    {
        public string? Icon { get; set; }
        public string? Link { get; set; }
    }

    public class FooterLinkDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public FooterLinkGroup Group { get; set; }
        public int SortOrder { get; set; }
    }

    // ---------- Admin ----------

    public class FooterAdminDto
    {
        public int Id { get; set; }
        public string? AddressTitle { get; set; }
        public string? Landline { get; set; }
        public string? Mobile { get; set; }
        public string? Copyright { get; set; }
        public string? LogoUrl { get; set; }
        public string? Email { get; set; }
        public string? Description { get; set; }
        public bool IsPublished { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }

        public List<FooterAddressLineDto> AddressLines { get; set; } = new();
        public List<FooterServiceItemDto> Services { get; set; } = new();
        public List<FooterSocialItemDto> Socials { get; set; } = new();
        public List<FooterLinkItemDto> Links { get; set; } = new();
    }

    public class FooterAddressLineDto
    {
        public int Id { get; set; }
        public string Text { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }

    public class FooterServiceItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }

    public class FooterSocialItemDto
    {
        public int Id { get; set; }
        public string Icon { get; set; } = string.Empty;
        public string Link { get; set; } = string.Empty;
        public bool IsDeleted { get; set; }
    }

    public class FooterLinkItemDto
    {
        public int Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Url { get; set; } = string.Empty;
        public FooterLinkGroup Group { get; set; }
        public int SortOrder { get; set; }
        public bool IsActive { get; set; }
        public bool IsDeleted { get; set; }
    }

    public class UpdateFooterDto
    {
        [StringLength(200)]
        public string? AddressTitle { get; set; }

        [StringLength(50)]
        [RegularExpression(@"^[0-9+\-() ]*$", ErrorMessage = "Landline contains invalid characters.")]
        public string? Landline { get; set; }

        [StringLength(50)]
        [RegularExpression(@"^[0-9+\-() ]*$", ErrorMessage = "Mobile contains invalid characters.")]
        public string? Mobile { get; set; }

        [StringLength(500)]
        public string? Copyright { get; set; }

        [EmailAddress(ErrorMessage = "Email is not valid.")]
        [StringLength(200)]
        public string? Email { get; set; }

        [StringLength(1000)]
        public string? Description { get; set; }

        public bool IsPublished { get; set; } = true;
    }

    public class UploadFooterLogoDto
    {
        public IFormFile? Image { get; set; }
    }

    public class UpsertFooterAddressLineDto
    {
        [Required(ErrorMessage = "Text is required.")]
        [StringLength(300, MinimumLength = 1)]
        public string Text { get; set; } = null!;
    }

    public class UpsertFooterServiceDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string Title { get; set; } = null!;
    }

    public class UpsertFooterSocialDto
    {
        [Required(ErrorMessage = "Icon is required.")]
        [StringLength(100, MinimumLength = 1)]
        public string Icon { get; set; } = null!;

        [Required(ErrorMessage = "Link is required.")]
        [StringLength(500, MinimumLength = 1)]
        [Url(ErrorMessage = "Link must be an absolute URL.")]
        public string Link { get; set; } = null!;
    }

    public class UpsertFooterLinkDto
    {
        [Required(ErrorMessage = "Title is required.")]
        [StringLength(150, MinimumLength = 1)]
        public string Title { get; set; } = null!;

        [Required(ErrorMessage = "Url is required.")]
        [StringLength(500, MinimumLength = 1)]
        public string Url { get; set; } = null!;

        public FooterLinkGroup Group { get; set; } = FooterLinkGroup.Navigation;

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
