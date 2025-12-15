namespace BelanjaYuk.Api.Models;

public class LtCategory
{
    public Guid IdCategory { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<MsProduct> Products { get; set; } = new List<MsProduct>();
}

