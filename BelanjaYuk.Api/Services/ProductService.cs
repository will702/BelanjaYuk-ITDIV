using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;
using BelanjaYuk.Shared.DTOs.Products;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Services;

public class ProductService : IProductService
{
    private readonly BelanjaYukDbContext _context;
    private readonly ILogger<ProductService> _logger;

    public ProductService(BelanjaYukDbContext context, ILogger<ProductService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResult<ProductDto>> GetProductsAsync(string? search, Guid? categoryId, Guid? sellerId, int page = 1, int pageSize = 10)
    {
        var query = _context.Products
            .Include(p => p.Category)
            .Include(p => p.UserSeller)
            .Include(p => p.ProductImages.OrderBy(img => img.DisplayOrder).ThenBy(img => img.CreatedAt))
            .Where(p => p.IsActive);

        // Apply search filter
        if (!string.IsNullOrWhiteSpace(search))
        {
            var searchLower = search.ToLower();
            query = query.Where(p => 
                p.ProductName.ToLower().Contains(searchLower) ||
                (p.Description != null && p.Description.ToLower().Contains(searchLower)));
        }

        // Apply category filter
        if (categoryId.HasValue)
        {
            query = query.Where(p => p.IdCategory == categoryId.Value);
        }

        // Apply seller filter
        if (sellerId.HasValue)
        {
            query = query.Where(p => p.IdUserSeller == sellerId.Value);
        }

        // Get total count before pagination
        var totalCount = await query.CountAsync();

        // Apply pagination and sorting (newest first)
        var products = await query
            .OrderByDescending(p => p.DateIn)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var productDtos = products.Select(p => MapToDto(p)).ToList();

        return new PagedResult<ProductDto>
        {
            Data = productDtos,
            Page = page,
            PageSize = pageSize,
            TotalCount = totalCount
        };
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid productId)
    {
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.UserSeller)
            .Include(p => p.ProductImages.OrderBy(img => img.DisplayOrder).ThenBy(img => img.CreatedAt))
            .FirstOrDefaultAsync(p => p.IdProduct == productId);

        if (product == null) return null;

        return MapToDto(product);
    }

    public async Task<ProductDto?> CreateProductAsync(Guid sellerId, CreateProductRequest request)
    {
        // Verify seller exists
        var seller = await _context.UserSellers.FirstOrDefaultAsync(s => s.IdUserSeller == sellerId);
        if (seller == null || !seller.IsActive)
        {
            return null;
        }

        // Verify category exists
        var category = await _context.Categories.FirstOrDefaultAsync(c => c.IdCategory == request.IdCategory);
        if (category == null || !category.IsActive)
        {
            return null;
        }

        var product = new MsProduct
        {
            IdProduct = Guid.NewGuid(),
            IdCategory = request.IdCategory,
            IdUserSeller = sellerId,
            ProductName = request.ProductName,
            Description = request.Description,
            Price = request.Price,
            DiscountPercent = request.DiscountPercent,
            DiscountAmount = request.DiscountAmount,
            Stock = request.Stock,
            Rating = null,
            ReviewCount = 0,
            IsActive = true,
            DateIn = DateTime.UtcNow
        };

        _context.Products.Add(product);
        await _context.SaveChangesAsync();

        // Reload with navigation properties
        return await GetProductByIdAsync(product.IdProduct);
    }

    public async Task<ProductDto?> UpdateProductAsync(Guid sellerId, Guid productId, UpdateProductRequest request)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.IdProduct == productId && p.IdUserSeller == sellerId);

        if (product == null)
        {
            return null;
        }

        // Verify category exists if changed
        if (product.IdCategory != request.IdCategory)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.IdCategory == request.IdCategory);
            if (category == null || !category.IsActive)
            {
                return null;
            }
        }

        product.IdCategory = request.IdCategory;
        product.ProductName = request.ProductName;
        product.Description = request.Description;
        product.Price = request.Price;
        product.DiscountPercent = request.DiscountPercent;
        product.DiscountAmount = request.DiscountAmount;
        product.Stock = request.Stock;
        product.IsActive = request.IsActive;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        return await GetProductByIdAsync(productId);
    }

    public async Task<bool> DeleteProductAsync(Guid sellerId, Guid productId)
    {
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.IdProduct == productId && p.IdUserSeller == sellerId);

        if (product == null)
        {
            return false;
        }

        // Soft delete
        product.IsActive = false;
        product.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();
        return true;
    }

    public async Task<List<ProductImageDto>> AddProductImagesAsync(Guid sellerId, Guid productId, List<IFormFile> images)
    {
        // Verify product belongs to seller
        var product = await _context.Products
            .FirstOrDefaultAsync(p => p.IdProduct == productId && p.IdUserSeller == sellerId);

        if (product == null)
        {
            return new List<ProductImageDto>();
        }

        var uploadedImages = new List<ProductImageDto>();

        foreach (var image in images)
        {
            if (image.Length == 0) continue;

            // Convert image to base64 string (hex/blob storage in DB)
            using var ms = new MemoryStream();
            await image.CopyToAsync(ms);
            var imageBytes = ms.ToArray();
            var base64Image = Convert.ToBase64String(imageBytes);
            var imageDataUri = $"data:{image.ContentType};base64,{base64Image}";

            // Check if this is the first image (make it primary)
            var existingImagesCount = await _context.ProductImages
                .CountAsync(img => img.IdProduct == productId);

            var productImage = new TrProductImages
            {
                IdProductImage = Guid.NewGuid(),
                IdProduct = productId,
                ImageUrl = imageDataUri,
                ImageName = image.FileName,
                DisplayOrder = existingImagesCount + 1,
                IsPrimary = existingImagesCount == 0,
                CreatedAt = DateTime.UtcNow
            };

            _context.ProductImages.Add(productImage);

            uploadedImages.Add(new ProductImageDto
            {
                IdProductImage = productImage.IdProductImage,
                IdProduct = productImage.IdProduct,
                ImageUrl = productImage.ImageUrl,
                ImageName = productImage.ImageName,
                DisplayOrder = productImage.DisplayOrder,
                IsPrimary = productImage.IsPrimary
            });
        }

        await _context.SaveChangesAsync();
        return uploadedImages;
    }

    private ProductDto MapToDto(MsProduct product)
    {
        var finalPrice = CalculateFinalPrice(product.Price, product.DiscountPercent, product.DiscountAmount);

        return new ProductDto
        {
            IdProduct = product.IdProduct,
            IdCategory = product.IdCategory,
            CategoryName = product.Category?.CategoryName ?? string.Empty,
            IdUserSeller = product.IdUserSeller,
            SellerName = product.UserSeller?.SellerName ?? string.Empty,
            ProductName = product.ProductName,
            Description = product.Description,
            Price = product.Price,
            DiscountPercent = product.DiscountPercent,
            DiscountAmount = product.DiscountAmount,
            FinalPrice = finalPrice,
            Stock = product.Stock,
            Rating = product.Rating,
            ReviewCount = product.ReviewCount,
            IsActive = product.IsActive,
            DateIn = product.DateIn,
            Images = product.ProductImages.Select(img => new ProductImageDto
            {
                IdProductImage = img.IdProductImage,
                IdProduct = img.IdProduct,
                ImageUrl = img.ImageUrl,
                ImageName = img.ImageName,
                DisplayOrder = img.DisplayOrder,
                IsPrimary = img.IsPrimary
            }).ToList()
        };
    }

    private decimal CalculateFinalPrice(decimal price, decimal? discountPercent, decimal? discountAmount)
    {
        if (discountPercent.HasValue && discountPercent.Value > 0)
        {
            var finalPrice = price * (1 - discountPercent.Value / 100.0m);
            return Math.Max(0, finalPrice); // Ensure non-negative
        }
        else if (discountAmount.HasValue && discountAmount.Value > 0)
        {
            var finalPrice = price - discountAmount.Value;
            return Math.Max(0, finalPrice); // Ensure non-negative
        }
        
        return price;
    }
}

