using DocPortal.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Domain.Entities.Footers
{
    public class Footer:BaseEntity
    {
        public string AddressTitle { get; set; }
        public string Landline { get; set; }
        public string Mobile { get; set; }
        public string Copyright { get; set; }

        public ICollection<FooterAddressLine> AddressLines { get; set; }
        public ICollection<FooterService> Services { get; set; }
        public ICollection<FooterSocial> Socials { get; set; }
    }
}
