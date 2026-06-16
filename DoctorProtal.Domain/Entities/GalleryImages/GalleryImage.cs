using DocPortal.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Domain.Entities.GalleryImages
{
    public class GalleryImage:BaseEntity
    {
        public string Title { get; set; }
        public string ImageUrl { get; set; }
        public bool IsActive { get; set; } = true;
    }
}
