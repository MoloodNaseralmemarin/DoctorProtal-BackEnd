using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.Footers
{
    public class FooterAddressLine : BaseEntity
    {
        public int FooterId { get; set; }

        [Required]
        public string Text { get; set; } = null!;

        public Footer? Footer { get; set; }
    }
}
