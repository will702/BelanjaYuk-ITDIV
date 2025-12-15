namespace BelanjaYuk.Shared.DTOs.Auth;

public class RegisterRequest
{
    public string FullName { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string Password { get; set; } = string.Empty;
    public string ConfirmPassword { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public Guid? IdGender { get; set; }
    
    // Optional address fields
    public string? AddressLine1 { get; set; }
    public string? AddressLine2 { get; set; }
    public string? Province { get; set; }
    public string? City { get; set; }
    public string? Subdistrict { get; set; }
    public string? PostalCode { get; set; }
}

