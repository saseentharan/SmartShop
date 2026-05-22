using SmartShop.Application.DTOs.Auth;

namespace SmartShop.Application.Interfaces
{
    public interface IAuthService
    {
        Task<(bool Success, string Message)> RegisterAsync(RegisterRequestDto dto);
        Task<(bool Success, TokenResponseDto? Token, string Message)> LoginAsync(LoginRequestDto dto);
        Task<(bool Success, TokenResponseDto? Token, string Message)> RefreshTokenAsync(RefreshTokenRequestDto dto);
        Task<(bool Success, string Message)> LogoutAsync(int userId);
    }
}
