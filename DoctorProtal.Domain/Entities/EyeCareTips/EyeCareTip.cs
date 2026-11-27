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

        /// <summary>
        /// Rich-text article body rendered on the public detail page. Optional so
        /// existing rows (which only have a short description) keep working.
        /// </summary>
        [MaxLength(100000)]
        public string? BodyText { get; set; }

        public bool IsActive { get; set; }
    }
}
