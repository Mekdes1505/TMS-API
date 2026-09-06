using TmsApi.Application.Dtos;

namespace TmsApi.Application.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
    Task<AuthResponse?> RefreshTokenAsync(RefreshRequest request);
    Task<AuthResponse?> GetAuthStatusAsync(string userId);
}