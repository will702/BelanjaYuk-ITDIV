namespace BelanjaYuk.Shared.DTOs.Products;

public class ProductDto
{
    public Guid IdProduct { get; set; }
    public Guid IdCategory { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public Guid IdUserSeller { get; set; }
    public string SellerName { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal FinalPrice { get; set; } // Calculated: Price * (1 - DiscountPercent/100)
    public int Stock { get; set; }
    public decimal? Rating { get; set; }
    public int? ReviewCount { get; set; }
    public bool IsActive { get; set; }
    public DateTime DateIn { get; set; }
    public List<ProductImageDto> Images { get; set; } = new();
}

