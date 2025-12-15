using BelanjaYuk.Api.Models;
using BelanjaYuk.Shared.DTOs.Auth;

namespace BelanjaYuk.Api.Services;

public interface IAuthService
{
    Task<(AuthResponse? response, string? errorMessage)> RegisterAsync(RegisterRequest request);
    Task<AuthResponse?> LoginAsync(LoginRequest request);
}

