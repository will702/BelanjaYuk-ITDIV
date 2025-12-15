namespace BelanjaYuk.Shared.DTOs.Sellers;

public class CreateSellerRequest
{
    public string SellerName { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

