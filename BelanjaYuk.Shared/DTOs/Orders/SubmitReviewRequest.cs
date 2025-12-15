namespace BelanjaYuk.Shared.DTOs.Orders;

public class SubmitReviewRequest
{
    public Guid IdTransactionDetail { get; set; }
    public int Rating { get; set; } // 1-5
    public string? Comment { get; set; } // 5-1000 chars, optional
}

