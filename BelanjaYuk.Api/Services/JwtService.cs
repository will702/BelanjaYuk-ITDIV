using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using BelanjaYuk.Api.Models;
using Microsoft.IdentityModel.Tokens;

namespace BelanjaYuk.Api.Services;

public class JwtService : IJwtService
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<JwtService> _logger;

    public JwtService(IConfiguration configuration, ILogger<JwtService> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    public string GenerateToken(MsUser user, bool rememberMe = false)
    {
        var jwtSecret = _configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");
        var jwtIssuer = _configuration["Jwt:Issuer"] ?? "BelanjaYuk.Api";
        var jwtAudience = _configuration["Jwt:Audience"] ?? "BelanjaYuk.WebClient";
        var defaultExpirationMinutes = int.Parse(_configuration["Jwt:ExpirationMinutes"] ?? "60");

        // Extended expiration for "Remember Me"
        var expirationMinutes = rememberMe ? defaultExpirationMinutes * 24 * 7 : defaultExpirationMinutes; // 7 days if remember me

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSecret));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new Claim(JwtRegisteredClaimNames.Sub, user.IdUser.ToString()),
            new Claim(JwtRegisteredClaimNames.Email, user.Email),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.NameIdentifier, user.IdUser.ToString())
        };

        // Determine role: Seller if has UserSeller, otherwise Buyer
        var role = user.UserSeller != null ? "Seller" : "Buyer";
        claims.Add(new Claim(ClaimTypes.Role, role));

        // Add sellerId if user is a seller
        if (user.UserSeller != null)
        {
            claims.Add(new Claim("sellerId", user.UserSeller.IdUserSeller.ToString()));
        }

        var token = new JwtSecurityToken(
            issuer: jwtIssuer,
            audience: jwtAudience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(expirationMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    public ClaimsPrincipal? ValidateToken(string token)
    {
        try
        {
            var jwtSecret = _configuration["Jwt:Secret"] ?? throw new InvalidOperationException("JWT Secret not configured");
            var jwtIssuer = _configuration["Jwt:Issuer"] ?? "BelanjaYuk.Api";
            var jwtAudience = _configuration["Jwt:Audience"] ?? "BelanjaYuk.WebClient";

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(jwtSecret);

            var validationParameters = new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = true,
                ValidIssuer = jwtIssuer,
                ValidateAudience = true,
                ValidAudience = jwtAudience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.Zero
            };

            return tokenHandler.ValidateToken(token, validationParameters, out _);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Token validation failed");
            return null;
        }
    }
}

