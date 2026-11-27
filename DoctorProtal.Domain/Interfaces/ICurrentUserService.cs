namespace DoctorPortal.Domain.Interfaces
{
    /// <summary>
    /// Access to the authenticated caller, used to populate audit fields
    /// (CreatedAt / UpdatedAt / DeletedByUserId) centrally.
    /// </summary>
    public interface ICurrentUserService
    {
        int? UserId { get; }

        string? UserName { get; }

        bool IsAuthenticated { get; }

        bool IsInRole(string role);
    }
}
