using DocPortal.Domain.Entities.Common;
using DocPortal.Domain.Entities.Doctors;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.EyeCareTips;
using DoctorPortal.Domain.Entities.Footers;
using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Domain.Entities.Services;
using DoctorPortal.Domain.Entities.Sites;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace DoctorPortal.Infrastructure.Persistence
{
    /// <summary>
    /// Single EF Core context.
    /// Responsibilities beyond plain mapping:
    ///  - a global query filter hides soft-deleted rows everywhere;
    ///  - every physical delete is converted into a soft delete;
    ///  - audit fields are stamped centrally.
    /// Because of the SaveChanges override, no code path can physically
    /// delete a business record.
    /// </summary>
    public class DoctorPortalDBContext : DbContext
    {
        private readonly ICurrentUserService? _currentUserService;

        public DoctorPortalDBContext(
            DbContextOptions<DoctorPortalDBContext> options,
            ICurrentUserService? currentUserService = null)
            : base(options)
        {
            _currentUserService = currentUserService;
        }

        public DbSet<User> Users => Set<User>();
        public DbSet<DoctorProfile> DoctorProfiles => Set<DoctorProfile>();
        public DbSet<Blog> Blogs => Set<Blog>();
        public DbSet<SiteBanner> SiteBanners => Set<SiteBanner>();
        public DbSet<Service> Services => Set<Service>();
        public DbSet<EyeCareTip> EyeCareTips => Set<EyeCareTip>();
        public DbSet<Footer> Footers => Set<Footer>();
        public DbSet<FooterAddressLine> FooterAddressLines => Set<FooterAddressLine>();
        public DbSet<FooterService> FooterServices => Set<FooterService>();
        public DbSet<FooterSocial> FooterSocials => Set<FooterSocial>();
        public DbSet<FooterLink> FooterLinks => Set<FooterLink>();
        public DbSet<GalleryImage> GalleryImages => Set<GalleryImage>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            ApplySoftDeleteFilters(modelBuilder);
            ConfigureRelationships(modelBuilder);
            ConfigureIndexes(modelBuilder);
        }

        /// <summary>Applies "!IsDeleted" to every BaseEntity-derived type.</summary>
        private static void ApplySoftDeleteFilters(ModelBuilder modelBuilder)
        {
            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (!typeof(BaseEntity).IsAssignableFrom(entityType.ClrType))
                    continue;

                var parameter = Expression.Parameter(entityType.ClrType, "e");
                var body = Expression.Equal(
                    Expression.Property(parameter, nameof(BaseEntity.IsDeleted)),
                    Expression.Constant(false));

                modelBuilder.Entity(entityType.ClrType)
                    .HasQueryFilter(Expression.Lambda(body, parameter));
            }
        }

        private static void ConfigureRelationships(ModelBuilder modelBuilder)
        {
            // Restrict instead of Cascade: related rows must never be removed
            // physically when a footer is deleted. Children are soft-deleted
            // explicitly by the footer service.
            modelBuilder.Entity<Footer>()
                .HasMany(f => f.AddressLines)
                .WithOne(a => a.Footer)
                .HasForeignKey(a => a.FooterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Footer>()
                .HasMany(f => f.Services)
                .WithOne(s => s.Footer)
                .HasForeignKey(s => s.FooterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Footer>()
                .HasMany(f => f.Socials)
                .WithOne(s => s.Footer)
                .HasForeignKey(s => s.FooterId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Footer>()
                .HasMany(f => f.Links)
                .WithOne(l => l.Footer)
                .HasForeignKey(l => l.FooterId)
                .OnDelete(DeleteBehavior.Restrict);
        }

        private static void ConfigureIndexes(ModelBuilder modelBuilder)
        {
            // Usernames must stay unique among live users only, so a deleted
            // account does not block re-creating the same username.
            modelBuilder.Entity<User>()
                .HasIndex(u => u.UserName)
                .IsUnique()
                .HasFilter("[IsDeleted] = 0");

            modelBuilder.Entity<FooterLink>()
                .HasIndex(l => new { l.FooterId, l.Group, l.SortOrder });
        }

        public override int SaveChanges()
        {
            ApplyAuditAndSoftDelete();
            return base.SaveChanges();
        }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            ApplyAuditAndSoftDelete();
            return base.SaveChangesAsync(cancellationToken);
        }

        /// <summary>
        /// Converts deletes into logical deletes and stamps audit columns.
        /// Also blocks modifications of rows that are already soft-deleted.
        /// </summary>
        private void ApplyAuditAndSoftDelete()
        {
            var now = DateTime.UtcNow;
            var userId = _currentUserService?.UserId;

            foreach (var entry in ChangeTracker.Entries<BaseEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.IsDeleted = false;
                        entry.Entity.DeletedAtUtc = null;
                        entry.Entity.DeletedByUserId = null;
                        if (entry.Entity.CreatedAt == default)
                            entry.Entity.CreatedAt = now;
                        break;

                    case EntityState.Modified:
                    {
                        var isDeleted = entry.Property(e => e.IsDeleted);
                        var wasDeleted = isDeleted.OriginalValue;

                        if (wasDeleted && entry.Entity.IsDeleted)
                            throw new AppException("Deleted records cannot be modified.");

                        if (!wasDeleted && isDeleted.IsModified && entry.Entity.IsDeleted)
                        {
                            // Soft delete requested by setting the flag directly.
                            entry.Entity.DeletedAtUtc = now;
                            entry.Entity.DeletedByUserId = userId;
                        }

                        entry.Entity.UpdatedAt = now;
                        break;
                    }

                    case EntityState.Deleted:
                        entry.State = EntityState.Modified;
                        entry.Entity.IsDeleted = true;
                        entry.Entity.DeletedAtUtc = now;
                        entry.Entity.DeletedByUserId = userId;
                        entry.Entity.UpdatedAt = now;
                        break;
                }
            }
        }
    }
}
