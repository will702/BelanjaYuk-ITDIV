using BelanjaYuk.Shared.DTOs.Products;

namespace BelanjaYuk.Api.Services;

public interface IProductService
{
    Task<PagedResult<ProductDto>> GetProductsAsync(string? search, Guid? categoryId, Guid? sellerId, int page = 1, int pageSize = 10);
    Task<ProductDto?> GetProductByIdAsync(Guid productId);
    Task<ProductDto?> CreateProductAsync(Guid sellerId, CreateProductRequest request);
    Task<ProductDto?> UpdateProductAsync(Guid sellerId, Guid productId, UpdateProductRequest request);
    Task<bool> DeleteProductAsync(Guid sellerId, Guid productId);
    Task<List<ProductImageDto>> AddProductImagesAsync(Guid sellerId, Guid productId, List<IFormFile> images);
}

