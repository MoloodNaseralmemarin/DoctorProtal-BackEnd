using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DoctorPortal.Domain.Entities.Services
{
    public class Service : BaseEntity
    {
        [Required]
        public string Title { get; set; } = null!;

        public string? Description { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
