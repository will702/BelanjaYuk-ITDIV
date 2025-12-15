using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Shared.DTOs;
using BelanjaYuk.Shared.DTOs.Cart;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/cart")]
[Authorize]
public class CartController : BaseApiController
{
    private readonly ICartService _cartService;
    private readonly ILogger<CartController> _logger;

    public CartController(ICartService cartService, ILogger<CartController> logger)
    {
        _cartService = cartService;
        _logger = logger;
    }

    /// <summary>
    /// Get current user's cart
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(CartDto), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetCart()
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        var cart = await _cartService.GetCartAsync(userId.Value);
        return Ok(new BaseResponse<CartDto>
        {
            Success = true,
            Data = cart
        });
    }

    /// <summary>
    /// Add item to cart
    /// </summary>
    [HttpPost("items")]
    [ProducesResponseType(typeof(CartItemDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> AddCartItem([FromBody] AddCartItemRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Validasi gagal.",
                Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
            });
        }

        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        var cartItem = await _cartService.AddCartItemAsync(userId.Value, request);

        if (cartItem == null)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Produk tidak ditemukan atau stok tidak mencukupi."
            });
        }

        return Created($"/api/v1/cart/items/{cartItem.IdCart}", new BaseResponse<CartItemDto>
        {
            Success = true,
            Message = "Item berhasil ditambahkan ke keranjang.",
            Data = cartItem
        });
    }

    /// <summary>
    /// Update cart item quantity
    /// </summary>
    [HttpPut("items/{id}")]
    [ProducesResponseType(typeof(CartItemDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> UpdateCartItem(Guid id, [FromBody] UpdateCartItemRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Validasi gagal.",
                Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
            });
        }

        if (request.Quantity < 1 || request.Quantity > 99)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Jumlah harus antara 1-99."
            });
        }

        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        var cartItem = await _cartService.UpdateCartItemAsync(userId.Value, id, request);

        if (cartItem == null)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Item keranjang tidak ditemukan atau stok tidak mencukupi."
            });
        }

        return Ok(new BaseResponse<CartItemDto>
        {
            Success = true,
            Message = "Item keranjang berhasil diperbarui.",
            Data = cartItem
        });
    }

    /// <summary>
    /// Delete cart item
    /// </summary>
    [HttpDelete("items/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteCartItem(Guid id)
    {
        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        var deleted = await _cartService.DeleteCartItemAsync(userId.Value, id);

        if (!deleted)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Item keranjang tidak ditemukan."
            });
        }

        return Ok(new BaseResponse
        {
            Success = true,
            Message = "Item berhasil dihapus dari keranjang."
        });
    }

    /// <summary>
    /// Checkout (create transaction and clear cart)
    /// </summary>
    [HttpPost("checkout")]
    [ProducesResponseType(typeof(CheckoutResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Checkout([FromBody] CheckoutRequest request)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Validasi gagal.",
                Errors = ModelState.Values.SelectMany(v => v.Errors.Select(e => e.ErrorMessage)).ToList()
            });
        }

        if (request.ShippingCost < 0)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Biaya pengiriman tidak boleh negatif."
            });
        }

        var userId = GetUserId();
        if (userId == null)
        {
            return Unauthorized(new BaseResponse
            {
                Success = false,
                Message = "Token tidak valid."
            });
        }

        var checkoutResult = await _cartService.CheckoutAsync(userId.Value, request);

        if (checkoutResult == null)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Gagal checkout. Pastikan keranjang tidak kosong, metode pembayaran valid, dan stok mencukupi."
            });
        }

        return Ok(new BaseResponse<CheckoutResponse>
        {
            Success = true,
            Message = "Checkout berhasil.",
            Data = checkoutResult
        });
    }

    private Guid? GetUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (string.IsNullOrEmpty(userIdClaim) || !Guid.TryParse(userIdClaim, out var userId))
        {
            return null;
        }
        return userId;
    }
}

