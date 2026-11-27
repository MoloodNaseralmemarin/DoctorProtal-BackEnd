using DoctorPortal.Domain.Entities.Users;

namespace DoctorPortal.Domain.Interfaces
{
    public record JwtTokenResult(string Token, DateTime ExpiresAtUtc);

    public interface IJwtService
    {
        JwtTokenResult GenerateToken(User user);
    }
}
