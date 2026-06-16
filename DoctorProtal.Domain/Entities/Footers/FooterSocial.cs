using DocPortal.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Domain.Entities.Footers
{
    public class FooterSocial:BaseEntity
    {
        public int FooterId { get; set; }
        public string Icon { get; set; }
        public string Link { get; set; }
        public Footer Footer { get; set; }
    }
}
