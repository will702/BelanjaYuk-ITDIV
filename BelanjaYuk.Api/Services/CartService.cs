using BelanjaYuk.Api.Data;
using BelanjaYuk.Api.Models;
using BelanjaYuk.Shared.DTOs.Cart;
using Microsoft.EntityFrameworkCore;

namespace BelanjaYuk.Api.Services;

public class CartService : ICartService
{
    private readonly BelanjaYukDbContext _context;
    private readonly ILogger<CartService> _logger;

    public CartService(BelanjaYukDbContext context, ILogger<CartService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<CartDto> GetCartAsync(Guid userId, decimal shippingCost = 0m)
    {
        if (shippingCost < 0)
        {
            shippingCost = 0;
        }

        var cartItems = await _context.BuyerCarts
            .Include(c => c.Product)
                .ThenInclude(p => p.Category)
            .Include(c => c.Product)
                .ThenInclude(p => p.ProductImages.OrderBy(img => img.DisplayOrder).ThenBy(img => img.CreatedAt))
            .Where(c => c.IdUser == userId && c.Product.IsActive)
            .OrderBy(c => c.CreatedAt)
            .ToListAsync();

        var items = cartItems.Select(c => MapToCartItemDto(c)).ToList();

        var subtotal = items.Sum(i => i.Subtotal);
        var total = subtotal + shippingCost;

        return new CartDto
        {
            Items = items,
            Subtotal = subtotal,
            ShippingCost = shippingCost,
            Total = total
        };
    }

    public async Task<CartItemDto?> AddCartItemAsync(Guid userId, AddCartItemRequest request)
    {
        // Get product
        var product = await _context.Products
            .Include(p => p.Category)
            .Include(p => p.ProductImages.OrderBy(img => img.DisplayOrder).ThenBy(img => img.CreatedAt))
            .FirstOrDefaultAsync(p => p.IdProduct == request.ProductId && p.IsActive);

        if (product == null)
        {
            return null;
        }

        // Check stock
        if (product.Stock < request.Quantity)
        {
            return null;
        }

        // Check if item already exists in cart
        var existingCartItem = await _context.BuyerCarts
            .FirstOrDefaultAsync(c => c.IdUser == userId && c.IdProduct == request.ProductId);

        if (existingCartItem != null)
        {
            // Update quantity
            var newQuantity = existingCartItem.Quantity + request.Quantity;
            if (newQuantity > 99) newQuantity = 99;
            if (newQuantity > product.Stock) newQuantity = product.Stock;

            existingCartItem.Quantity = newQuantity;
            existingCartItem.UpdatedAt = DateTime.UtcNow;
        }
        else
        {
            // Create new cart item
            var cartItem = new TrBuyerCart
            {
                IdCart = Guid.NewGuid(),
                IdUser = userId,
                IdProduct = request.ProductId,
                Quantity = Math.Min(request.Quantity, 99),
                CreatedAt = DateTime.UtcNow
            };

            _context.BuyerCarts.Add(cartItem);
            existingCartItem = cartItem;
        }

        await _context.SaveChangesAsync();

        // Reload with includes
        var reloaded = await _context.BuyerCarts
            .Include(c => c.Product)
                .ThenInclude(p => p.Category)
            .Include(c => c.Product)
                .ThenInclude(p => p.ProductImages.OrderBy(img => img.DisplayOrder).ThenBy(img => img.CreatedAt))
            .FirstOrDefaultAsync(c => c.IdCart == existingCartItem.IdCart);

        return reloaded != null ? MapToCartItemDto(reloaded) : null;
    }

    public async Task<CartItemDto?> UpdateCartItemAsync(Guid userId, Guid cartItemId, UpdateCartItemRequest request)
    {
        if (request.Quantity < 1 || request.Quantity > 99)
        {
            return null;
        }

        var cartItem = await _context.BuyerCarts
            .Include(c => c.Product)
            .FirstOrDefaultAsync(c => c.IdCart == cartItemId && c.IdUser == userId);

        if (cartItem == null)
        {
            return null;
        }

        // Check stock
        if (request.Quantity > cartItem.Product.Stock)
        {
            return null;
        }

        cartItem.Quantity = request.Quantity;
        cartItem.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync();

        // Reload with includes
        var reloaded = await _context.BuyerCarts
            .Include(c => c.Product)
                .ThenInclude(p => p.Category)
            .Include(c => c.Product)
                .ThenInclude(p => p.ProductImages.OrderBy(img => img.DisplayOrder).ThenBy(img => img.CreatedAt))
            .FirstOrDefaultAsync(c => c.IdCart == cartItemId);

        return reloaded != null ? MapToCartItemDto(reloaded) : null;
    }

    public async Task<bool> DeleteCartItemAsync(Guid userId, Guid cartItemId)
    {
        var cartItem = await _context.BuyerCarts
            .FirstOrDefaultAsync(c => c.IdCart == cartItemId && c.IdUser == userId);

        if (cartItem == null)
        {
            return false;
        }

        _context.BuyerCarts.Remove(cartItem);
        await _context.SaveChangesAsync();

        return true;
    }

    public async Task<CheckoutResponse?> CheckoutAsync(Guid userId, CheckoutRequest request)
    {
        // Get cart items
        var cartItems = await _context.BuyerCarts
            .Include(c => c.Product)
            .Where(c => c.IdUser == userId && c.Product.IsActive)
            .ToListAsync();

        if (cartItems.Count == 0)
        {
            return null;
        }

        // Validate payment method
        var payment = await _context.Payments
            .FirstOrDefaultAsync(p => p.IdPayment == request.PaymentId && p.IsActive);

        if (payment == null)
        {
            return null;
        }

        // Validate shipping cost
        if (request.ShippingCost < 0)
        {
            request.ShippingCost = 0;
        }

        // Calculate totals
        decimal subtotal = 0;
        foreach (var cartItem in cartItems)
        {
            var finalPrice = cartItem.Product.Price;
            
            // Apply discount
            if (cartItem.Product.DiscountPercent.HasValue && cartItem.Product.DiscountPercent.Value > 0)
            {
                finalPrice = cartItem.Product.Price * (1 - cartItem.Product.DiscountPercent.Value / 100);
            }
            else if (cartItem.Product.DiscountAmount.HasValue && cartItem.Product.DiscountAmount.Value > 0)
            {
                finalPrice = cartItem.Product.Price - cartItem.Product.DiscountAmount.Value;
            }

            // Ensure final price doesn't exceed original price
            if (finalPrice > cartItem.Product.Price)
            {
                finalPrice = cartItem.Product.Price;
            }

            if (finalPrice < 0)
            {
                finalPrice = 0;
            }

            subtotal += finalPrice * cartItem.Quantity;

            // Check stock
            if (cartItem.Quantity > cartItem.Product.Stock)
            {
                return null; // Insufficient stock
            }
        }

        var totalAmount = subtotal + request.ShippingCost;

        // Generate transaction number
        var transactionNumber = GenerateTransactionNumber();

        // Create transaction
        var transaction = new TrBuyerTransaction
        {
            IdTransaction = Guid.NewGuid(),
            IdUser = userId,
            TransactionNumber = transactionNumber,
            IdPayment = request.PaymentId,
            TotalAmount = totalAmount,
            Status = "Pending", // Default status
            CreatedAt = DateTime.UtcNow
        };

        _context.BuyerTransactions.Add(transaction);

        // Create transaction details and update stock
        foreach (var cartItem in cartItems)
        {
            var finalPrice = cartItem.Product.Price;
            
            // Apply discount
            if (cartItem.Product.DiscountPercent.HasValue && cartItem.Product.DiscountPercent.Value > 0)
            {
                finalPrice = cartItem.Product.Price * (1 - cartItem.Product.DiscountPercent.Value / 100);
            }
            else if (cartItem.Product.DiscountAmount.HasValue && cartItem.Product.DiscountAmount.Value > 0)
            {
                finalPrice = cartItem.Product.Price - cartItem.Product.DiscountAmount.Value;
            }

            // Ensure final price doesn't exceed original price
            if (finalPrice > cartItem.Product.Price)
            {
                finalPrice = cartItem.Product.Price;
            }

            if (finalPrice < 0)
            {
                finalPrice = 0;
            }

            var detail = new TrBuyerTransactionDetail
            {
                IdTransactionDetail = Guid.NewGuid(),
                IdTransaction = transaction.IdTransaction,
                IdProduct = cartItem.IdProduct,
                Qty = cartItem.Quantity,
                Price = cartItem.Product.Price,
                DiscountPercent = cartItem.Product.DiscountPercent,
                DiscountAmount = cartItem.Product.DiscountAmount,
                FinalPrice = finalPrice,
                CreatedAt = DateTime.UtcNow
            };

            _context.BuyerTransactionDetails.Add(detail);

            // Update stock
            cartItem.Product.Stock -= cartItem.Quantity;
            cartItem.Product.UpdatedAt = DateTime.UtcNow;
        }

        // Clear cart
        _context.BuyerCarts.RemoveRange(cartItems);

        await _context.SaveChangesAsync();

        return new CheckoutResponse
        {
            TransactionId = transaction.IdTransaction,
            TransactionNumber = transaction.TransactionNumber,
            TotalAmount = totalAmount,
            CreatedAt = transaction.CreatedAt
        };
    }

    private string GenerateTransactionNumber()
    {
        var timestamp = DateTime.UtcNow.ToString("yyyyMMddHHmmss");
        var random = new Random().Next(1000, 9999);
        return $"TRX-{timestamp}-{random}";
    }

    private CartItemDto MapToCartItemDto(TrBuyerCart cartItem)
    {
        var product = cartItem.Product;
        var primaryImage = product.ProductImages.FirstOrDefault(img => img.IsPrimary) ?? product.ProductImages.FirstOrDefault();

        // Calculate final price
        var finalPrice = product.Price;
        if (product.DiscountPercent.HasValue && product.DiscountPercent.Value > 0)
        {
            finalPrice = product.Price * (1 - product.DiscountPercent.Value / 100);
        }
        else if (product.DiscountAmount.HasValue && product.DiscountAmount.Value > 0)
        {
            finalPrice = product.Price - product.DiscountAmount.Value;
        }

        // Ensure final price doesn't exceed original price
        if (finalPrice > product.Price)
        {
            finalPrice = product.Price;
        }

        if (finalPrice < 0)
        {
            finalPrice = 0;
        }

        var subtotal = finalPrice * cartItem.Quantity;

        return new CartItemDto
        {
            IdCart = cartItem.IdCart,
            IdProduct = product.IdProduct,
            ProductName = product.ProductName,
            ProductImageUrl = primaryImage?.ImageUrl,
            Price = product.Price,
            DiscountPercent = product.DiscountPercent,
            DiscountAmount = product.DiscountAmount,
            FinalPrice = finalPrice,
            Quantity = cartItem.Quantity,
            Subtotal = subtotal,
            IdCategory = product.IdCategory,
            CategoryName = product.Category?.CategoryName
        };
    }
}

