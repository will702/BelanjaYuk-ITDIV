namespace BelanjaYuk.Api.Models;

public class LtPayment
{
    public Guid IdPayment { get; set; }
    public string PaymentName { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;

    // Navigation properties
    public ICollection<TrBuyerTransaction> Transactions { get; set; } = new List<TrBuyerTransaction>();
}

