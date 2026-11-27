using DoctorPortal.Application.Common;
using DoctorPortal.Application.DTOs;
using DoctorPortal.Domain.Common;
using DoctorPortal.Domain.Entities.Users;
using DoctorPortal.Domain.Helpers;
using DoctorPortal.Domain.Interfaces;

namespace DoctorPortal.Application.Services
{
    public class UserService : IUserService
    {
        private readonly IUserRepository _users;
        private readonly IJwtService _jwt;
        private readonly ICurrentUserService _currentUser;

        public UserService(IUserRepository users, IJwtService jwt, ICurrentUserService currentUser)
        {
            _users = users;
            _jwt = jwt;
            _currentUser = currentUser;
        }

        public async Task<LoginResponseDto?> LoginAsync(LoginRequestDto dto)
        {
            var user = await _users.GetByUserNameAsync(dto.UserName.Trim());

            // Same response for unknown user, wrong password and inactive account.
            if (user is null || user.IsDeleted || !user.IsActive)
                return null;

            if (!PasswordHelper.VerifyPassword(dto.Password, user.PasswordHash))
                return null;

            // Upgrade legacy hashes transparently on successful login.
            if (PasswordHelper.NeedsRehash(user.PasswordHash))
            {
                user.PasswordHash = PasswordHelper.HashPassword(dto.Password);
                _users.Update(user);
                await _users.SaveChangesAsync();
            }

            var token = _jwt.GenerateToken(user);

            return new LoginResponseDto
            {
                Token = token.Token,
                ExpiresAtUtc = token.ExpiresAtUtc,
                FullName = user.FullName,
                Role = user.Role
            };
        }

        public Task<PagedResult<UserDto>> GetPagedAsync(UserQueryDto query)
            => ToPagedAsync(_users.GetQuery(), query);

        public Task<PagedResult<UserDto>> GetDeletedAsync(PagedQueryDto query)
            => ToPagedAsync(_users.GetQuery(includeDeleted: true).Where(u => u.IsDeleted), query);

        public async Task<UserDto?> GetByIdAsync(int id)
        {
            var user = await _users.GetByIdAsync(id);
            return user is null ? null : Map(user);
        }

        public async Task<UserDto> CreateAsync(CreateUserDto dto)
        {
            var userName = dto.UserName.Trim();
            var existing = await _users.GetByUserNameAsync(userName);

            if (existing is not null)
            {
                throw new ConflictException(existing.IsDeleted
                    ? "A deleted user already uses this username. Restore it instead."
                    : "Username is already taken.");
            }

            var user = new User
            {
                FullName = dto.FullName.Trim(),
                UserName = userName,
                PasswordHash = PasswordHelper.HashPassword(dto.Password),
                Role = NormalizeRole(dto.Role),
                IsActive = dto.IsActive
            };

            await _users.AddAsync(user);
            await _users.SaveChangesAsync();

            return Map(user);
        }

        public async Task<UserDto> UpdateAsync(int id, UpdateUserDto dto)
        {
            var user = await _users.GetByIdAsync(id)
                ?? throw new NotFoundException("User not found.");

            if (id == _currentUser.UserId && !dto.IsActive)
                throw new ValidationAppException("You cannot deactivate your own account.");

            var role = NormalizeRole(dto.Role);

            if (id == _currentUser.UserId && !string.Equals(role, Roles.Admin, StringComparison.OrdinalIgnoreCase))
                throw new ValidationAppException("You cannot remove your own admin role.");

            user.FullName = dto.FullName.Trim();
            user.Role = role;
            user.IsActive = dto.IsActive;

            _users.Update(user);
            await _users.SaveChangesAsync();

            return Map(user);
        }

        public async Task ChangePasswordAsync(int id, ChangePasswordDto dto)
        {
            var user = await _users.GetByIdAsync(id)
                ?? throw new NotFoundException("User not found.");

            user.PasswordHash = PasswordHelper.HashPassword(dto.Password);

            _users.Update(user);
            await _users.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            if (id == _currentUser.UserId)
                throw new ValidationAppException("You cannot delete your own account.");

            var user = await _users.GetByIdAsync(id)
                ?? throw new NotFoundException("User not found.");

            _users.Remove(user);
            await _users.SaveChangesAsync();
        }

        public async Task RestoreAsync(int id)
        {
            var user = await _users.GetByIdAsync(id, includeDeleted: true)
                ?? throw new NotFoundException("User not found.");

            if (!user.IsDeleted)
                throw new ConflictException("User is not deleted.");

            _users.Restore(user);
            await _users.SaveChangesAsync();
        }

        // ---------- helpers ----------

        private static string NormalizeRole(string? role)
        {
            var value = string.IsNullOrWhiteSpace(role) ? Roles.Admin : role.Trim();

            if (!string.Equals(value, Roles.Admin, StringComparison.OrdinalIgnoreCase) &&
                !string.Equals(value, Roles.Viewer, StringComparison.OrdinalIgnoreCase))
                throw new ValidationAppException($"Role must be '{Roles.Admin}' or '{Roles.Viewer}'.");

            return string.Equals(value, Roles.Admin, StringComparison.OrdinalIgnoreCase)
                ? Roles.Admin
                : Roles.Viewer;
        }

        private static Task<PagedResult<UserDto>> ToPagedAsync(IQueryable<User> source, PagedQueryDto query)
        {
            var filtered = source;

            if (!string.IsNullOrWhiteSpace(query.Search))
            {
                var term = query.Search.Trim();
                filtered = filtered.Where(u => u.UserName.Contains(term) || u.FullName.Contains(term));
            }

            if (query.IsActive.HasValue)
                filtered = filtered.Where(u => u.IsActive == query.IsActive.Value);

            var ordered = string.IsNullOrWhiteSpace(query.SortBy)
                ? filtered.OrderBy(u => u.Id)
                : query.SortBy.Trim().ToLowerInvariant() switch
                {
                    "username" => query.SortDescending ? filtered.OrderByDescending(u => u.UserName) : filtered.OrderBy(u => u.UserName),
                    "fullname" => query.SortDescending ? filtered.OrderByDescending(u => u.FullName) : filtered.OrderBy(u => u.FullName),
                    "role" => query.SortDescending ? filtered.OrderByDescending(u => u.Role) : filtered.OrderBy(u => u.Role),
                    "isactive" => query.SortDescending ? filtered.OrderByDescending(u => u.IsActive) : filtered.OrderBy(u => u.IsActive),
                    "createdat" => query.SortDescending ? filtered.OrderByDescending(u => u.CreatedAt) : filtered.OrderBy(u => u.CreatedAt),
                    _ => filtered.OrderBy(u => u.Id)
                };

            return ordered
                .Select(u => new UserDto
                {
                    Id = u.Id,
                    FullName = u.FullName,
                    UserName = u.UserName,
                    Role = u.Role,
                    IsActive = u.IsActive,
                    CreatedAt = u.CreatedAt,
                    UpdatedAt = u.UpdatedAt
                })
                .ToPagedResultAsync(query);
        }

        private static UserDto Map(User user) => new()
        {
            Id = user.Id,
            FullName = user.FullName,
            UserName = user.UserName,
            Role = user.Role,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            UpdatedAt = user.UpdatedAt
        };
    }
}
