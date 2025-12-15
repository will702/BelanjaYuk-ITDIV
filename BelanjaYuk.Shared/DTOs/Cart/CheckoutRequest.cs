namespace BelanjaYuk.Shared.DTOs.Cart;

public class CheckoutRequest
{
    public Guid PaymentId { get; set; }
    public decimal ShippingCost { get; set; } = 0;
}

