namespace BelanjaYuk.Shared.DTOs.Cart;

public class CheckoutResponse
{
    public Guid TransactionId { get; set; }
    public string TransactionNumber { get; set; } = string.Empty;
    public decimal TotalAmount { get; set; }
    public DateTime CreatedAt { get; set; }
}

