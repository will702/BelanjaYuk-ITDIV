namespace BelanjaYuk.Api.Models;

public class MsUserPassword
{
    public Guid IdUserPassword { get; set; }
    public Guid IdUser { get; set; }
    public string PasswordHash { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public MsUser User { get; set; } = null!;
}

