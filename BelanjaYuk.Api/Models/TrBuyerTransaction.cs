namespace BelanjaYuk.Api.Models;

public class TrBuyerTransaction
{
    public Guid IdTransaction { get; set; }
    public Guid IdUser { get; set; }
    public Guid? IdHomeAddress { get; set; }
    public Guid IdPayment { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public DateTime TransactionDate { get; set; } = DateTime.UtcNow;
    public decimal TotalAmount { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Paid, Shipped, Delivered, Cancelled
    public string? Notes { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public MsUser User { get; set; } = null!;
    public TrHomeAddress? HomeAddress { get; set; }
    public LtPayment Payment { get; set; } = null!;
    public ICollection<TrBuyerTransactionDetail> TransactionDetails { get; set; } = new List<TrBuyerTransactionDetail>();
}

