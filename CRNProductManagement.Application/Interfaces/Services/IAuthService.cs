using CRNProductManagement.Application.DTOs.Auth;

namespace CRNProductManagement.Application.Interfaces.Services;

public interface IAuthService
{
    Task<string> RegisterAsync(RegisterRequest request);

    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RefreshTokenAsync(
    RefreshTokenRequest request);

    Task LogoutAsync(string refreshToken);
}