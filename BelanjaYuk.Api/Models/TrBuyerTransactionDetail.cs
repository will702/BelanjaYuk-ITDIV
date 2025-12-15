namespace BelanjaYuk.Api.Models;

public class TrBuyerTransactionDetail
{
    public Guid IdTransactionDetail { get; set; }
    public Guid IdTransaction { get; set; }
    public Guid IdProduct { get; set; }
    public int Qty { get; set; }
    public decimal Price { get; set; }
    public decimal? DiscountPercent { get; set; }
    public decimal? DiscountAmount { get; set; }
    public decimal? FinalPrice { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation properties
    public TrBuyerTransaction Transaction { get; set; } = null!;
    public MsProduct Product { get; set; } = null!;
    public ICollection<TrProductReview> Reviews { get; set; } = new List<TrProductReview>();
}

