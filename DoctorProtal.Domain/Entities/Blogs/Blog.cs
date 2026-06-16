using DocPortal.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace DoctorPortal.Domain.Entities.Blogs
{
    public class Blog:BaseEntity
    {
        [Required]
        public string Title { get; set; }
        [Required]
        public string Description { get; set; }

        public string BodyText { get; set; }

        public string ImageUrl { get; set; }

        public bool IsActive {  get; set; }
    }
}
