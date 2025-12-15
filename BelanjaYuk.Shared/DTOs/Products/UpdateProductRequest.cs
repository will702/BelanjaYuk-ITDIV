namespace BelanjaYuk.Shared.DTOs.Products;

public class UpdateProductRequest
{
    public Guid IdCategory { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public int Stock { get; set; }
    public bool IsActive { get; set; } = true;
}

