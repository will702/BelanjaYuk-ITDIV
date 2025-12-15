namespace BelanjaYuk.Api.Models;

public class MsProduct
{
    public Guid IdProduct { get; set; }
    public Guid IdCategory { get; set; }
    public Guid IdUserSeller { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public int Stock { get; set; } = 0;
    public decimal? Rating { get; set; }
    public int? ReviewCount { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime DateIn { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public LtCategory Category { get; set; } = null!;
    public MsUserSeller UserSeller { get; set; } = null!;
    public ICollection<TrProductImages> ProductImages { get; set; } = new List<TrProductImages>();
    public ICollection<TrBuyerCart> Carts { get; set; } = new List<TrBuyerCart>();
    public ICollection<TrBuyerTransactionDetail> TransactionDetails { get; set; } = new List<TrBuyerTransactionDetail>();
    public ICollection<TrProductReview> ProductReviews { get; set; } = new List<TrProductReview>();
}

