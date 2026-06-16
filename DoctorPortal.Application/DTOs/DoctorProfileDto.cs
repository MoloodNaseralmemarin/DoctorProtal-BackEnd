using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.DTOs
{
    public class DoctorProfileDto
    {
        public string FullName { get; set; }
        public string ClinicInfo { get; set; }
        public string ImageUrl {  get; set; }
    }

    public class UpdateDoctorProfileDto
    {
        public string FullName { get; set; }
        public string ClinicInfo { get; set; }
    }
}
