namespace BelanjaYuk.Api.Models;

public class TrProductReview
{
    public Guid IdReview { get; set; }
    public Guid IdUser { get; set; }
    public Guid IdProduct { get; set; }
    public Guid IdTransactionDetail { get; set; } // Link to specific purchase
    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; } // 5-1000 chars
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public MsUser User { get; set; } = null!;
    public MsProduct Product { get; set; } = null!;
    public TrBuyerTransactionDetail TransactionDetail { get; set; } = null!;
}

