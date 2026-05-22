using Microsoft.EntityFrameworkCore;
using SmartShop.Application.DTOs.Auth;
using SmartShop.Application.Interfaces;
using SmartShop.Domain.Entities.Auth;
using SmartShop.Persistence;

namespace SmartShop.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly ApplicationDbContext _db;
        private readonly IJwtTokenService _jwt;

        public AuthService(ApplicationDbContext db, IJwtTokenService jwt)
        {
            _db = db;
            _jwt = jwt;
        }

        public async Task<(bool Success, string Message)> RegisterAsync(RegisterRequestDto dto)
        {
            if (await _db.Users.AnyAsync(u => u.Email == dto.Email))
                return (false, "Email already in use.");

            if (await _db.Users.AnyAsync(u => u.Username == dto.Username))
                return (false, "Username already taken.");

            var user = new User
            {
                Username = dto.Username,
                Email = dto.Email,
                Name = dto.FullName,
                FullName = dto.FullName,
                PhoneNumber = dto.PhoneNumber,
                PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password),
                IsActive = true,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            _db.Users.Add(user);
            await _db.SaveChangesAsync();

            _db.UserRoles.Add(new UserRole
            {
                UserId = user.Id,
                Role = "Customer",
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            });
            await _db.SaveChangesAsync();

            return (true, "Registration successful.");
        }

        public async Task<(bool Success, TokenResponseDto? Token, string Message)> LoginAsync(LoginRequestDto dto)
        {
            var user = await _db.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.Email == dto.Email);

            if (user == null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash))
                return (false, null, "Invalid email or password.");

            if (!user.IsActive)
                return (false, null, "Account is deactivated.");

            var accessToken = _jwt.GenerateAccessToken(user);
            var refreshToken = _jwt.GenerateRefreshToken();

            user.RefreshToken = refreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            user.LastLoginDate = DateTime.UtcNow;
            await _db.SaveChangesAsync();

            return (true, new TokenResponseDto
            {
                AccessToken = accessToken,
                RefreshToken = refreshToken,
                ExpiresIn = 20 * 60
            }, "Login successful.");
        }

        public async Task<(bool Success, TokenResponseDto? Token, string Message)> RefreshTokenAsync(RefreshTokenRequestDto dto)
        {
            var user = await _db.Users
                .Include(u => u.UserRoles)
                .FirstOrDefaultAsync(u => u.RefreshToken == dto.RefreshToken
                                       && u.RefreshTokenExpiry > DateTime.UtcNow);

            if (user == null)
                return (false, null, "Invalid or expired refresh token.");

            var newAccessToken = _jwt.GenerateAccessToken(user);
            var newRefreshToken = _jwt.GenerateRefreshToken();

            user.RefreshToken = newRefreshToken;
            user.RefreshTokenExpiry = DateTime.UtcNow.AddDays(7);
            await _db.SaveChangesAsync();

            return (true, new TokenResponseDto
            {
                AccessToken = newAccessToken,
                RefreshToken = newRefreshToken,
                ExpiresIn = 20 * 60
            }, "Token refreshed.");
        }

        public async Task<(bool Success, string Message)> LogoutAsync(int userId)
        {
            var user = await _db.Users.FindAsync(userId);
            if (user == null) return (false, "User not found.");

            user.RefreshToken = null;
            user.RefreshTokenExpiry = null;
            await _db.SaveChangesAsync();

            return (true, "Logged out successfully.");
        }
    }
}
