using NumeroBordereaux.Application.DTOs.Auth;

namespace NumeroBordereaux.Application.Interfaces;

public interface IAuthService
{
    Task<LoginResponse> LoginAsync(LoginRequest request);
    Task<RefreshResponse> RefreshTokenAsync(string refreshToken);
    Task LogoutAsync(string accessToken, Guid userId);
}
