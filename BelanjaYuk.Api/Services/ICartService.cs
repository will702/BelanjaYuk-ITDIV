using BelanjaYuk.Shared.DTOs.Cart;

namespace BelanjaYuk.Api.Services;

public interface ICartService
{
    Task<CartDto> GetCartAsync(Guid userId, decimal shippingCost = 0m);
    Task<CartItemDto?> AddCartItemAsync(Guid userId, AddCartItemRequest request);
    Task<CartItemDto?> UpdateCartItemAsync(Guid userId, Guid cartItemId, UpdateCartItemRequest request);
    Task<bool> DeleteCartItemAsync(Guid userId, Guid cartItemId);
    Task<CheckoutResponse?> CheckoutAsync(Guid userId, CheckoutRequest request);
}

