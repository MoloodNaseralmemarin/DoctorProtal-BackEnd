using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.Footers
{
    /// <summary>
    /// Singleton aggregate that drives every footer block on the public site.
    /// Exactly one non-deleted Footer may exist (enforced by the service).
    /// </summary>
    public class Footer : BaseEntity
    {
        // Existing columns keep their nvarchar(max) shape to avoid narrowing
        // migrations; lengths are enforced by the DTOs.
        public string? AddressTitle { get; set; }

        public string? Landline { get; set; }

        public string? Mobile { get; set; }

        public string? Copyright { get; set; }

        [MaxLength(500)]
        public string? LogoUrl { get; set; }

        [MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(1000)]
        public string? Description { get; set; }

        /// <summary>When false the footer is hidden from public endpoints.</summary>
        public bool IsPublished { get; set; } = true;

        public ICollection<FooterAddressLine> AddressLines { get; set; } = new List<FooterAddressLine>();

        public ICollection<FooterService> Services { get; set; } = new List<FooterService>();

        public ICollection<FooterSocial> Socials { get; set; } = new List<FooterSocial>();

        public ICollection<FooterLink> Links { get; set; } = new List<FooterLink>();
    }
}
