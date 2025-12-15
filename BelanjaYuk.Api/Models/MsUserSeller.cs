namespace BelanjaYuk.Api.Models;

public class MsUserSeller
{
    public Guid IdUserSeller { get; set; }
    public Guid IdUser { get; set; }
    public string SellerCode { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string? SellerUrl { get; set; }
    public string? Description { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public MsUser User { get; set; } = null!;
    public ICollection<MsProduct> Products { get; set; } = new List<MsProduct>();
}

