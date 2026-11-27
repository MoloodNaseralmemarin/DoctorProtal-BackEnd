using DoctorPortal.Domain.Entities.Footers;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IFooterRepository : IGenericRepository<Footer>
    {
        /// <summary>
        /// Loads the single footer with all of its child collections.
        /// When <paramref name="includeDeleted"/> is true the soft-deleted
        /// children are included as well (admin trash views).
        /// </summary>
        Task<Footer?> GetAggregateAsync(bool includeDeleted = false);

        /// <summary>True when at least one footer row exists (deleted or not).</summary>
        Task<bool> AnyFooterAsync();
    }
}
