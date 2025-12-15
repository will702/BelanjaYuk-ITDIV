namespace BelanjaYuk.Shared.DTOs.Auth;

public class LoginRequest
{
    public string EmailOrPhone { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool RememberMe { get; set; } = false; // "ingat saya"
}

