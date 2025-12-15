namespace BelanjaYuk.Shared.DTOs.Products;

public class CategoryDto
{
    public Guid IdCategory { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}

