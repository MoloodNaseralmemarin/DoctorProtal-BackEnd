using DocPortal.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Domain.Entities.Services
{
    public class Service:BaseEntity
    {
        public string Title {  get; set; }

        public string Description { get; set; }
    }
}
