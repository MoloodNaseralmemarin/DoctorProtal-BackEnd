using DocPortal.Domain.Entities.Common;


namespace DoctorPortal.Domain.Entities.Footers
{
    public class FooterService:BaseEntity
    {
        public int FooterId { get; set; }
        public string Title { get; set; }

        public Footer Footer { get; set; }
    }
}
