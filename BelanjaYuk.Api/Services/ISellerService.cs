using BelanjaYuk.Shared.DTOs.Sellers;

namespace BelanjaYuk.Api.Services;

public interface ISellerService
{
    Task<(SellerDto? seller, string? errorMessage)> CreateSellerAsync(Guid userId, CreateSellerRequest request);
    Task<SellerDto?> GetSellerByIdAsync(Guid sellerId);
    Task<SellerDto?> GetSellerByUserIdAsync(Guid userId);
    Task<SellerDto?> UpdateSellerAsync(Guid sellerId, Guid userId, UpdateSellerRequest request);
    string GenerateSellerUrl(string sellerName);
}

