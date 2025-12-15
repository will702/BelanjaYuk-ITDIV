namespace BelanjaYuk.Api.Models;

public class MsUser
{
    public Guid IdUser { get; set; }
    public string Username { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? PhoneNumber { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateTime? DateOfBirth { get; set; }
    public Guid? IdGender { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public LtGender? Gender { get; set; }
    public MsUserPassword? UserPassword { get; set; }
    public MsUserSeller? UserSeller { get; set; }
    public ICollection<TrHomeAddress> HomeAddresses { get; set; } = new List<TrHomeAddress>();
    public ICollection<TrBuyerCart> Carts { get; set; } = new List<TrBuyerCart>();
    public ICollection<TrBuyerTransaction> Transactions { get; set; } = new List<TrBuyerTransaction>();
    public ICollection<TrProductReview> ProductReviews { get; set; } = new List<TrProductReview>();
}

