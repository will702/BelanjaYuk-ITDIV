namespace BelanjaYuk.Shared.DTOs.Products;

public class ProductImageDto
{
    public Guid IdProductImage { get; set; }
    public Guid IdProduct { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? ImageName { get; set; }
    public int? DisplayOrder { get; set; }
    public bool IsPrimary { get; set; }
}

