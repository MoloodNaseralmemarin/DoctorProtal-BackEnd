using DoctorPortal.Domain.Entities.Users;


namespace DoctorPortal.Application.Services
{
    public interface IJwtService
    {
        string GenerateToken(User user);
    }

}
