namespace DoctorPortal.Domain.Common
{
    /// <summary>
    /// Shared paging / searching / sorting query for list endpoints.
    /// Page size is clamped so a caller cannot request an unbounded result set.
    /// </summary>
    public class PagedQueryDto
    {
        public const int MaxPageSize = 100;
        public const int DefaultPageSize = 10;

        private int _pageNumber = 1;
        private int _pageSize = DefaultPageSize;

        public int PageNumber
        {
            get => _pageNumber;
            set => _pageNumber = value < 1 ? 1 : value;
        }

        public int PageSize
        {
            get => _pageSize;
            set => _pageSize = value switch
            {
                < 1 => DefaultPageSize,
                > MaxPageSize => MaxPageSize,
                _ => value
            };
        }

        /// <summary>Free text search, interpreted per entity.</summary>
        public string? Search { get; set; }

        /// <summary>Whitelisted sort key, interpreted per entity.</summary>
        public string? SortBy { get; set; }

        public bool SortDescending { get; set; }

        /// <summary>Optional active/published filter for entities that have one.</summary>
        public bool? IsActive { get; set; }
    }
}
