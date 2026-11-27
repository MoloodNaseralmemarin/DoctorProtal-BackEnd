using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DocPortal.Domain.Entities.Doctors
{
    public class DoctorProfile:BaseEntity
    {
        // The public title is a full sentence (currently 51 characters), so the
        // old 50-character limit rejected the site's own stored value.
        [MaxLength(150)]
        public string FullName { get; set; } = null!;

        // Rich-text biography; the stored value is already >1000 characters.
        public string ClinicInfo { get; set; } = null!;

        [MaxLength(200)]
        public string? Specialty { get; set; }

        [MaxLength(200)]
        public string? Education { get; set; }

        [MaxLength(500)]
        public string? Services { get; set; }

        public string ImageUrl { get; set;  }
    }
}
