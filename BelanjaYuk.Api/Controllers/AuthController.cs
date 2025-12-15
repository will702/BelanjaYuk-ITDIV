using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Shared.DTOs;
using BelanjaYuk.Shared.DTOs.Auth;
using Microsoft.AspNetCore.Mvc;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/auth")]
public class AuthController : BaseApiController
{
    private readonly IAuthService _authService;
    private readonly ILogger<AuthController> _logger;

    public AuthController(IAuthService authService, ILogger<AuthController> logger)
    {
        _authService = authService;
        _logger = logger;
    }

    /// <summary>
    /// Register a new user account
    /// </summary>
    [HttpPost("register")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Register([FromBody] RegisterRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => e.ErrorMessage))
                .ToList();

            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Validasi gagal.",
                Errors = errors
            });
        }

        try
        {
            var (result, errorMessage) = await _authService.RegisterAsync(request);

            if (result == null)
            {
                return BadRequest(new BaseResponse
                {
                    Success = false,
                    Message = errorMessage ?? "Registrasi gagal."
                });
            }

            return Created("/api/v1/auth/register", new BaseResponse<AuthResponse>
            {
                Success = true,
                Message = "Registrasi berhasil.",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during registration: {Error}", ex.Message);
            _logger.LogError(ex, "Stack trace: {StackTrace}", ex.StackTrace);
            return StatusCode(500, new BaseResponse
            {
                Success = false,
                Message = $"Terjadi kesalahan saat registrasi: {ex.Message}"
            });
        }
    }

    /// <summary>
    /// Login with email/phone and password
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(AuthResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status401Unauthorized)]
    public async Task<IActionResult> Login([FromBody] LoginRequest request)
    {
        if (!ModelState.IsValid)
        {
            var errors = ModelState
                .Where(x => x.Value?.Errors.Count > 0)
                .SelectMany(x => x.Value!.Errors.Select(e => e.ErrorMessage))
                .ToList();

            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Validasi gagal.",
                Errors = errors
            });
        }

        try
        {
            var result = await _authService.LoginAsync(request);

            if (result == null)
            {
                return Unauthorized(new BaseResponse
                {
                    Success = false,
                    Message = "Email atau nomor HP atau password salah."
                });
            }

            return Ok(new BaseResponse<AuthResponse>
            {
                Success = true,
                Message = "Login berhasil.",
                Data = result
            });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error during login");
            return StatusCode(500, new BaseResponse
            {
                Success = false,
                Message = "Terjadi kesalahan saat login."
            });
        }
    }
}

