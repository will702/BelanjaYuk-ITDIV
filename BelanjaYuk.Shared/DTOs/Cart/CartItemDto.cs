namespace BelanjaYuk.Shared.DTOs.Cart;

public class CartItemDto
{
    public Guid IdCart { get; set; }
    public Guid IdProduct { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? ProductImageUrl { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; }
    public int Quantity { get; set; }
    public decimal Subtotal { get; set; }
    public Guid? IdCategory { get; set; }
    public string? CategoryName { get; set; }
}

