using DoctorPortal.Application.Common;
using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Blogs;
using DoctorPortal.Domain.Interfaces;

namespace DoctorPortal.Application.Services
{
    public class BlogService : IBlogService
    {
        private readonly IBlogRepository _blogs;

        public BlogService(IBlogRepository blogs)
        {
            _blogs = blogs;
        }

        public Task<PagedResult<BlogListItemDto>> GetPagedAsync(BlogQueryDto query)
            => ToPagedAsync(_blogs.GetQuery(), query);

        public Task<PagedResult<BlogListItemDto>> GetDeletedAsync(PagedQueryDto query)
            => ToPagedAsync(_blogs.GetQuery(includeDeleted: true).Where(b => b.IsDeleted), query);

        public Task<PagedResult<BlogListItemDto>> GetPublicPagedAsync(BlogQueryDto query)
            => ToPagedAsync(_blogs.GetQuery().Where(b => b.IsActive), query);

        public async Task<BlogDto?> GetByIdAsync(int id)
        {
            var blog = await _blogs.GetByIdAsync(id);
            return blog is null ? null : MapDetail(blog);
        }

        public async Task<BlogDto?> GetPublicByIdAsync(int id)
        {
            var blog = await _blogs.GetByIdAsync(id);
            return blog is null || !blog.IsActive ? null : MapDetail(blog);
        }

        public async Task<BlogDto> CreateAsync(CreateBlogDto dto)
        {
            var blog = new Blog
            {
                Title = dto.Title.Trim(),
                Description = dto.Description.Trim(),
                // BodyText / ImageUrl are NOT NULL columns: store empty strings.
                BodyText = dto.BodyText?.Trim() ?? string.Empty,
                ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? string.Empty : dto.ImageUrl.Trim(),
                IsActive = dto.IsActive
            };

            await _blogs.AddAsync(blog);
            await _blogs.SaveChangesAsync();

            return MapDetail(blog);
        }

        public async Task<BlogDto> UpdateAsync(int id, UpdateBlogDto dto)
        {
            var blog = await _blogs.GetByIdAsync(id)
                ?? throw new NotFoundException("Blog not found.");

            blog.Title = dto.Title.Trim();
            blog.Description = dto.Description.Trim();
            blog.BodyText = dto.BodyText?.Trim() ?? string.Empty;
            blog.ImageUrl = string.IsNullOrWhiteSpace(dto.ImageUrl) ? string.Empty : dto.ImageUrl.Trim();
            blog.IsActive = dto.IsActive;

            _blogs.Update(blog);
            await _blogs.SaveChangesAsync();

            return MapDetail(blog);
        }

        public async Task<BlogDto> SetImageAsync(int id, string imageUrl)
        {
            var blog = await _blogs.GetByIdAsync(id)
                ?? throw new NotFoundException("Blog not found.");

            blog.ImageUrl = imageUrl;
            _blogs.Update(blog);
            await _blogs.SaveChangesAsync();

            return MapDetail(blog);
        }

        public async Task DeleteAsync(int id)
        {
            var blog = await _blogs.GetByIdAsync(id)
                ?? throw new NotFoundException("Blog not found.");

            _blogs.Remove(blog);
            await _blogs.SaveChangesAsync();
        }

        public async Task RestoreAsync(int id)
        {
            var blog = await _blogs.GetByIdAsync(id, includeDeleted: true)
                ?? throw new NotFoundException("Blog not found.");

            if (!blog.IsDeleted)
                throw new ConflictException("Blog is not deleted.");

            _blogs.Restore(blog);
            await _blogs.SaveChangesAsync();
        }

        // ---------- helpers ----------

        private static Task<PagedResult<BlogListItemDto>> ToPagedAsync(IQueryable<Blog> source, PagedQueryDto query)
        {
            var filtered = source;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                filtered = filtered.Where(b => b.Title.Contains(term) || b.Description.Contains(term));
            }

            if (query.IsActive.HasValue)
                filtered = filtered.Where(b => b.IsActive == query.IsActive.Value);

            var ordered = ApplySort(filtered, query);

            return ordered
                .Select(b => new BlogListItemDto
                {
                    Id = b.Id,
                    Title = b.Title,
                    Description = b.Description,
                    ImageUrl = b.ImageUrl,
                    IsActive = b.IsActive,
                    CreatedAt = b.CreatedAt,
                    UpdatedAt = b.UpdatedAt
                })
                .ToPagedResultAsync(query);
        }

        private static IQueryable<Blog> ApplySort(IQueryable<Blog> source, PagedQueryDto query)
        {
            if (string.IsNullOrWhiteSpace(query.SortBy))
                return source.OrderByDescending(b => b.CreatedAt);

            return query.SortBy.Trim().ToLowerInvariant() switch
            {
                "title" => query.SortDescending ? source.OrderByDescending(b => b.Title) : source.OrderBy(b => b.Title),
                "isactive" => query.SortDescending ? source.OrderByDescending(b => b.IsActive) : source.OrderBy(b => b.IsActive),
                "updatedat" => query.SortDescending ? source.OrderByDescending(b => b.UpdatedAt) : source.OrderBy(b => b.UpdatedAt),
                "createdat" => query.SortDescending ? source.OrderByDescending(b => b.CreatedAt) : source.OrderBy(b => b.CreatedAt),
                _ => source.OrderByDescending(b => b.CreatedAt)
            };
        }

        private static BlogDto MapDetail(Blog blog) => new()
        {
            Id = blog.Id,
            Title = blog.Title,
            Description = blog.Description,
            BodyText = blog.BodyText,
            ImageUrl = blog.ImageUrl,
            IsActive = blog.IsActive,
            CreatedAt = blog.CreatedAt,
            UpdatedAt = blog.UpdatedAt
        };
    }
}
