using BelanjaYuk.Api.Controllers;
using BelanjaYuk.Api.Services;
using BelanjaYuk.Shared.DTOs;
using BelanjaYuk.Shared.DTOs.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace BelanjaYuk.Api.Controllers;

[ApiController]
[Route("api/v1/products")]
public class ProductsController : BaseApiController
{
    private readonly IProductService _productService;
    private readonly ILogger<ProductsController> _logger;

    public ProductsController(IProductService productService, ILogger<ProductsController> logger)
    {
        _productService = productService;
        _logger = logger;
    }

    /// <summary>
    /// Get products with search, category filter, and pagination
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(PagedResult<ProductDto>), StatusCodes.Status200OK)]
    public async Task<IActionResult> GetProducts(
        [FromQuery] string? search,
        [FromQuery] Guid? categoryId,
        [FromQuery] Guid? sellerId,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 10;

        var result = await _productService.GetProductsAsync(search, categoryId, sellerId, page, pageSize);
        return Ok(new BaseResponse<PagedResult<ProductDto>>
        {
            Success = true,
            Data = result
        });
    }

    /// <summary>
    /// Get product by ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(ProductDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetProductById(Guid id)
    {
        var product = await _productService.GetProductByIdAsync(id);

        if (product == null)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Produk tidak ditemukan."
            });
        }

        return Ok(new BaseResponse<ProductDto>
        {
            Success = true,
            Data = product
        });
    }

    /// <summary>
    /// Upload multiple images for a product (seller-only)
    /// </summary>
    [HttpPost("{id}/images")]
    [Authorize(Roles = "Seller")]
    [ProducesResponseType(typeof(List<ProductImageDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status403Forbidden)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> UploadProductImages(
        Guid id,
        [FromForm] List<IFormFile> images)
    {
        if (images == null || images.Count == 0)
        {
            return BadRequest(new BaseResponse
            {
                Success = false,
                Message = "Tidak ada gambar yang diunggah."
            });
        }

        // Get seller ID from JWT claim
        var sellerIdClaim = User.FindFirst("sellerId")?.Value;
        if (string.IsNullOrEmpty(sellerIdClaim) || !Guid.TryParse(sellerIdClaim, out var sellerId))
        {
            return Forbid();
        }

        var uploadedImages = await _productService.AddProductImagesAsync(sellerId, id, images);

        if (uploadedImages.Count == 0)
        {
            return NotFound(new BaseResponse
            {
                Success = false,
                Message = "Produk tidak ditemukan atau Anda tidak memiliki akses."
            });
        }

        return Ok(new BaseResponse<List<ProductImageDto>>
        {
            Success = true,
            Message = $"{uploadedImages.Count} gambar berhasil diunggah.",
            Data = uploadedImages
        });
    }
}

