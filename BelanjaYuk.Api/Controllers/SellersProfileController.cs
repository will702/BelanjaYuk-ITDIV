using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Shared.DTOs;
using BelanjaYuk.Shared.DTOs.Sellers;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/sellers")]
[Authorize]
public class SellersProfileController : BaseApiController
{
    private readonly ISellerService _sellerService;
    private readonly ILogger<SellersProfileController> _logger;

    public SellersProfileController(ISellerService sellerService, ILogger<SellersProfileController> logger)
    {
        _sellerService = sellerService;
        _logger = logger;
    }

    /// <summary>
    /// Create seller profile (requires authenticated buyer)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(SellerDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(BaseResponse), StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> CreateSeller([FromBody] CreateSellerRequest request)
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

        // Get user ID from JWT
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        // Check if user already has seller profile
        var existingSeller = await _sellerService.GetSellerByUserIdAsync(userId);
        if (existingSeller != null)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Anda sudah memiliki profil seller."
            });
        }

        var (seller, errorMessage) = await _sellerService.CreateSellerAsync(userId, request);

        if (seller == null)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = errorMessage ?? "Gagal membuat profil seller."
            });
        }

        return Created($"/api/v1/sellers/{seller.IdUserSeller}", new BaseResponse<SellerDto>
        {
            Success = true,
            Message = "Profil seller berhasil dibuat.",
            Data = seller
        });
    }

    /// <summary>
    /// Get seller by ID
    /// </summary>
    [HttpGet("{sellerId}")]
    [ProducesResponseType(typeof(SellerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetSeller(Guid sellerId)
    {
        var seller = await _sellerService.GetSellerByIdAsync(sellerId);

        if (seller == null)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Profil seller tidak ditemukan."
            });
        }

        return Ok(new BaseResponse<SellerDto>
        {
            Success = true,
            Data = seller
        });
    }

    /// <summary>
    /// Get current user's seller profile
    /// </summary>
    [HttpGet("me")]
    [ProducesResponseType(typeof(SellerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetMySeller()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        var seller = await _sellerService.GetSellerByUserIdAsync(userId);

        if (seller == null)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Anda belum memiliki profil seller."
            });
        }

        return Ok(new BaseResponse<SellerDto>
        {
            Success = true,
            Data = seller
        });
    }

    /// <summary>
    /// Update seller profile (requires seller ownership)
    /// </summary>
    [HttpPut("{sellerId}")]
    [Authorize(Roles = "Seller")]
    [ProducesResponseType(typeof(SellerDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateSeller(Guid sellerId, [FromBody] UpdateSellerRequest request)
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

        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        // Verify seller ownership
        var sellerIdClaim = User.FindFirst("sellerId")?.Value;
        if (string.IsNullOrEmpty(sellerIdClaim) || !Guid.TryParse(sellerIdClaim, out var authenticatedSellerId))
        {
            return Forbid();
        }

        if (sellerId != authenticatedSellerId)
        {
            return Forbid();
        }

        var seller = await _sellerService.UpdateSellerAsync(sellerId, userId, request);

        if (seller == null)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Profil seller tidak ditemukan atau Anda tidak memiliki akses."
            });
        }

        return Ok(new BaseResponse<SellerDto>
        {
            Success = true,
            Message = "Profil seller berhasil diperbarui.",
            Data = seller
        });
    }
}

