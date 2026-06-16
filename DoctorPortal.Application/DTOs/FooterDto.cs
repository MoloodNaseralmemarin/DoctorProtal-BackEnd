using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.DTOs
{
    public class FooterDto
    {
        public AddressDto Address { get; set; }
        public List<string> Services { get; set; }
        public List<SocialDto> Social { get; set; }
        public string Copyright { get; set; }
    }

    public class AddressDto
    {
        public string Title { get; set; }
        public List<string> Lines { get; set; }
        public PhoneDto Phone { get; set; }
    }

    public class PhoneDto
    {
        public string Landline { get; set; }
        public string Mobile { get; set; }
    }

    public class SocialDto
    {
        public string Icon { get; set; }
        public string Link { get; set; }
    }

}
