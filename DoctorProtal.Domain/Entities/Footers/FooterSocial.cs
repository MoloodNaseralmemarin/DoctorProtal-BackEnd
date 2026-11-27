using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.Footers
{
    public class FooterSocial : BaseEntity
    {
        public int FooterId { get; set; }

        /// <summary>Icon key/CSS class used by the frontend (e.g. "instagram").</summary>
        [Required]
        public string Icon { get; set; } = null!;

        [Required]
        public string Link { get; set; } = null!;

        public Footer? Footer { get; set; }
    }
}
