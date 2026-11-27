namespace DocPortal.Domain.Entities.Common
{
    /// <summary>
    /// Base type for every persisted business entity.
    /// Deletion is always logical: <see cref="IsDeleted"/> + audit columns are
    /// maintained centrally by the DbContext (see SaveChanges override).
    /// </summary>
    public abstract class BaseEntity
    {
        public int Id { get; set; }

        public bool IsDeleted { get; set; }

        public DateTime? DeletedAtUtc { get; set; }

        public int? DeletedByUserId { get; set; }

        public DateTime CreatedAt { get; set; }

        public DateTime? UpdatedAt { get; set; }
    }
}
