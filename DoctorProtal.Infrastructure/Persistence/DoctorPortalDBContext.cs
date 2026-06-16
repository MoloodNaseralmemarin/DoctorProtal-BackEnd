using DocPortal.Domain.Entities.Doctors;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Entities.Footers;
using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Domain.Entities.Services;
using DoctorPortal.Domain.Entities.Sites;
using DoctorPortal.Domain.Entities.Users;
using Microsoft.EntityFrameworkCore;
using System;

namespace DoctorPortal.Infrastructure.Persistence
{
    public class DoctorPortalDBContext: DbContext
    {

        public DbSet<User> Users { get; set; }
        public DbSet<DoctorProfile> DoctorProfiles {  get; set; }
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<SiteBanner> SiteBanners { get; set;  }
        public DbSet<Service> Services { get; set; }

        public DbSet<EyeCareTip> EyeCareTips { get; set; }

        public DbSet<Footer> Footers { get; set; }
        public DbSet<FooterAddressLine> FooterAddressLines { get; set; }
        public DbSet<FooterService> FooterServices { get; set; }
        public DbSet<FooterSocial> FooterSocials { get; set; }

        public DbSet<GalleryImage> GalleryImages { get; set; }

        public DoctorPortalDBContext(DbContextOptions<DoctorPortalDBContext> options)
        : base(options) { }

    }
}
