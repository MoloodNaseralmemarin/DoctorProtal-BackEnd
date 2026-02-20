using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.Domain.Helpers;
using DoctorPortal.Domain.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace DoctorPortal.Application.Services
{
    public class UserService:IUserService
    {
        private readonly IUserRepository _userRepository;
        private readonly IJwtService _jwtService;

        public UserService(IUserRepository userRepository,IJwtService jwtService)
        {
            _userRepository = userRepository;
            _jwtService = jwtService;
        }

        public async Task<string?> LoginAsync(LoginRequestDto dto)
        {
             //var s=PasswordHelper.HashPassword(dto.Password);
            var user = await _userRepository
              .GetQuery()
              .FirstOrDefaultAsync(x =>
                  x.UserName == dto.UserName &&
                  x.IsActive);
            if (user == null)
                return null;


            var result = PasswordHelper.VerifyPassword(
                dto.Password,
                user.PasswordHash
            );

            return _jwtService.GenerateToken(user);
        }
    }
}
