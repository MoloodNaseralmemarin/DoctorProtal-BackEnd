using DocPortal.Domain.Entities.Common;
using System.ComponentModel.DataAnnotations;

namespace DocPortal.Domain.Entities.Doctors
{
    public class DoctorProfile:BaseEntity
    {
        [MaxLength(50)]
        public string FullName { get; set; } = null!;

        [MaxLength(1000)]
        public string ClinicInfo { get; set; } = null!;

        public string ImageUrl { get; set;  }
    }
}
