namespace BelanjaYuk.Shared.DTOs.Sellers;

public class SellerDto
{
    public Guid IdUserSeller { get; set; }
    public Guid IdUser { get; set; }
    public string SellerCode { get; set; } = string.Empty;
    public string SellerName { get; set; } = string.Empty;
    public string? SellerUrl { get; set; }
    public string? Description { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Address { get; set; }
    public bool IsActive { get; set; }
    public DateTime CreatedAt { get; set; }
}

