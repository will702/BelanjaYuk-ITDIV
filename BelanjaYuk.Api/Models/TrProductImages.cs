namespace BelanjaYuk.Api.Models;

public class TrProductImages
{
    public Guid IdProductImage { get; set; }
    public Guid IdProduct { get; set; }
    public string ImageUrl { get; set; } = string.Empty;
    public string? ImageName { get; set; }
    public int? DisplayOrder { get; set; }
    public bool IsPrimary { get; set; } = false;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public MsProduct Product { get; set; } = null!;
}

