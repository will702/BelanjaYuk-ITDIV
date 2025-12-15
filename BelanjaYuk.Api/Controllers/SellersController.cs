using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Shared.DTOs;
using BelanjaYuk.Shared.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/sellers/{sellerId}")]
[Authorize(Roles = "Seller")]
public class SellersController : BaseApiController
{
    private readonly IProductService _productService;
    private readonly ILogger<SellersController> _logger;

    public SellersController(IProductService productService, ILogger<SellersController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new product (seller-only)
    /// </summary>
    [HttpPost("products")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> CreateProduct(
        Guid sellerId,
        [FromBody] CreateProductRequest request)
    {
        // Verify seller ID matches authenticated user
        var sellerIdClaim = User.FindFirst("sellerId")?.Value;
        if (string.IsNullOrEmpty(sellerIdClaim) || !Guid.TryParse(sellerIdClaim, out var authenticatedSellerId))
        {
            return Forbid();
        }

        if (sellerId != authenticatedSellerId)
        {
            return Forbid();
        }

        var product = await _productService.CreateProductAsync(sellerId, request);

        if (product == null)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Gagal membuat produk. Pastikan kategori valid dan seller aktif."
            });
        }

        return Created($"/api/v1/products/{product.IdProduct}", new BaseResponse<ProductDto>
        {
            Success = true,
            Message = "Produk berhasil dibuat.",
            Data = product
        });
    }

    /// <summary>
    /// Update a product (seller-only)
    /// </summary>
    [HttpPut("products/{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> UpdateProduct(
        Guid sellerId,
        Guid id,
        [FromBody] UpdateProductRequest request)
    {
        // Verify seller ID matches authenticated user
        var sellerIdClaim = User.FindFirst("sellerId")?.Value;
        if (string.IsNullOrEmpty(sellerIdClaim) || !Guid.TryParse(sellerIdClaim, out var authenticatedSellerId))
        {
            return Forbid();
        }

        if (sellerId != authenticatedSellerId)
        {
            return Forbid();
        }

        var product = await _productService.UpdateProductAsync(sellerId, id, request);

        if (product == null)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Produk tidak ditemukan atau Anda tidak memiliki akses."
            });
        }

        return Ok(new BaseResponse<ProductDto>
        {
            Success = true,
            Message = "Produk berhasil diperbarui.",
            Data = product
        });
    }

    /// <summary>
    /// Soft delete a product (seller-only)
    /// </summary>
    [HttpDelete("products/{id}")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    public async Task<IActionResult> DeleteProduct(Guid sellerId, Guid id)
    {
        // Verify seller ID matches authenticated user
        var sellerIdClaim = User.FindFirst("sellerId")?.Value;
        if (string.IsNullOrEmpty(sellerIdClaim) || !Guid.TryParse(sellerIdClaim, out var authenticatedSellerId))
        {
            return Forbid();
        }

        if (sellerId != authenticatedSellerId)
        {
            return Forbid();
        }

        var deleted = await _productService.DeleteProductAsync(sellerId, id);

        if (!deleted)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Produk tidak ditemukan atau Anda tidak memiliki akses."
            });
        }

        return Ok(new BaseResponse
        {
            Success = true,
            Message = "Produk berhasil dihapus."
        });
    }
}

