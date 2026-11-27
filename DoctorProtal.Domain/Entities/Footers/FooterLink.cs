using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.Footers
{
    public enum FooterLinkGroup
    {
        Navigation = 1,
        Useful = 2,
        Service = 3
    }

    /// <summary>
    /// URL-bearing footer link (navigation / useful links / service shortcuts).
    /// Kept separate from <see cref="FooterService"/>, which only stores titles
    /// used by the existing public layout.
    /// </summary>
    public class FooterLink : BaseEntity
    {
        public int FooterId { get; set; }

        [Required]
        [MaxLength(150)]
        public string Title { get; set; } = null!;

        [Required]
        [MaxLength(500)]
        public string Url { get; set; } = null!;

        public FooterLinkGroup Group { get; set; } = FooterLinkGroup.Navigation;

        public int SortOrder { get; set; }

        public bool IsActive { get; set; } = true;

        public Footer? Footer { get; set; }
    }
}
