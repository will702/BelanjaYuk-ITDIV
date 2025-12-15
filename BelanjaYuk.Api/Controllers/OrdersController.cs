using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Shared.DTOs;
using BelanjaYuk.Shared.DTOs.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/orders")]
[Authorize]
public class OrdersController : BaseApiController
{
    private readonly IOrderService _orderService;
    private readonly ILogger<OrdersController> _logger;

    public OrdersController(IOrderService orderService, ILogger<OrdersController> logger)
    {
        _orderService = orderService;
        _logger = logger;
    }

    /// <summary>
    /// Get user's orders with date range filter
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<OrderDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetOrders(
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        [FromQuery] string status = "Completed")
    {
        // Validate date range: from <= to
        if (from.HasValue && to.HasValue && from.Value > to.Value)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Tanggal dari tidak boleh lebih besar dari tanggal sampai."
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

        var orders = await _orderService.GetOrdersAsync(userId.Value, from, to, status);

        return Ok(new BaseResponse<List<OrderDto>>
        {
            Success = true,
            Data = orders
        });
    }

    /// <summary>
    /// Submit a review for a product in an order
    /// </summary>
    [HttpPost("reviews")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> SubmitReview([FromBody] SubmitReviewRequest request)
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

        var success = await _orderService.SubmitReviewAsync(userId.Value, request);

        if (!success)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Gagal menambahkan review. Pastikan Anda telah membeli produk ini dan belum memberikan review."
            });
        }

        return Ok(new BaseResponse
        {
            Success = true,
            Message = "Review berhasil ditambahkan."
        });
    }

    /// <summary>
    /// Update an existing review
    /// </summary>
    [HttpPut("reviews/{reviewId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UpdateReview(Guid reviewId, [FromBody] SubmitReviewRequest request)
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

        var success = await _orderService.UpdateReviewAsync(userId.Value, reviewId, request);

        if (!success)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Review tidak ditemukan atau Anda tidak memiliki akses."
            });
        }

        return Ok(new BaseResponse
        {
            Success = true,
            Message = "Review berhasil diperbarui."
        });
    }

    /// <summary>
    /// Delete a review
    /// </summary>
    [HttpDelete("reviews/{reviewId}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DeleteReview(Guid reviewId)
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

        var success = await _orderService.DeleteReviewAsync(userId.Value, reviewId);

        if (!success)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Review tidak ditemukan atau Anda tidak memiliki akses."
            });
        }

        return Ok(new BaseResponse
        {
            Success = true,
            Message = "Review berhasil dihapus."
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

