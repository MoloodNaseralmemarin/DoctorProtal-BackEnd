using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.Footers
{
    public class FooterService : BaseEntity
    {
        public int FooterId { get; set; }

        [Required]
        public string Title { get; set; } = null!;

        public Footer? Footer { get; set; }
    }
}
