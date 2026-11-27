using DoctorPortal.Domain.Common;
using Microsoft.EntityFrameworkCore;

namespace DoctorPortal.Application.Common
{
    public static class QueryableExtensions
    {
        /// <summary>
        /// Counts and pages a query. Page size is already clamped by
        /// <see cref="PagedQueryDto"/>.
        /// </summary>
        public static async Task<PagedResult<T>> ToPagedResultAsync<T>(
            this IQueryable<T> query,
            PagedQueryDto paging)
        {
            var totalCount = await query.CountAsync();

            var items = await query
                .Skip((paging.PageNumber - 1) * paging.PageSize)
                .Take(paging.PageSize)
                .ToListAsync();

            return new PagedResult<T>
            {
                Items = items,
                TotalCount = totalCount,
                PageNumber = paging.PageNumber,
                PageSize = paging.PageSize
            };
        }
    }
}
