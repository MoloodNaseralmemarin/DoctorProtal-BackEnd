using System;
using System.Collections.Generic;
using System.Text;

namespace DoctorPortal.Application.DTOs
{

    public class BlogDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
    public class CreateBlogDto
    {
        public string Title { get; set; } 
        public string Description { get; set; }
    }

    public class UpdateBlogDto
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
    }
}
