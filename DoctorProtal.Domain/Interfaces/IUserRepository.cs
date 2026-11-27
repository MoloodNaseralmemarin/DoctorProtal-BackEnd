using DoctorPortal.Domain.Entities.Users;

namespace DoctorPortal.Domain.Interfaces
{
    public interface IUserRepository : IGenericRepository<User>
    {
        /// <summary>Case-insensitive username lookup including soft-deleted rows.</summary>
        Task<User?> GetByUserNameAsync(string userName);
    }
}
