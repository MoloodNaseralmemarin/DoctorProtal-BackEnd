using DocPortal.Domain.Entities.Common;

namespace DoctorPortal.Domain.Entities.Footers
{
    public class FooterAddressLine:BaseEntity
    {
        public int FooterId { get; set;  }
        public string Text { get; set; }

        public Footer Footer { get; set; }
    }
}
