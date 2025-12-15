using System.Security.Claims;
using BelanjaYuk.Api.Models;

namespace BelanjaYuk.Api.Services;

public interface IJwtService
{
    string GenerateToken(MsUser user, bool rememberMe = false);
    ClaimsPrincipal? ValidateToken(string token);
}

