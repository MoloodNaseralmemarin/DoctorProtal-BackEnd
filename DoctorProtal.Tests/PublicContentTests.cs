using DoctorPortal.Application.DTOs;
using DoctorPortal.Application.Services;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.Footers;
using DoctorPortal.Domain.Entities.GalleryImages;
using DoctorPortal.Infrastructure.Repositories;

namespace DoctorProtal.Tests
{
    public class PublicContentTests
    {
        [Fact]
        public async Task Blog_public_list_hides_inactive_and_deleted_posts()
        {
            using var db = new TestDatabase();
            var service = new BlogService(new BlogRepository(db.Context));

            db.Context.Blogs.Add(new Blog { Title = "active", Description = "d", BodyText = "", ImageUrl = "", IsActive = true });
            db.Context.Blogs.Add(new Blog { Title = "inactive", Description = "d", BodyText = "", ImageUrl = "", IsActive = false });
            var deleted = new Blog { Title = "deleted", Description = "d", BodyText = "", ImageUrl = "", IsActive = true };
            db.Context.Blogs.Add(deleted);
            await db.Context.SaveChangesAsync();

            db.Context.Blogs.Remove(deleted);
            await db.Context.SaveChangesAsync();

            var page = await service.GetPublicPagedAsync(new BlogQueryDto());

            Assert.Single(page.Items);
            Assert.Equal("active", page.Items.Single().Title);
        }

        [Fact]
        public async Task Blog_public_detail_returns_null_for_inactive_post()
        {
            using var db = new TestDatabase();
            var service = new BlogService(new BlogRepository(db.Context));

            var blog = new Blog { Title = "inactive", Description = "d", BodyText = "", ImageUrl = "", IsActive = false };
            db.Context.Blogs.Add(blog);
            await db.Context.SaveChangesAsync();

            Assert.Null(await service.GetPublicByIdAsync(blog.Id));
            Assert.NotNull(await service.GetByIdAsync(blog.Id));
        }

        [Fact]
        public async Task Footer_public_read_returns_null_when_unpublished()
        {
            using var db = new TestDatabase();
            var service = CreateFooterService(db);

            db.Context.Footers.Add(new Footer { AddressTitle = "Clinic", IsPublished = false });
            await db.Context.SaveChangesAsync();

            Assert.Null(await service.GetFooterAsync());
        }

        [Fact]
        public async Task Footer_public_read_only_contains_published_children()
        {
            using var db = new TestDatabase();
            var service = CreateFooterService(db);

            var footer = new Footer
            {
                AddressTitle = "Clinic",
                IsPublished = true,
                Email = "clinic@example.com",
                Copyright = "copyright"
            };
            footer.AddressLines.Add(new FooterAddressLine { Text = "Line 1" });
            footer.Socials.Add(new FooterSocial { Icon = "instagram", Link = "https://instagram.com/x" });
            footer.Links.Add(new FooterLink { Title = "Home", Url = "/", Group = FooterLinkGroup.Navigation, SortOrder = 1 });
            footer.Links.Add(new FooterLink { Title = "Hidden", Url = "/hidden", Group = FooterLinkGroup.Navigation, IsActive = false });

            db.Context.Footers.Add(footer);
            await db.Context.SaveChangesAsync();

            var dto = await service.GetFooterAsync();

            Assert.NotNull(dto);
            Assert.Equal("Clinic", dto!.Address.Title);
            Assert.Single(dto.Address.Lines);
            Assert.Single(dto.Social);
            Assert.Single(dto.NavigationLinks);
            Assert.Equal("Home", dto.NavigationLinks.Single().Title);
            Assert.Empty(dto.UsefulLinks);
        }

        [Fact]
        public async Task Gallery_public_list_hides_inactive_images()
        {
            using var db = new TestDatabase();
            var service = new GalleryService(new GalleryRepository(db.Context), new StubMediaUrlResolver());

            db.Context.GalleryImages.Add(new GalleryImage { Title = "visible", ImageUrl = "1.jpg", IsActive = true });
            db.Context.GalleryImages.Add(new GalleryImage { Title = "hidden", ImageUrl = "2.jpg", IsActive = false });
            await db.Context.SaveChangesAsync();

            var page = await service.GetPagedAsync(1, 10);

            Assert.Single(page.Items);
            Assert.Equal("visible", page.Items.Single().Title);
        }

        private static DoctorPortal.Application.Services.FooterService CreateFooterService(TestDatabase db)
            => new(
                new FooterRepository(db.Context),
                new GenericRepository<FooterAddressLine>(db.Context),
                new GenericRepository<DoctorPortal.Domain.Entities.Footers.FooterService>(db.Context),
                new GenericRepository<FooterSocial>(db.Context),
                new GenericRepository<FooterLink>(db.Context),
                new StubMediaUrlResolver());
    }
}
