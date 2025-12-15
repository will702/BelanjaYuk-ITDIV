using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;
using BelanjaYuk.Shared.DTOs.Auth;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace BelanjaYuk.Api.Services;

public class AuthService : IAuthService
{
    private readonly BelanjaYukDbContext _context;
    private readonly IPasswordHasher _passwordHasher;
    private readonly IJwtService _jwtService;
    private readonly ILogger<AuthService> _logger;

    public AuthService(
        BelanjaYukDbContext context,
        IPasswordHasher passwordHasher,
        IJwtService jwtService,
        ILogger<AuthService> logger)
    {
        _context = context;
        _passwordHasher = passwordHasher;
        _jwtService = jwtService;
        _logger = logger;
    }

    public async Task<(AuthResponse? response, string? errorMessage)> RegisterAsync(RegisterRequest request)
    {
        // Check if email already exists
        if (await _context.Users.AnyAsync(u => u.Email.ToLower() == request.Email.ToLower()))
        {
            return (null, "Email sudah terdaftar.");
        }

        // Check if username already exists
        if (await _context.Users.AnyAsync(u => u.Username.ToLower() == request.Username.ToLower()))
        {
            return (null, "Username sudah terdaftar.");
        }

        // Verify gender exists
        if (request.IdGender.HasValue && !await _context.Genders.AnyAsync(g => g.IdGender == request.IdGender.Value))
        {
            return (null, "Jenis kelamin tidak valid.");
        }

        // Create user
        var user = new MsUser
        {
            IdUser = Guid.NewGuid(),
            Username = request.Username.ToLowerInvariant(),
            Email = request.Email.ToLowerInvariant(),
            PhoneNumber = request.PhoneNumber,
            FullName = request.FullName,
            DateOfBirth = request.DateOfBirth,
            IdGender = request.IdGender,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        // Hash and store password
        var passwordHash = _passwordHasher.HashPassword(request.Password);
        var userPassword = new MsUserPassword
        {
            IdUserPassword = Guid.NewGuid(),
            IdUser = user.IdUser,
            PasswordHash = passwordHash,
            CreatedAt = DateTime.UtcNow
        };

        // Create home address if provided
        if (!string.IsNullOrWhiteSpace(request.AddressLine1))
        {
            var address = new TrHomeAddress
            {
                IdHomeAddress = Guid.NewGuid(),
                IdUser = user.IdUser,
                AddressLine1 = request.AddressLine1,
                AddressLine2 = request.AddressLine2,
                City = request.City ?? string.Empty,
                Province = request.Province ?? string.Empty,
                PostalCode = request.PostalCode ?? string.Empty,
                IsDefault = true,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };
            _context.HomeAddresses.Add(address);
        }

        _context.Users.Add(user);
        _context.UserPasswords.Add(userPassword);

        try
        {
            await _context.SaveChangesAsync();

            // Reload user with navigation properties for JWT generation
            var savedUser = await _context.Users
                .Include(u => u.UserSeller)
                .FirstAsync(u => u.IdUser == user.IdUser);

            // Generate JWT token
            var token = _jwtService.GenerateToken(savedUser, false);

            return (new AuthResponse
            {
                Token = token,
                ExpiresAt = DateTime.UtcNow.AddHours(1),
                User = new UserInfo
                {
                    IdUser = savedUser.IdUser,
                    Username = savedUser.Username,
                    Email = savedUser.Email,
                    FullName = savedUser.FullName,
                    Role = "Buyer",
                    IdUserSeller = null
                }
            }, null);
        }
        catch (DbUpdateException dbEx)
        {
            _logger.LogError(dbEx, "Database error during registration");
            var innerMessage = dbEx.InnerException?.Message ?? dbEx.Message;
            
            // Check for specific database errors
            if (innerMessage.Contains("UNIQUE constraint") || innerMessage.Contains("duplicate"))
            {
                return (null, "Email atau username sudah terdaftar.");
            }
            
            return (null, $"Database error: {innerMessage}");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error registering user: {Error}", ex.Message);
            _logger.LogError(ex, "Stack trace: {StackTrace}", ex.StackTrace);
            return (null, $"Terjadi kesalahan saat registrasi: {ex.Message}");
        }
    }

    public async Task<AuthResponse?> LoginAsync(LoginRequest request)
    {
        // Find user by email or phone
        var user = await _context.Users
            .Include(u => u.UserPassword)
            .Include(u => u.UserSeller)
            .Where(u => 
                u.Email == request.EmailOrPhone.ToLowerInvariant() || 
                u.PhoneNumber == request.EmailOrPhone)
            .FirstOrDefaultAsync();

        if (user == null || user.UserPassword == null)
        {
            return null; // User not found
        }

        // Verify password
        if (!_passwordHasher.VerifyPassword(request.Password, user.UserPassword.PasswordHash))
        {
            return null; // Invalid password
        }

        if (!user.IsActive)
        {
            return null; // User inactive
        }

        // Generate JWT token with "Remember Me" support
        var token = _jwtService.GenerateToken(user, request.RememberMe);
        var expirationMinutes = request.RememberMe ? 60 * 24 * 7 : 60; // 7 days or 1 hour

        return new AuthResponse
        {
            Token = token,
            ExpiresAt = DateTime.UtcNow.AddMinutes(expirationMinutes),
            User = new UserInfo
            {
                IdUser = user.IdUser,
                Username = user.Username,
                Email = user.Email,
                FullName = user.FullName,
                Role = user.UserSeller != null ? "Seller" : "Buyer",
                IdUserSeller = user.UserSeller?.IdUserSeller
            }
        };
    }
}

