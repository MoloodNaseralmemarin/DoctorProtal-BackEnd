using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.EyeCareTips
{
    public class EyeCareTip:BaseEntity
    {
        [Required]
        [MaxLength(150)]
        public string Title { get; set; } 

        [Required]
        [MaxLength(700)]
        public string Description { get; set; }

        public bool IsActive { get; set; }
    }
}
