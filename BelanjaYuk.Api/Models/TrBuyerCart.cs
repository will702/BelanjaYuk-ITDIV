namespace BelanjaYuk.Api.Models;

public class TrBuyerCart
{
    public Guid IdCart { get; set; }
    public Guid IdUser { get; set; }
    public Guid IdProduct { get; set; }
    public int Quantity { get; set; } = 1;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    // Navigation properties
    public MsUser User { get; set; } = null!;
    public MsProduct Product { get; set; } = null!;
}

