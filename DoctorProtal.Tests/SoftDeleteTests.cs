using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Entities.Footers;
using Microsoft.EntityFrameworkCore;

namespace DoctorProtal.Tests
{
    public class SoftDeleteTests
    {
        [Fact]
        public async Task Delete_marks_row_as_deleted_and_hides_it_from_normal_queries()
        {
            using var db = new TestDatabase();

            var blog = new Blog { Title = "Title", Description = "Description", BodyText = "", ImageUrl = "", IsActive = true };
            db.Context.Blogs.Add(blog);
            await db.Context.SaveChangesAsync();

            db.Context.Blogs.Remove(blog);
            await db.Context.SaveChangesAsync();

            Assert.Empty(await db.Context.Blogs.ToListAsync());

            var deleted = await db.Context.Blogs.IgnoreQueryFilters().SingleAsync();
            Assert.True(deleted.IsDeleted);
            Assert.NotNull(deleted.DeletedAtUtc);
            Assert.Equal(1, deleted.DeletedByUserId);
        }

        [Fact]
        public async Task Physical_remove_never_deletes_the_row()
        {
            using var db = new TestDatabase();

            var blog = new Blog { Title = "Title", Description = "Description", BodyText = "", ImageUrl = "" };
            db.Context.Blogs.Add(blog);
            await db.Context.SaveChangesAsync();
            var id = blog.Id;

            db.Context.Blogs.Remove(blog);
            await db.Context.SaveChangesAsync();

            var rowStillExists = await db.Context.Blogs
                .IgnoreQueryFilters()
                .AnyAsync(b => b.Id == id);

            Assert.True(rowStillExists);
        }

        [Fact]
        public async Task Modifying_a_deleted_row_is_rejected()
        {
            using var db = new TestDatabase();

            var blog = new Blog { Title = "Title", Description = "Description", BodyText = "", ImageUrl = "" };
            db.Context.Blogs.Add(blog);
            await db.Context.SaveChangesAsync();

            db.Context.Blogs.Remove(blog);
            await db.Context.SaveChangesAsync();

            var deleted = await db.Context.Blogs.IgnoreQueryFilters().SingleAsync();
            deleted.Title = "Changed";

            await Assert.ThrowsAsync<AppException>(() => db.Context.SaveChangesAsync());
        }

        [Fact]
        public async Task Restoring_a_deleted_row_makes_it_visible_again()
        {
            using var db = new TestDatabase();

            var blog = new Blog { Title = "Title", Description = "Description", BodyText = "", ImageUrl = "" };
            db.Context.Blogs.Add(blog);
            await db.Context.SaveChangesAsync();

            db.Context.Blogs.Remove(blog);
            await db.Context.SaveChangesAsync();

            var deleted = await db.Context.Blogs.IgnoreQueryFilters().SingleAsync();
            deleted.IsDeleted = false;
            deleted.DeletedAtUtc = null;
            deleted.DeletedByUserId = null;
            await db.Context.SaveChangesAsync();

            Assert.Single(await db.Context.Blogs.ToListAsync());
        }

        [Fact]
        public async Task Footer_children_are_soft_deleted_and_never_cascade_hard_deleted()
        {
            using var db = new TestDatabase();

            var footer = new Footer { AddressTitle = "Clinic", IsPublished = true };
            footer.AddressLines.Add(new FooterAddressLine { Text = "Line 1" });
            footer.Socials.Add(new FooterSocial { Icon = "instagram", Link = "https://instagram.com/x" });

            db.Context.Footers.Add(footer);
            await db.Context.SaveChangesAsync();

            var line = footer.AddressLines.Single();
            db.Context.FooterAddressLines.Remove(line);
            await db.Context.SaveChangesAsync();

            var lineStillExists = await db.Context.FooterAddressLines
                .IgnoreQueryFilters()
                .SingleAsync(l => l.Id == line.Id);

            Assert.True(lineStillExists.IsDeleted);
            Assert.Single(await db.Context.FooterSocials.ToListAsync());
        }

        [Fact]
        public async Task Footer_soft_delete_keeps_child_rows_in_the_database()
        {
            using var db = new TestDatabase();

            var footer = new Footer { AddressTitle = "Clinic", IsPublished = true };
            footer.AddressLines.Add(new FooterAddressLine { Text = "Line 1" });
            db.Context.Footers.Add(footer);
            await db.Context.SaveChangesAsync();

            db.Context.FooterAddressLines.Remove(footer.AddressLines.Single());
            db.Context.Footers.Remove(footer);
            await db.Context.SaveChangesAsync();

            Assert.True(await db.Context.Footers.IgnoreQueryFilters().AnyAsync());
            Assert.True(await db.Context.FooterAddressLines.IgnoreQueryFilters().AnyAsync());
        }
    }
}
